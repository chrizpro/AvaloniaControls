# Histogram

## Overview

Use `Histogram` for frequency counts across continuous bins. Adjacent bars touch to communicate
that the ranges are continuous rather than independent categories.

## Examples

<Example example="histogram" poster="/snapshots/fig-histogram-light.png" posterDark="/snapshots/fig-histogram-dark.png" :height="620" />

```xml
<kit:Histogram Values="{Binding BinCounts}" />
```

`BinGap` controls separation between bins from `0` through `0.8`. `Outline` and
`OutlineThickness` style bin edges. The shared `Minimum`, `Maximum`, `Accent`, `PlotPadding`,
`ShowGridLines`, `GridLineCount`, `GridLineBrush`, and `GridLineThickness` properties control the
scale and plotting surface.

### Variations

```xml
<kit:Histogram Values="{Binding BinCounts}" BinGap="0.2" OutlineThickness="0" />
```

Keep the default of touching bins unless the bins are genuinely separate categories, in which case
a bar chart is the better choice.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `BinGap` | `double` | `0` | Fraction of each bin reserved for spacing, clamped to 0–0.8. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `Outline` | `IBrush?` | `null` | Histogram bin outline brush. |
| `OutlineThickness` | `double` | `1` | Histogram bin outline width. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |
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

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Histogram`. Entries written as `Histogram:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Histogram:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Histogram` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
