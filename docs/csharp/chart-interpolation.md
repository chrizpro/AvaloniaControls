# ChartInterpolation Enum

How a trend connects consecutive observations.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ChartInterpolation](/csharp/chart-interpolation)

```csharp
public enum ChartInterpolation
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new TrendChartBase { Interpolation = ChartInterpolation.Linear };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Linear` | 0 | A straight line between observations. |
| `StepBefore` | 1 | Change to the next value at the previous observation's X position. |
| `StepAfter` | 2 | Keep the previous value until the next observation's X position. |
| `StepCenter` | 3 | Change value halfway between observations. |

## Used by

- `TrendChartBase.Interpolation`
