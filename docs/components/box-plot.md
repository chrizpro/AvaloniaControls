# Box Plot

## Overview

Compare distributions with `BoxPlot`. Each `BoxPlotItem` contains the minimum, first quartile, median, third quartile, and maximum, in that order.

## Examples

<Example example="box-plot" poster="/snapshots/fig-box-plot-light.png" posterDark="/snapshots/fig-box-plot-dark.png" :height="620" />

```xml
<kit:BoxPlot Boxes="{Binding QuarterlyDistributions}" />
```

`Boxes` is an `IReadOnlyList<BoxPlotItem>`. Use `SetBoxes(IEnumerable<BoxPlotItem>)` and `ClearBoxes()` for code-driven updates; those methods raise the inherited `DataChanged` event. Invalid or unordered five-number summaries are skipped. `Minimum` and `Maximum` pin the vertical scale; otherwise the valid data determines it. `BoxWidthRatio`, `StrokeThickness`, and `BoxFill` customize the mark. Inherited grid, padding, and `Accent` properties work as on the other charts.

This control expects computed quartiles; it does not calculate them from raw observations.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `Boxes` | `IReadOnlyList<BoxPlotItem>` | `Empty collection` | Five-number summaries: minimum, first quartile, median, third quartile, maximum. |
| `BoxFill` | `IBrush?` | `null` | Fill brush for each quartile box. |
| `BoxWidthRatio` | `double` | `0.48` | Fraction of a category slot occupied by its box. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |
| `StrokeThickness` | `double` | `2` | Width of the series stroke. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearBoxes()` | `void` | Clears box summaries and raises DataChanged. |
| `SetBoxes(IEnumerable<BoxPlotItem>? boxes)` | `void` | Replaces box summaries and raises DataChanged. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|BoxPlot`. Entries written as `BoxPlot:state` are selector forms: append the pseudo-class to the type selector, such as `kit|BoxPlot:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `BoxPlot` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
