# BoxPlot Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [BoxPlot](/csharp/box-plot)

```csharp
public sealed class BoxPlot : ChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `BoxPlot()` | Initializes a new instance of the `BoxPlot` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BoxesProperty` | `StyledProperty<IReadOnlyList<BoxPlotItem>>` | Identifies the `Boxes` property. |
| `BoxWidthRatioProperty` | `StyledProperty<double>` | Identifies the `BoxWidthRatio` property. |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `BoxFillProperty` | `StyledProperty<IBrush?>` | Identifies the `BoxFill` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Boxes` | `IReadOnlyList<BoxPlotItem>` | Gets or sets the  The default is `Array.Empty<BoxPlotItem>(`. |
| `BoxFill` | `IBrush?` | Gets or sets the  |
| `BoxWidthRatio` | `double` | Gets or sets the  The default is `.48`. |
| `StrokeThickness` | `double` | Gets or sets the  The default is `2`. |

## Methods

| Name | Description |
| --- | --- |
| `ClearBoxes()` | Removes all boxes. |
| `SetBoxes(IEnumerable<BoxPlotItem>?)` | Replaces the boxes. |

## Inherited members

From [ChartBase](/csharp/chart-base): see the documentation for the members it declares.

## See also

- [BoxPlot component](/components/box-plot)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
