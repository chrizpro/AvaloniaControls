# Area chart

`AreaChart` combines a trend line with a filled baseline, making accumulated magnitude easier to
scan while preserving the shape of change.

<Example example="area-chart" poster="/snapshots/fig-area-chart-light.png" posterDark="/snapshots/fig-area-chart-dark.png" :height="620" />

```xml
<kit:AreaChart Values="{Binding RequestsPerMinute}" ShowGridLines="False" />
```

## API

`StrokeThickness` controls the trend edge and `AreaFill` replaces the theme's subtle fill brush.
The shared scale, accent, padding, and complete grid-line API remain available.

## Variations

```xml
<kit:AreaChart Values="{Binding Utilisation}" Minimum="0" Maximum="100" GridLineCount="3" />
```

Fix `Minimum` and `Maximum` when the values are a percentage, so a quiet day does not fill the plot
the way a busy one does.
