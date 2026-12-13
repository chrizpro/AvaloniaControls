# ScatterPlot Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [ScatterPlot](/csharp/scatter-plot)

```csharp
public sealed class ScatterPlot : ChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `ScatterPlot()` | Initializes a new instance of the `ScatterPlot` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `PointsProperty` | `StyledProperty<IReadOnlyList<ChartPoint>>` | Identifies the `Points` property. |
| `MinimumXProperty` | `StyledProperty<double>` | Identifies the `MinimumX` property. |
| `MaximumXProperty` | `StyledProperty<double>` | Identifies the `MaximumX` property. |
| `MarkerSizeProperty` | `StyledProperty<double>` | Identifies the `MarkerSize` property. |
| `MarkerFillProperty` | `StyledProperty<IBrush?>` | Identifies the `MarkerFill` property. |
| `MarkerOutlineProperty` | `StyledProperty<IBrush?>` | Identifies the `MarkerOutline` property. |
| `MarkerOutlineThicknessProperty` | `StyledProperty<double>` | Identifies the `MarkerOutlineThickness` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `MarkerFill` | `IBrush?` | Gets or sets the  |
| `MarkerOutline` | `IBrush?` | Gets or sets the  |
| `MarkerOutlineThickness` | `double` | Gets or sets the  The default is `3`. |
| `MarkerSize` | `double` | Gets or sets the  The default is `10`. |
| `MaximumX` | `double` | Gets or sets the  The default is `double.NaN`. |
| `MinimumX` | `double` | Gets or sets the  The default is `double.NaN`. |
| `Points` | `IReadOnlyList<ChartPoint>` | Gets or sets the  The default is `Array.Empty<ChartPoint>(`. |

## Inherited members

From [ChartBase](/csharp/chart-base): see the documentation for the members it declares.

## See also

- [ScatterPlot component](/components/scatter-plot)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
