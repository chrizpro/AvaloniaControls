using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>The surface treatment of a chip.</summary>
public enum ChipVariant
{
    /// <summary>A transparent surface with an outline.</summary>
    Outlined,
    /// <summary>A solid neutral surface.</summary>
    Filled,
    /// <summary>A soft primary tint, with the text in the primary color.</summary>
    Tonal,
    /// <summary>A solid primary fill. The strongest chip.</summary>
    Solid,
}

/// <summary>
/// A compact pill for a filter, a choice or an entered value. Toggles like a filter chip by default;
/// turn <see cref="IsSelectable"/> off and <see cref="IsRemovable"/> on for an input chip.
/// </summary>
[TemplatePart("PART_RemoveButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":has-icon", ":removable", ":filled", ":tonal", ":solid", ":small", ":large", ":clickable", ":touch")]
public class Chip : ToggleButton
{
    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<Chip, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ChipVariant> VariantProperty = AvaloniaProperty.Register<Chip, ChipVariant>(nameof(Variant));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<Chip, ControlSize>(nameof(Size), ControlSize.Medium);
    /// <summary>Defines the <see cref="IsClickable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClickableProperty = AvaloniaProperty.Register<Chip, bool>(nameof(IsClickable), true);
    /// <summary>Defines the <see cref="IconTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty = AvaloniaProperty.Register<Chip, IDataTemplate?>(nameof(IconTemplate));
    /// <summary>Defines the <see cref="RemoveIcon"/> property.</summary>
    public static readonly StyledProperty<object?> RemoveIconProperty = AvaloniaProperty.Register<Chip, object?>(nameof(RemoveIcon), "×");
    /// <summary>Defines the <see cref="RemoveIconTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> RemoveIconTemplateProperty = AvaloniaProperty.Register<Chip, IDataTemplate?>(nameof(RemoveIconTemplate));

    /// <summary>Outlined or filled treatment. Defaults to Outlined.</summary>
    public ChipVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    /// <summary>Small, medium, or large sizing. Touch targets remain at least 44 pixels.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>Allows body activation and selection. Removal remains independent.</summary>
    public bool IsClickable { get => GetValue(IsClickableProperty); set => SetValue(IsClickableProperty, value); }
    /// <summary>Template for the leading icon or avatar content.</summary>
    public IDataTemplate? IconTemplate { get => GetValue(IconTemplateProperty); set => SetValue(IconTemplateProperty, value); }
    /// <summary>Content of the remove affordance, default ×.</summary>
    public object? RemoveIcon { get => GetValue(RemoveIconProperty); set => SetValue(RemoveIconProperty, value); }
    /// <summary>Template for the remove affordance.</summary>
    public IDataTemplate? RemoveIconTemplate { get => GetValue(RemoveIconTemplateProperty); set => SetValue(RemoveIconTemplateProperty, value); }

    /// <summary>Defines the <see cref="IsSelectable"/> property.</summary>
    public static readonly StyledProperty<bool> IsSelectableProperty =
        AvaloniaProperty.Register<Chip, bool>(nameof(IsSelectable), true);

    /// <summary>Defines the <see cref="IsRemovable"/> property.</summary>
    public static readonly StyledProperty<bool> IsRemovableProperty =
        AvaloniaProperty.Register<Chip, bool>(nameof(IsRemovable));

    /// <summary>Defines the <see cref="RemoveCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> RemoveCommandProperty =
        AvaloniaProperty.Register<Chip, ICommand?>(nameof(RemoveCommand));

    /// <summary>Defines the <see cref="RemoveCommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> RemoveCommandParameterProperty =
        AvaloniaProperty.Register<Chip, object?>(nameof(RemoveCommandParameter));

    /// <summary>Defines the <see cref="Removed"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> RemovedEvent =
        RoutedEvent.Register<Chip, RoutedEventArgs>(nameof(Removed), RoutingStrategies.Bubble);

    private Avalonia.Controls.Button? _remove;
    private readonly AdaptiveWatcher _adaptive;

    /// <summary>Creates a <see cref="Chip"/>.</summary>
    public Chip() { _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses); UpdatePseudoClasses(); }

    /// <summary>Activates the chip through its normal click/command path.</summary>
    public bool Invoke()
    {
        if (!IsClickable || !IsEffectivelyEnabled || Command?.CanExecute(CommandParameter) == false) return false;
        OnClick();
        return true;
    }

    /// <inheritdoc />
    protected override void OnClick() { if (IsClickable) base.OnClick(); }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (IsFocused && (e.Key is Key.Delete or Key.Back) && RequestRemove()) { e.Handled = true; return; }
        base.OnKeyUp(e);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _adaptive.Attach(); UpdatePseudoClasses(); }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _adaptive.Detach(); base.OnDetachedFromVisualTree(e); }

    /// <summary>Raised when the remove button is pressed. The chip does not remove itself.</summary>
    public event EventHandler<RoutedEventArgs> Removed
    {
        add => AddHandler(RemovedEvent, value);
        remove => RemoveHandler(RemovedEvent, value);
    }

    /// <summary>Content shown before the label.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Whether a press toggles <c>IsChecked</c>.</summary>
    public bool IsSelectable
    {
        get => GetValue(IsSelectableProperty);
        set => SetValue(IsSelectableProperty, value);
    }

    /// <summary>Shows a remove button after the label.</summary>
    public bool IsRemovable
    {
        get => GetValue(IsRemovableProperty);
        set => SetValue(IsRemovableProperty, value);
    }

    /// <summary>Run when the remove button is pressed.</summary>
    public ICommand? RemoveCommand
    {
        get => GetValue(RemoveCommandProperty);
        set => SetValue(RemoveCommandProperty, value);
    }

    /// <summary>Invokes the remove command and event without removing the control from its parent.</summary>
    public bool RequestRemove()
    {
        if (!IsRemovable || !IsEffectivelyEnabled || RemoveCommand?.CanExecute(RemoveCommandParameter) == false) return false;
        RemoveCommand?.Execute(RemoveCommandParameter);
        OnRemoved();
        return true;
    }

    /// <summary>Raises <see cref="Removed"/>. Override to customize a reusable chip family.</summary>
    protected virtual void OnRemoved() => RaiseEvent(new RoutedEventArgs(RemovedEvent));

    /// <summary>Passed to <see cref="RemoveCommand"/>.</summary>
    public object? RemoveCommandParameter
    {
        get => GetValue(RemoveCommandParameterProperty);
        set => SetValue(RemoveCommandParameterProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Chip);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_remove is not null) _remove.Click -= OnRemoveClick;
        base.OnApplyTemplate(e);
        _remove = e.NameScope.Find<Avalonia.Controls.Button>("PART_RemoveButton");
        if (_remove is not null) _remove.Click += OnRemoveClick;
    }

    /// <inheritdoc />
    protected override void Toggle()
    {
        if (IsSelectable)
        {
            base.Toggle();
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property)) _adaptive.Refresh();
        if (change.Property == IconProperty || change.Property == IsRemovableProperty ||
            change.Property == VariantProperty || change.Property == SizeProperty || change.Property == IsClickableProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void OnRemoveClick(object? sender, RoutedEventArgs e)
    {
        // The remove button is inside the chip, so without this its click would toggle the chip too.
        e.Handled = true;

        RequestRemove();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":has-icon", Icon is not null);
        PseudoClasses.Set(":removable", IsRemovable);
        PseudoClasses.Set(":filled", Variant == ChipVariant.Filled);
        PseudoClasses.Set(":tonal", Variant == ChipVariant.Tonal);
        PseudoClasses.Set(":solid", Variant == ChipVariant.Solid);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":clickable", IsClickable);
        PseudoClasses.Set(":touch", _adaptive.IsTouch);
    }
}

