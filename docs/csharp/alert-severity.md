# AlertSeverity Enum

Semantic meaning and visual treatment of an `Alert`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [AlertSeverity](/csharp/alert-severity)

```csharp
public enum AlertSeverity
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Alert { Severity = AlertSeverity.Info };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Info` | 0 | Neutral informational message. |
| `Success` | 1 | Successful outcome. |
| `Warning` | 2 | Condition requiring attention. |
| `Error` | 3 | Error or destructive condition. |
| `Neutral` | 4 | A plain notice with no color of its own: gray, for something that is not news. |

## Used by

- [`Alert.Severity`](/csharp/alert)
- [`ToastItem.Severity`](/csharp/toast-item)
