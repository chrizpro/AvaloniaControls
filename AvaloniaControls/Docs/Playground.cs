using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;

namespace AvaloniaControls.Docs;

/// <summary>
/// The interactive block that every component page is built from: a live preview on one side, the
/// controls that drive it on the other, and the XAML those settings produce underneath, with a copy
/// button.
/// </summary>
[TemplatePart("PART_CopyButton", typeof(Button))]
[TemplatePart("PART_Split", typeof(Grid))]
[PseudoClasses(":narrow", ":copied")]
public class Playground : TemplatedControl
{
    /// <summary>Defines the <see cref="Heading"/> property.</summary>
    public static readonly StyledProperty<string?> HeadingProperty =
        AvaloniaProperty.Register<Playground, string?>(nameof(Heading));

    /// <summary>Defines the <see cref="Description"/> property.</summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<Playground, string?>(nameof(Description));

    /// <summary>Defines the <see cref="Preview"/> property.</summary>
    public static readonly StyledProperty<object?> PreviewProperty =
        AvaloniaProperty.Register<Playground, object?>(nameof(Preview));

    /// <summary>Defines the <see cref="Options"/> property.</summary>
    public static readonly StyledProperty<object?> OptionsProperty =
        AvaloniaProperty.Register<Playground, object?>(nameof(Options));

    /// <summary>Defines the <see cref="Xaml"/> property.</summary>
    public static readonly StyledProperty<string?> XamlProperty =
        AvaloniaProperty.Register<Playground, string?>(nameof(Xaml));

    private const double NarrowThreshold = 860;

    private Grid? _split;
    private Control? _preview;
    private Control? _divider;
    private Control? _options;
    private Control? _code;
    private bool? _isNarrow;

    /// <summary>Title of the block.</summary>
    public string? Heading
    {
        get => GetValue(HeadingProperty);
        set => SetValue(HeadingProperty, value);
    }

    /// <summary>One-line explanation shown under the heading.</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>The live control being demonstrated.</summary>
    public object? Preview
    {
        get => GetValue(PreviewProperty);
        set => SetValue(PreviewProperty, value);
    }

    /// <summary>The editors that drive the preview.</summary>
    public object? Options
    {
        get => GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    /// <summary>The generated markup, shown in the code panel.</summary>
    public string? Xaml
    {
        get => GetValue(XamlProperty);
        set => SetValue(XamlProperty, value);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (e.NameScope.Find<Button>("PART_CopyButton") is { } copy)
        {
            copy.Click += async (_, _) => await CopyAsync();
        }

        _split = e.NameScope.Find<Grid>("PART_Split");
        _preview = e.NameScope.Find<Control>("PART_PreviewHost");
        _divider = e.NameScope.Find<Control>("PART_Divider");
        _options = e.NameScope.Find<Control>("PART_OptionsHost");
        _code = e.NameScope.Find<Control>("PART_Code");

        _isNarrow = null;
        ApplyLayout(Bounds.Width < NarrowThreshold);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        // Avalonia has no container queries, so the side-by-side layout is switched to a stack
        // from here. This is what lets the same build serve desktop, a narrow browser window and
        // the mobile heads.
        ApplyLayout(finalSize.Width < NarrowThreshold);
        return base.ArrangeOverride(finalSize);
    }

    /// <summary>
    /// Swaps the split between side-by-side and stacked.
    /// </summary>
    /// <remarks>
    /// Done in code rather than with a style because <c>Grid.ColumnDefinitions</c> is a plain CLR
    /// property, not an <c>AvaloniaProperty</c>, so a setter cannot reach it. The attached
    /// Grid.Row/Grid.Column values on the children are styleable, but splitting the change across
    /// two mechanisms would be worse than keeping all of it here.
    /// </remarks>
    private void ApplyLayout(bool narrow)
    {
        if (_split is null || _isNarrow == narrow)
        {
            return;
        }

        _isNarrow = narrow;
        PseudoClasses.Set(":narrow", narrow);

        if (narrow)
        {
            _split.ColumnDefinitions = new ColumnDefinitions("*");
            _split.RowDefinitions = new RowDefinitions("Auto,Auto,Auto");
            Place(_preview, 0, 0);
            Place(_options, 1, 0);
            Place(_code, 2, 0);

            if (_divider is not null)
            {
                _divider.IsVisible = false;
            }

            if (_options is ScrollViewer scroller)
            {
                scroller.MaxHeight = double.PositiveInfinity;
            }
        }
        else
        {
            _split.ColumnDefinitions = new ColumnDefinitions("*,Auto,300");
            _split.RowDefinitions = new RowDefinitions("Auto,Auto");
            Place(_preview, 0, 0);
            Place(_divider, 0, 1);
            Place(_options, 0, 2);
            Place(_code, 1, 0, columnSpan: 3);

            if (_divider is not null)
            {
                _divider.IsVisible = true;
            }

            if (_options is ScrollViewer scroller)
            {
                scroller.MaxHeight = 380;
            }
        }
    }

    private static void Place(Control? control, int row, int column, int columnSpan = 1)
    {
        if (control is null)
        {
            return;
        }

        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        Grid.SetColumnSpan(control, columnSpan);
    }

    private async Task CopyAsync()
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

        if (clipboard is null || string.IsNullOrEmpty(Xaml))
        {
            return;
        }

        await clipboard.SetTextAsync(Xaml);

        // Confirm in place. A toast would be more machinery than a copy button deserves.
        PseudoClasses.Set(":copied", true);
        await Task.Delay(TimeSpan.FromSeconds(1.6));
        Dispatcher.UIThread.Post(() => PseudoClasses.Set(":copied", false));
    }
}