/// <summary>A track of mutually exclusive segments, one of which is selected.</summary>
/// <remarks>
/// It derives from <see cref="ListBox"/>, so <c>ItemsSource</c>, <c>SelectedItem</c>,
/// <c>SelectedIndex</c>, <c>SelectionMode</c> and arrow-key navigation are the framework's. One
/// segment is selected by default; <c>SelectionMode="Multiple"</c> turns it into a row of toggles.
/// </remarks>
public partial class SegmentedControl : ListBox
{
    /// <summary>Defines the <see cref="CanSelectIndex"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanSelectIndexProperty =
        AvaloniaProperty.Register<SegmentedControl, Func<int, bool>?>(nameof(CanSelectIndex));

    private int _lastSelectedIndex = -1;

    /// <summary>Creates a segmented control.</summary>
    public SegmentedControl()
    {
        ReadOnlyInput.Install(this, () => IsReadOnly);
        UpdateAppearance();
        SelectionChanged += (_, _) =>
        {
            if (_lastSelectedIndex == SelectedIndex) return;
            var previous = _lastSelectedIndex;
            _lastSelectedIndex = SelectedIndex;
            OnSelectionCommitted(new IndexSelectionChangedEventArgs(previous, SelectedIndex));
        };
    }

    /// <summary>Composable policy for imperative segment selection.</summary>
    public Func<int, bool>? CanSelectIndex
    {
        get => GetValue(CanSelectIndexProperty);
        set => SetValue(CanSelectIndexProperty, value);
    }

