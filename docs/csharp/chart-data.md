# Chart data types

**Namespace:** `AvaloniaControls.Kit.Controls`

These public immutable value types let code-created charts receive strongly typed data. They are
data records, not visual controls or observable view models.

| Type and constructor | Consumer |
| --- | --- |
| `ChartPoint(double X, double Y)` | `ScatterPlot.Points` |
| `BoxPlotItem(double Minimum, double FirstQuartile, double Median, double ThirdQuartile, double Maximum)` | `BoxPlot.Boxes` |
| `HeatMapCell(int Row, int Column, double Value)` | `HeatMap.Cells` |
| `BubbleMapPoint(double X, double Y, double Value)` | `BubbleMap.Points` |

Each is a `public readonly record struct`; constructor arguments become read-only properties.

```csharp
using AvaloniaControls.Kit.Controls;

var scatter = new ScatterPlot
{
    Points = new[] { new ChartPoint(1, 3), new ChartPoint(2, 5) }
};

var boxes = new BoxPlot();
boxes.SetBoxes(new[] { new BoxPlotItem(1, 2, 4, 6, 9) });

var heat = new HeatMap();
heat.SetCells(new[] { new HeatMapCell(0, 0, 12), new HeatMapCell(0, 1, 24) });

var bubbles = new BubbleMap();
bubbles.SetPoints(new[] { new BubbleMapPoint(1, 3, 10), new BubbleMapPoint(2, 5, 25) });
```

The bubble map uses numeric X/Y coordinates; it is not a geographical map. `Value` supplies the
bubble magnitude. Box summaries should be ordered from minimum through maximum. Use finite
numeric values, nonnegative bubble magnitudes, and nonnegative heat-map indices. The records
themselves do not validate constructor arguments.

Replace the property value or call the relevant setter method when your data changes; do not
depend on mutating an existing list to refresh a chart. `ClearBoxes`, `ClearCells`, and `ClearPoints`
clear their corresponding specialized series.

For ordinary numeric series, the public abstract `ChartBase` supplies `Values`,
`SetValues(IEnumerable<double>?)`, `ClearValues()`, and `TryGetValue(int, out double)`.
Use concrete charts for normal construction. The specialized data collections above are separate
from this numeric series.

See [Scatter plot](/components/scatter-plot), [Box plot](/components/box-plot),
[Heat map](/components/heat-map), and [Bubble map](/components/bubble-map) for presentation options.
