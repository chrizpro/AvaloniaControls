# Scatter Plot

## Overview

Use `ScatterPlot` to reveal correlation, clusters, and outliers across paired numeric observations.

## Examples

<Example example="scatter-plot" poster="/snapshots/fig-scatter-plot-light.png" posterDark="/snapshots/fig-scatter-plot-dark.png" :height="620" />

```xml
<kit:ScatterPlot Points="{Binding ConversionByLatency}" />
```

Each item is a `ChartPoint` containing an `X` and `Y` value.

`MinimumX` and `MaximumX` fix the horizontal domain; inherited `Minimum` and `Maximum` fix the
vertical domain. `MarkerSize`, `MarkerFill`, `MarkerOutline`, and `MarkerOutlineThickness` control
point appearance. Grid count, brush, thickness, and plot padding are inherited from `ChartBase`.

### Variations

```xml
<kit:ScatterPlot Points="{Binding Samples}" MarkerSize="6" MarkerOutlineThickness="0" />
```

Shrink the markers and drop the outline as the number of points grows, or the clusters the plot is
for become one solid mass.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `MarkerFill` | `IBrush?` | `null` | Marker fill brush; null uses the series accent. |
| `MarkerOutline` | `IBrush?` | `null` | Marker outline brush. |
| `MarkerOutlineThickness` | `double` | `3` | Marker outline width; zero omits the outline. |
| `MarkerSize` | `double` | `10` | Marker diameter in device-independent pixels. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `MaximumX` | `double` | `NaN` | Upper X bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `MinimumX` | `double` | `NaN` | Lower X bound. NaN chooses an automatic bound. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `Points` | `IReadOnlyList<ChartPoint>` | `Empty collection` | Typed coordinates plotted by the control. Replace the collection to update. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|ScatterPlot`. Entries written as `ScatterPlot:state` are selector forms: append the pseudo-class to the type selector, such as `kit|ScatterPlot:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `ScatterPlot` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