    /// <summary>Raised after the selected segment changes.</summary>
    public event EventHandler<IndexSelectionChangedEventArgs>? SelectionCommitted;

    /// <summary>Selects a segment by index.</summary>
    public bool SelectIndex(int index)
    {
        if (IsReadOnly || !IsEffectivelyEnabled || index < 0 || index >= ItemCount || CanSelectIndex?.Invoke(index) == false) return false;
        SetCurrentValue(SelectedIndexProperty, index);
        return SelectedIndex == index;
    }

    /// <summary>Selects the next segment.</summary>
    public bool SelectNext() => SelectIndex(SelectedIndex + 1);

    /// <summary>Selects the previous segment.</summary>
    public bool SelectPrevious() => SelectIndex(SelectedIndex - 1);

    /// <summary>Raises <see cref="SelectionCommitted"/>.</summary>
    protected virtual void OnSelectionCommitted(IndexSelectionChangedEventArgs e) => SelectionCommitted?.Invoke(this, e);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SegmentedControl);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new SegmentedControlItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<SegmentedControlItem>(item, out recycleKey);
}

/// <summary>One segment of a <see cref="SegmentedControl"/>.</summary>
[PseudoClasses(":small", ":medium", ":large", ":outlined")]
public class SegmentedControlItem : ListBoxItem
{
    /// <summary>Creates a medium segment in the track look.</summary>
    public SegmentedControlItem() => ApplyAppearance(ControlSize.Medium, SegmentedControlVariant.Track);

    internal void ApplyAppearance(ControlSize size, SegmentedControlVariant variant)
    {
        PseudoClasses.Set(":small", size == ControlSize.Small);
        PseudoClasses.Set(":medium", size == ControlSize.Medium);
        PseudoClasses.Set(":large", size == ControlSize.Large);
        PseudoClasses.Set(":outlined", variant == SegmentedControlVariant.Outlined);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SegmentedControlItem);
}

/// <summary>One box of a <see cref="OtpField"/>.</summary>
/// <param name="Text">What the box shows: the character, its mask, or nothing.</param>
/// <param name="IsActive">Whether the next character typed lands here.</param>
/// <param name="IsFilled">Whether the box holds a character.</param>
public sealed record OtpCell(string Text, bool IsActive, bool IsFilled);

/// <summary>A one-time code or PIN entered into a row of single-character boxes.</summary>
/// <remarks>
/// Derives from <see cref="TextBox"/> and keeps a real, invisible text presenter, so the soft
/// keyboard and paste are the platform's. The boxes are a drawing of
/// <c>Text</c>, not separate fields with focus hopping between them.
/// </remarks>
[PseudoClasses(":error", ":complete", ":field-outlined", ":field-filled", ":field-flushed")]
public partial class OtpField : TextBox
{
    /// <summary>Defines the <see cref="Length"/> property.</summary>
    public static readonly StyledProperty<int> LengthProperty =
        AvaloniaProperty.Register<OtpField, int>(nameof(Length), 6, coerce: (_, v) => Math.Clamp(v, 1, 12));

    /// <summary>Defines the <see cref="IsMasked"/> property.</summary>
    public static readonly StyledProperty<bool> IsMaskedProperty =
        AvaloniaProperty.Register<OtpField, bool>(nameof(IsMasked));

