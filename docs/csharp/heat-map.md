# HeatMap Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [HeatMap](/csharp/heat-map)

```csharp
public sealed class HeatMap : ChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `HeatMap()` | Initializes a new instance of the `HeatMap` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CellsProperty` | `StyledProperty<IReadOnlyList<HeatMapCell>>` | Identifies the `Cells` property. |
| `RowsProperty` | `StyledProperty<int>` | Identifies the `Rows` property. |
| `ColumnsProperty` | `StyledProperty<int>` | Identifies the `Columns` property. |
| `CellGapProperty` | `StyledProperty<double>` | Identifies the `CellGap` property. |
| `LowBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `LowBrush` property. |
| `HighBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `HighBrush` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CellGap` | `double` | Gets or sets the  The default is `3`. |
| `Cells` | `IReadOnlyList<HeatMapCell>` | Gets or sets the  The default is `Array.Empty<HeatMapCell>(`. |
| `Columns` | `int` | Gets or sets the  The default is `0`. |
| `HighBrush` | `IBrush?` | Gets or sets the  |
| `LowBrush` | `IBrush?` | Gets or sets the  |
| `Rows` | `int` | Gets or sets the  The default is `0`. |

## Methods

| Name | Description |
| --- | --- |
| `ClearCells()` | Removes all cells. |
| `SetCells(IEnumerable<HeatMapCell>?)` | Replaces the cells. |

## Inherited members

From [ChartBase](/csharp/chart-base): see the documentation for the members it declares.

## See also

- [HeatMap component](/components/heat-map)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
