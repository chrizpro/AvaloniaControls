# Pie chart

Use `PieChart` for a small number of non-negative parts that add up to a meaningful whole. For
precise comparisons or many categories, prefer a bar chart.

<Example example="pie-chart" poster="/snapshots/fig-pie-chart-light.png" posterDark="/snapshots/fig-pie-chart-dark.png" :height="620" />

```xml
<kit:PieChart Values="{Binding ChannelShare}" />
```

## API

`InnerRadiusRatio` turns a pie into a donut from `0` through `0.9`. `StartAngle` rotates the first
slice. Supply `Palette` for application colors, or use `SliceOutline` and `SliceOutlineThickness`
to separate adjacent slices. `PlotPadding` controls the space around the circle.

## Variations

```xml
<kit:PieChart Values="{Binding ChannelShare}" InnerRadiusRatio="0.6" SliceOutlineThickness="3" />
```

The donut leaves room in the middle for a total, and the outline separates slices of similar colour.
