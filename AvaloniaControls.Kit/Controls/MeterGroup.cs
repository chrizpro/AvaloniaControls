using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.Media;
using Avalonia.Styling;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Where the legend of a <see cref="MeterGroup"/> sits relative to its bar.</summary>
public enum MeterLegendPlacement
{
    /// <summary>Under a horizontal bar, or after a vertical one. The default.</summary>
    Bottom,

    /// <summary>Above a horizontal bar.</summary>
    Top,

    /// <summary>Before the bar, on its left.</summary>
    Start,

    /// <summary>After the bar, on its right.</summary>
    End,

    /// <summary>No legend; the bar stands alone.</summary>
    None,
}

/// <summary>One labeled share of a <see cref="MeterGroup"/>.</summary>
public sealed class MeterItem : AvaloniaObject
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<MeterItem, string?>(nameof(Label));

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<MeterItem, double>(nameof(Value));

    /// <summary>Defines the <see cref="Brush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BrushProperty = AvaloniaProperty.Register<MeterItem, IBrush?>(nameof(Brush));

    internal event EventHandler? Changed;

    static MeterItem()
    {
        LabelProperty.Changed.AddClassHandler<MeterItem>((item, _) => item.Changed?.Invoke(item, EventArgs.Empty));
        ValueProperty.Changed.AddClassHandler<MeterItem>((item, _) => item.Changed?.Invoke(item, EventArgs.Empty));
        BrushProperty.Changed.AddClassHandler<MeterItem>((item, _) => item.Changed?.Invoke(item, EventArgs.Empty));
    }

    /// <summary>Creates an empty item.</summary>
    public MeterItem() { }

    /// <summary>Creates an item with a label and a value.</summary>
    public MeterItem(string label, double value, IBrush? brush = null)
    {
        Label = label;
        Value = value;
        Brush = brush;
    }

    /// <summary>What the share is, such as "Documents". Shown in the legend.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

    /// <summary>How much of the whole this is, in the same unit as the group's <see cref="MeterGroup.Maximum"/>. Negative values count as zero.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>The color of the segment and its legend dot. Unset, the group picks the next color from its palette.</summary>
    public IBrush? Brush { get => GetValue(BrushProperty); set => SetValue(BrushProperty, value); }
}

/// <summary>
/// A single bar divided into labeled segments, each a share of a whole: storage by file type, a budget by
/// category, the stages of a pipeline. A legend names the segments.
/// </summary>
/// <remarks>
/// Unlike <see cref="Progress"/>, which shows one value, a meter group shows how several values add up. Set
/// <see cref="Maximum"/> to the whole, such as the disk size, and the bar leaves the remainder empty. Leave it at zero
/// and the segments fill the bar, each as its share of their own total.
/// </remarks>
[TemplatePart("PART_Bar", typeof(MeterBar))]
[TemplatePart("PART_Legend", typeof(Panel))]
[PseudoClasses(":vertical")]
public class MeterGroup : TemplatedControl
{
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<MeterGroup, double>(nameof(Maximum), 100, validate: value => value >= 0);

    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<MeterGroup, Orientation>(nameof(Orientation), Orientation.Horizontal);

    /// <summary>Defines the <see cref="LegendPlacement"/> property.</summary>
    public static readonly StyledProperty<MeterLegendPlacement> LegendPlacementProperty =
        AvaloniaProperty.Register<MeterGroup, MeterLegendPlacement>(nameof(LegendPlacement), MeterLegendPlacement.Bottom);

    /// <summary>Defines the <see cref="ShowValues"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValuesProperty =
        AvaloniaProperty.Register<MeterGroup, bool>(nameof(ShowValues), true);

    /// <summary>Defines the <see cref="ValueFormat"/> property.</summary>
    public static readonly StyledProperty<string> ValueFormatProperty =
        AvaloniaProperty.Register<MeterGroup, string>(nameof(ValueFormat), "0.##");

    /// <summary>Defines the <see cref="ValueSuffix"/> property.</summary>
    public static readonly StyledProperty<string?> ValueSuffixProperty =
        AvaloniaProperty.Register<MeterGroup, string?>(nameof(ValueSuffix));

    /// <summary>Defines the <see cref="Thickness"/> property.</summary>
    public static readonly StyledProperty<double> ThicknessProperty =
        AvaloniaProperty.Register<MeterGroup, double>(nameof(Thickness), 10, validate: value => value > 0);

    /// <summary>Defines the <see cref="SegmentGap"/> property.</summary>
    public static readonly StyledProperty<double> SegmentGapProperty =
        AvaloniaProperty.Register<MeterGroup, double>(nameof(SegmentGap), 2, validate: value => value >= 0);

