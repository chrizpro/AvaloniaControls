# LineChart Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [LineChart](/csharp/line-chart)

```csharp
public sealed class LineChart : TrendChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `LineChart()` | Initializes a new instance of the `LineChart` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `ShowMarkersProperty` | `StyledProperty<bool>` | Identifies the `ShowMarkers` property. |
| `MarkerSizeProperty` | `StyledProperty<double>` | Identifies the `MarkerSize` property. |
| `MarkerFillProperty` | `StyledProperty<IBrush?>` | Identifies the `MarkerFill` property. |
| `MarkerOutlineProperty` | `StyledProperty<IBrush?>` | Identifies the `MarkerOutline` property. |
| `MarkerOutlineThicknessProperty` | `StyledProperty<double>` | Identifies the `MarkerOutlineThickness` property. |
| `MarkerShapeProperty` | `StyledProperty<ChartMarkerShape>` | Identifies the `MarkerShape` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `MarkerFill` | `IBrush?` | Gets or sets the  |
| `MarkerOutline` | `IBrush?` | Gets or sets the  |
| `MarkerOutlineThickness` | `double` | Gets or sets the  The default is `0`. |
| `MarkerShape` | `ChartMarkerShape` | Gets or sets the  |
| `MarkerSize` | `double` | Gets or sets the  The default is `8`. |
| `ShowMarkers` | `bool` | Gets or sets the  The default is `true`. |
| `StrokeThickness` | `double` | Gets or sets the  The default is `3`. |

## Inherited members

From [TrendChartBase](https://github.com/chrizpro/AvaloniaControls/blob/main/AvaloniaControls.Kit/Controls/TrendChartBase.cs): see the documentation for the members it declares.

## See also

- [LineChart component](/components/line-chart)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
