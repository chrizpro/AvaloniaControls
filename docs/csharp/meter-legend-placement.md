# MeterLegendPlacement Enum

Where the legend of a `MeterGroup` sits relative to its bar.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [MeterLegendPlacement](/csharp/meter-legend-placement)

```csharp
public enum MeterLegendPlacement
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new MeterGroup { LegendPlacement = MeterLegendPlacement.Bottom };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Bottom` | 0 | Under a horizontal bar, or after a vertical one. The default. |
| `Top` | 1 | Above a horizontal bar. |
| `Start` | 2 | Before the bar, on its left. |
| `End` | 3 | After the bar, on its right. |
| `None` | 4 | No legend; the bar stands alone. |

## Used by

- [`MeterGroup.LegendPlacement`](/csharp/meter-group)
