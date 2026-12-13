using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class RadarChartTests
{
    private static RadarChart Sized(IReadOnlyList<double> values)
    {
        var chart = new RadarChart { Values = values, Width = 400, Height = 400, ShowLabels = false, Minimum = 0, Maximum = 100 };
        chart.Measure(new Size(400, 400)); chart.Arrange(new Rect(0, 0, 400, 400)); return chart;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Focused_graph_examples(string theme)
    {
        var radar = new GraphsPageViewModel(GraphExample.Radar) { ShowMultipleSeries = true };
        SnapshotHarness.CaptureFigure($"fig-radar-chart-{theme.ToLowerInvariant()}", theme, 1060, 680,
            new GraphsPageView { DataContext = radar });
        SnapshotHarness.CaptureFigure($"fig-sparkline-graphs-{theme.ToLowerInvariant()}", theme, 1060, 510,
            new GraphsPageView { DataContext = new GraphsPageViewModel(GraphExample.Sparkline) });
    }

    [AvaloniaFact]
    public void Axis_coordinates_follow_start_angle_direction_and_shared_range()
    {
        var chart = Sized([0, 50, 100, 25]);
        Assert.True(chart.TryGetPoint(0, 0, out var center)); Assert.Equal(new Point(200, 200), center);
        Assert.True(chart.TryGetPoint(0, 1, out var half)); Assert.Equal(292.5, half.X, 6); Assert.Equal(200, half.Y, 6);
        Assert.True(chart.TryGetPoint(0, 2, out var full)); Assert.Equal(385, full.Y, 6);
        chart.Clockwise = false;
        Assert.True(chart.TryGetPoint(0, 1, out half)); Assert.Equal(107.5, half.X, 6);
        chart.StartAngle = 0;
        Assert.True(chart.TryGetPoint(0, 2, out full)); Assert.Equal(15, full.X, 6); Assert.Equal(200, full.Y, 6);
        Assert.False(chart.TryGetPoint(-1, 0, out _)); Assert.False(chart.TryGetPoint(0, -1, out _)); Assert.False(chart.TryGetPoint(0, 4, out _));
    }

    [AvaloniaFact]
    public void Visible_series_share_a_scale_and_keep_original_indexes_when_hidden()
    {
        var chart = Sized([999, 999, 999]); chart.Minimum = double.NaN; chart.Maximum = double.NaN;
        chart.Series.Add(new() { Values = [20, 40, 50, 30] });
        chart.Series.Add(new() { Values = [100, 200, 150, 250] });
        Assert.Equal((0d, 250d), chart.GetValueRange());
        Assert.True(chart.TryGetPoint(0, 0, out var a)); Assert.True(chart.TryGetPoint(1, 0, out var b)); Assert.True(b.Y < a.Y);
        chart.Series[0].IsVisible = false; Assert.False(chart.TryGetPoint(0, 0, out _)); Assert.True(chart.TryGetPoint(1, 0, out _));
        chart.Series[1].IsVisible = false; Assert.Equal((0d, 1d), chart.GetValueRange()); Assert.False(chart.TryGetPoint(1, 0, out _));
        chart.Series.Clear(); Assert.Equal((0d, 999d), chart.GetValueRange());
    }

    [AvaloniaFact]
    public void Missing_categories_keep_their_axes_without_fabricating_points()
    {
        var chart = Sized([50, double.NaN, 80, double.PositiveInfinity]);
        chart.Labels = ["A", "B", "C", "D", "E", "F"];
        Assert.True(chart.TryGetPoint(0, 0, out _)); Assert.False(chart.TryGetPoint(0, 1, out _));
        Assert.True(chart.TryGetPoint(0, 2, out var c)); Assert.True(c.X > 200); Assert.True(c.Y > 200);
        Assert.False(chart.TryGetPoint(0, 3, out _)); Assert.False(chart.TryGetPoint(0, 4, out _));
        chart.Values = [double.NaN, double.NaN, double.NaN]; Assert.False(chart.TryGetPoint(0, 0, out _));
        chart.Labels = []; chart.Values = [10, 20]; Assert.False(chart.TryGetPoint(0, 0, out _));
    }

    [AvaloniaFact]
    public void Extreme_ranges_clamping_and_small_layouts_keep_coordinates_finite()
    {
        var chart = Sized([double.MaxValue, -double.MaxValue, 0]); chart.Minimum = -double.MaxValue; chart.Maximum = double.MaxValue;
        for (var index = 0; index < 3; index++)
        { Assert.True(chart.TryGetPoint(0, index, out var point)); Assert.True(double.IsFinite(point.X)); Assert.True(double.IsFinite(point.Y)); }
        chart.Minimum = 0; chart.Maximum = 100; chart.Values = [-100, 200, 50];
        chart.TryGetPoint(0, 0, out var center); Assert.Equal(new Point(200, 200), center);
        chart.Width = 1; chart.Height = 1; chart.Measure(new Size(1, 1)); chart.Arrange(new Rect(0, 0, 1, 1));
        Assert.False(chart.TryGetPoint(0, 0, out _));
        chart.StartAngle = double.NaN; chart.LabelFontSize = double.NaN; chart.StrokeThickness = double.PositiveInfinity; chart.MarkerSize = -5; chart.FillOpacity = 5;
        Assert.Equal(-90, chart.StartAngle); Assert.Equal(12, chart.LabelFontSize); Assert.Equal(0, chart.StrokeThickness); Assert.Equal(0, chart.MarkerSize); Assert.Equal(1, chart.FillOpacity);
    }

    [AvaloniaFact]
    public void Observable_labels_and_data_redraw_only_while_attached()
    {
        var labels = new ObservableCollection<string> { "A", "B", "C" };
        var values = new ObservableCollection<double> { 10, 20, 30 };
        var chart = new RadarChart { Labels = labels, Values = values };
        var changes = 0; chart.DataChanged += (_, _) => changes++;
        var window = new Window { Width = 400, Height = 400, Content = chart }; window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs(); labels.Add("D"); values.Add(40); Assert.Equal(2, changes);
            window.Content = null; labels.Add("E"); values.Add(50); Assert.Equal(2, changes);
            window.Content = chart; labels[0] = "Quality"; Assert.Equal(3, changes);
            chart.Labels = ["New A", "New B", "New C"]; var replaced = changes; labels.Add("Old"); Assert.Equal(replaced, changes);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory, InlineData(RadarGridShape.Polygon), InlineData(RadarGridShape.Circle)]
    public void Missing_data_and_long_labels_render_with_both_grid_shapes(RadarGridShape shape)
    {
        SnapshotHarness.Capture($"radar-missing-{shape}", "Light", 400, 300,
            new RadarChart { Labels = ["A very long category name to truncate", "Speed", "Support", "Value", "Reliability", "Reach"], Values = [60, double.NaN, 90, 50], GridShape = shape, Maximum = 100 });
    }

    [AvaloniaFact]
    public void Radar_and_sparkline_routes_use_graphs_and_live_display_bindings()
    {
        var model = new MainViewModel(); model.Navigate("sparkline");
        Assert.Equal(GraphExample.Sparkline, Assert.IsType<GraphsPageViewModel>(model.Current!.Page).Example);
        var vm = new GraphsPageViewModel(GraphExample.Radar); var view = new GraphsPageView { DataContext = vm };
        var window = new Window { Width = 1060, Height = 680, Content = view }; window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs(); var chart = view.GetVisualDescendants().OfType<RadarChart>().Single(chart => chart.IsEffectivelyVisible);
            vm.ShowMultipleSeries = true; vm.RadarGridShape = RadarGridShape.Circle; vm.RadarShowFill = false;
            Assert.Equal(2, chart.Series.Count); Assert.Equal(RadarGridShape.Circle, chart.GridShape); Assert.False(chart.ShowFill);
            vm.ShowComparison = false; Assert.False(chart.Series[1].IsVisible);
        }
        finally { window.Close(); }
    }
}

