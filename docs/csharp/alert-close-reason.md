# AlertCloseReason Enum

Why an alert was asked to close.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [AlertCloseReason](/csharp/alert-close-reason)

```csharp
public enum AlertCloseReason
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new AlertClosingEventArgs { Reason = AlertCloseReason.Programmatic };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Programmatic` | 0 | Application code or a binding requested closure. |
| `Timeout` | 1 | The auto-hide interval expired. |
| `Action` | 2 | The action was used and `DismissOnAction` closed the alert. |
| `EscapeKey` | 3 | Escape was pressed inside the alert. |
| `CloseButton` | 4 | The close button was pressed. |

## Used by

- `AlertClosingEventArgs.Reason`
- [`Alert.LastCloseReason`](/csharp/alert)
