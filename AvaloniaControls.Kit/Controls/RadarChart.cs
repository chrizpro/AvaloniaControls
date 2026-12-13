using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>The shape of a radar chart's concentric grid.</summary>
public enum RadarGridShape
{
    /// <summary>One polygon ring per grid level.</summary>
    Polygon,
    /// <summary>One circular ring per grid level.</summary>
    Circle,
}

/// <summary>Compares observations on radial category axes sharing a common value scale.</summary>
public sealed class RadarChart : CategoryChartBase
{
    /// <summary>Defines category captions in value order.</summary>
    public static readonly StyledProperty<IReadOnlyList<string>> LabelsProperty = AvaloniaProperty.Register<RadarChart, IReadOnlyList<string>>(nameof(Labels), Array.Empty<string>());
    /// <summary>Defines the starting angle in degrees.</summary>
    public static readonly StyledProperty<double> StartAngleProperty = AvaloniaProperty.Register<RadarChart, double>(nameof(StartAngle), -90, coerce: (_, value) => double.IsFinite(value) ? value % 360 : -90);
    /// <summary>Defines category direction.</summary>
    public static readonly StyledProperty<bool> ClockwiseProperty = AvaloniaProperty.Register<RadarChart, bool>(nameof(Clockwise), true);
    /// <summary>Defines concentric grid shape.</summary>
    public static readonly StyledProperty<RadarGridShape> GridShapeProperty = AvaloniaProperty.Register<RadarChart, RadarGridShape>(nameof(GridShape));
    /// <summary>Defines radial axis visibility.</summary>
    public static readonly StyledProperty<bool> ShowAxisLinesProperty = AvaloniaProperty.Register<RadarChart, bool>(nameof(ShowAxisLines), true);
    /// <summary>Defines category label visibility.</summary>
    public static readonly StyledProperty<bool> ShowLabelsProperty = AvaloniaProperty.Register<RadarChart, bool>(nameof(ShowLabels), true);
    /// <summary>Defines label text size.</summary>
    public static readonly StyledProperty<double> LabelFontSizeProperty = AvaloniaProperty.Register<RadarChart, double>(nameof(LabelFontSize), 12, coerce: (_, value) => double.IsFinite(value) ? Math.Clamp(value, 1, 96) : 12);
    /// <summary>Defines label color.</summary>
    public static readonly StyledProperty<IBrush?> LabelBrushProperty = AvaloniaProperty.Register<RadarChart, IBrush?>(nameof(LabelBrush));
    /// <summary>Defines distance between the outer ring and labels.</summary>
    public static readonly StyledProperty<double> LabelGapProperty = AvaloniaProperty.Register<RadarChart, double>(nameof(LabelGap), 8, coerce: (_, value) => SafeSize(value));
    /// <summary>Defines series outline width.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<RadarChart, double>(nameof(StrokeThickness), 2, coerce: (_, value) => SafeSize(value));
    /// <summary>Defines polygon fill visibility.</summary>
    public static readonly StyledProperty<bool> ShowFillProperty = AvaloniaProperty.Register<RadarChart, bool>(nameof(ShowFill), true);
    /// <summary>Defines an optional chart-wide fill override.</summary>
    public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<RadarChart, IBrush?>(nameof(Fill));
    /// <summary>Defines fill opacity, multiplied by the brush opacity.</summary>
    public static readonly StyledProperty<double> FillOpacityProperty = AvaloniaProperty.Register<RadarChart, double>(nameof(FillOpacity), 1, coerce: (_, value) => double.IsFinite(value) ? Math.Clamp(value, 0, 1) : 1);
    /// <summary>Defines observation marker visibility.</summary>
    public static readonly StyledProperty<bool> ShowMarkersProperty = AvaloniaProperty.Register<RadarChart, bool>(nameof(ShowMarkers), true);
    /// <summary>Defines marker diameter in pixels.</summary>
    public static readonly StyledProperty<double> MarkerSizeProperty = AvaloniaProperty.Register<RadarChart, double>(nameof(MarkerSize), 6, coerce: (_, value) => SafeSize(value));
    private INotifyCollectionChanged? _observedLabels;
    private bool _attached;
    static RadarChart() => AffectsRender<RadarChart>(LabelsProperty, StartAngleProperty, ClockwiseProperty, GridShapeProperty, ShowAxisLinesProperty, ShowLabelsProperty, LabelFontSizeProperty, LabelBrushProperty, LabelGapProperty, StrokeThicknessProperty, ShowFillProperty, FillProperty, FillOpacityProperty, ShowMarkersProperty, MarkerSizeProperty);
    private static double SafeSize(double value) => double.IsFinite(value) ? Math.Max(0, value) : 0;
    /// <summary>Category captions; shorter lists leave numbered axes. Observable collections redraw automatically.</summary>
    public IReadOnlyList<string> Labels { get => GetValue(LabelsProperty); set => SetValue(LabelsProperty, value); }
    /// <summary>Angle of the first axis; -90 starts at the top.</summary>
    public double StartAngle { get => GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    /// <summary>True places successive categories clockwise.</summary>
    public bool Clockwise { get => GetValue(ClockwiseProperty); set => SetValue(ClockwiseProperty, value); }
    /// <summary>Polygon or circular grid rings.</summary>
    public RadarGridShape GridShape { get => GetValue(GridShapeProperty); set => SetValue(GridShapeProperty, value); }
    /// <summary>Shows spokes, independently of ShowGridLines.</summary>
    public bool ShowAxisLines { get => GetValue(ShowAxisLinesProperty); set => SetValue(ShowAxisLinesProperty, value); }
    /// <summary>Shows category labels and reserves space for them.</summary>
    public bool ShowLabels { get => GetValue(ShowLabelsProperty); set => SetValue(ShowLabelsProperty, value); }
    /// <summary>Label text size in pixels.</summary>
    public double LabelFontSize { get => GetValue(LabelFontSizeProperty); set => SetValue(LabelFontSizeProperty, value); }
    /// <summary>Label brush; null uses the theme's muted foreground.</summary>
    public IBrush? LabelBrush { get => GetValue(LabelBrushProperty); set => SetValue(LabelBrushProperty, value); }
    /// <summary>Space between labels and the outer ring.</summary>
    public double LabelGap { get => GetValue(LabelGapProperty); set => SetValue(LabelGapProperty, value); }
    /// <summary>Series stroke width; zero hides strokes.</summary>
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    /// <summary>Fills complete polygons. Missing observations never produce a fabricated filled shape.</summary>
    public bool ShowFill { get => GetValue(ShowFillProperty); set => SetValue(ShowFillProperty, value); }
    /// <summary>Fill override for all series; null uses each ChartSeries.Fill or its theme default.</summary>
    public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); }
    /// <summary>Additional opacity applied to polygon fills, from zero to one.</summary>
    public double FillOpacity { get => GetValue(FillOpacityProperty); set => SetValue(FillOpacityProperty, value); }
    /// <summary>Displays a marker at every finite observation.</summary>
    public bool ShowMarkers { get => GetValue(ShowMarkersProperty); set => SetValue(ShowMarkersProperty, value); }
    /// <summary>Marker diameter.</summary>
    public double MarkerSize { get => GetValue(MarkerSizeProperty); set => SetValue(MarkerSizeProperty, value); }
    private int CategoryCount(IReadOnlyList<RenderedSeries> series) => Math.Max(Labels?.Count ?? 0, series.Select(item => item.Values.Count).DefaultIfEmpty(0).Max());
    private string Caption(int index) => Labels is { } labels && index < labels.Count ? labels[index] ?? string.Empty : (index + 1).ToString(CultureInfo.CurrentCulture);
    private FormattedText Label(int index) => new(Caption(index), CultureInfo.CurrentCulture, FlowDirection, new Typeface(FontFamily.Default), LabelFontSize, LabelBrush ?? ResourceBrush("KitBrushForegroundMuted", Brushes.Gray)) { MaxTextWidth = Math.Max(1, Math.Min(120, Plot.Width / 3)), MaxLineCount = 1, Trimming = TextTrimming.CharacterEllipsis };
    private double Radius(int count)
    {
        var horizontal = ShowLabels ? Enumerable.Range(0, count).Select(index => Label(index).Width).DefaultIfEmpty(0).Max() + LabelGap : 0;
        var vertical = ShowLabels ? LabelFontSize * 1.5 + LabelGap : 0;
        return Math.Max(0, Math.Min(Plot.Width / 2 - horizontal, Plot.Height / 2 - vertical) - Math.Max(StrokeThickness, ShowMarkers ? MarkerSize : 0) / 2);
    }
    private Point Position(int index, int count, double radius)
    {
        var angle = (StartAngle + (Clockwise ? 1 : -1) * 360d * index / count) * Math.PI / 180;
        var center = Plot.Center;
        return new(center.X + radius * Math.Cos(angle), center.Y + radius * Math.Sin(angle));
    }
    private static StreamGeometry Polygon(IReadOnlyList<Point> points)
    {
        var geometry = new StreamGeometry();
        using var path = geometry.Open();
        path.BeginFigure(points[0], true);
        foreach (var point in points.Skip(1)) path.LineTo(point);
        path.EndFigure(true); return geometry;
    }
    /// <summary>Finds a finite observation in local coordinates. Series indexes retain their original collection positions; Values uses index zero.</summary>
    public bool TryGetPoint(int seriesIndex, int categoryIndex, out Point point)
    {
        point = default;
        var series = GetRenderedSeries(); var count = CategoryCount(series); var radius = Radius(count);
        if (count < 3 || radius <= 0 || categoryIndex < 0 || categoryIndex >= count) return false;
        foreach (var item in series)
        {
            if (item.Index != seriesIndex || categoryIndex >= item.Values.Count || !double.IsFinite(item.Values[categoryIndex])) continue;
            var (minimum, maximum) = GetRange(series);
            point = Position(categoryIndex, count, radius * NormalizeValue(item.Values[categoryIndex], minimum, maximum)); return true;
        }
        return false;
    }
    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var series = GetRenderedSeries(); var count = CategoryCount(series);
        if (count < 3) return;
        var radius = Radius(count); if (radius <= 0) return;
        var gridPen = GridLineThickness > 0 && double.IsFinite(GridLineThickness) ? new Pen(DefaultGrid, GridLineThickness) : null;
        if (ShowGridLines && gridPen is not null)
            for (var level = 1; level <= GridLineCount; level++)
            {
                var ring = radius * level / GridLineCount;
                if (GridShape == RadarGridShape.Circle) context.DrawEllipse(null, gridPen, Plot.Center, ring, ring);
                else context.DrawGeometry(null, gridPen, Polygon(Enumerable.Range(0, count).Select(index => Position(index, count, ring)).ToArray()));
            }
        if (ShowAxisLines && gridPen is not null)
            for (var index = 0; index < count; index++) context.DrawLine(gridPen, Plot.Center, Position(index, count, radius));
        var (minimum, maximum) = GetRange(series);
        foreach (var item in series)
        {
            var points = Enumerable.Range(0, count).Select(index => index < item.Values.Count && double.IsFinite(item.Values[index]) ? (Point?)Position(index, count, radius * NormalizeValue(item.Values[index], minimum, maximum)) : null).ToArray();
            var pen = StrokeThickness > 0 ? new Pen(item.Brush, StrokeThickness) : null;
            if (points.All(point => point.HasValue))
            {
                var geometry = Polygon(points.Select(point => point!.Value).ToArray());
                if (ShowFill && FillOpacity > 0)
                    using (context.PushOpacity(FillOpacity)) context.DrawGeometry(Fill ?? item.Fill, null, geometry);
                if (pen is not null) context.DrawGeometry(null, pen, geometry);
            }
            else if (pen is not null)
                for (var index = 0; index < count; index++)
                    if (points[index] is { } a && points[(index + 1) % count] is { } b) context.DrawLine(pen, a, b);
            if (ShowMarkers && MarkerSize > 0)
                foreach (var point in points) if (point is { } position) context.DrawEllipse(item.Brush, null, position, MarkerSize / 2, MarkerSize / 2);
        }
        if (!ShowLabels) return;
        for (var index = 0; index < count; index++)
        {
            var label = Label(index); var anchor = Position(index, count, radius + LabelGap);
            var dx = anchor.X - Plot.Center.X; var dy = anchor.Y - Plot.Center.Y;
            context.DrawText(label, new Point(anchor.X - (Math.Abs(dx) < .01 ? label.Width / 2 : dx < 0 ? label.Width : 0), anchor.Y - (Math.Abs(dy) < .01 ? label.Height / 2 : dy < 0 ? label.Height : 0)));
        }
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _attached = true; ObserveLabels(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _attached = false; ObserveLabels(); base.OnDetachedFromVisualTree(e); }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == LabelsProperty) { ObserveLabels(); OnDataChanged(); } }
    private void ObserveLabels()
    {
        if (_observedLabels is not null) _observedLabels.CollectionChanged -= LabelsChanged;
        _observedLabels = _attached ? Labels as INotifyCollectionChanged : null;
        if (_observedLabels is not null) _observedLabels.CollectionChanged += LabelsChanged;
    }
    private void LabelsChanged(object? sender, NotifyCollectionChangedEventArgs e) { InvalidateVisual(); OnDataChanged(); }
}
