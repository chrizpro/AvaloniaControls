# AreaChart Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [AreaChart](/csharp/area-chart)

```csharp
public sealed class AreaChart : TrendChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `AreaChart()` | Initializes a new instance of the `AreaChart` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `AreaFillProperty` | `StyledProperty<IBrush?>` | Identifies the `AreaFill` property. |
| `BaselineProperty` | `StyledProperty<double>` | Identifies the `Baseline` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AreaFill` | `IBrush?` | Gets or sets the  |
| `Baseline` | `double` | Gets or sets the  The default is `double.NaN`. |
| `StrokeThickness` | `double` | Gets or sets the  The default is `3`. |

## Inherited members

From [TrendChartBase](https://github.com/chrizpro/AvaloniaControls/blob/main/AvaloniaControls.Kit/Controls/TrendChartBase.cs): see the documentation for the members it declares.

## See also

- [AreaChart component](/components/area-chart)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
