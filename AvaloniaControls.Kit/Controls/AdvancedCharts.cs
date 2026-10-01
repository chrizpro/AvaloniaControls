using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;

#pragma warning disable CS1591
namespace AvaloniaControls.Kit.Controls;

public readonly record struct BoxPlotItem(double Minimum, double FirstQuartile, double Median, double ThirdQuartile, double Maximum);
public readonly record struct HeatMapCell(int Row, int Column, double Value);
public readonly record struct BubbleMapPoint(double X, double Y, double Value);

public sealed class BoxPlot : ChartBase
{
    public static readonly StyledProperty<IReadOnlyList<BoxPlotItem>> BoxesProperty = AvaloniaProperty.Register<BoxPlot, IReadOnlyList<BoxPlotItem>>(nameof(Boxes), Array.Empty<BoxPlotItem>());
    public static readonly StyledProperty<double> BoxWidthRatioProperty = AvaloniaProperty.Register<BoxPlot, double>(nameof(BoxWidthRatio), .48, coerce: (_, v) => Math.Clamp(v, .05, .95));
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<BoxPlot, double>(nameof(StrokeThickness), 2, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<IBrush?> BoxFillProperty = AvaloniaProperty.Register<BoxPlot, IBrush?>(nameof(BoxFill));
    static BoxPlot() => AffectsRender<BoxPlot>(BoxesProperty, BoxWidthRatioProperty, StrokeThicknessProperty, BoxFillProperty);
    public IReadOnlyList<BoxPlotItem> Boxes { get => GetValue(BoxesProperty); set => SetValue(BoxesProperty, value); }
    public double BoxWidthRatio { get => GetValue(BoxWidthRatioProperty); set => SetValue(BoxWidthRatioProperty, value); }
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    public IBrush? BoxFill { get => GetValue(BoxFillProperty); set => SetValue(BoxFillProperty, value); }
    public void SetBoxes(IEnumerable<BoxPlotItem>? boxes) { SetCurrentValue(BoxesProperty, boxes?.ToList() ?? []); OnDataChanged(); }
    public void ClearBoxes() => SetBoxes(null);
    public override void Render(DrawingContext c)
    {
        base.Render(c); DrawGrid(c);
        if (Boxes.Count == 0) return;
        var valid = Boxes.Where(b => double.IsFinite(b.Minimum) && double.IsFinite(b.FirstQuartile) && double.IsFinite(b.Median) && double.IsFinite(b.ThirdQuartile) && double.IsFinite(b.Maximum) && b.Minimum <= b.FirstQuartile && b.FirstQuartile <= b.Median && b.Median <= b.ThirdQuartile && b.ThirdQuartile <= b.Maximum).ToArray();
        if (valid.Length == 0) return;
        var low = double.IsFinite(Minimum) ? Minimum : valid.Min(b => b.Minimum);
        var high = double.IsFinite(Maximum) ? Maximum : valid.Max(b => b.Maximum);
        if (high <= low) high = low + 1;
        var p = Plot; var slot = p.Width / Boxes.Count; var width = slot * BoxWidthRatio;
        var pen = new Pen(Primary, StrokeThickness);
        double Y(double v) => p.Bottom - p.Height * Math.Clamp((v - low) / (high - low), 0, 1);
        for (var i = 0; i < Boxes.Count; i++)
        {
            var b = Boxes[i]; if (!valid.Contains(b)) continue;
            var x = p.X + slot * (i + .5); var cap = width * .45;
            c.DrawLine(pen, new Point(x, Y(b.Maximum)), new Point(x, Y(b.Minimum)));
            c.DrawLine(pen, new Point(x - cap, Y(b.Maximum)), new Point(x + cap, Y(b.Maximum)));
            c.DrawLine(pen, new Point(x - cap, Y(b.Minimum)), new Point(x + cap, Y(b.Minimum)));
            c.DrawRectangle(BoxFill ?? DefaultFill, pen, new Rect(x - width / 2, Y(b.ThirdQuartile), width, Math.Max(1, Y(b.FirstQuartile) - Y(b.ThirdQuartile))), 3, 3);
            c.DrawLine(pen, new Point(x - width / 2, Y(b.Median)), new Point(x + width / 2, Y(b.Median)));
        }
    }
}

public sealed class HeatMap : ChartBase
{
    public static readonly StyledProperty<IReadOnlyList<HeatMapCell>> CellsProperty = AvaloniaProperty.Register<HeatMap, IReadOnlyList<HeatMapCell>>(nameof(Cells), Array.Empty<HeatMapCell>());
    public static readonly StyledProperty<int> RowsProperty = AvaloniaProperty.Register<HeatMap, int>(nameof(Rows), 0, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<int> ColumnsProperty = AvaloniaProperty.Register<HeatMap, int>(nameof(Columns), 0, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<double> CellGapProperty = AvaloniaProperty.Register<HeatMap, double>(nameof(CellGap), 3, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<IBrush?> LowBrushProperty = AvaloniaProperty.Register<HeatMap, IBrush?>(nameof(LowBrush));
    public static readonly StyledProperty<IBrush?> HighBrushProperty = AvaloniaProperty.Register<HeatMap, IBrush?>(nameof(HighBrush));
    static HeatMap() => AffectsRender<HeatMap>(CellsProperty, RowsProperty, ColumnsProperty, CellGapProperty, LowBrushProperty, HighBrushProperty);
    public IReadOnlyList<HeatMapCell> Cells { get => GetValue(CellsProperty); set => SetValue(CellsProperty, value); }
    public int Rows { get => GetValue(RowsProperty); set => SetValue(RowsProperty, value); }
    public int Columns { get => GetValue(ColumnsProperty); set => SetValue(ColumnsProperty, value); }
    public double CellGap { get => GetValue(CellGapProperty); set => SetValue(CellGapProperty, value); }
    public IBrush? LowBrush { get => GetValue(LowBrushProperty); set => SetValue(LowBrushProperty, value); }
    public IBrush? HighBrush { get => GetValue(HighBrushProperty); set => SetValue(HighBrushProperty, value); }
    public void SetCells(IEnumerable<HeatMapCell>? cells) { SetCurrentValue(CellsProperty, cells?.ToList() ?? []); OnDataChanged(); }
    public void ClearCells() => SetCells(null);
    public override void Render(DrawingContext c)
    {
        base.Render(c);
        var cells = Cells.Where(v => v.Row >= 0 && v.Column >= 0 && double.IsFinite(v.Value)).ToArray();
        if (cells.Length == 0) return;
        var rows = Rows > 0 ? Rows : cells.Max(v => v.Row) + 1;
        var columns = Columns > 0 ? Columns : cells.Max(v => v.Column) + 1;
        var low = double.IsFinite(Minimum) ? Minimum : cells.Min(v => v.Value);
        var high = double.IsFinite(Maximum) ? Maximum : cells.Max(v => v.Value);
        if (high <= low) high = low + 1;
        var start = ((LowBrush ?? ResourceBrush("KitBrushPrimarySubtle", Brushes.LightBlue)) as ISolidColorBrush)?.Color ?? Colors.LightBlue;
        var end = ((HighBrush ?? Primary) as ISolidColorBrush)?.Color ?? Colors.RoyalBlue;
        var p = Plot; var width = p.Width / columns; var height = p.Height / rows;
        foreach (var cell in cells)
        {
            if (cell.Row >= rows || cell.Column >= columns) continue;
            var t = Math.Clamp((cell.Value - low) / (high - low), 0, 1);
            var color = Color.FromArgb(255, (byte)(start.R + (end.R - start.R) * t), (byte)(start.G + (end.G - start.G) * t), (byte)(start.B + (end.B - start.B) * t));
            var rect = new Rect(p.X + cell.Column * width + CellGap / 2, p.Y + cell.Row * height + CellGap / 2, Math.Max(0, width - CellGap), Math.Max(0, height - CellGap));
            c.DrawRectangle(new SolidColorBrush(color), null, rect, 3, 3);
        }
    }
}

/// <summary>An X/Y bubble plot where the third value controls marker size.</summary>
public sealed class BubbleMap : ChartBase
{
    public static readonly StyledProperty<IReadOnlyList<BubbleMapPoint>> PointsProperty = AvaloniaProperty.Register<BubbleMap, IReadOnlyList<BubbleMapPoint>>(nameof(Points), Array.Empty<BubbleMapPoint>());
    public static readonly StyledProperty<double> MinimumBubbleSizeProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MinimumBubbleSize), 8, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<double> MaximumBubbleSizeProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MaximumBubbleSize), 34, coerce: (_, v) => Math.Max(0, v));
    public static readonly StyledProperty<double> MinimumXProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MinimumX), double.NaN);
    public static readonly StyledProperty<double> MaximumXProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MaximumX), double.NaN);
    public static readonly StyledProperty<IBrush?> BubbleFillProperty = AvaloniaProperty.Register<BubbleMap, IBrush?>(nameof(BubbleFill));
    public static readonly StyledProperty<IBrush?> BubbleOutlineProperty = AvaloniaProperty.Register<BubbleMap, IBrush?>(nameof(BubbleOutline));
    static BubbleMap() => AffectsRender<BubbleMap>(PointsProperty, MinimumBubbleSizeProperty, MaximumBubbleSizeProperty, MinimumXProperty, MaximumXProperty, BubbleFillProperty, BubbleOutlineProperty);
    public IReadOnlyList<BubbleMapPoint> Points { get => GetValue(PointsProperty); set => SetValue(PointsProperty, value); }
    public double MinimumBubbleSize { get => GetValue(MinimumBubbleSizeProperty); set => SetValue(MinimumBubbleSizeProperty, value); }
    public double MaximumBubbleSize { get => GetValue(MaximumBubbleSizeProperty); set => SetValue(MaximumBubbleSizeProperty, value); }
    public double MinimumX { get => GetValue(MinimumXProperty); set => SetValue(MinimumXProperty, value); }
    public double MaximumX { get => GetValue(MaximumXProperty); set => SetValue(MaximumXProperty, value); }
    public IBrush? BubbleFill { get => GetValue(BubbleFillProperty); set => SetValue(BubbleFillProperty, value); }
    public IBrush? BubbleOutline { get => GetValue(BubbleOutlineProperty); set => SetValue(BubbleOutlineProperty, value); }
    public void SetPoints(IEnumerable<BubbleMapPoint>? points) { SetCurrentValue(PointsProperty, points?.ToList() ?? []); OnDataChanged(); }
    public void ClearPoints() => SetPoints(null);
    public override void Render(DrawingContext c)
    {
        base.Render(c);
        DrawGrid(c);
        DrawGrid(c, vertical: true);
        var valid = Points.Where(v => double.IsFinite(v.X) && double.IsFinite(v.Y) && double.IsFinite(v.Value) && v.Value >= 0).ToArray();
        if (valid.Length == 0) return;
        var minX = double.IsFinite(MinimumX) ? MinimumX : valid.Min(v => v.X);
        var maxX = double.IsFinite(MaximumX) ? MaximumX : valid.Max(v => v.X);
        var minY = double.IsFinite(Minimum) ? Minimum : valid.Min(v => v.Y);
        var maxY = double.IsFinite(Maximum) ? Maximum : valid.Max(v => v.Y);
        if (maxX <= minX) maxX = minX + 1;
        if (maxY <= minY) maxY = minY + 1;
        var p = Plot; var maxValue = valid.Max(v => v.Value);
        var penBubble = new Pen(BubbleOutline ?? ResourceBrush("KitBrushSurface", Brushes.White), 2);
        foreach (var point in valid)
        {
            var diameter = MinimumBubbleSize + (Math.Max(MinimumBubbleSize, MaximumBubbleSize) - MinimumBubbleSize) * (maxValue <= 0 ? 0 : Math.Sqrt(point.Value / maxValue));
            var center = new Point(p.X + p.Width * Math.Clamp((point.X - minX) / (maxX - minX), 0, 1), p.Bottom - p.Height * Math.Clamp((point.Y - minY) / (maxY - minY), 0, 1));
            c.DrawEllipse(BubbleFill ?? Primary, penBubble, center, Math.Max(0, diameter) / 2, Math.Max(0, diameter) / 2);
        }
    }
}
#pragma warning restore CS1591
