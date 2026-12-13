# SectionedList Class

A scrolling list of ListSections that asks for more as its end comes into view and says so when it has nothing to show.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SectionedList](/csharp/sectioned-list)

```csharp
public class SectionedList : ItemsControl
```

## Constructors

| Name | Description |
| --- | --- |
| `SectionedList()` | Initializes a new instance of the `SectionedList` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LoadMoreCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `LoadMoreCommand` property. |
| `LoadMoreThresholdProperty` | `StyledProperty<double>` | Identifies the `LoadMoreThreshold` property. |
| `IsLoadingMoreProperty` | `StyledProperty<bool>` | Identifies the `IsLoadingMore` property. |
| `EmptyContentProperty` | `StyledProperty<object?>` | Identifies the `EmptyContent` property. |
| `LoadMoreCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `LoadMoreCommandParameter` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `EmptyContent` | `object?` | Gets or sets the shown when the list has no sections. |
| `IsLoadingMore` | `bool` | Shows a progress ring under the last section, and holds further requests until it clears. |
| `LoadMoreCommand` | `ICommand?` | Gets or sets the run when the list is scrolled to within LoadMoreThreshold of its end. |
| `LoadMoreCommandParameter` | `object?` | Gets or sets the passed to LoadMoreCommand. |
| `LoadMoreThreshold` | `double` | Gets or sets how close to the end, in pixels, counts as reaching it. The default is `120`. |

## Methods

| Name | Description |
| --- | --- |
| `CompleteLoadMore()` | Ends the current load-more operation. |
| `protected virtual OnLoadMoreCompleted()` | Raises LoadMoreCompleted. |
| `protected virtual OnLoadMoreRequested()` | Raises LoadMoreRequested. |
| `RequestLoadMore()` | Requests another page and marks the list busy until CompleteLoadMore. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `LoadMoreCompleted` | `EventArgs` | Occurs after CompleteLoadMore ends a load. |
| `LoadMoreRequested` | `EventArgs` | Occurs alongside LoadMoreCommand. |

## Inherited members

From [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl): see the documentation for the members it declares.

## See also

- [SectionedList component](/components/sectioned-list)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
