# DataGridSelectionMode Enum

How rows in a `DataGrid` respond to selection input.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataGridSelectionMode](/csharp/data-grid-selection-mode)

```csharp
public enum DataGridSelectionMode
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid { SelectionMode = DataGridSelectionMode.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Rows cannot be selected. |
| `Single` | 1 | One row at a time. The default. |
| `Multiple` | 2 | Several rows, extended with Ctrl and Shift. |
| `Toggle` | 3 | Several rows, each press toggling one. The mode that works with a finger. |

## Used by

- [`DataGrid.SelectionMode`](/csharp/data-grid)
