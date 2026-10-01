# Box plot

Compare distributions with `BoxPlot`. Each `BoxPlotItem` contains the minimum, first quartile, median, third quartile, and maximum, in that order.

<Example example="box-plot" poster="/snapshots/fig-box-plot-light.png" posterDark="/snapshots/fig-box-plot-dark.png" :height="620" />

```xml
<kit:BoxPlot Boxes="{Binding QuarterlyDistributions}" />
```

## API

`Boxes` is an `IReadOnlyList<BoxPlotItem>`. Use `SetBoxes(IEnumerable<BoxPlotItem>)` and `ClearBoxes()` for code-driven updates; those methods raise the inherited `DataChanged` event. Invalid or unordered five-number summaries are skipped. `Minimum` and `Maximum` pin the vertical scale; otherwise the valid data determines it. `BoxWidthRatio`, `StrokeThickness`, and `BoxFill` customize the mark. Inherited grid, padding, and `Accent` properties work as on the other charts.

This control expects computed quartiles; it does not calculate them from raw observations.
