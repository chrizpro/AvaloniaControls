# DataGridSortDirection Enum

Sort state of a `DataGridColumn`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataGridSortDirection](/csharp/data-grid-sort-direction)

```csharp
public enum DataGridSortDirection
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid { SortDirection = DataGridSortDirection.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Rows keep the order of the source. |
| `Ascending` | 1 | Smallest first. |
| `Descending` | 2 | Largest first. |

## Used by

- [`DataGrid.SortDirection`](/csharp/data-grid)
- [`DataGridColumn.SortDirection`](/csharp/data-grid-column)
- [`DataGridGroupDescriptor.SortDirection`](/csharp/data-grid-group-descriptor)