    private static readonly (string Key, IBrush Fallback)[] Palette =
    [
        ("KitBrushPrimary", Brushes.RoyalBlue),
        ("KitBrushSuccess", Brushes.SeaGreen),
        ("KitBrushWarning", Brushes.Goldenrod),
        ("KitBrushDanger", Brushes.IndianRed),
        ("KitBrushInfo", Brushes.DeepSkyBlue),
    ];

    private MeterBar? _bar;
    private Panel? _legend;

    /// <summary>Creates a meter group.</summary>
    public MeterGroup()
    {
        Items.CollectionChanged += OnItemsChanged;
    }

    /// <summary>The segments, in the order they run along the bar.</summary>
    [Content]
    public AvaloniaList<MeterItem> Items { get; } = [];

    /// <summary>
    /// The whole the segments are shares of. When the segments add up to less, the rest of the bar stays empty;
    /// when they add up to more, they are scaled down to fit. Zero uses the total of the segments as the whole.
    /// </summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }

    /// <summary>A bar that runs across, the default, or one that runs down.</summary>
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

    /// <summary>Where the legend sits, or <see cref="MeterLegendPlacement.None"/> to hide it.</summary>
    public MeterLegendPlacement LegendPlacement { get => GetValue(LegendPlacementProperty); set => SetValue(LegendPlacementProperty, value); }

    /// <summary>Shows each segment's value next to its label in the legend.</summary>
    public bool ShowValues { get => GetValue(ShowValuesProperty); set => SetValue(ShowValuesProperty, value); }

    /// <summary>Standard .NET numeric format for the values in the legend.</summary>
    public string ValueFormat { get => GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }

    /// <summary>Text after each value in the legend, such as " GB" or "%".</summary>
    public string? ValueSuffix { get => GetValue(ValueSuffixProperty); set => SetValue(ValueSuffixProperty, value); }

    /// <summary>How thick the bar is, in device-independent pixels.</summary>
    public double Thickness { get => GetValue(ThicknessProperty); set => SetValue(ThicknessProperty, value); }

    /// <summary>The space between segments.</summary>
    public double SegmentGap { get => GetValue(SegmentGapProperty); set => SetValue(SegmentGapProperty, value); }

    /// <summary>The total of all segment values.</summary>
    public double Total => Items.Sum(item => Math.Max(0, item.Value));

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _bar = e.NameScope.Find<MeterBar>("PART_Bar");
        _legend = e.NameScope.Find<Panel>("PART_Legend");
        Refresh();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MaximumProperty || change.Property == OrientationProperty || change.Property == LegendPlacementProperty
            || change.Property == ShowValuesProperty || change.Property == ValueFormatProperty || change.Property == ValueSuffixProperty
            || change.Property == ThicknessProperty || change.Property == SegmentGapProperty)
        {
            Refresh();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new MeterGroupPeer(this);

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null) foreach (MeterItem item in e.OldItems) item.Changed -= OnItemChanged;
        if (e.NewItems is not null) foreach (MeterItem item in e.NewItems) item.Changed += OnItemChanged;
        Refresh();
    }

    private void OnItemChanged(object? sender, EventArgs e) => Refresh();

    private string FormatValue(double value) =>
        value.ToString(ValueFormat, CultureInfo.CurrentCulture) + ValueSuffix;

    private string Summary() => string.Join(", ", Items.Select(item => $"{item.Label} {FormatValue(item.Value)}"));

    private void Refresh()
    {
        var vertical = Orientation == Orientation.Vertical;
        PseudoClasses.Set(":vertical", vertical);

        if (_bar is not null)
        {
            _bar.Vertical = vertical;
            _bar.Thickness = Thickness;
            _bar.Gap = SegmentGap;
            _bar.Maximum = Maximum;
            _bar.SetSegments([.. Items.Select((item, index) => new MeterBar.Segment(Math.Max(0, item.Value), item.Brush, PaletteKey(index)))]);
        }

        if (_legend is null) return;

        var placement = LegendPlacement;
        _legend.IsVisible = placement != MeterLegendPlacement.None && Items.Count > 0;
        _legend.Children.Clear();
        if (!_legend.IsVisible) return;

        // A legend beside the bar lists top to bottom; one above or below wraps along it.
        var beside = placement is MeterLegendPlacement.Start or MeterLegendPlacement.End;
        Control host = beside
            ? new StackPanel { Spacing = 6 }
            : new WrapPanel { ItemSpacing = 16, LineSpacing = 6 };
        var children = host is StackPanel stack ? stack.Children : ((WrapPanel)host).Children;

        for (var index = 0; index < Items.Count; index++)
        {
            children.Add(LegendEntry(Items[index], index));
        }

        _legend.Children.Add(host);
        var dock = placement switch
        {
            MeterLegendPlacement.Top => Dock.Top,
            MeterLegendPlacement.Start => Dock.Left,
            MeterLegendPlacement.End => Dock.Right,
            _ => Dock.Bottom,
        };
        DockPanel.SetDock(_legend, dock);
        _legend.Margin = dock switch
        {
            Dock.Top => new Thickness(0, 0, 0, 10),
            Dock.Left => new Thickness(0, 0, 16, 0),
            Dock.Right => new Thickness(16, 0, 0, 0),
            _ => new Thickness(0, 10, 0, 0),
        };
    }

    private static string PaletteKey(int index) => Palette[index % Palette.Length].Key;

    private Control LegendEntry(MeterItem item, int index)
    {
        var dot = new Border { Width = 10, Height = 10, CornerRadius = new CornerRadius(999), VerticalAlignment = VerticalAlignment.Center };
        if (item.Brush is { } brush)
        {
            dot.Background = brush;
        }
        else
        {
            dot.Bind(Border.BackgroundProperty, dot.GetResourceObservable(PaletteKey(index)));
        }

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        row.Children.Add(dot);
        row.Children.Add(new TextBlock { Text = item.Label, VerticalAlignment = VerticalAlignment.Center });

        if (ShowValues)
        {
            var value = new TextBlock { Text = FormatValue(item.Value), VerticalAlignment = VerticalAlignment.Center };
            value.Bind(TextBlock.ForegroundProperty, value.GetResourceObservable("KitBrushForegroundMuted"));
            row.Children.Add(value);
        }

        return row;
    }

    private sealed class MeterGroupPeer(MeterGroup owner) : ControlAutomationPeer(owner)
    {
        protected override string GetClassNameCore() => nameof(MeterGroup);

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;

        protected override string? GetNameCore() => base.GetNameCore() ?? owner.Summary();
    }
}

