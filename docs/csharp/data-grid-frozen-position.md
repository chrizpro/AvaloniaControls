# DataGridFrozenPosition Enum

The edge at which a column remains during horizontal scrolling.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataGridFrozenPosition](/csharp/data-grid-frozen-position)

```csharp
public enum DataGridFrozenPosition
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridColumn { FrozenPosition = DataGridFrozenPosition.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Scroll normally. |
| `Left` | 1 | Pin to the left edge. |
| `Right` | 2 | Pin to the right edge. |

## Used by

- [`DataGridColumn.FrozenPosition`](/csharp/data-grid-column)
