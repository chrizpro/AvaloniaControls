using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#pragma warning disable CS1591
namespace AvaloniaControls.Kit.Controls;

public readonly record struct ChartPoint(double X, double Y);
public enum ChartOrientation { Vertical, Horizontal }

public abstract class ChartBase : Control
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
    protected ChartBase() => MinHeight = 180;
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
    protected Rect Plot => new(PlotPadding.Left, PlotPadding.Top, Math.Max(0, Bounds.Width - PlotPadding.Left - PlotPadding.Right), Math.Max(0, Bounds.Height - PlotPadding.Top - PlotPadding.Bottom));
    protected double EffectiveMinimum => double.IsNaN(Minimum) ? Math.Min(0, Values.Count == 0 ? 0 : Values.Min()) : Minimum;
    protected double EffectiveMaximum { get { var v = double.IsNaN(Maximum) ? Math.Max(0, Values.Count == 0 ? 1 : Values.Max()) : Maximum; return v <= EffectiveMinimum ? EffectiveMinimum + 1 : v; } }
    protected IBrush Primary => Accent ?? ResourceBrush("KitBrushPrimary", Brushes.RoyalBlue);
    protected IBrush DefaultFill => ResourceBrush("KitBrushPrimarySubtle", new SolidColorBrush(Color.FromArgb(48, 65, 105, 225)));
    protected IBrush DefaultGrid => GridLineBrush ?? ResourceBrush("KitBrushOutline", Brushes.LightGray);
    protected double Normalize(double value) => Math.Clamp((value - EffectiveMinimum) / (EffectiveMaximum - EffectiveMinimum), 0, 1);
    protected Point PointAt(int i, double value) { var p = Plot; return new Point(Values.Count <= 1 ? p.Center.X : p.X + p.Width * i / (Values.Count - 1), p.Bottom - p.Height * Normalize(value)); }
    protected void DrawGrid(DrawingContext c, bool vertical = false) { if (!ShowGridLines || GridLineThickness <= 0) return; var p = Plot; var pen = new Pen(DefaultGrid, GridLineThickness); for (var i = 0; i < GridLineCount; i++) { var r = i / (double)(GridLineCount - 1); if (vertical) { var x = p.X + p.Width * r; c.DrawLine(pen, new Point(x, p.Y), new Point(x, p.Bottom)); } else { var y = p.Y + p.Height * r; c.DrawLine(pen, new Point(p.X, y), new Point(p.Right, y)); } } }
    // TryFindResource, not TryGetResource: the latter looks only at this control's own resources, so
    // the theme tokens were never found and every chart drew in the fallback colours.
    protected IBrush ResourceBrush(string key, IBrush fallback) => this.TryFindResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
}

public sealed class BarChart : ChartBase
{
    public static readonly StyledProperty<ChartOrientation> OrientationProperty = AvaloniaProperty.Register<BarChart, ChartOrientation>(nameof(Orientation));
    public static readonly StyledProperty<double> BarWidthRatioProperty = AvaloniaProperty.Register<BarChart, double>(nameof(BarWidthRatio), .62, coerce: (_, v) => Math.Clamp(v, .05, 1));
    public static readonly StyledProperty<double> BarCornerRadiusProperty = AvaloniaProperty.Register<BarChart, double>(nameof(BarCornerRadius), 4, coerce: (_, v) => Math.Max(0, v));
    static BarChart() => AffectsRender<BarChart>(OrientationProperty, BarWidthRatioProperty, BarCornerRadiusProperty);
    public ChartOrientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public double BarWidthRatio { get => GetValue(BarWidthRatioProperty); set => SetValue(BarWidthRatioProperty, value); }
    public double BarCornerRadius { get => GetValue(BarCornerRadiusProperty); set => SetValue(BarCornerRadiusProperty, value); }
    public override void Render(DrawingContext c) { base.Render(c); DrawGrid(c, Orientation == ChartOrientation.Horizontal); if (Values.Count == 0) return; var p = Plot; if (Orientation == ChartOrientation.Vertical) { var slot = p.Width / Values.Count; var width = Math.Max(1, slot * BarWidthRatio); var zero = p.Bottom - p.Height * Normalize(0); for (var i = 0; i < Values.Count; i++) { var end = p.Bottom - p.Height * Normalize(Values[i]); c.DrawRectangle(Primary, null, new Rect(p.X + i * slot + (slot - width) / 2, Math.Min(end, zero), width, Math.Abs(zero - end)), BarCornerRadius, BarCornerRadius); } } else { var slot = p.Height / Values.Count; var height = Math.Max(1, slot * BarWidthRatio); var zero = p.X + p.Width * Normalize(0); for (var i = 0; i < Values.Count; i++) { var end = p.X + p.Width * Normalize(Values[i]); c.DrawRectangle(Primary, null, new Rect(Math.Min(end, zero), p.Y + i * slot + (slot - height) / 2, Math.Abs(end - zero), height), BarCornerRadius, BarCornerRadius); } } }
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
    public override void Render(DrawingContext c) { base.Render(c); DrawGrid(c); if (Values.Count == 0) return; var p = Plot; var slot = p.Width / Values.Count; var gap = slot * BinGap; var pen = OutlineThickness > 0 ? new Pen(Outline ?? DefaultGrid, OutlineThickness) : null; for (var i = 0; i < Values.Count; i++) { var h = p.Height * Normalize(Values[i]); c.DrawRectangle(Primary, pen, new Rect(p.X + i * slot + gap / 2, p.Bottom - h, Math.Max(1, slot - gap), h)); } }
}

