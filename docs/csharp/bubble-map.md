# BubbleMap Class

An X/Y bubble plot where the third value controls marker size.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [BubbleMap](/csharp/bubble-map)

```csharp
public sealed class BubbleMap : ChartBase
```

## Constructors

| Name | Description |
| --- | --- |
| `BubbleMap()` | Initializes a new instance of the `BubbleMap` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `PointsProperty` | `StyledProperty<IReadOnlyList<BubbleMapPoint>>` | Identifies the `Points` property. |
| `MinimumBubbleSizeProperty` | `StyledProperty<double>` | Identifies the `MinimumBubbleSize` property. |
| `MaximumBubbleSizeProperty` | `StyledProperty<double>` | Identifies the `MaximumBubbleSize` property. |
| `MinimumXProperty` | `StyledProperty<double>` | Identifies the `MinimumX` property. |
| `MaximumXProperty` | `StyledProperty<double>` | Identifies the `MaximumX` property. |
| `BubbleFillProperty` | `StyledProperty<IBrush?>` | Identifies the `BubbleFill` property. |
| `BubbleOutlineProperty` | `StyledProperty<IBrush?>` | Identifies the `BubbleOutline` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BubbleFill` | `IBrush?` | Gets or sets the  |
| `BubbleOutline` | `IBrush?` | Gets or sets the  |
| `MaximumBubbleSize` | `double` | Gets or sets the  The default is `34`. |
| `MaximumX` | `double` | Gets or sets the  The default is `double.NaN`. |
| `MinimumBubbleSize` | `double` | Gets or sets the  The default is `8`. |
| `MinimumX` | `double` | Gets or sets the  The default is `double.NaN`. |
| `Points` | `IReadOnlyList<BubbleMapPoint>` | Gets or sets the  The default is `Array.Empty<BubbleMapPoint>(`. |

## Methods

| Name | Description |
| --- | --- |
| `ClearPoints()` | Removes all points. |
| `SetPoints(IEnumerable<BubbleMapPoint>?)` | Replaces the points. |

## Inherited members

From [ChartBase](/csharp/chart-base): see the documentation for the members it declares.

## See also

- [BubbleMap component](/components/bubble-map)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
