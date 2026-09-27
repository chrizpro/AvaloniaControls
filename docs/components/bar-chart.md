# Bar chart

Use `BarChart` to compare discrete categories. Each value becomes a separate vertical bar.

<Example example="bar-chart" poster="/snapshots/bar-chart-light.png" posterDark="/snapshots/bar-chart-dark.png" :height="620" />

```xml
<kit:BarChart Values="{Binding QuarterlyRevenue}" ShowGridLines="True" />
```

Set `Accent` to give the series a semantic color; otherwise the active theme's primary color is used.
