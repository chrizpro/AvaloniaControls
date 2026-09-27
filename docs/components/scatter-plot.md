# Scatter plot

Use `ScatterPlot` to reveal correlation, clusters, and outliers across paired numeric observations.

<Example example="scatter-plot" poster="/snapshots/scatter-plot-light.png" posterDark="/snapshots/scatter-plot-dark.png" :height="620" />

```xml
<kit:ScatterPlot Points="{Binding ConversionByLatency}" />
```

Each item is a `ChartPoint` containing an `X` and `Y` value.
