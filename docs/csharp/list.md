# List Class

A selectable, data-driven collection of ListItem rows with the kit's list treatment.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [List](/csharp/list)

```csharp
public class List : ListBox
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var inbox = new List
{
    Header = "Inbox",
    IsDense = true,
    ShowDividers = true,
    Items = { new ListItem { Content = "Alice" }, new ListItem { Content = "Bob" } },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `List()` | Initializes a new instance of the `List` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ShowDividersProperty` | `StyledProperty<bool>` | Identifies the `ShowDividers` property. |
| `IsDenseProperty` | `StyledProperty<bool>` | Identifies the `IsDense` property. |
| `DisableGuttersProperty` | `StyledProperty<bool>` | Identifies the `DisableGutters` property. |
| `DividerInsetProperty` | `StyledProperty<Thickness>` | Identifies the `DividerInset` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DisableGutters` | `bool` | Gets or sets whether horizontal row padding is removed. Rows inherit the value. |
| `DividerInset` | `Thickness` | Gets or sets the inset of the row dividers. Rows inherit the value. |
| `Header` | `object?` | Gets or sets the optional fixed header above the scrollable rows. |
| `HeaderTemplate` | `IDataTemplate?` | Gets or sets the template for the fixed header. |
| `IsDense` | `bool` | Gets or sets whether rows use compact spacing. |
| `ShowDividers` | `bool` | Gets or sets whether a rule separates rows. The default is `true`. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox): see the documentation for the members it declares.

## See also

- [List component](/components/list)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