public sealed class LineChart : ChartBase
{
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<LineChart, double>(nameof(StrokeThickness), 3, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<bool> ShowMarkersProperty = AvaloniaProperty.Register<LineChart, bool>(nameof(ShowMarkers), true);
    public static readonly StyledProperty<double> MarkerSizeProperty = AvaloniaProperty.Register<LineChart, double>(nameof(MarkerSize), 8, coerce: (_, v) => Math.Max(0, v));
    static LineChart() => AffectsRender<LineChart>(StrokeThicknessProperty, ShowMarkersProperty, MarkerSizeProperty);
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    public bool ShowMarkers { get => GetValue(ShowMarkersProperty); set => SetValue(ShowMarkersProperty, value); }
    public double MarkerSize { get => GetValue(MarkerSizeProperty); set => SetValue(MarkerSizeProperty, value); }
    public override void Render(DrawingContext c) { base.Render(c); DrawGrid(c); if (Values.Count < 2) return; var pen = new Pen(Primary, StrokeThickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round); for (var i = 1; i < Values.Count; i++) c.DrawLine(pen, PointAt(i - 1, Values[i - 1]), PointAt(i, Values[i])); if (ShowMarkers) for (var i = 0; i < Values.Count; i++) c.DrawEllipse(Primary, null, PointAt(i, Values[i]), MarkerSize / 2, MarkerSize / 2); }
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
    public override void Render(DrawingContext c) { base.Render(c); var total = Values.Sum(v => Math.Max(0, v)); if (total <= 0) return; var p = Plot; var center = p.Center; var radius = Math.Min(p.Width, p.Height) / 2; var start = StartAngle; IReadOnlyList<IBrush> defaults = [Primary, ResourceBrush("KitBrushSuccess", Brushes.SeaGreen), ResourceBrush("KitBrushWarning", Brushes.Goldenrod), ResourceBrush("KitBrushDanger", Brushes.IndianRed), ResourceBrush("KitBrushInfo", Brushes.DeepSkyBlue)]; var colors = Palette.Count > 0 ? Palette : defaults; var pen = SliceOutlineThickness > 0 ? new Pen(SliceOutline ?? ResourceBrush("KitBrushSurface", Brushes.White), SliceOutlineThickness) : null; for (var i = 0; i < Values.Count; i++) { var sweep = Math.Max(0, Values[i]) / total * 360; if (sweep <= 0) continue; c.DrawGeometry(colors[i % colors.Count], pen, Wedge(center, radius, start, sweep)); start += sweep; } if (InnerRadiusRatio > 0) c.DrawEllipse(ResourceBrush("KitBrushSurfaceRaised", Brushes.White), null, center, radius * InnerRadiusRatio, radius * InnerRadiusRatio); }
    private static StreamGeometry Wedge(Point center, double radius, double start, double sweep) { var g = new StreamGeometry(); using var path = g.Open(); var first = Polar(center, radius, start); var last = Polar(center, radius, start + sweep); path.BeginFigure(center, true); path.LineTo(first); path.ArcTo(last, new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise); path.EndFigure(true); return g; }
    private static Point Polar(Point c, double r, double d) { var a = d * Math.PI / 180; return new Point(c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a)); }
}

public sealed class AreaChart : ChartBase
{
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<AreaChart, double>(nameof(StrokeThickness), 3, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<IBrush?> AreaFillProperty = AvaloniaProperty.Register<AreaChart, IBrush?>(nameof(AreaFill));
    static AreaChart() => AffectsRender<AreaChart>(StrokeThicknessProperty, AreaFillProperty);
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    public IBrush? AreaFill { get => GetValue(AreaFillProperty); set => SetValue(AreaFillProperty, value); }
    public override void Render(DrawingContext c) { base.Render(c); DrawGrid(c); if (Values.Count < 2) return; var g = new StreamGeometry(); using (var path = g.Open()) { path.BeginFigure(new Point(Plot.X, Plot.Bottom), true); for (var i = 0; i < Values.Count; i++) path.LineTo(PointAt(i, Values[i])); path.LineTo(new Point(Plot.Right, Plot.Bottom)); path.EndFigure(true); } c.DrawGeometry(AreaFill ?? DefaultFill, new Pen(Primary, StrokeThickness, lineJoin: PenLineJoin.Round), g); }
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
    public override void Render(DrawingContext c) { base.Render(c); DrawGrid(c); if (Points.Count == 0) return; var minX = double.IsNaN(MinimumX) ? Math.Min(0, Points.Min(p => p.X)) : MinimumX; var maxX = double.IsNaN(MaximumX) ? Math.Max(1, Points.Max(p => p.X)) : MaximumX; if (maxX <= minX) maxX = minX + 1; var minY = double.IsNaN(Minimum) ? Math.Min(0, Points.Min(p => p.Y)) : Minimum; var maxY = double.IsNaN(Maximum) ? Math.Max(1, Points.Max(p => p.Y)) : Maximum; if (maxY <= minY) maxY = minY + 1; var plot = Plot; var pen = MarkerOutlineThickness > 0 ? new Pen(MarkerOutline ?? DefaultFill, MarkerOutlineThickness) : null; foreach (var point in Points) { var center = new Point(plot.X + plot.Width * Math.Clamp((point.X - minX) / (maxX - minX), 0, 1), plot.Bottom - plot.Height * Math.Clamp((point.Y - minY) / (maxY - minY), 0, 1)); c.DrawEllipse(MarkerFill ?? Primary, pen, center, MarkerSize / 2, MarkerSize / 2); } }
}
#pragma warning restore CS1591
