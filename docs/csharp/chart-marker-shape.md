# ChartMarkerShape Enum

The shape of a line chart's observation markers.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ChartMarkerShape](/csharp/chart-marker-shape)

```csharp
public enum ChartMarkerShape
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new LineChart { MarkerShape = ChartMarkerShape.Circle };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Circle` | 0 | A circular marker. |
| `Square` | 1 | A square marker. |
| `Diamond` | 2 | A diamond marker. |

## Used by

- [`LineChart.MarkerShape`](/csharp/line-chart)
