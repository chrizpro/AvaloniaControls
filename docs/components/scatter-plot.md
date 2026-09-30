# Scatter plot

Use `ScatterPlot` to reveal correlation, clusters, and outliers across paired numeric observations.

<Example example="scatter-plot" poster="/snapshots/fig-scatter-plot-light.png" posterDark="/snapshots/fig-scatter-plot-dark.png" :height="620" />

```xml
<kit:ScatterPlot Points="{Binding ConversionByLatency}" />
```

Each item is a `ChartPoint` containing an `X` and `Y` value.

## API

`MinimumX` and `MaximumX` fix the horizontal domain; inherited `Minimum` and `Maximum` fix the
vertical domain. `MarkerSize`, `MarkerFill`, `MarkerOutline`, and `MarkerOutlineThickness` control
point appearance. Grid count, brush, thickness, and plot padding are inherited from `ChartBase`.

## Variations

```xml
<kit:ScatterPlot Points="{Binding Samples}" MarkerSize="6" MarkerOutlineThickness="0" />
```

Shrink the markers and drop the outline as the number of points grows, or the clusters the plot is
for become one solid mass.
