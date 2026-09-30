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
}
