# PieChart Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [PieChart](/csharp/pie-chart)

```csharp
public sealed class PieChart : ChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `PieChart()` | Initializes a new instance of the `PieChart` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. |
| `InnerRadiusRatioProperty` | `StyledProperty<double>` | Identifies the `InnerRadiusRatio` property. |
| `PaletteProperty` | `StyledProperty<IReadOnlyList<IBrush>>` | Identifies the `Palette` property. |
| `SliceOutlineProperty` | `StyledProperty<IBrush?>` | Identifies the `SliceOutline` property. |
| `SliceOutlineThicknessProperty` | `StyledProperty<double>` | Identifies the `SliceOutlineThickness` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `InnerRadiusRatio` | `double` | Gets or sets the  The default is `0`. |
| `Palette` | `IReadOnlyList<IBrush>` | Gets or sets the  The default is `Array.Empty<IBrush>(`. |
| `SliceOutline` | `IBrush?` | Gets or sets the  |
| `SliceOutlineThickness` | `double` | Gets or sets the  The default is `0`. |
| `StartAngle` | `double` | Gets or sets the  The default is `-90`. |

## Inherited members

From [ChartBase](/csharp/chart-base): see the documentation for the members it declares.

## See also

- [PieChart component](/components/pie-chart)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