    /// <summary>Defines the <see cref="DigitsOnly"/> property.</summary>
    public static readonly StyledProperty<bool> DigitsOnlyProperty =
        AvaloniaProperty.Register<OtpField, bool>(nameof(DigitsOnly), true);

    /// <summary>Defines the <see cref="HasError"/> property.</summary>
    public static readonly StyledProperty<bool> HasErrorProperty =
        AvaloniaProperty.Register<OtpField, bool>(nameof(HasError));

    /// <summary>Defines the <see cref="Cells"/> property.</summary>
    public static readonly DirectProperty<OtpField, IReadOnlyList<OtpCell>> CellsProperty =
        AvaloniaProperty.RegisterDirect<OtpField, IReadOnlyList<OtpCell>>(nameof(Cells), o => o.Cells);

    private IReadOnlyList<OtpCell> _cells = [];
    private bool _sanitizing;
    private bool _wasComplete;

    /// <summary>Creates a <see cref="OtpField"/>.</summary>
    public OtpField()
    {
        MaxLength = Length;
        TextInputOptions.SetContentType(this, TextInputContentType.Digits);
        UpdateCells();
        UpdateVariantClasses();
    }

    /// <summary>Raised when the last box is filled.</summary>
    public event EventHandler? Completed;
    /// <summary>Raised when <see cref="TrySubmit"/> accepts a complete code.</summary>
    public event EventHandler? Submitted;

    /// <summary>How many characters the code has.</summary>
    public int Length
    {
        get => GetValue(LengthProperty);
        set => SetValue(LengthProperty, value);
    }

    /// <summary>Shows a dot in place of each character.</summary>
    public bool IsMasked
    {
        get => GetValue(IsMaskedProperty);
        set => SetValue(IsMaskedProperty, value);
    }

    /// <summary>Accepts digits alone, and asks the platform for its numeric keyboard.</summary>
    public bool DigitsOnly
    {
        get => GetValue(DigitsOnlyProperty);
        set => SetValue(DigitsOnlyProperty, value);
    }

    /// <summary>Switches the boxes to their error appearance, for a code that was rejected.</summary>
    public bool HasError
    {
        get => GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    /// <summary>The boxes, as the template draws them.</summary>
    public IReadOnlyList<OtpCell> Cells
    {
        get => _cells;
        private set => SetAndRaise(CellsProperty, ref _cells, value);
    }

    /// <summary>Whether every box is filled.</summary>
    public bool IsComplete => (Text?.Length ?? 0) == Length;

    /// <summary>Clears the code and, optionally, its error state without replacing bindings.</summary>
    public void ClearCode(bool clearError = true)
    {
        SetCurrentValue(TextProperty, string.Empty);
        if (clearError) SetCurrentValue(HasErrorProperty, false);
        MoveCaretToEnd();
    }

    /// <summary>Sets a pasted or restored code through the same sanitization path as user input.</summary>
    public void SetCode(string? code) => SetCurrentValue(TextProperty, code ?? string.Empty);

    /// <summary>Submits the current code when complete.</summary>
    public bool TrySubmit()
    {
        if (!IsComplete) return false;
        OnSubmitted();
        return true;
    }

    /// <summary>Raises <see cref="Completed"/>. Override to add reusable completion behavior.</summary>
    protected virtual void OnCompleted()
    {
        Completed?.Invoke(this, EventArgs.Empty);
        if (IsFocused && !IsReadOnly && IsEffectivelyEnabled)
        {
            if (AutoSubmit) TrySubmit();
            if (BlurOnComplete) TopLevel.GetTopLevel(this)?.FocusManager?.ClearFocus();
        }
    }

    /// <summary>Raises <see cref="Submitted"/>.</summary>
    protected virtual void OnSubmitted() => Submitted?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(OtpField);

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        // The base class would put the caret wherever the press landed in the invisible text. There
        // is one place to type here, and it is the end.
        Focus();
        MoveCaretToEnd();
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        MoveCaretToEnd();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(GotFocusEventArgs e)
    {
        base.OnGotFocus(e);
        MoveCaretToEnd();
        UpdateCells();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        UpdateCells();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TextProperty)
        {
            if (Sanitize())
            {
                return;
            }

            UpdateCells();

            var completed = IsComplete && !_wasComplete;
            _wasComplete = IsComplete;
            if (completed) OnCompleted();
        }
        else if (change.Property == LengthProperty)
        {
            MaxLength = Length;
            _wasComplete = IsComplete;

            if (!Sanitize())
            {
                UpdateCells();
            }
        }
        else if (change.Property == DigitsOnlyProperty)
        {
            TextInputOptions.SetContentType(this, DigitsOnly ? TextInputContentType.Digits : TextInputContentType.Normal);

            if (!Sanitize())
            {
                UpdateCells();
            }
        }
        else if (change.Property == IsMaskedProperty)
        {
            UpdateCells();
        }
        else if (change.Property == HasErrorProperty)
        {
            PseudoClasses.Set(":error", HasError);
        }
    }

