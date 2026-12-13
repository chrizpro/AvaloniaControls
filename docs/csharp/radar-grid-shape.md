# RadarGridShape Enum

The shape of a radar chart's concentric grid.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [RadarGridShape](/csharp/radar-grid-shape)

```csharp
public enum RadarGridShape
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new RadarChart { GridShape = RadarGridShape.Polygon };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Polygon` | 0 | One polygon ring per grid level. |
| `Circle` | 1 | One circular ring per grid level. |

## Used by

- [`RadarChart.GridShape`](/csharp/radar-chart)
