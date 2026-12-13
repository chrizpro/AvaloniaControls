# ProgressShape Enum

The corners of the bar of a linear `Progress`.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ProgressShape](/csharp/progress-shape)

```csharp
public enum ProgressShape
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Progress { Value = 65, Shape = ProgressShape.Square };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Full` | 0 | Fully rounded ends. The default. |
| `Rounded` | 1 | Gently rounded corners. |
| `Square` | 2 | Square corners. |

## Used by

- [`Progress.Shape`](/csharp/progress)
