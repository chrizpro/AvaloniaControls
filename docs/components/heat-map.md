# Heat Map

## Overview

Show the intensity of values in a row-and-column grid with `HeatMap`.

## Examples

<Example example="heat-map" poster="/snapshots/fig-heat-map-light.png" posterDark="/snapshots/fig-heat-map-dark.png" :height="620" />

```xml
<kit:HeatMap Cells="{Binding ActivityByDayAndHour}" Rows="7" Columns="24" />
```

Each `HeatMapCell` has a zero-based `Row`, `Column`, and numeric `Value`. `Rows` and `Columns` can fix the grid size or be left at zero to infer it from the data. `Minimum` and `Maximum` fix the color domain; by default the finite cell values determine it. `LowBrush`, `HighBrush`, and `CellGap` tune the appearance. The two color brushes should be solid brushes for interpolation. `SetCells`, `ClearCells`, and `DataChanged` support code-driven updates.

Cells outside the grid or with non-finite values are ignored. Provide row and column labels beside the control when the meaning of each position is not obvious.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `CellGap` | `double` | `3` | Spacing between heat-map cells in device-independent pixels. |
| `Cells` | `IReadOnlyList<HeatMapCell>` | `Empty collection` | Heat-map cells containing row, column, and value. |
| `Columns` | `int` | `0` | Column count; zero infers it from the cells. |
| `HighBrush` | `IBrush?` | `null` | Color at the high end of the heat-map scale. |
| `LowBrush` | `IBrush?` | `null` | Color at the low end of the heat-map scale. |
| `Maximum` | `double` | `NaN` | Upper color-domain bound. NaN chooses a bound from finite cell values. |
| `Minimum` | `double` | `NaN` | Lower color-domain bound. NaN chooses a bound from finite cell values. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `Rows` | `int` | `0` | Row count; zero infers it from the cells. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearCells()` | `void` | Clears heat-map cells and raises DataChanged. |
| `SetCells(IEnumerable<HeatMapCell>? cells)` | `void` | Replaces heat-map cells and raises DataChanged. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|HeatMap`. Entries written as `HeatMap:state` are selector forms: append the pseudo-class to the type selector, such as `kit|HeatMap:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `HeatMap` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
