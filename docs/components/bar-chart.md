# Bar chart

Use `BarChart` to compare discrete categories. Each value becomes a separate vertical bar.

<Example example="bar-chart" poster="/snapshots/fig-bar-chart-light.png" posterDark="/snapshots/fig-bar-chart-dark.png" :height="620" />

```xml
<kit:BarChart Values="{Binding QuarterlyRevenue}" ShowGridLines="True" />
```

Set `Accent` to give the series a semantic color; otherwise the active theme's primary color is used.

## API

| Property | Default | Purpose |
| --- | --- | --- |
| `Orientation` | `Vertical` | Switches between vertical and horizontal bars. |
| `BarWidthRatio` | `0.62` | Controls the portion of each category slot occupied by its bar. |
| `BarCornerRadius` | `4` | Rounds each bar. |
| `Minimum` / `Maximum` | Auto | Fixes the value scale and supports negative ranges. |
| `GridLineCount` | `5` | Sets 2–12 reference lines. |
| `PlotPadding` | `12` | Insets the plotting surface. |

All chart types inherit `SetValues()`, `ClearValues()`, `TryGetValue()`, and `DataChanged`. These are
useful for streaming or imperative data sources while `Values` remains the normal bindable API.

## Variations

```xml
<kit:BarChart Values="{Binding Revenue}" Orientation="Horizontal" />
<kit:BarChart Values="{Binding Margin}" Minimum="-10" Maximum="20" />
<kit:BarChart Values="{Binding Revenue}" BarCornerRadius="0" BarWidthRatio="0.35" ShowGridLines="False" />
```

With a fixed `Minimum` below zero, bars grow up or down from the zero line rather than from the
bottom of the plot.
