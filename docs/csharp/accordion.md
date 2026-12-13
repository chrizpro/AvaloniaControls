# Accordion Class

A group of disclosure panels, optionally restricting the group to one open item.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [Accordion](/csharp/accordion)

```csharp
public class Accordion : ItemsControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var accordion = new Accordion
{
    AllowMultiple = false,
    ItemSpacing = 8,
    Items =
    {
        new AccordionItem { Header = "Shipping", Content = new TextBlock { Text = "Ships in 2 days" } },
        new AccordionItem { Header = "Returns", Content = new TextBlock { Text = "30-day returns" } },
    },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Accordion()` | Initializes a new instance of the `Accordion` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowMultipleProperty` | `StyledProperty<bool>` | Identifies the `AllowMultiple` property. |
| `ItemSpacingProperty` | `StyledProperty<double>` | Identifies the `ItemSpacing` property. |
| `ExpandedIndexProperty` | `StyledProperty<int>` | Identifies the `ExpandedIndex` property. |
| `IsCollapsibleProperty` | `StyledProperty<bool>` | Identifies the IsCollapsible property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowMultiple` | `bool` | Gets or sets whether more than one item may remain open. |
| `ExpandedIndex` | `int` | Gets or sets the first open index, or -1. The default is `-1`. |
| `IsCollapsible` | `bool` | When false, requests to collapse the last open panel are rejected. Switching panels remains allowed. |
| `ItemSpacing` | `double` | Gets or sets the spacing between panels. The default is `8`. |

## Methods

| Name | Description |
| --- | --- |
| `Collapse(int)` | Closes an item by index. |
| `CollapseAll()` | Closes all realized panels. |
| `Expand(int)` | Opens an item by index. |
| `ExpandAll()` | Opens all panels when AllowMultiple is enabled. |

## Inherited members

From [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl): see the documentation for the members it declares.

## See also

- [Accordion component](/components/accordion)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
