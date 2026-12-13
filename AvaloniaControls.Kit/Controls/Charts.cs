using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#pragma warning disable CS1591
namespace AvaloniaControls.Kit.Controls;

public readonly record struct ChartPoint(double X, double Y);
public enum ChartOrientation { Vertical, Horizontal }

public abstract partial class ChartBase : Control
{
    public static readonly StyledProperty<IReadOnlyList<double>> ValuesProperty = AvaloniaProperty.Register<ChartBase, IReadOnlyList<double>>(nameof(Values), Array.Empty<double>());
    public static readonly StyledProperty<IBrush?> AccentProperty = AvaloniaProperty.Register<ChartBase, IBrush?>(nameof(Accent));
    public static readonly StyledProperty<bool> ShowGridLinesProperty = AvaloniaProperty.Register<ChartBase, bool>(nameof(ShowGridLines), true);
    public static readonly StyledProperty<int> GridLineCountProperty = AvaloniaProperty.Register<ChartBase, int>(nameof(GridLineCount), 5, coerce: (_, v) => Math.Clamp(v, 2, 12));
    public static readonly StyledProperty<IBrush?> GridLineBrushProperty = AvaloniaProperty.Register<ChartBase, IBrush?>(nameof(GridLineBrush));
    public static readonly StyledProperty<double> GridLineThicknessProperty = AvaloniaProperty.Register<ChartBase, double>(nameof(GridLineThickness), 1, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<Thickness> PlotPaddingProperty = AvaloniaProperty.Register<ChartBase, Thickness>(nameof(PlotPadding), new Thickness(12));
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<ChartBase, double>(nameof(Minimum), double.NaN);
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<ChartBase, double>(nameof(Maximum), double.NaN);
    static ChartBase() => AffectsRender<ChartBase>(ValuesProperty, AccentProperty, ShowGridLinesProperty, GridLineCountProperty, GridLineBrushProperty, GridLineThicknessProperty, PlotPaddingProperty, MinimumProperty, MaximumProperty);
    protected ChartBase() { MinHeight = 180; InitializeChartDepth(); }
    public IReadOnlyList<double> Values { get => GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
    public IBrush? Accent { get => GetValue(AccentProperty); set => SetValue(AccentProperty, value); }
    public bool ShowGridLines { get => GetValue(ShowGridLinesProperty); set => SetValue(ShowGridLinesProperty, value); }
    public int GridLineCount { get => GetValue(GridLineCountProperty); set => SetValue(GridLineCountProperty, value); }
    public IBrush? GridLineBrush { get => GetValue(GridLineBrushProperty); set => SetValue(GridLineBrushProperty, value); }
    public double GridLineThickness { get => GetValue(GridLineThicknessProperty); set => SetValue(GridLineThicknessProperty, value); }
    public Thickness PlotPadding { get => GetValue(PlotPaddingProperty); set => SetValue(PlotPaddingProperty, value); }
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public event EventHandler? DataChanged;
    public void SetValues(IEnumerable<double>? values) { IReadOnlyList<double> collected = values?.ToList() ?? []; SetCurrentValue(ValuesProperty, collected); OnDataChanged(); }
    public void ClearValues() => SetValues(null);
    public bool TryGetValue(int index, out double value) { if (index >= 0 && index < Values.Count) { value = Values[index]; return true; } value = default; return false; }
    protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
    protected Rect Plot => InteractivePlot;
    protected virtual double EffectiveMinimum => double.IsFinite(Minimum) ? Minimum : Math.Min(0, Values.Where(double.IsFinite).DefaultIfEmpty(0).Min());
    protected virtual double EffectiveMaximum { get { var v = double.IsFinite(Maximum) ? Maximum : Math.Max(0, Values.Where(double.IsFinite).DefaultIfEmpty(1).Max()); return v <= EffectiveMinimum ? EffectiveMinimum + 1 : v; } }
    protected IBrush Primary => Accent ?? ResourceBrush("KitBrushPrimary", Brushes.RoyalBlue);
    protected IBrush DefaultFill => ResourceBrush("KitBrushPrimarySubtle", new SolidColorBrush(Color.FromArgb(48, 65, 105, 225)));
    protected IBrush DefaultGrid => GridLineBrush ?? ResourceBrush("KitBrushOutline", Brushes.LightGray);
    protected double Normalize(double value) => Math.Clamp(ValueAxis?.Normalize(value, EffectiveMinimum, EffectiveMaximum) ?? (value - EffectiveMinimum) / (EffectiveMaximum - EffectiveMinimum), 0, 1);
    protected Point PointAt(int i, double value) { var p = Plot; return new Point(Values.Count <= 1 ? p.Center.X : p.X + p.Width * i / (Values.Count - 1), p.Bottom - p.Height * Normalize(value)); }
    protected void DrawGrid(DrawingContext c, bool vertical = false) { if (!ShowGridLines || GridLineThickness <= 0) return; var p = Plot; var pen = new Pen(DefaultGrid, GridLineThickness); for (var i = 0; i < GridLineCount; i++) { var r = i / (double)(GridLineCount - 1); if (vertical) { var x = p.X + p.Width * r; c.DrawLine(pen, new Point(x, p.Y), new Point(x, p.Bottom)); } else { var y = p.Y + p.Height * r; c.DrawLine(pen, new Point(p.X, y), new Point(p.Right, y)); } } }
    // TryFindResource, not TryGetResource: the latter looks only at this control's own resources, so
    // the theme tokens were never found and every chart drew in the fallback colors.
    protected IBrush ResourceBrush(string key, IBrush fallback) => this.TryFindResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
}

public enum BarChartLayout { Grouped, Stacked }

public sealed class BarChart : CategoryChartBase
{
    public static readonly StyledProperty<ChartOrientation> OrientationProperty = AvaloniaProperty.Register<BarChart, ChartOrientation>(nameof(Orientation));
    public static readonly StyledProperty<double> BarWidthRatioProperty = AvaloniaProperty.Register<BarChart, double>(nameof(BarWidthRatio), .62, coerce: (_, v) => Math.Clamp(v, .05, 1));
    public static readonly StyledProperty<double> BarCornerRadiusProperty = AvaloniaProperty.Register<BarChart, double>(nameof(BarCornerRadius), 4, coerce: (_, v) => Math.Max(0, v));
    static BarChart() => AffectsRender<BarChart>(OrientationProperty, BarWidthRatioProperty, BarCornerRadiusProperty);
    public ChartOrientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public double BarWidthRatio { get => GetValue(BarWidthRatioProperty); set => SetValue(BarWidthRatioProperty, value); }
    public double BarCornerRadius { get => GetValue(BarCornerRadiusProperty); set => SetValue(BarCornerRadiusProperty, value); }
    public static readonly StyledProperty<BarChartLayout> LayoutProperty = AvaloniaProperty.Register<BarChart, BarChartLayout>(nameof(Layout));
    public BarChartLayout Layout { get => GetValue(LayoutProperty); set => SetValue(LayoutProperty, value); }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LayoutProperty) InvalidateVisual();
    }
    protected override IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series)
    {
        if (Layout != BarChartLayout.Stacked) return base.GetScaleValues(series);
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        var totals = new List<double>();
        for (var i = 0; i < count; i++)
        {
            double positive = 0, negative = 0;
            foreach (var s in series)
                if (i < s.Values.Count && double.IsFinite(s.Values[i]))
                { if (s.Values[i] >= 0) positive = Add(positive, s.Values[i]); else negative = Add(negative, s.Values[i]); }
            totals.Add(positive); totals.Add(negative);
        }
        return totals;
    }
    private static double Add(double a, double b) => Math.Clamp(a + b, -double.MaxValue, double.MaxValue);
    private IEnumerable<(int Series, int Category, Rect Bounds, IBrush Brush)> Bars()
    {
        var series = GetRenderedSeries();
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        if (count == 0) yield break;
        var (min, max) = GetRange(series);
        var p = Plot;
        var vertical = Orientation == ChartOrientation.Vertical;
        var slot = (vertical ? p.Width : p.Height) / count;
        var group = slot * BarWidthRatio;
        var width = Layout == BarChartLayout.Stacked ? group : group / series.Count;
        for (var i = 0; i < count; i++)
        {
            double positive = 0, negative = 0;
            for (var j = 0; j < series.Count; j++)
            {
                var s = series[j];
                if (i >= s.Values.Count || !double.IsFinite(s.Values[i])) continue;
                var value = s.Values[i];
                double start = 0, end = value;
                if (Layout == BarChartLayout.Stacked)
                {
                    start = value >= 0 ? positive : negative; end = Add(start, value);
                    if (value >= 0) positive = end; else negative = end;
                }
                var a = NormalizeValue(ValueAxis?.IsLogarithmic == true && start <= 0 ? min : start, min, max); var b = NormalizeValue(end, min, max);
                if (!double.IsFinite(a) || !double.IsFinite(b)) continue;
                var offset = i * slot + (slot - group) / 2 + (Layout == BarChartLayout.Grouped ? j * width : 0);
                var rect = vertical
                    ? new Rect(p.X + offset, p.Bottom - p.Height * Math.Max(a, b), width, p.Height * Math.Abs(b - a))
                    : new Rect(p.X + p.Width * Math.Min(a, b), p.Y + offset, p.Width * Math.Abs(b - a), width);
                yield return (s.Index, i, rect, s.Brush);
            }
        }
    }
    public bool TryGetBarBounds(int seriesIndex, int categoryIndex, out Rect bounds)
    {
        foreach (var bar in Bars())
            if (bar.Series == seriesIndex && bar.Category == categoryIndex) { bounds = bar.Bounds; return true; }
        bounds = default; return false;
    }
    public override void Render(DrawingContext c)
    {
        base.Render(c); using var plotClip = c.PushClip(ViewportPlot); DrawGrid(c, Orientation == ChartOrientation.Horizontal);
        var radius = Layout == BarChartLayout.Stacked ? 0 : BarCornerRadius;
        foreach (var bar in Bars()) c.DrawRectangle(bar.Brush, null, bar.Bounds, radius, radius);
     DrawInteractionOverlay(c); }
}

