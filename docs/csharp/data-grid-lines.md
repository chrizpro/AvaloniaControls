# DataGridLines Enum

Which separators a `DataGrid` draws between cells.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataGridLines](/csharp/data-grid-lines)

```csharp
public enum DataGridLines
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid { GridLines = DataGridLines.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No separators. |
| `Horizontal` | 1 | A rule under each row. The default. |
| `All` | 2 | A rule under each row and between each column. |

## Used by

- [`DataGrid.GridLines`](/csharp/data-grid)