    /// <summary>
    /// Drops what the field does not accept: a pasted code arrives with spaces, dashes, or more
    /// characters than there are boxes.
    /// </summary>
    /// <returns>True if the text was rewritten, in which case this runs again for the new text.</returns>
    private bool Sanitize()
    {
        if (_sanitizing)
        {
            return false;
        }

        var text = Text ?? string.Empty;
        var kept = new string(text.Where(c => DigitsOnly ? char.IsDigit(c) : !char.IsWhiteSpace(c)).Take(Length).ToArray());

        if (kept == text)
        {
            return false;
        }

        // Setting the text re-enters the property change, which draws the boxes and reports
        // completion for the cleaned value; none of that is repeated here.
        _sanitizing = true;
        SetCurrentValue(TextProperty, kept);
        _sanitizing = false;

        MoveCaretToEnd();
        return true;
    }

    private void MoveCaretToEnd()
    {
        var end = Text?.Length ?? 0;
        SelectionStart = SelectionEnd = CaretIndex = end;
    }

    private void UpdateCells()
    {
        var text = Text ?? string.Empty;
        var active = IsFocused ? Math.Min(text.Length, Length - 1) : -1;

        Cells = Enumerable.Range(0, Length)
            .Select(i => new OtpCell(
                i < text.Length ? (IsMasked ? "●" : text[i].ToString()) : string.Empty,
                i == active,
                i < text.Length))
            .ToList();

        PseudoClasses.Set(":complete", IsComplete);
    }
}

/// <summary>Shared surface of <see cref="DateTimeField"/> and <see cref="TimeField"/>: the field furniture around a picker.</summary>
[PseudoClasses(":has-label", ":has-helper", ":error")]
public abstract partial class PickerField : TemplatedControl
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<PickerField, string?>(nameof(Label));

    /// <summary>Defines the <see cref="HelperText"/> property.</summary>
    public static readonly StyledProperty<string?> HelperTextProperty =
        AvaloniaProperty.Register<PickerField, string?>(nameof(HelperText));

    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<PickerField, string?>(nameof(ErrorText));

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly DirectProperty<PickerField, string?> SupportingTextProperty =
        AvaloniaProperty.RegisterDirect<PickerField, string?>(nameof(SupportingText), o => o.SupportingText);

    private string? _supportingText;

    /// <summary>Creates the field.</summary>
    protected PickerField()
    {
        ReadOnlyInput.Install(this, () => IsReadOnly);
        UpdateFieldState();
    }

    /// <summary>Caption above the picker.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Guidance below the picker.</summary>
    public string? HelperText
    {
        get => GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Validation message. Non-empty switches to the error appearance and replaces <see cref="HelperText"/>.</summary>
    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>The line under the picker: the error if there is one, the helper text otherwise.</summary>
    public string? SupportingText
    {
        get => _supportingText;
        private set => SetAndRaise(SupportingTextProperty, ref _supportingText, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsReadOnlyProperty) PseudoClasses.Set(":readonly", IsReadOnly);

        if (change.Property == LabelProperty || change.Property == HelperTextProperty || change.Property == ErrorTextProperty)
        {
            UpdateFieldState();
        }
    }

    private void UpdateFieldState()
    {
        var hasError = !string.IsNullOrWhiteSpace(ErrorText) || !string.IsNullOrWhiteSpace(_selectionError);
        SupportingText = !string.IsNullOrWhiteSpace(ErrorText) ? ErrorText : _selectionError ?? HelperText;
        PseudoClasses.Set(":has-label", !string.IsNullOrWhiteSpace(Label));
        PseudoClasses.Set(":has-helper", !string.IsNullOrWhiteSpace(SupportingText));
        PseudoClasses.Set(":error", hasError);
    }
}

