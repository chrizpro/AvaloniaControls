# Area chart

`AreaChart` combines a trend line with a filled baseline, making accumulated magnitude easier to
scan while preserving the shape of change.

<Example example="area-chart" poster="/snapshots/area-chart-light.png" posterDark="/snapshots/area-chart-dark.png" :height="620" />

```xml
<kit:AreaChart Values="{Binding RequestsPerMinute}" ShowGridLines="False" />
```

## API

`StrokeThickness` controls the trend edge and `AreaFill` replaces the theme's subtle fill brush.
The shared scale, accent, padding, and complete grid-line API remain available.
