using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#pragma warning disable CS1591

namespace AvaloniaControls.Kit.Controls;

/// <summary>A point used by <see cref="ScatterPlot"/>.</summary>
public readonly record struct ChartPoint(double X, double Y);

/// <summary>Shared data and presentation properties for the kit's lightweight charts.</summary>
public abstract class ChartBase : Control
{
    public static readonly StyledProperty<IReadOnlyList<double>> ValuesProperty =
        AvaloniaProperty.Register<ChartBase, IReadOnlyList<double>>(nameof(Values), Array.Empty<double>());
    public static readonly StyledProperty<IBrush?> AccentProperty =
        AvaloniaProperty.Register<ChartBase, IBrush?>(nameof(Accent));
    public static readonly StyledProperty<bool> ShowGridLinesProperty =
        AvaloniaProperty.Register<ChartBase, bool>(nameof(ShowGridLines), true);

    static ChartBase() => AffectsRender<ChartBase>(ValuesProperty, AccentProperty, ShowGridLinesProperty);

    protected ChartBase() => MinHeight = 180;

    /// <summary>The values rendered by the chart.</summary>
    public IReadOnlyList<double> Values { get => GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
    /// <summary>Overrides the theme's primary chart color.</summary>
    public IBrush? Accent { get => GetValue(AccentProperty); set => SetValue(AccentProperty, value); }
    /// <summary>Shows horizontal reference lines on Cartesian charts.</summary>
    public bool ShowGridLines { get => GetValue(ShowGridLinesProperty); set => SetValue(ShowGridLinesProperty, value); }

    protected Rect Plot => new(12, 12, Math.Max(0, Bounds.Width - 24), Math.Max(0, Bounds.Height - 24));
    protected double Maximum => Math.Max(1, Values.Count == 0 ? 1 : Values.Max());
    protected IBrush Primary => Accent ?? Resource("KitBrushPrimary", Brushes.RoyalBlue);
    protected IBrush Fill => Resource("KitBrushPrimarySubtle", new SolidColorBrush(Color.FromArgb(48, 65, 105, 225)));
    protected IBrush Muted => Resource("KitBrushOutline", Brushes.LightGray);

    protected void DrawGrid(DrawingContext context)
    {
        if (!ShowGridLines) return;
        var plot = Plot;
        var pen = new Pen(Muted, 1);
        for (var line = 0; line <= 4; line++)
        {
            var y = plot.Y + plot.Height * line / 4;
            context.DrawLine(pen, new Point(plot.X, y), new Point(plot.Right, y));
        }
    }

    protected Point PointAt(int index, double value)
    {
        var plot = Plot;
        var x = Values.Count <= 1 ? plot.Center.X : plot.X + plot.Width * index / (Values.Count - 1);
        return new Point(x, plot.Bottom - plot.Height * Math.Max(0, value) / Maximum);
    }

    private IBrush Resource(string key, IBrush fallback) =>
        TryGetResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
}

/// <summary>Compares discrete values with vertical bars.</summary>
public sealed class BarChart : ChartBase
{
    public override void Render(DrawingContext context)
    {
        base.Render(context); DrawGrid(context);
        if (Values.Count == 0) return;
        var plot = Plot; var slot = plot.Width / Values.Count; var width = Math.Max(2, slot * .62);
        for (var i = 0; i < Values.Count; i++)
        {
            var height = plot.Height * Math.Max(0, Values[i]) / Maximum;
            context.DrawRectangle(Primary, null, new Rect(plot.X + i * slot + (slot - width) / 2, plot.Bottom - height, width, height), 4, 4);
        }
    }
}

/// <summary>Displays the frequency of values in continuous bins.</summary>
public sealed class Histogram : ChartBase
{
    public override void Render(DrawingContext context)
    {
        base.Render(context); DrawGrid(context);
        if (Values.Count == 0) return;
        var plot = Plot; var width = plot.Width / Values.Count;
        for (var i = 0; i < Values.Count; i++)
        {
            var height = plot.Height * Math.Max(0, Values[i]) / Maximum;
            context.DrawRectangle(Primary, new Pen(Muted, 1), new Rect(plot.X + i * width, plot.Bottom - height, width, height));
        }
    }
}

/// <summary>Shows change across an ordered sequence.</summary>
public sealed class LineChart : ChartBase
{
    public override void Render(DrawingContext context)
    {
        base.Render(context); DrawGrid(context);
        if (Values.Count < 2) return;
        var pen = new Pen(Primary, 3, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
        for (var i = 1; i < Values.Count; i++) context.DrawLine(pen, PointAt(i - 1, Values[i - 1]), PointAt(i, Values[i]));
        for (var i = 0; i < Values.Count; i++) context.DrawEllipse(Primary, null, PointAt(i, Values[i]), 4, 4);
    }
}

/// <summary>Shows how individual values contribute to a whole.</summary>
public sealed class PieChart : ChartBase
{
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var total = Values.Sum(value => Math.Max(0, value)); if (total <= 0) return;
        var plot = Plot; var center = plot.Center; var radius = Math.Min(plot.Width, plot.Height) / 2; var start = -90d;
        var colors = new[] { Primary, ResourceBrush("KitBrushSuccess", Brushes.SeaGreen), ResourceBrush("KitBrushWarning", Brushes.Goldenrod), ResourceBrush("KitBrushDanger", Brushes.IndianRed), ResourceBrush("KitBrushInfo", Brushes.DeepSkyBlue) };
        for (var i = 0; i < Values.Count; i++)
        {
            var sweep = Math.Max(0, Values[i]) / total * 360;
            if (sweep <= 0) continue;
            var geometry = new StreamGeometry();
            using (var path = geometry.Open())
            {
                var first = Polar(center, radius, start); var last = Polar(center, radius, start + sweep);
                path.BeginFigure(center, true); path.LineTo(first); path.ArcTo(last, new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise); path.EndFigure(true);
            }
            context.DrawGeometry(colors[i % colors.Length], null, geometry); start += sweep;
        }
    }