/// <summary>A labeled date picker: day, month and year wheels behind a field.</summary>
/// <remarks>
/// The picker inside is the framework's <see cref="DatePicker"/>, whose wheels are already sized for
/// a finger. This adds the label, helper and error text every other field in the library has.
/// </remarks>
public partial class DateTimeField : PickerField
{
    /// <summary>Defines the <see cref="SelectedDate"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> SelectedDateProperty =
        AvaloniaProperty.Register<DateTimeField, DateTimeOffset?>(nameof(SelectedDate), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="MinYear"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset> MinYearProperty =
        AvaloniaProperty.Register<DateTimeField, DateTimeOffset>(nameof(MinYear), new DateTimeOffset(1900, 1, 1, 0, 0, 0, TimeSpan.Zero));

    /// <summary>Defines the <see cref="MaxYear"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset> MaxYearProperty =
        AvaloniaProperty.Register<DateTimeField, DateTimeOffset>(nameof(MaxYear), new DateTimeOffset(2100, 12, 31, 0, 0, 0, TimeSpan.Zero));

    /// <summary>The chosen date, or null. Binds two-way.</summary>
    public DateTimeOffset? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>The earliest year offered.</summary>
    public DateTimeOffset MinYear
    {
        get => GetValue(MinYearProperty);
        set => SetValue(MinYearProperty, value);
    }

    /// <summary>The latest year offered.</summary>
    public DateTimeOffset MaxYear
    {
        get => GetValue(MaxYearProperty);
        set => SetValue(MaxYearProperty, value);
    }

    private DatePicker? _picker;

    /// <summary>Raised after an imperative date request commits.</summary>
    public event EventHandler? DateCommitted;

    /// <summary>Sets a date inside the configured year range.</summary>
    public bool SetDate(DateTimeOffset? date)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        if (date is { } value && !IsDateSelectable(value)) { SetValidation(ValidateDate(value)); return false; }
        SetValidation(SelectionValidationReason.None);
        if (Nullable.Equals(date, SelectedDate)) return false;
        SetCurrentValue(SelectedDateProperty, date);
        OnDateCommitted();
        return true;
    }

    /// <summary>Clears the selected date.</summary>
    public bool ClearDate() => SetDate(null);

    private void RequestDate(DateTimeOffset? value)
    {
        if (!PreviewValue(value, InputChangeSource.Pointer)) return;
        if (!RequireConfirmation) Accept();
    }

    /// <summary>Raises <see cref="DateCommitted"/>.</summary>
    protected virtual void OnDateCommitted() => DateCommitted?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_picker is not null) _picker.SelectedDateChanged -= OnPickerChanged;
        base.OnApplyTemplate(e);
        _picker = e.NameScope.Find<DatePicker>("PART_Picker");

        if (_picker is not null)
        {
            _picker.SelectedDate = SelectedDate is { } day ? new DateTimeOffset(day.Date, day.Offset) : null;
            _picker.SelectedDateChanged += OnPickerChanged;
        }
        ApplyCalendarTemplate(e);
        ApplyTimeTemplate(e);
        ApplySessionTemplate(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        UpdateDateConstraints(change);
        UpdateSession(change);
    }

    // Wired by hand rather than with a two-way template binding: the picker assigns its own value
    // when the wheels are confirmed, and an assignment would replace a binding on that property.
    private void OnPickerChanged(object? sender, DatePickerSelectedValueChangedEventArgs e)
    {
        if (_syncingPicker) return;
        RequestDate(WithTime(_picker?.SelectedDate));
        SyncDatePicker();
    }
}

