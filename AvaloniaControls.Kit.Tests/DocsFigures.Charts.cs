using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    private static readonly double[] Revenue = [28, 46, 39, 68, 57, 82, 74];
    private static readonly double[] Trend = [12, 18, 15, 26, 31, 29, 38, 44];
    private static readonly double[] Distribution = [4, 11, 24, 31, 19, 8, 3];
    private static readonly double[] Share = [42, 27, 18, 13];
    private static readonly double[] Margin = [12, -6, 8, 15, -3, 10];

    private static Control Chart(ChartBase chart)
    {
        chart.Height = 220;
        return chart;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Charts(string theme)
    {
        Figure("bar-chart", theme, 760, () => Columns(2,
            Example("Vertical", Chart(new BarChart { Values = Revenue })),
            Example("Horizontal", Chart(new BarChart { Values = Revenue, Orientation = ChartOrientation.Horizontal })),
            Example("Negative values", Chart(new BarChart { Values = Margin, Minimum = -10, Maximum = 20 })),
            Example("Square, narrow bars, no grid", Chart(new BarChart { Values = Revenue, BarCornerRadius = 0, BarWidthRatio = 0.35, ShowGridLines = false }))));

        Figure("histogram", theme, 760, () => Columns(2,
            Example("Touching bins", Chart(new Histogram { Values = Distribution })),
            Example("With a gap", Chart(new Histogram { Values = Distribution, BinGap = 0.2, OutlineThickness = 0 }))));

        Figure("line-chart", theme, 760, () => Columns(2,
            Example("With markers", Chart(new LineChart { Values = Trend })),
            Example("A thin line, no markers", Chart(new LineChart { Values = Trend, ShowMarkers = false, StrokeThickness = 2 }))));

        Figure("area-chart", theme, 760, () => Columns(2,
            Example("Default", Chart(new AreaChart { Values = Trend })),
            Example("Fixed scale, fewer grid lines", Chart(new AreaChart { Values = Revenue, Minimum = 0, Maximum = 100, GridLineCount = 3 }))));

        Figure("pie-chart", theme, 760, () => Columns(2,
            Example("Pie", Chart(new PieChart { Values = Share })),
            Example("Donut, outlined slices", Chart(new PieChart { Values = Share, InnerRadiusRatio = 0.6, SliceOutlineThickness = 3 }))));

        Figure("scatter-plot", theme, 760, () => Columns(2,
            Example("Default", Chart(new ScatterPlot { Points = [new(1, 18), new(2, 31), new(2.7, 25), new(3.5, 47), new(4.2, 43), new(5, 68), new(6, 61), new(7, 82)] })),
            Example("Small markers, no outline", Chart(new ScatterPlot
            {
                Points = [.. Enumerable.Range(0, 40).Select(i => new ChartPoint(i, 20 + i * 1.6 + (i * 37 % 11) * 2.2))],
                MarkerSize = 6,
                MarkerOutlineThickness = 0,
            }))));
    }
}
