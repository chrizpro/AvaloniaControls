# SegmentedControl Class

A track of mutually exclusive segments, one of which is selected.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [SegmentedControl](/csharp/segmented-control)

```csharp
public class SegmentedControl : ListBox
```

## Remarks

It derives from ListBox, so ItemsSource, SelectedItem, SelectedIndex, SelectionMode and arrow-key navigation are the framework's.

## Constructors

| Name | Description |
| --- | --- |
| `SegmentedControl()` | Initializes a new instance of the `SegmentedControl` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Gets or sets the composable policy for imperative segment selection. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual OnSelectionCommitted(IndexSelectionChangedEventArgs)` | Raises SelectionCommitted. |
| `SelectIndex(int)` | Selects a segment by index. |
| `SelectNext()` | Selects the next segment. |
| `SelectPrevious()` | Selects the previous segment. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | `IndexSelectionChangedEventArgs` | Occurs after the selected segment changes. |

## Inherited members

From [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox): see the documentation for the members it declares.

## See also

- [SegmentedControl component](/components/segmented-control)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