/// <summary>A labeled time picker: hour and minute wheels behind a field.</summary>
public partial class TimeField : PickerField
{
    /// <summary>Defines the <see cref="SelectedTime"/> property.</summary>
    public static readonly StyledProperty<TimeSpan?> SelectedTimeProperty =
        AvaloniaProperty.Register<TimeField, TimeSpan?>(nameof(SelectedTime), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="MinuteIncrement"/> property.</summary>
    public static readonly StyledProperty<int> MinuteIncrementProperty =
        AvaloniaProperty.Register<TimeField, int>(nameof(MinuteIncrement), 1, coerce: (_, v) => Math.Clamp(v, 1, 59));

    /// <summary>Defines the <see cref="Is24Hour"/> property.</summary>
    public static readonly StyledProperty<bool> Is24HourProperty =
        AvaloniaProperty.Register<TimeField, bool>(nameof(Is24Hour));

    /// <summary>Defines the <see cref="ClockIdentifier"/> property.</summary>
    public static readonly DirectProperty<TimeField, string> ClockIdentifierProperty =
        AvaloniaProperty.RegisterDirect<TimeField, string>(nameof(ClockIdentifier), o => o.ClockIdentifier);

    /// <summary>The chosen time of day, or null. Binds two-way.</summary>
    public TimeSpan? SelectedTime
    {
        get => GetValue(SelectedTimeProperty);
        set => SetValue(SelectedTimeProperty, value);
    }

    /// <summary>Step between the minutes offered: 5 or 15 for appointments.</summary>
    public int MinuteIncrement
    {
        get => GetValue(MinuteIncrementProperty);
        set => SetValue(MinuteIncrementProperty, value);
    }

    /// <summary>Uses a 24-hour clock instead of AM and PM.</summary>
    public bool Is24Hour
    {
        get => GetValue(Is24HourProperty);
        set => SetValue(Is24HourProperty, value);
    }

    /// <summary>What the inner picker is told, derived from <see cref="Is24Hour"/>.</summary>
    public string ClockIdentifier => Is24Hour ? "24HourClock" : "12HourClock";

    /// <summary>Raised after an imperative time request commits.</summary>
    public event EventHandler? TimeCommitted;

    /// <summary>Sets a time of day, rejecting values outside one day.</summary>
    public bool SetTime(TimeSpan? time)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        if (time is { } value && !IsTimeSelectable(value)) { SetValidation(ValidateTime(value)); return false; }
        SetValidation(SelectionValidationReason.None);
        if (Nullable.Equals(time, SelectedTime)) return false;
        SetCurrentValue(SelectedTimeProperty, time);
        OnTimeCommitted();
        return true;
    }

    /// <summary>Clears the selected time.</summary>
    public bool ClearTime() => SetTime(null);

    private void RequestTime(TimeSpan? value)
    {
        if (!PreviewValue(value, InputChangeSource.Pointer)) return;
        if (!RequireConfirmation) Accept();
    }

    /// <summary>Raises <see cref="TimeCommitted"/>.</summary>
    protected virtual void OnTimeCommitted() => TimeCommitted?.Invoke(this, EventArgs.Empty);

    private TimePicker? _picker;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_picker is not null) _picker.SelectedTimeChanged -= OnPickerChanged;
        base.OnApplyTemplate(e);
        _picker = e.NameScope.Find<TimePicker>("PART_Picker");

        if (_picker is not null)
        {
            _picker.SelectedTime = SelectedTime is { } time && (time < TimeSpan.Zero || time >= TimeSpan.FromDays(1)) ? null : SelectedTime;
            _picker.SelectedTimeChanged += OnPickerChanged;
        }
        ApplyTimeFeatures(e);
        ApplyDigitalTemplate(e);
        ApplySessionTemplate(e);
    }

    private void OnPickerChanged(object? sender, TimePickerSelectedValueChangedEventArgs e)
    {
        if (_syncingPicker) return;
        RequestTime(_picker?.SelectedTime);
        SyncTimePicker();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        UpdateTimeConstraints(change);
        UpdateDigital(change);
        UpdateSession(change);

        if (change.Property == Is24HourProperty)
        {
            RaisePropertyChanged(ClockIdentifierProperty, Is24Hour ? "12HourClock" : "24HourClock", ClockIdentifier);
        }
    }
}

