using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Text;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Which panes a <see cref="RichTextEditor"/> shows.</summary>
public enum RichTextEditorMode
{
    /// <summary>The source only, for a field where the markdown itself is the point.</summary>
    Edit,

    /// <summary>
    /// Source and preview side by side, stacking when there is no room for two columns. The default.
    /// </summary>
    Split,

    /// <summary>The rendered result only.</summary>
    Preview,
}

/// <summary>Which formatting buttons a <see cref="RichTextEditor"/> offers.</summary>
[Flags]
public enum RichTextTools
{
    /// <summary>No toolbar. The keyboard shortcuts still work.</summary>
    None = 0,
    /// <summary>Bold, from Ctrl+B.</summary>
    Bold = 1,
    /// <summary>Italic, from Ctrl+I.</summary>
    Italic = 2,
    /// <summary>Strikethrough.</summary>
    Strikethrough = 4,
    /// <summary>Inline code.</summary>
    Code = 8,
    /// <summary>Second-level heading on the lines the selection touches.</summary>
    Heading = 16,
    /// <summary>Block quote.</summary>
    Quote = 32,
    /// <summary>Bullet list.</summary>
    BulletList = 64,
    /// <summary>Numbered list.</summary>
    NumberedList = 128,
    /// <summary>Link, from Ctrl+K.</summary>
    Link = 256,

    /// <summary>Everything. The default.</summary>
    All = Bold | Italic | Strikethrough | Code | Heading | Quote | BulletList | NumberedList | Link,
}

