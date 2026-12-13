# Bubble Map

## Overview

Plot three numeric dimensions with `BubbleMap`: horizontal position is X, vertical position is Y, and bubble size represents a non-negative value.

## Examples

<Example example="bubble-map" poster="/snapshots/fig-bubble-map-light.png" posterDark="/snapshots/fig-bubble-map-dark.png" :height="620" />

```xml
<kit:BubbleMap Points="{Binding RevenueByConversionAndLatency}" />
```

Each `BubbleMapPoint` supplies `X`, `Y`, and `Value`. `MinimumX` and `MaximumX` fix the horizontal domain; inherited `Minimum` and `Maximum` fix the vertical domain. Otherwise each axis is inferred from the finite points. `MinimumBubbleSize`, `MaximumBubbleSize`, `BubbleFill`, and `BubbleOutline` style the markers. Inherited grid settings control both horizontal and vertical guides. `SetPoints`, `ClearPoints`, and `DataChanged` support imperative updates.

Non-finite coordinates and negative or non-finite values are ignored. Bubble diameter scales with the square root of value, so the represented area grows approximately with the value. This is an X/Y data visualization, not a geographic map.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `BubbleFill` | `IBrush?` | `null` | Bubble fill brush. |
| `BubbleOutline` | `IBrush?` | `null` | Bubble outline brush. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `MaximumBubbleSize` | `double` | `34` | Largest bubble diameter. |
| `MaximumX` | `double` | `NaN` | Upper X bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `MinimumBubbleSize` | `double` | `8` | Smallest bubble diameter. |
| `MinimumX` | `double` | `NaN` | Lower X bound. NaN chooses an automatic bound. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `Points` | `IReadOnlyList<BubbleMapPoint>` | `Empty collection` | Typed coordinates plotted by the control. Replace the collection to update. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearPoints()` | `void` | Clears typed points and raises DataChanged. |
| `SetPoints(IEnumerable<BubbleMapPoint>? points)` | `void` | Replaces typed points and raises DataChanged. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|BubbleMap`. Entries written as `BubbleMap:state` are selector forms: append the pseudo-class to the type selector, such as `kit|BubbleMap:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `BubbleMap` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
