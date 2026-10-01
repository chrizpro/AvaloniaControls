# Heat map

Show the intensity of values in a row-and-column grid with `HeatMap`.

<Example example="heat-map" poster="/snapshots/fig-heat-map-light.png" posterDark="/snapshots/fig-heat-map-dark.png" :height="620" />

```xml
<kit:HeatMap Cells="{Binding ActivityByDayAndHour}" Rows="7" Columns="24" />
```

## API

Each `HeatMapCell` has a zero-based `Row`, `Column`, and numeric `Value`. `Rows` and `Columns` can fix the grid size or be left at zero to infer it from the data. `Minimum` and `Maximum` fix the color domain; by default the finite cell values determine it. `LowBrush`, `HighBrush`, and `CellGap` tune the appearance. The two color brushes should be solid brushes for interpolation. `SetCells`, `ClearCells`, and `DataChanged` support code-driven updates.

Cells outside the grid or with non-finite values are ignored. Provide row and column labels beside the control when the meaning of each position is not obvious.
