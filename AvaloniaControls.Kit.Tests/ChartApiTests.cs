using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class ChartApiTests
{
    [Fact]
    public void Chart_data_methods_replace_clear_and_query_values()
    {
        var chart = new BarChart();
        var changed = 0;
        chart.DataChanged += (_, _) => changed++;

        chart.SetValues([2, 4, 8]);
        Assert.True(chart.TryGetValue(1, out var value));
        Assert.Equal(4, value);
        chart.ClearValues();
        Assert.Empty(chart.Values);
        Assert.Equal(2, changed);
    }
    [Fact]
    public void Shared_and_specialized_values_are_coerced_to_safe_ranges()
    {
        var bar = new BarChart { GridLineCount = 99, GridLineThickness = -2, BarWidthRatio = 4, BarCornerRadius = -3 };
        var pie = new PieChart { InnerRadiusRatio = 2, SliceOutlineThickness = -1 };
        var histogram = new Histogram { BinGap = -1 };

        Assert.Equal(12, bar.GridLineCount);
        Assert.Equal(0, bar.GridLineThickness);
        Assert.Equal(1, bar.BarWidthRatio);
        Assert.Equal(0, bar.BarCornerRadius);
        Assert.Equal(.9, pie.InnerRadiusRatio);
        Assert.Equal(0, pie.SliceOutlineThickness);
        Assert.Equal(0, histogram.BinGap);
    }

    [Fact]
    public void Every_chart_exposes_theme_overrides_without_replacing_its_data()
    {
        IReadOnlyList<double> values = [1, 2, 3];
        var chart = new LineChart { Values = values, Accent = Brushes.Crimson, Minimum = -5, Maximum = 10, ShowMarkers = false };

        Assert.Same(values, chart.Values);
        Assert.Equal(Brushes.Crimson, chart.Accent);
        Assert.Equal(-5, chart.Minimum);
        Assert.Equal(10, chart.Maximum);
        Assert.False(chart.ShowMarkers);
    }

    [Fact]
    public void New_chart_data_methods_replace_and_clear_typed_data()
    {
        var box = new BoxPlot();
        var heat = new HeatMap();
        var map = new BubbleMap();
        var changes = 0;
        box.DataChanged += (_, _) => changes++;
        heat.DataChanged += (_, _) => changes++;
        map.DataChanged += (_, _) => changes++;
        box.SetBoxes([new(1, 2, 3, 4, 5)]);
        heat.SetCells([new(0, 0, 3)]);
        map.SetPoints([new(4, 12, 10)]);
        Assert.Single(box.Boxes);
        Assert.Single(heat.Cells);
        Assert.Single(map.Points);
        box.ClearBoxes(); heat.ClearCells(); map.ClearPoints();
        Assert.Empty(box.Boxes);
        Assert.Empty(heat.Cells);
        Assert.Empty(map.Points);
        Assert.Equal(6, changes);
    }

    [Fact]
    public void New_chart_dimensions_are_coerced_to_safe_ranges()
    {
        var box = new BoxPlot { BoxWidthRatio = 4, StrokeThickness = -1 };
        var heat = new HeatMap { Rows = -2, Columns = -1, CellGap = -3 };
        var map = new BubbleMap { MinimumBubbleSize = -2, MaximumBubbleSize = -4, MinimumX = -10, MaximumX = 10, Minimum = 0, Maximum = 100 };
        Assert.Equal(.95, box.BoxWidthRatio);
        Assert.Equal(0, box.StrokeThickness);
        Assert.Equal(0, heat.Rows);
        Assert.Equal(0, heat.Columns);
        Assert.Equal(0, heat.CellGap);
        Assert.Equal(0, map.MinimumBubbleSize);
        Assert.Equal(0, map.MaximumBubbleSize);
        Assert.Equal(-10, map.MinimumX);
        Assert.Equal(10, map.MaximumX);
        Assert.Equal(0, map.Minimum);
        Assert.Equal(100, map.Maximum);
    }
}