    private IBrush ResourceBrush(string key, IBrush fallback) => TryGetResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
    private static Point Polar(Point center, double radius, double degrees) { var radians = degrees * Math.PI / 180; return new Point(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians)); }
}

/// <summary>Combines a filled trend surface with a defined line.</summary>
public sealed class AreaChart : ChartBase
{
    public override void Render(DrawingContext context)
    {
        base.Render(context); DrawGrid(context); if (Values.Count < 2) return;
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.BeginFigure(new Point(Plot.X, Plot.Bottom), true);
            for (var i = 0; i < Values.Count; i++) path.LineTo(PointAt(i, Values[i]));
            path.LineTo(new Point(Plot.Right, Plot.Bottom)); path.EndFigure(true);
        }
        context.DrawGeometry(Fill, new Pen(Primary, 3, lineJoin: PenLineJoin.Round), geometry);
    }
}

/// <summary>Plots paired observations to reveal distribution and correlation.</summary>
public sealed class ScatterPlot : ChartBase
{
    public static readonly StyledProperty<IReadOnlyList<ChartPoint>> PointsProperty =
        AvaloniaProperty.Register<ScatterPlot, IReadOnlyList<ChartPoint>>(nameof(Points), Array.Empty<ChartPoint>());
    static ScatterPlot() => AffectsRender<ScatterPlot>(PointsProperty);
    public IReadOnlyList<ChartPoint> Points { get => GetValue(PointsProperty); set => SetValue(PointsProperty, value); }

    public override void Render(DrawingContext context)
    {
        base.Render(context); DrawGrid(context); if (Points.Count == 0) return;
        var maxX = Math.Max(1, Points.Max(point => point.X)); var maxY = Math.Max(1, Points.Max(point => point.Y)); var plot = Plot;
        foreach (var point in Points)
        {
            var center = new Point(plot.X + plot.Width * point.X / maxX, plot.Bottom - plot.Height * point.Y / maxY);
            context.DrawEllipse(Primary, new Pen(Fill, 3), center, 5, 5);
        }
    }
}

#pragma warning restore CS1591
