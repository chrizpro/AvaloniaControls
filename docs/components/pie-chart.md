# Pie Chart

## Overview

Use `PieChart` for a small number of non-negative parts that add up to a meaningful whole. For
precise comparisons or many categories, prefer a bar chart.

## Examples

<Example example="pie-chart" poster="/snapshots/fig-pie-chart-light.png" posterDark="/snapshots/fig-pie-chart-dark.png" :height="620" />

```xml
<kit:PieChart Values="{Binding ChannelShare}" />
```

`InnerRadiusRatio` turns a pie into a donut from `0` through `0.9`. `StartAngle` rotates the first
slice. Supply `Palette` for application colors, or use `SliceOutline` and `SliceOutlineThickness`
to separate adjacent slices. `PlotPadding` controls the space around the circle.

### Variations

```xml
<kit:PieChart Values="{Binding ChannelShare}" InnerRadiusRatio="0.6" SliceOutlineThickness="3" />
```

The donut leaves room in the middle for a total, and the outline separates slices of similar color.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `InnerRadiusRatio` | `double` | `0` | Hole radius as a fraction of the outer radius; zero draws a pie. |
| `Palette` | `IReadOnlyList<IBrush>` | `Empty collection` | Slice brushes, repeated when there are more slices than brushes. Empty uses theme colors. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `SliceOutline` | `IBrush?` | `null` | Slice outline brush; null uses the theme surface brush. |
| `SliceOutlineThickness` | `double` | `0` | Slice outline width; zero omits the outline. |
| `StartAngle` | `double` | `-90` | Start angle of the first slice in degrees. |
| `Values` | `IReadOnlyList<double>` | `Empty collection` | Ordered observations. Replace the list or use SetValues() to update the chart. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears the values through SetValues(). |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces the values, preserves the binding, and raises DataChanged. |
| `TryGetValue(int index, out double value)` | `bool` | Returns whether the index exists and writes the value to the out parameter. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|PieChart`. Entries written as `PieChart:state` are selector forms: append the pseudo-class to the type selector, such as `kit|PieChart:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `PieChart` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushSuccess` | Second default slice color. |
| `KitBrushWarning` | Third default slice color. |
| `KitBrushDanger` | Fourth default slice color. |
| `KitBrushInfo` | Fifth default slice color. |
| `KitBrushSurface` | Default slice-outline brush. |
| `KitBrushSurfaceRaised` | Fill of the donut center. |
