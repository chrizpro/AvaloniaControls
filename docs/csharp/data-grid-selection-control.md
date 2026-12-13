# DataGridSelectionControl Enum

A built-in row-selection control.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataGridSelectionControl](/csharp/data-grid-selection-control)

```csharp
public enum DataGridSelectionControl
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridColumn { SelectionControl = DataGridSelectionControl.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Ordinary cell content. |
| `CheckBox` | 1 | Checkboxes with a current-page select-all header. |
| `RadioButton` | 2 | Radio buttons selecting one row. |

## Used by

- [`DataGridColumn.SelectionControl`](/csharp/data-grid-column)
