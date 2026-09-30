# Line chart

Use `LineChart` when the order between observations matters, especially for change over time.

<Example example="line-chart" poster="/snapshots/fig-line-chart-light.png" posterDark="/snapshots/fig-line-chart-dark.png" :height="620" />

```xml
<kit:LineChart Values="{Binding WeeklyActiveUsers}" />
```

## API

Use `StrokeThickness`, `ShowMarkers`, and `MarkerSize` to tune the series. Scale, padding, accent,
and grid appearance come from the shared chart properties: `Minimum`, `Maximum`, `PlotPadding`,
`Accent`, `GridLineCount`, `GridLineBrush`, and `GridLineThickness`.

## Variations

```xml
<kit:LineChart Values="{Binding Latency}" ShowMarkers="False" StrokeThickness="2" />
```

Markers help when there are few points and each one matters; drop them for a long series, where
they turn the line into a row of beads.
