# BarChart Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [BarChart](/csharp/bar-chart)

```csharp
public sealed class BarChart : CategoryChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `BarChart()` | Initializes a new instance of the `BarChart` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `OrientationProperty` | `StyledProperty<ChartOrientation>` | Identifies the `Orientation` property. |
| `BarWidthRatioProperty` | `StyledProperty<double>` | Identifies the `BarWidthRatio` property. |
| `BarCornerRadiusProperty` | `StyledProperty<double>` | Identifies the `BarCornerRadius` property. |
| `LayoutProperty` | `StyledProperty<BarChartLayout>` | Identifies the `Layout` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BarCornerRadius` | `double` | Gets or sets the  The default is `4`. |
| `BarWidthRatio` | `double` | Gets or sets the  The default is `.62`. |
| `Layout` | `BarChartLayout` | Gets or sets the  |
| `Orientation` | `ChartOrientation` | Gets or sets the  |

## Methods

| Name | Description |
| --- | --- |
| `TryGetBarBounds(int, int, out Rect)` | Gets the bounds of a rendered bar. Returns false if there is none. |

## Inherited members

From [CategoryChartBase](https://github.com/chrizpro/AvaloniaControls/blob/main/AvaloniaControls.Kit/Controls/CategoryChartBase.cs): see the documentation for the members it declares.

## See also

- [BarChart component](/components/bar-chart)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