/// <summary>Draws the segments of a <see cref="MeterGroup"/>.</summary>
internal sealed class MeterBar : Control
{
    internal readonly record struct Segment(double Value, IBrush? Brush, string PaletteKey);

    private Segment[] _segments = [];
    private bool _vertical;
    private double _thickness = 10;
    private double _gap = 2;
    private double _maximum = 100;

    public MeterBar() => ActualThemeVariantChanged += (_, _) => InvalidateVisual();

    internal bool Vertical { get => _vertical; set { if (_vertical == value) return; _vertical = value; InvalidateMeasure(); InvalidateVisual(); } }

    internal double Thickness { get => _thickness; set { if (_thickness == value) return; _thickness = value; InvalidateMeasure(); InvalidateVisual(); } }

    internal double Gap { get => _gap; set { if (_gap == value) return; _gap = value; InvalidateVisual(); } }

    internal double Maximum { get => _maximum; set { if (_maximum == value) return; _maximum = value; InvalidateVisual(); } }

    internal void SetSegments(Segment[] segments)
    {
        _segments = segments;
        InvalidateVisual();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // A bar takes the thickness across and whatever length it is offered along.
        var length = _vertical ? availableSize.Height : availableSize.Width;
        if (double.IsInfinity(length)) length = 160;
        return _vertical ? new Size(_thickness, length) : new Size(length, _thickness);
    }


    private IBrush Resolve(Segment segment, string key)
    {
        if (segment.Brush is { } brush) return brush;
        if (this.TryFindResource(key, ActualThemeVariant, out var found) && found is IBrush themed) return themed;
        return Brushes.Gray;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 0 || height <= 0) return;

        var radius = (_vertical ? width : height) / 2;
        var track = new Rect(0, 0, width, height);
        var trackBrush = this.TryFindResource("KitBrushSurfaceVariant", ActualThemeVariant, out var surface) && surface is IBrush s ? s : Brushes.LightGray;
        context.DrawRectangle(trackBrush, null, track, radius, radius);

        var total = _segments.Sum(segment => segment.Value);
        if (total <= 0) return;

        var whole = _maximum > 0 ? Math.Max(_maximum, total) : total;
        var length = _vertical ? height : width;
        var count = _segments.Count(segment => segment.Value > 0);
        var usable = Math.Max(0, length - _gap * Math.Max(0, count - 1));

        using (context.PushClip(new RoundedRect(track, radius)))
        {
            var cursor = 0d;
            for (var i = 0; i < _segments.Length; i++)
            {
                var segment = _segments[i];
                if (segment.Value <= 0) continue;

                var size = usable * segment.Value / whole;
                var rect = _vertical ? new Rect(0, cursor, width, size) : new Rect(cursor, 0, size, height);
                context.DrawRectangle(Resolve(segment, segment.PaletteKey), null, rect);
                cursor += size + _gap;
            }
        }
    }
}
