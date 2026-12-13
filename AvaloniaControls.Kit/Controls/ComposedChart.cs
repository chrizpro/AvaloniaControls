using Avalonia;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides composed chart.</summary>
public enum ChartSeriesKind
{
    /// <summary>Line.</summary>
    Line,
    /// <summary>Bar.</summary>
    Bar,
    /// <summary>Area.</summary>
    Area,
}
/// <summary>Provides composed chart.</summary>
public sealed partial class ChartSeries
{
    /// <summary>Provides kind.</summary>
    public ChartSeriesKind Kind { get; set; }
    /// <summary>Provides axis.</summary>
    public ChartAxis? Axis { get; set; }
}
/// <summary>Bar, line, and area series share category coordinates while optionally using separate value axes.</summary>
public sealed class ComposedChart : CategoryChartBase
{
    /// <summary>Provides stroke thickness.</summary>
    public double StrokeThickness { get; set; } = 2;
    /// <summary>Provides render.</summary>
    public override void Render(DrawingContext context)
    {
        base.Render(context); using var clip = context.PushClip(ViewportPlot); DrawGrid(context);
        var series = GetRenderedSeries(); var (sharedMin, sharedMax) = GetRange(series);
        var count = series.Select(series => series.Values.Count).DefaultIfEmpty(0).Max(); if (count == 0) return;
        var bars = series.Where(series => Series.Count > series.Index && Series[series.Index].Kind == ChartSeriesKind.Bar).ToArray();
        foreach (var data in series)
        {
            var definition = Series.Count > data.Index ? Series[data.Index] : null;
            var axis = definition?.Axis ?? ValueAxis;
            var finite = data.Values.Where(double.IsFinite).ToArray();
            var min = definition?.Axis is null ? sharedMin : axis?.IsLogarithmic == true ? finite.Where(value => value > 0).DefaultIfEmpty(1).Min() : Math.Min(0, finite.DefaultIfEmpty(0).Min());
            var max = definition?.Axis is null ? sharedMax : Math.Max(min + 1, finite.DefaultIfEmpty(min + 1).Max());
            double Y(double value) => Plot.Bottom - Plot.Height * Math.Clamp(axis?.Normalize(value, min, max) ?? (value - min) / (max - min), 0, 1);
            var baseline = Y(axis?.IsLogarithmic == true ? min : 0);
            if (definition?.Kind == ChartSeriesKind.Bar)
            {
                var slot = Plot.Width / count; var width = slot * .7 / Math.Max(1, bars.Length); var barIndex = Array.FindIndex(bars, bar => bar.Index == data.Index);
                for (var i = 0; i < data.Values.Count; i++)
                {
                    if (!double.IsFinite(data.Values[i])) continue;
                    var y = Y(data.Values[i]); if (!double.IsFinite(y)) continue;
                    context.DrawRectangle(data.Brush, null, new(Plot.X + slot * i + slot * .15 + width * barIndex, Math.Min(y, baseline), width, Math.Abs(y - baseline)));
                }
            }
            else
            {
                var run = new List<Point>();
                void DrawRun()
                {
                    if (run.Count == 0) return;
                    var geometry = new StreamGeometry(); using (var path = geometry.Open())
                    {
                        var area = definition?.Kind == ChartSeriesKind.Area;
                        path.BeginFigure(area ? new(run[0].X, baseline) : run[0], area);
                        if (area) path.LineTo(run[0]);
                        foreach (var point in run.Skip(1)) path.LineTo(point);
                        if (area) path.LineTo(new(run[^1].X, baseline)); path.EndFigure(area);
                    }
                    context.DrawGeometry(definition?.Kind == ChartSeriesKind.Area ? data.Fill : null, new Pen(data.Brush, Math.Max(0, StrokeThickness)), geometry); run.Clear();
                }
                for (var i = 0; i < data.Values.Count; i++)
                {
                    var y = Y(data.Values[i]); if (!double.IsFinite(data.Values[i]) || !double.IsFinite(y)) { DrawRun(); continue; }
                    run.Add(new(Plot.X + Plot.Width * (i + .5) / count, y));
                }
                DrawRun();
            }
        }
        DrawInteractionOverlay(context);
    }
}
