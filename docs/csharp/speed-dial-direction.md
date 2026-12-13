# SpeedDialDirection Enum

Which way a `SpeedDial` opens its actions.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [SpeedDialDirection](/csharp/speed-dial-direction)

```csharp
public enum SpeedDialDirection
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new SpeedDial { Direction = SpeedDialDirection.Up };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Up` | 0 | Above the button. The default, for a button in the bottom corner. |
| `Down` | 1 | Below the button. |
| `Left` | 2 | To the left of the button. |
| `Right` | 3 | To the right of the button. |

## Used by

- [`SpeedDial.Direction`](/csharp/speed-dial)
