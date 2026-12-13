using Avalonia.Headless.XUnit;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class GraphComponentSnapshots
{
    [AvaloniaTheory]
    [InlineData(GraphExample.Bar, "bar-chart", "Light")]
    [InlineData(GraphExample.Bar, "bar-chart", "Dark")]
    [InlineData(GraphExample.Histogram, "histogram", "Light")]
    [InlineData(GraphExample.Histogram, "histogram", "Dark")]
    [InlineData(GraphExample.Line, "line-chart", "Light")]
    [InlineData(GraphExample.Line, "line-chart", "Dark")]
    [InlineData(GraphExample.Pie, "pie-chart", "Light")]
    [InlineData(GraphExample.Pie, "pie-chart", "Dark")]
    [InlineData(GraphExample.Area, "area-chart", "Light")]
    [InlineData(GraphExample.Area, "area-chart", "Dark")]
    [InlineData(GraphExample.Scatter, "scatter-plot", "Light")]
    [InlineData(GraphExample.Scatter, "scatter-plot", "Dark")]
    [InlineData(GraphExample.Box, "box-plot", "Light")]
    [InlineData(GraphExample.Box, "box-plot", "Dark")]
    [InlineData(GraphExample.Bubble, "bubble-map", "Light")]
    [InlineData(GraphExample.Bubble, "bubble-map", "Dark")]
    [InlineData(GraphExample.Heat, "heat-map", "Light")]
    [InlineData(GraphExample.Heat, "heat-map", "Dark")]
    public void Focused_graph(GraphExample example, string name, string theme) => SnapshotHarness.Capture(
        $"{name}-{theme.ToLowerInvariant()}", theme, 900, 620,
        new GraphsPageView { DataContext = new GraphsPageViewModel(example) });
}