public sealed class Histogram : ChartBase
{
    public static readonly StyledProperty<double> BinGapProperty = AvaloniaProperty.Register<Histogram, double>(nameof(BinGap), 0, coerce: (_, v) => Math.Clamp(v, 0, .8));
    public static readonly StyledProperty<IBrush?> OutlineProperty = AvaloniaProperty.Register<Histogram, IBrush?>(nameof(Outline));
    public static readonly StyledProperty<double> OutlineThicknessProperty = AvaloniaProperty.Register<Histogram, double>(nameof(OutlineThickness), 1, coerce: (_, v) => Math.Max(0, v));
    static Histogram() => AffectsRender<Histogram>(BinGapProperty, OutlineProperty, OutlineThicknessProperty);
    public double BinGap { get => GetValue(BinGapProperty); set => SetValue(BinGapProperty, value); }
    public IBrush? Outline { get => GetValue(OutlineProperty); set => SetValue(OutlineProperty, value); }
    public double OutlineThickness { get => GetValue(OutlineThicknessProperty); set => SetValue(OutlineThicknessProperty, value); }
    public override void Render(DrawingContext c) { base.Render(c); using var plotClip = c.PushClip(ViewportPlot); DrawGrid(c); if (Values.Count == 0) return; var p = Plot; var slot = p.Width / Values.Count; var gap = slot * BinGap; var pen = OutlineThickness > 0 ? new Pen(Outline ?? DefaultGrid, OutlineThickness) : null; for (var i = 0; i < Values.Count; i++) { var h = p.Height * Normalize(Values[i]); c.DrawRectangle(Primary, pen, new Rect(p.X + i * slot + gap / 2, p.Bottom - h, Math.Max(1, slot - gap), h)); }  DrawInteractionOverlay(c); }
}

