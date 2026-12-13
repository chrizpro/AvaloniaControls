# Tabs Class

A strip of tabs above the content of whichever is selected. Swipe the content to move between them.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [TabControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabControl) → [Tabs](/csharp/tabs)

```csharp
public class Tabs : TabControl
```

## Examples

```csharp
using System;
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var tabs = new Tabs
{
    Items =
    {
        new Tab { Header = "Overview", Content = new TextBlock { Text = "Summary" } },
        new Tab { Header = "Activity", Content = new TextBlock { Text = "History" } },
    },
};

tabs.SelectionCommitted += (_, e) =>
    System.Diagnostics.Debug.WriteLine($"{e.PreviousIndex} -> {e.Index}");
tabs.SelectNext();
```

## Constructors

| Name | Description |
| --- | --- |
| `Tabs()` | Initializes a new instance of the `Tabs` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `ActivationModeProperty` | `StyledProperty<TabActivationMode>` | Identifies the ActivationMode property. |
| `LoopFocusProperty` | `StyledProperty<bool>` | Identifies the LoopFocus property. |
| `IsFittedProperty` | `StyledProperty<bool>` | Identifies the IsFitted property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActivationMode` | `TabActivationMode` | Automatic activation selects on arrow navigation. Manual activation waits for Enter or Space. |
| `CanSelectIndex` | `Func<int, bool>?` | Gets or sets the optional composable policy for imperative and swipe selection. |
| `IsFitted` | `bool` | Stretches headers to equal widths. False sizes each header to its content. |
| `LoopFocus` | `bool` | Arrow navigation wraps when true and skips disabled tabs. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual OnSelectionCommitted(IndexSelectionChangedEventArgs)` | Raises SelectionCommitted. |
| `SelectIndex(int)` | Selects a tab by index. |
| `SelectNext()` | Selects the next tab without moving beyond the end. |
| `SelectPrevious()` | Selects the previous tab without moving beyond the start. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | `IndexSelectionChangedEventArgs` | Occurs after the selected tab changes. |

## Inherited members

From [TabControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabControl): see the documentation for the members it declares.

## See also

- [Tabs component](/components/tabs)
- [Class index](/csharp/classes)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
