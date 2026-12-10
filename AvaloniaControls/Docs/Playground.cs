using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Threading;

namespace AvaloniaControls.Docs;

/// <summary>Where a <see cref="Playground"/> puts the controls that drive its preview.</summary>
public enum OptionsPlacement
{
    /// <summary>Beside the preview when there is room for both, above it when the preview needs the width, and below it on a phone.</summary>
    Auto,

    /// <summary>Across the top, so the preview has the full width.</summary>
    Top,

    /// <summary>In a column beside the preview, whenever the window is wide enough for one.</summary>
    Side,
}

/// <summary>
/// The interactive block that every component page is built from: the live preview, the controls that
/// drive it, and the XAML those settings produce, with a copy button.
/// </summary>
/// <remarks>
/// Where the controls sit depends on the room. A small control gets a column beside it, so the preview
/// and its controls are on screen together. A control that needs width, such as a grid or a chart, gets
/// the controls across the top and the whole width beneath them. On a phone the preview comes first and
/// the controls follow it, because the thing people came to try is the thing they should see.
/// </remarks>
[TemplatePart("PART_Layout", typeof(Grid))]
[TemplatePart("PART_OptionsHost", typeof(Border))]
[TemplatePart("PART_PreviewHost", typeof(Border))]
[TemplatePart("PART_PreviewPresenter", typeof(ContentPresenter))]
[TemplatePart("PART_Code", typeof(CodePanel))]
[TemplatePart("PART_OptionsToggle", typeof(Button))]
[PseudoClasses(":stretch", ":side", ":top", ":stacked", ":options-collapsed")]
public class Playground : TemplatedControl
{
    /// <summary>The width of the controls column beside the preview.</summary>
    private const double SideWidth = 300;

    /// <summary>Below this width the preview comes first and the controls follow it.</summary>
    private const double CompactWidth = 620;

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

    /// <summary>Defines the <see cref="StretchPreview"/> property.</summary>
    public static readonly StyledProperty<bool> StretchPreviewProperty =
        AvaloniaProperty.Register<Playground, bool>(nameof(StretchPreview));

    /// <summary>Defines the <see cref="Placement"/> property.</summary>
    public static readonly StyledProperty<OptionsPlacement> PlacementProperty =
        AvaloniaProperty.Register<Playground, OptionsPlacement>(nameof(Placement));

    private enum Arrangement { Top, Side, Stacked }

    private Grid? _layout;
    private Border? _optionsHost;
    private Border? _previewHost;
    private ContentPresenter? _previewPresenter;
    private Control? _code;
    private Button? _toggle;
    private Arrangement? _current;
    private bool _collapsed;
    private List<Control>? _optionRows;
    private WrapPanel? _wrap;
    private StackPanel? _stack;

    static Playground()
    {
        StretchPreviewProperty.Changed.AddClassHandler<Playground>((playground, e) =>
        {
            playground.PseudoClasses.Set(":stretch", e.GetNewValue<bool>());
            playground.ChooseLayout();
        });
        PlacementProperty.Changed.AddClassHandler<Playground>((playground, _) => playground.ChooseLayout());
    }

    /// <summary>
    /// Fills the preview area instead of centering the control in it, and puts the controls across the top.
    /// Set it for controls that are naturally as wide as their container, such as a grid or a chart.
    /// </summary>
    public bool StretchPreview { get => GetValue(StretchPreviewProperty); set => SetValue(StretchPreviewProperty, value); }

    /// <summary>Where the controls go. <see cref="OptionsPlacement.Auto"/> picks from the room and the preview.</summary>
    public OptionsPlacement Placement { get => GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }

    /// <summary>Title of the block.</summary>
    public string? Heading { get => GetValue(HeadingProperty); set => SetValue(HeadingProperty, value); }

    /// <summary>One-line explanation shown under the heading.</summary>
    public string? Description { get => GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    /// <summary>The live control being demonstrated.</summary>
    public object? Preview { get => GetValue(PreviewProperty); set => SetValue(PreviewProperty, value); }

    /// <summary>The editors that drive the preview.</summary>
    public object? Options { get => GetValue(OptionsProperty); set => SetValue(OptionsProperty, value); }

    /// <summary>The generated markup, shown in the code panel.</summary>
    public string? Xaml { get => GetValue(XamlProperty); set => SetValue(XamlProperty, value); }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_layout is not null) _layout.SizeChanged -= OnLayoutSizeChanged;
        if (_toggle is not null) _toggle.Click -= OnToggleClick;

        base.OnApplyTemplate(e);
        _layout = e.NameScope.Find<Grid>("PART_Layout");
        _optionsHost = e.NameScope.Find<Border>("PART_OptionsHost");
        _previewHost = e.NameScope.Find<Border>("PART_PreviewHost");
        _previewPresenter = e.NameScope.Find<ContentPresenter>("PART_PreviewPresenter");
        _code = e.NameScope.Find<Control>("PART_Code");
        _toggle = e.NameScope.Find<Button>("PART_OptionsToggle");

