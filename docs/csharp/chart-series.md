# ChartSeries Class

A named series of evenly spaced observations shared by bar, line, area, and radar charts.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ChartSeries](/csharp/chart-series)

```csharp
public sealed class ChartSeries : AvaloniaObject
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brush` | `IBrush?` | Series stroke/bar brush. Null chooses a stable theme color by series index. |
| `Fill` | `IBrush?` | Area/radar fill override. Null chooses a translucent version of the series color. |
| `IsVisible` | `bool` | Includes the series in rendering and automatic scale calculation. |
| `Label` | `string?` | Name available to an application-supplied legend or tooltip. |
| `Values` | `IReadOnlyList<double>` | Observations at category indexes. NaN and infinity denote missing observations. |


## Used by

- `CategoryChartBase.Series`
