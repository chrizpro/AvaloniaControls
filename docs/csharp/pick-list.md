# PickList Class

Two lists side by side: what is available, and what has been chosen, with buttons to move items between them and to order the chosen ones. Columns for a report, members for a group.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickList](/csharp/pick-list)

```csharp
public class PickList : TemplatedControl
```

## Remarks

The two lists are yours: SourceItems and TargetItems are moved between in place, so give it collections that raise change notifications, such as ObservableCollection. Double-tapping an item moves it across.

## Constructors

| Name | Description |
| --- | --- |
| `PickList()` | Initializes a new instance of the `PickList` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SourceItemsProperty` | `StyledProperty<IList?>` | Identifies the `SourceItems` property. |
| `TargetItemsProperty` | `StyledProperty<IList?>` | Identifies the `TargetItems` property. |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. |
| `SourceHeaderProperty` | `StyledProperty<object?>` | Identifies the `SourceHeader` property. |
| `TargetHeaderProperty` | `StyledProperty<object?>` | Identifies the `TargetHeader` property. |
| `CanReorderProperty` | `StyledProperty<bool>` | Identifies the `CanReorder` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanReorder` | `bool` | Gets or sets whether the chosen list shows buttons to move items up and down. The default is `true`. |
| `ItemTemplate` | `IDataTemplate?` | Builds each row of both lists. |
| `SourceHeader` | `object?` | Gets or sets the caption above the available list. The default is `"Available"`. |
| `SourceItems` | `IList?` | Gets or sets what can be chosen. |
| `TargetHeader` | `object?` | Gets or sets the caption above the chosen list. The default is `"Chosen"`. |
| `TargetItems` | `IList?` | Gets or sets what has been chosen, in order. |

## Methods

| Name | Description |
| --- | --- |
| `MoveAllToSource()` | Moves every chosen item back to the available list. |
| `MoveAllToTarget()` | Moves every available item to the chosen list. |
| `MoveDown()` | Moves the selected chosen items one place later. |
| `MoveItems(IEnumerable<object>, PickListDirection)` | Moves specific items from one list to the other, whichever they are in. |
| `MoveToSource()` | Moves the selected chosen items back to the available list. |
| `MoveToTarget()` | Moves the selected available items to the end of the chosen list. |
| `MoveUp()` | Moves the selected chosen items one place earlier. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Moved` | `PickListMovedEventArgs` | Occurs after items move. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [PickList component](/components/pick-list)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