        if (_layout is not null) _layout.SizeChanged += OnLayoutSizeChanged;
        if (_toggle is not null) _toggle.Click += OnToggleClick;
        _current = null;
        ChooseLayout();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        CaptureOptionRows();
        _current = null;
        ChooseLayout();
    }

    private void OnLayoutSizeChanged(object? sender, SizeChangedEventArgs e) => ChooseLayout();

    private void OnToggleClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _collapsed = !_collapsed;
        UpdateToggle();
    }

    /// <summary>
    /// Takes each page's vertical stack of property rows so they can be shown as a wrapping strip or as a column.
    /// </summary>
    /// <remarks>
    /// Every page writes its options as a vertical <see cref="StackPanel"/>. The rows move between two
    /// panels rather than being copied, so their bindings come with them. It runs once the control is in the
    /// tree, because the XAML loader assigns <see cref="Options"/> before it has finished adding the
    /// stack's children.
    /// </remarks>
    private void CaptureOptionRows()
    {
        if (_optionRows is not null || Options is not StackPanel { Orientation: Orientation.Vertical } stack) return;

        _optionRows = stack.Children.ToList();
        stack.Children.Clear();
        _wrap = new WrapPanel { Orientation = Orientation.Horizontal };
        _wrap.Classes.Add("docs-options");
        _stack = new StackPanel { Spacing = 18 };
    }

    private double NaturalPreviewWidth()
    {
        if (_previewPresenter?.Child is not Control child) return 0;
        return !double.IsNaN(child.Width) ? child.Width : child.DesiredSize.Width;
    }

    private void ChooseLayout()
    {
        if (_layout is null || _layout.Bounds.Width <= 0) return;

        var width = _layout.Bounds.Width;
        Arrangement wanted;

        if (width < CompactWidth)
        {
            wanted = Arrangement.Stacked;
        }
        else if (Placement == OptionsPlacement.Top || (Placement == OptionsPlacement.Auto && StretchPreview))
        {
            wanted = Arrangement.Top;
        }
        else if (Placement == OptionsPlacement.Side)
        {
            wanted = Arrangement.Side;
        }
        else
        {
            // The column only fits if the preview can keep its own width beside it.
            wanted = NaturalPreviewWidth() + 56 + SideWidth > width ? Arrangement.Top : Arrangement.Side;
        }

        if (wanted == _current) return;
        _current = wanted;
        Dispatcher.UIThread.Post(() => Apply(wanted), DispatcherPriority.Render);
    }

    private void Apply(Arrangement layout)
    {
        if (_layout is null || _optionsHost is null || _previewHost is null || _code is null) return;

        PseudoClasses.Set(":side", layout == Arrangement.Side);
        PseudoClasses.Set(":top", layout == Arrangement.Top);
        PseudoClasses.Set(":stacked", layout == Arrangement.Stacked);

        // The rows go in a strip across the top or the bottom, and in a column when they sit beside the preview.
        if (_optionRows is not null && _wrap is not null && _stack is not null)
        {
            var target = layout == Arrangement.Side ? (Panel)_stack : _wrap;
            var source = layout == Arrangement.Side ? (Panel)_wrap : _stack;
            foreach (var row in _optionRows.Where(row => ReferenceEquals(row.Parent, source) || row.Parent is null).ToList())
            {
                source.Children.Remove(row);
                target.Children.Add(row);
            }

            if (!ReferenceEquals(Options, target)) Options = target;
        }

        switch (layout)
        {
            case Arrangement.Side:
                _layout.ColumnDefinitions = new ColumnDefinitions($"*,{SideWidth}");
                _layout.RowDefinitions = new RowDefinitions("Auto,Auto");
                Place(_previewHost, 0, 0, 1);
                Place(_optionsHost, 0, 1, 1);
                Place(_code, 1, 0, 2);
                break;

            case Arrangement.Top:
                _layout.ColumnDefinitions = new ColumnDefinitions("*");
                _layout.RowDefinitions = new RowDefinitions("Auto,Auto,Auto");
                Place(_optionsHost, 0, 0, 1);
                Place(_previewHost, 1, 0, 1);
                Place(_code, 2, 0, 1);
                break;

            default:
                _layout.ColumnDefinitions = new ColumnDefinitions("*");
                _layout.RowDefinitions = new RowDefinitions("Auto,Auto,Auto");
                Place(_previewHost, 0, 0, 1);
                Place(_optionsHost, 1, 0, 1);
                Place(_code, 2, 0, 1);
                break;
        }

        UpdateToggle();
    }

    private static void Place(Control control, int row, int column, int columnSpan)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        Grid.SetColumnSpan(control, columnSpan);
    }

    private void UpdateToggle()
    {
        PseudoClasses.Set(":options-collapsed", _collapsed && _current != Arrangement.Side);
        if (_toggle is not null) _toggle.Content = _collapsed ? "Show" : "Hide";
    }
}
