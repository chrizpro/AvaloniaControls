# Timeline Class

Events in order down a line: an order's progress, a deployment's history, an activity feed.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [Timeline](/csharp/timeline)

```csharp
public class Timeline : ItemsControl
```

## Remarks

Items are TimelineItems, or data with an ItemTemplate. The line stops at the last entry, and the time column appears only when some entry has a time.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var timeline = new Timeline
{
    ShowConnectors = true,
    ItemSpacing = 24,
    Items =
    {
        new TimelineItem { Content = "Order placed" },
        new TimelineItem { Content = "Shipped" },
    },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Timeline()` | Initializes a new instance of the `Timeline` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemSpacingProperty` | `StyledProperty<double>` | Identifies the `ItemSpacing` property. |
| `ShowConnectorsProperty` | `StyledProperty<bool>` | Identifies the `ShowConnectors` property. |
| `ModeProperty` | `StyledProperty<TimelineMode>` | Identifies the `Mode` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `CurrentIndexProperty` | `StyledProperty<int>` | Identifies the `CurrentIndex` property. |
| `IsInteractiveProperty` | `StyledProperty<bool>` | Identifies the `IsInteractive` property. |
| `CanMoveToProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanMoveTo` property. |
| `TimeWidthProperty` | `StyledProperty<double>` | Identifies the `TimeWidth` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ItemSpacing` | `double` | Gets or sets the space below each entry except the final entry. The default is `26`. |
| `ShowConnectors` | `bool` | Gets or sets whether lines connect timeline entries. The default is `true`. |
| `TimeWidth` | `double` | Gets or sets the width of the time column, so that every entry's line falls in the same place. The default is `88`. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl): see the documentation for the members it declares.

## See also

- [Timeline component](/components/timeline)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
