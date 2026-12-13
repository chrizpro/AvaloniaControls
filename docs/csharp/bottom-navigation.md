# BottomNavigation Class

A thumb-reachable selector for three to five primary destinations.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [BottomNavigation](/csharp/bottom-navigation)

```csharp
public class BottomNavigation : ListBox
```

## Constructors

| Name | Description |
| --- | --- |
| `BottomNavigation()` | Initializes a new instance of the `BottomNavigation` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Gets or sets the  |

## Methods

| Name | Description |
| --- | --- |
| `SelectIndex(int)` | Selects a destination by index. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | `IndexSelectionChangedEventArgs` | Occurs when SelectionCommitted. |

## Inherited members

From [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox): see the documentation for the members it declares.

## See also

- [BottomNavigation component](/components/bottom-navigation)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
