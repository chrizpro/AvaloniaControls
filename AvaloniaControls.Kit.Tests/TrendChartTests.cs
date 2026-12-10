using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class TrendChartTests
{
    private sealed class ProbeChart : TrendChartBase
    {
        public IReadOnlyList<IReadOnlyList<Point>> Segments => GetSegments();
        public double Low => EffectiveMinimum;
        public double High => EffectiveMaximum;
        public StreamGeometry Fill(IReadOnlyList<Point> points, double baseline) => CreatePath(points, baseline);
        public Pen? Stroke(double thickness) => CreateStroke(thickness);
    }

    [AvaloniaFact]
    public void Missing_observations_break_runs_without_moving_later_observations()
    {
        var chart = new ProbeChart { Values = [10, double.NaN, 20, double.PositiveInfinity, 30], PlotPadding = new Thickness(0) };
        chart.Measure(new Size(400, 200));
        chart.Arrange(new Rect(0, 0, 400, 200));

        Assert.Equal(0, chart.Low);
        Assert.Equal(30, chart.High);
        Assert.Equal(3, chart.Segments.Count);
        Assert.Equal(new[] { 0d, 200d, 400d }, chart.Segments.SelectMany(run => run).Select(p => p.X));

        chart.SpanGaps = true;
        var connected = Assert.Single(chart.Segments);
        Assert.Equal(new[] { 0d, 200d, 400d }, connected.Select(p => p.X));
        Assert.All(connected, point => Assert.True(double.IsFinite(point.Y)));
    }

    [AvaloniaFact]
    public void All_missing_and_constant_values_keep_a_usable_scale()
    {
        var chart = new ProbeChart { Values = [double.NaN, double.NegativeInfinity] };
        Assert.Empty(chart.Segments);
        Assert.Equal(0, chart.Low);
        Assert.Equal(1, chart.High);
        chart.Values = [0, 0];
        Assert.Equal(1, chart.High);
        chart.Minimum = 10;
        chart.Maximum = 5;
        Assert.Equal(11, chart.High);
    }

    [AvaloniaTheory]
    [InlineData(ChartInterpolation.Linear, true, false)]
    [InlineData(ChartInterpolation.StepBefore, true, true)]
    [InlineData(ChartInterpolation.StepAfter, false, false)]
    [InlineData(ChartInterpolation.StepCenter, false, true)]
    public void Step_modes_fill_the_expected_side_of_each_transition(ChartInterpolation mode, bool left, bool right)
    {
        var chart = new ProbeChart { Interpolation = mode };
        var fill = chart.Fill([new Point(0, 100), new Point(100, 0)], 150);
        Assert.Equal(left, fill.FillContains(new Point(25, 90)));
        Assert.Equal(right, fill.FillContains(new Point(75, 10)));
    }

    [AvaloniaFact]
    public void Area_fill_ends_at_the_requested_baseline()
    {
        var chart = new ProbeChart();
        var fill = chart.Fill([new Point(20, 10), new Point(80, 30)], 60);
        Assert.Equal(new Rect(20, 10, 60, 50), fill.Bounds);
        Assert.True(fill.FillContains(new Point(50, 50)));
        Assert.False(fill.FillContains(new Point(50, 70)));
    }

    [AvaloniaFact]
    public void Dash_styles_ignore_invalid_lengths_and_zero_width_omits_the_stroke()
    {
        var chart = new ProbeChart { StrokeDashArray = [4, double.NaN, -1, 2, double.PositiveInfinity] };
        var stroke = chart.Stroke(3);
        Assert.NotNull(stroke);
        Assert.Equal(new[] { 4d, 2d }, stroke.DashStyle!.Dashes);
        Assert.Null(chart.Stroke(0));
        Assert.Null(chart.Stroke(double.NaN));
    }
}