public sealed class LineChart : TrendChartBase
{
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<LineChart, double>(nameof(StrokeThickness), 3, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<bool> ShowMarkersProperty = AvaloniaProperty.Register<LineChart, bool>(nameof(ShowMarkers), true);
    public static readonly StyledProperty<double> MarkerSizeProperty = AvaloniaProperty.Register<LineChart, double>(nameof(MarkerSize), 8, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<IBrush?> MarkerFillProperty = AvaloniaProperty.Register<LineChart, IBrush?>(nameof(MarkerFill));
    public static readonly StyledProperty<IBrush?> MarkerOutlineProperty = AvaloniaProperty.Register<LineChart, IBrush?>(nameof(MarkerOutline));
    public static readonly StyledProperty<double> MarkerOutlineThicknessProperty = AvaloniaProperty.Register<LineChart, double>(nameof(MarkerOutlineThickness), 0, coerce: (_, v) => double.IsFinite(v) ? Math.Max(0, v) : 0);
    public static readonly StyledProperty<ChartMarkerShape> MarkerShapeProperty = AvaloniaProperty.Register<LineChart, ChartMarkerShape>(nameof(MarkerShape));
    static LineChart() => AffectsRender<LineChart>(StrokeThicknessProperty, ShowMarkersProperty, MarkerSizeProperty, MarkerFillProperty, MarkerOutlineProperty, MarkerOutlineThicknessProperty, MarkerShapeProperty);
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    public bool ShowMarkers { get => GetValue(ShowMarkersProperty); set => SetValue(ShowMarkersProperty, value); }
    public double MarkerSize { get => GetValue(MarkerSizeProperty); set => SetValue(MarkerSizeProperty, value); }
    public IBrush? MarkerFill { get => GetValue(MarkerFillProperty); set => SetValue(MarkerFillProperty, value); }
    public IBrush? MarkerOutline { get => GetValue(MarkerOutlineProperty); set => SetValue(MarkerOutlineProperty, value); }
    public double MarkerOutlineThickness { get => GetValue(MarkerOutlineThicknessProperty); set => SetValue(MarkerOutlineThicknessProperty, value); }
    public ChartMarkerShape MarkerShape { get => GetValue(MarkerShapeProperty); set => SetValue(MarkerShapeProperty, value); }
    public override void Render(DrawingContext c)
    {
        base.Render(c); using var plotClip = c.PushClip(ViewportPlot);
        DrawGrid(c);
        var series = GetRenderedSeries();
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        var (min, max) = GetRange(series);
        foreach (var s in series)
        {
        var pen = CreateStroke(StrokeThickness, s.Brush);
        foreach (var segment in GetSegments(s.Values, count, min, max))
        {
            if (segment.Count > 1 && pen is not null)
                c.DrawGeometry(null, pen, CreatePath(segment));
            if (!ShowMarkers || MarkerSize <= 0) continue;
            var outline = MarkerOutlineThickness > 0 ? new Pen(MarkerOutline ?? s.Brush, MarkerOutlineThickness) : null;
            foreach (var point in segment) DrawMarker(c, point, MarkerFill ?? s.Brush, outline);
        }
        }
     DrawInteractionOverlay(c); }

    private void DrawMarker(DrawingContext c, Point point, IBrush fill, Pen? outline)
    {
        var radius = MarkerSize / 2;
        if (MarkerShape == ChartMarkerShape.Square)
            c.DrawRectangle(fill, outline, new Rect(point.X - radius, point.Y - radius, MarkerSize, MarkerSize));
        else if (MarkerShape == ChartMarkerShape.Diamond)
        {
            var geometry = new StreamGeometry();
            using (var path = geometry.Open())
            {
                path.BeginFigure(new Point(point.X, point.Y - radius), true);
                path.LineTo(new Point(point.X + radius, point.Y));
                path.LineTo(new Point(point.X, point.Y + radius));
                path.LineTo(new Point(point.X - radius, point.Y));
                path.EndFigure(true);
            }
            c.DrawGeometry(fill, outline, geometry);
        }
        else c.DrawEllipse(fill, outline, point, radius, radius);
    }
}

public sealed class PieChart : ChartBase
{
    public static readonly StyledProperty<double> StartAngleProperty = AvaloniaProperty.Register<PieChart, double>(nameof(StartAngle), -90);
    public static readonly StyledProperty<double> InnerRadiusRatioProperty = AvaloniaProperty.Register<PieChart, double>(nameof(InnerRadiusRatio), 0, coerce: (_, v) => Math.Clamp(v, 0, .9));
    public static readonly StyledProperty<IReadOnlyList<IBrush>> PaletteProperty = AvaloniaProperty.Register<PieChart, IReadOnlyList<IBrush>>(nameof(Palette), Array.Empty<IBrush>());
    public static readonly StyledProperty<IBrush?> SliceOutlineProperty = AvaloniaProperty.Register<PieChart, IBrush?>(nameof(SliceOutline));
    public static readonly StyledProperty<double> SliceOutlineThicknessProperty = AvaloniaProperty.Register<PieChart, double>(nameof(SliceOutlineThickness), 0, coerce: (_, v) => Math.Max(0, v));
    static PieChart() => AffectsRender<PieChart>(StartAngleProperty, InnerRadiusRatioProperty, PaletteProperty, SliceOutlineProperty, SliceOutlineThicknessProperty);
    public double StartAngle { get => GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    public double InnerRadiusRatio { get => GetValue(InnerRadiusRatioProperty); set => SetValue(InnerRadiusRatioProperty, value); }
    public IReadOnlyList<IBrush> Palette { get => GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
    public IBrush? SliceOutline { get => GetValue(SliceOutlineProperty); set => SetValue(SliceOutlineProperty, value); }
    public double SliceOutlineThickness { get => GetValue(SliceOutlineThicknessProperty); set => SetValue(SliceOutlineThicknessProperty, value); }
    public override void Render(DrawingContext c) { base.Render(c); var total = Values.Sum(v => Math.Max(0, v)); if (total <= 0) return; var p = Plot; var center = p.Center; var radius = Math.Min(p.Width, p.Height) / 2; var start = StartAngle; IReadOnlyList<IBrush> defaults = [Primary, ResourceBrush("KitBrushSuccess", Brushes.SeaGreen), ResourceBrush("KitBrushWarning", Brushes.Goldenrod), ResourceBrush("KitBrushDanger", Brushes.IndianRed), ResourceBrush("KitBrushInfo", Brushes.DeepSkyBlue)]; var colors = Palette.Count > 0 ? Palette : defaults; var pen = SliceOutlineThickness > 0 ? new Pen(SliceOutline ?? ResourceBrush("KitBrushSurface", Brushes.White), SliceOutlineThickness) : null; for (var i = 0; i < Values.Count; i++) { var sweep = Math.Max(0, Values[i]) / total * 360; if (sweep <= 0) continue; c.DrawGeometry(colors[i % colors.Count], pen, Wedge(center, radius, start, sweep)); start += sweep; } if (InnerRadiusRatio > 0) c.DrawEllipse(ResourceBrush("KitBrushSurfaceRaised", Brushes.White), null, center, radius * InnerRadiusRatio, radius * InnerRadiusRatio);  DrawInteractionOverlay(c); }
    private static StreamGeometry Wedge(Point center, double radius, double start, double sweep) { var g = new StreamGeometry(); using var path = g.Open(); var first = Polar(center, radius, start); var last = Polar(center, radius, start + sweep); path.BeginFigure(center, true); path.LineTo(first); path.ArcTo(last, new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise); path.EndFigure(true); return g; }
    private static Point Polar(Point c, double r, double d) { var a = d * Math.PI / 180; return new Point(c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a)); }
}

public sealed class AreaChart : TrendChartBase
{
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<AreaChart, double>(nameof(StrokeThickness), 3, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<IBrush?> AreaFillProperty = AvaloniaProperty.Register<AreaChart, IBrush?>(nameof(AreaFill));
    public static readonly StyledProperty<double> BaselineProperty = AvaloniaProperty.Register<AreaChart, double>(nameof(Baseline), double.NaN);
    static AreaChart() => AffectsRender<AreaChart>(StrokeThicknessProperty, AreaFillProperty, BaselineProperty);
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    public IBrush? AreaFill { get => GetValue(AreaFillProperty); set => SetValue(AreaFillProperty, value); }
    public double Baseline { get => GetValue(BaselineProperty); set => SetValue(BaselineProperty, value); }
    public override void Render(DrawingContext c)
    {
        base.Render(c); using var plotClip = c.PushClip(ViewportPlot);
        DrawGrid(c);
        var series = GetRenderedSeries();
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        var (min, max) = GetRange(series);
        var baseline = double.IsFinite(Baseline) ? Plot.Bottom - Plot.Height * NormalizeValue(Baseline, min, max) : Plot.Bottom;
        foreach (var s in series)
        {
        var pen = CreateStroke(StrokeThickness, s.Brush);
        foreach (var segment in GetSegments(s.Values, count, min, max))
        {
            if (segment.Count < 2) continue;
            c.DrawGeometry(AreaFill ?? s.Fill, null, CreatePath(segment, baseline));
            if (pen is not null) c.DrawGeometry(null, pen, CreatePath(segment));
        }
        }
     DrawInteractionOverlay(c); }
}

public sealed class ScatterPlot : ChartBase
{
    public static readonly StyledProperty<IReadOnlyList<ChartPoint>> PointsProperty = AvaloniaProperty.Register<ScatterPlot, IReadOnlyList<ChartPoint>>(nameof(Points), Array.Empty<ChartPoint>());
    public static readonly StyledProperty<double> MinimumXProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MinimumX), double.NaN);
    public static readonly StyledProperty<double> MaximumXProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MaximumX), double.NaN);
    public static readonly StyledProperty<double> MarkerSizeProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MarkerSize), 10, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<IBrush?> MarkerFillProperty = AvaloniaProperty.Register<ScatterPlot, IBrush?>(nameof(MarkerFill));
    public static readonly StyledProperty<IBrush?> MarkerOutlineProperty = AvaloniaProperty.Register<ScatterPlot, IBrush?>(nameof(MarkerOutline));
    public static readonly StyledProperty<double> MarkerOutlineThicknessProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MarkerOutlineThickness), 3, coerce: (_, v) => Math.Max(0, v));
    static ScatterPlot() => AffectsRender<ScatterPlot>(PointsProperty, MinimumXProperty, MaximumXProperty, MarkerSizeProperty, MarkerFillProperty, MarkerOutlineProperty, MarkerOutlineThicknessProperty);
    public IReadOnlyList<ChartPoint> Points { get => GetValue(PointsProperty); set => SetValue(PointsProperty, value); }
    public double MinimumX { get => GetValue(MinimumXProperty); set => SetValue(MinimumXProperty, value); }
    public double MaximumX { get => GetValue(MaximumXProperty); set => SetValue(MaximumXProperty, value); }
    public double MarkerSize { get => GetValue(MarkerSizeProperty); set => SetValue(MarkerSizeProperty, value); }
    public IBrush? MarkerFill { get => GetValue(MarkerFillProperty); set => SetValue(MarkerFillProperty, value); }
    public IBrush? MarkerOutline { get => GetValue(MarkerOutlineProperty); set => SetValue(MarkerOutlineProperty, value); }
    public double MarkerOutlineThickness { get => GetValue(MarkerOutlineThicknessProperty); set => SetValue(MarkerOutlineThicknessProperty, value); }
    public override void Render(DrawingContext c) { base.Render(c); using var plotClip = c.PushClip(ViewportPlot); DrawGrid(c); if (Points.Count == 0) return; var minX = double.IsNaN(MinimumX) ? Math.Min(0, Points.Min(p => p.X)) : MinimumX; var maxX = double.IsNaN(MaximumX) ? Math.Max(1, Points.Max(p => p.X)) : MaximumX; if (maxX <= minX) maxX = minX + 1; var minY = double.IsNaN(Minimum) ? Math.Min(0, Points.Min(p => p.Y)) : Minimum; var maxY = double.IsNaN(Maximum) ? Math.Max(1, Points.Max(p => p.Y)) : Maximum; if (maxY <= minY) maxY = minY + 1; var plot = Plot; var pen = MarkerOutlineThickness > 0 ? new Pen(MarkerOutline ?? DefaultFill, MarkerOutlineThickness) : null; foreach (var point in Points) { var center = new Point(plot.X + plot.Width * Math.Clamp((point.X - minX) / (maxX - minX), 0, 1), plot.Bottom - plot.Height * Math.Clamp((point.Y - minY) / (maxY - minY), 0, 1)); c.DrawEllipse(MarkerFill ?? Primary, pen, center, MarkerSize / 2, MarkerSize / 2); }  DrawInteractionOverlay(c); }
}
#pragma warning restore CS1591
