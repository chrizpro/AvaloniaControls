# NumericUpdateTrigger Enum

When editable text updates the numeric value.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [NumericUpdateTrigger](/csharp/numeric-update-trigger)

```csharp
public enum NumericUpdateTrigger
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new NumericField { UpdateTrigger = NumericUpdateTrigger.PropertyChanged };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `PropertyChanged` | 0 | Update as each valid edit is made. |
| `LostFocus` | 1 | Commit when focus leaves the field. |
| `Explicit` | 2 | Commit only through Enter, Submit, or CommitText. |

## Used by

- [`NumericField.UpdateTrigger`](/csharp/numeric-field)