/// <summary>
/// A text editor with a formatting toolbar, keyboard shortcuts and a live preview.
/// </summary>
/// <remarks>
/// <para>
/// <b>The document is markdown, and that is a deliberate trade.</b> A true what-you-see editor needs
/// a document model of formatted runs, text layout across them, and a caret that moves through them
/// — and Avalonia has no <c>RichTextBox</c> to build that on. Storing markdown instead means the
/// caret, selection, undo, clipboard, input methods and accessibility all come from
/// <see cref="TextBox"/>, which has spent years getting them right on five platforms.
/// </para>
/// <para>
/// What you give up is seeing bold text as bold while you type it. What you get is a document that
/// is a <see cref="string"/> — diffable, storable in any column, and readable by anything. For most
/// applications asking for "rich text" that is the better end of the trade, and where it is not,
/// this control is the wrong one.
/// </para>
/// <para>
/// Every formatting command is one call into <see cref="MarkdownSyntax"/>, which is pure string
/// work and tested on its own.
/// </para>
/// </remarks>
[TemplatePart("PART_Editor", typeof(TextBox))]
[TemplatePart("PART_Preview", typeof(ContentControl))]
[PseudoClasses(":mode-edit", ":mode-split", ":mode-preview", ":has-label", ":has-helper", ":error",
    ":toolbar", ":stacked", ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public class RichTextEditor : TemplatedControl
{
    /// <summary>Defines the <see cref="Text"/> property.</summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<RichTextEditor, string?>(
            nameof(Text), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Mode"/> property.</summary>
    /// <remarks>
    /// Defaults to <see cref="RichTextEditorMode.Split"/>. Editing markdown with the preview switched
    /// off is editing punctuation: you press bold and watch two asterisks appear. The rendered half
    /// is the only thing that makes this a rich text editor rather than a text box with buttons.
    /// </remarks>
    public static readonly StyledProperty<RichTextEditorMode> ModeProperty =
        AvaloniaProperty.Register<RichTextEditor, RichTextEditorMode>(
            nameof(Mode), RichTextEditorMode.Split);

    /// <summary>Defines the <see cref="Tools"/> property.</summary>
    public static readonly StyledProperty<RichTextTools> ToolsProperty =
        AvaloniaProperty.Register<RichTextEditor, RichTextTools>(nameof(Tools), RichTextTools.All);

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<RichTextEditor, string?>(nameof(Label));

    /// <summary>Defines the <see cref="HelperText"/> property.</summary>
    public static readonly StyledProperty<string?> HelperTextProperty =
        AvaloniaProperty.Register<RichTextEditor, string?>(nameof(HelperText));

    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<RichTextEditor, string?>(nameof(ErrorText));

    /// <summary>Defines the <see cref="Placeholder"/> property.</summary>
    public static readonly StyledProperty<string?> PlaceholderProperty =
        AvaloniaProperty.Register<RichTextEditor, string?>(nameof(Placeholder));

    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<RichTextEditor, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="ShowToolbar"/> property.</summary>
    public static readonly StyledProperty<bool> ShowToolbarProperty =
        AvaloniaProperty.Register<RichTextEditor, bool>(nameof(ShowToolbar), true);

    /// <summary>Defines the <see cref="MinLines"/> property.</summary>
    public static readonly StyledProperty<int> MinLinesProperty =
        AvaloniaProperty.Register<RichTextEditor, int>(nameof(MinLines), 6);

    /// <summary>Defines the <see cref="Preview"/> property.</summary>
    public static readonly DirectProperty<RichTextEditor, Control?> PreviewProperty =
        AvaloniaProperty.RegisterDirect<RichTextEditor, Control?>(nameof(Preview), editor => editor.Preview);

    /// <summary>Defines the <see cref="WordCount"/> property.</summary>
    public static readonly DirectProperty<RichTextEditor, int> WordCountProperty =
        AvaloniaProperty.RegisterDirect<RichTextEditor, int>(nameof(WordCount), editor => editor.WordCount);

    /// <summary>Below this the split lays out as two rows rather than two columns.</summary>
    private const double SplitThreshold = 620;

    /// <summary>
    /// How long typing has to pause before the preview is rebuilt. Rendering on every keystroke is
    /// wasted work on a long document, and a preview that lags a few frames behind the caret is not
    /// something anyone notices.
    /// </summary>
    private static readonly TimeSpan PreviewDelay = TimeSpan.FromMilliseconds(150);

    private readonly AdaptiveWatcher _adaptive;

    private TextBox? _editor;
    private Grid? _split;
    private Control? _divider;
    private Control? _previewHost;
    private DispatcherTimer? _previewTimer;
    private Control? _preview;
    private int _wordCount;
    private bool? _stacked;

    /// <summary>Raised after a formatting command changes the source.</summary>
    public event EventHandler? FormattingApplied;
    /// <summary>Raised after the preview is rebuilt.</summary>
    public event EventHandler? PreviewRebuilt;

    /// <summary>The markdown source. Binds two-way.</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Which panes are shown. Defaults to <see cref="RichTextEditorMode.Edit"/>.</summary>
    public RichTextEditorMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>Which formatting buttons the toolbar offers. Defaults to <see cref="RichTextTools.All"/>.</summary>
    public RichTextTools Tools
    {
        get => GetValue(ToolsProperty);
        set => SetValue(ToolsProperty, value);
    }

    /// <summary>Caption above the editor.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Guidance below it. Replaced by <see cref="ErrorText"/> when that is set.</summary>
    public string? HelperText
    {
        get => GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Validation message. Non-empty switches the appearance and replaces the helper text.</summary>
    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Watermark shown in an empty editor.</summary>
    public string? Placeholder
    {
        get => GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Stops editing without dimming the text, for a document someone may still want to read.</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>The formatting toolbar. Shortcuts keep working when it is hidden.</summary>
    public bool ShowToolbar
    {
        get => GetValue(ShowToolbarProperty);
        set => SetValue(ShowToolbarProperty, value);
    }

    /// <summary>How many lines tall the editor starts. It grows past this with the content.</summary>
    public int MinLines
    {
        get => GetValue(MinLinesProperty);
        set => SetValue(MinLinesProperty, value);
    }

    /// <summary>The rendered preview. Rebuilt shortly after typing stops.</summary>
    public Control? Preview
    {
        get => _preview;
        private set => SetAndRaise(PreviewProperty, ref _preview, value);
    }

    /// <summary>Words in the source, for a character or word budget shown next to the editor.</summary>
    public int WordCount
    {
        get => _wordCount;
        private set => SetAndRaise(WordCountProperty, ref _wordCount, value);
    }

    /// <summary>Clears the document without replacing the text binding.</summary>
    public bool ClearDocument()
    {
        if (string.IsNullOrEmpty(Text) || IsReadOnly) return false;
        SetCurrentValue(TextProperty, string.Empty);
        return true;
    }

    /// <summary>Changes mode and reports whether it changed.</summary>
    public bool SetMode(RichTextEditorMode mode)
    {
        if (Mode == mode) return false;
        SetCurrentValue(ModeProperty, mode);
        return true;
    }

    /// <summary>Moves keyboard focus into the source editor when it is available.</summary>
    public bool FocusEditor() => _editor?.Focus() == true;

    /// <summary>Rebuilds the preview immediately.</summary>
    public void RefreshPreview()
    {
        _previewTimer?.Stop();
        _previewTimer = null;
        RebuildPreview();
    }

    /// <summary>Raises <see cref="FormattingApplied"/>.</summary>
    protected virtual void OnFormattingApplied() => FormattingApplied?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="PreviewRebuilt"/>.</summary>
    protected virtual void OnPreviewRebuilt() => PreviewRebuilt?.Invoke(this, EventArgs.Empty);

    /// <summary>Applies bold to the selection, or removes it.</summary>
    public void ToggleBold() => Apply((text, start, length) => MarkdownSyntax.ToggleWrap(text, start, length, "**"));

    /// <summary>Applies italic to the selection, or removes it.</summary>
    public void ToggleItalic() => Apply((text, start, length) => MarkdownSyntax.ToggleWrap(text, start, length, "*"));

    /// <summary>Applies strikethrough to the selection, or removes it.</summary>
    public void ToggleStrikethrough() => Apply((text, start, length) => MarkdownSyntax.ToggleWrap(text, start, length, "~~"));

    /// <summary>Applies inline code to the selection, or removes it.</summary>
    public void ToggleCode() => Apply((text, start, length) => MarkdownSyntax.ToggleWrap(text, start, length, "`"));

    /// <summary>Makes the lines the selection touches a heading, or removes it.</summary>
    public void ToggleHeading() => Apply((text, start, length) => MarkdownSyntax.TogglePrefix(text, start, length, "## "));

    /// <summary>Makes the lines the selection touches a quote, or removes it.</summary>
    public void ToggleQuote() => Apply((text, start, length) => MarkdownSyntax.TogglePrefix(text, start, length, "> "));

    /// <summary>Makes the lines the selection touches a bullet list, or removes it.</summary>
    public void ToggleBulletList() => Apply((text, start, length) => MarkdownSyntax.TogglePrefix(text, start, length, "- "));

    /// <summary>Makes the lines the selection touches a numbered list, or removes it.</summary>
    public void ToggleNumberedList() => Apply(MarkdownSyntax.ToggleOrderedList);

    /// <summary>Turns the selection into a link, leaving the caret where the URL goes.</summary>
    public void InsertLink(string? url = null) =>
        Apply((text, start, length) => MarkdownSyntax.InsertLink(text, start, length, url));

    /// <summary>Creates a <see cref="RichTextEditor"/>.</summary>
    public RichTextEditor()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        UpdatePseudoClasses();
        RebuildPreview();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdatePseudoClasses();
        RebuildPreview();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
        _previewTimer?.Stop();
        _previewTimer = null;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _editor = e.NameScope.Find<TextBox>("PART_Editor");
        _split = e.NameScope.Find<Grid>("PART_Split");
        _divider = e.NameScope.Find<Control>("PART_Divider");
        _previewHost = e.NameScope.Find<Control>("PART_PreviewHost");

        Wire(e, "PART_Bold", ToggleBold);
        Wire(e, "PART_Italic", ToggleItalic);
        Wire(e, "PART_Strikethrough", ToggleStrikethrough);
        Wire(e, "PART_Code", ToggleCode);
        Wire(e, "PART_Heading", ToggleHeading);
        Wire(e, "PART_Quote", ToggleQuote);
        Wire(e, "PART_BulletList", ToggleBulletList);
        Wire(e, "PART_NumberedList", ToggleNumberedList);
        Wire(e, "PART_Link", () => InsertLink());

        _stacked = null;
        _placedMode = null;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        // Avalonia has no container queries, so the split falls back to two rows from here — the
        // same approach the documentation site's playground uses for the same reason.
        ApplyLayout(finalSize.Width < SplitThreshold);
        return base.ArrangeOverride(finalSize);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        // The shortcuts are handled here rather than on the text box so they keep working when the
        // toolbar is hidden, and so a consumer who retemplates the toolbar away does not lose them.
        var accelerator = e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta);

        if (accelerator && !IsReadOnly)
        {
            switch (e.Key)
            {
                case Key.B:
                    ToggleBold();
                    e.Handled = true;
                    return;

                case Key.I:
                    ToggleItalic();
                    e.Handled = true;
                    return;

                case Key.K:
                    InsertLink();
                    e.Handled = true;
                    return;
            }
        }

        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == TextProperty)
        {
            SchedulePreview();
            UpdateWordCount();
        }

        if (change.Property == ModeProperty ||
            change.Property == LabelProperty ||
            change.Property == HelperTextProperty ||
            change.Property == ErrorTextProperty ||
            change.Property == ToolsProperty ||
            change.Property == ShowToolbarProperty)
        {
            UpdatePseudoClasses();
        }

        if (change.Property == ModeProperty)
        {
            ApplyLayout(Bounds.Width < SplitThreshold);
        }
    }

    /// <summary>Whether a given tool is switched on, for the template to bind each button's visibility.</summary>
    public bool HasTool(RichTextTools tool) => Tools.HasFlag(tool) && ShowToolbar;

    private void Wire(TemplateAppliedEventArgs e, string name, Action action)
    {
        // Fully qualified: in this namespace a bare Button is the Kit one, and the toolbar's are
        // plain framework buttons.
        if (e.NameScope.Find<Avalonia.Controls.Button>(name) is { } button)
        {
            button.Click += (_, args) =>
            {
                action();
                args.Handled = true;
            };
        }
    }

    /// <summary>
    /// Runs one formatting command against the editor's current selection and puts the caret back
    /// where the command asked for it.
    /// </summary>
    private void Apply(Func<string?, int, int, MarkdownEdit> command)
    {
        if (IsReadOnly)
        {
            return;
        }

        var start = _editor?.SelectionStart ?? 0;
        var end = _editor?.SelectionEnd ?? 0;

        // A selection dragged right to left reports its ends the other way round.
        var from = Math.Min(start, end);
        var length = Math.Abs(end - start);

        var edit = command(Text, from, length);
        if (edit.Text == Text) return;
        SetCurrentValue(TextProperty, edit.Text);
        OnFormattingApplied();

        if (_editor is null)
        {
            return;
        }

        // After the text is replaced, not during: the box clamps a selection against the text it
        // currently holds, so setting it first would lose anything past the old length.
        Dispatcher.UIThread.Post(() =>
        {
            _editor.SelectionStart = edit.SelectionStart;
            _editor.SelectionEnd = edit.SelectionStart + edit.SelectionLength;
            _editor.Focus();
        }, DispatcherPriority.Input);
    }

    private void SchedulePreview()
    {
        _previewTimer?.Stop();
        _previewTimer = new DispatcherTimer { Interval = PreviewDelay };
        _previewTimer.Tick += (_, _) =>
        {
            _previewTimer?.Stop();
            _previewTimer = null;
            RebuildPreview();
        };

        _previewTimer.Start();
    }

    private void RebuildPreview()
    {
        Preview = MarkdownRenderer.Render(Text, this);
        OnPreviewRebuilt();
    }

    private void UpdateWordCount() =>
        WordCount = string.IsNullOrWhiteSpace(Text)
            ? 0
            : Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    private RichTextEditorMode? _placedMode;

    /// <summary>
    /// Puts the editor and the preview into the grid: side by side when there is room, stacked when
    /// there is not, and one pane filling the whole thing in the single-pane modes.
    /// </summary>
    private void ApplyLayout(bool stacked)
    {
        if (_stacked == stacked && _placedMode == Mode)
        {
            return;
        }

        _stacked = stacked;
        _placedMode = Mode;
        PseudoClasses.Set(":stacked", stacked);

        if (_split is null)
        {
            return;
        }

        // The panes have just been given different amounts of room, and a wrapped paragraph measured
        // against the old width would keep the line breaks it worked out there — visibly, as text
        // running past the edge of its column.
        InvalidateMeasure();

        if (Mode != RichTextEditorMode.Split)
        {
            _split.ColumnDefinitions = new ColumnDefinitions("*");
            _split.RowDefinitions = new RowDefinitions("*");
            Place(_editor, 0, 0);
            Place(_previewHost, 0, 0);
            Place(_divider, 0, 0);
            return;
        }

        if (stacked)
        {
            _split.ColumnDefinitions = new ColumnDefinitions("*");
            _split.RowDefinitions = new RowDefinitions("Auto,Auto,Auto");
            Place(_editor, 0, 0);
            Place(_divider, 1, 0);
            Place(_previewHost, 2, 0);
            return;
        }

        _split.ColumnDefinitions = new ColumnDefinitions("*,Auto,*");
        _split.RowDefinitions = new RowDefinitions("*");
        Place(_editor, 0, 0);
        Place(_divider, 0, 1);
        Place(_previewHost, 0, 2);
    }

    private static void Place(Control? control, int row, int column)
    {
        if (control is null)
        {
            return;
        }

        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);

        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);

        PseudoClasses.Set(":mode-edit", Mode == RichTextEditorMode.Edit);
        PseudoClasses.Set(":mode-split", Mode == RichTextEditorMode.Split);
        PseudoClasses.Set(":mode-preview", Mode == RichTextEditorMode.Preview);

        var hasError = !string.IsNullOrEmpty(ErrorText);
        PseudoClasses.Set(":error", hasError);
        PseudoClasses.Set(":has-label", !string.IsNullOrEmpty(Label));
        PseudoClasses.Set(":has-helper", hasError || !string.IsNullOrEmpty(HelperText));
        PseudoClasses.Set(":toolbar", ShowToolbar && Tools != RichTextTools.None);
    }
}
