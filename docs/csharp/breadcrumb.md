# Breadcrumb Class

The path from the root to the current page, each step a link back to it. The last crumb is the current page and is not a link.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [Breadcrumb](/csharp/breadcrumb)

```csharp
public class Breadcrumb : ItemsControl
```

## Remarks

A long path collapses its middle to … once it has more than MaxItems crumbs, keeping the root and the most recent; pressing the ellipsis shows the rest.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var path = new Breadcrumb
{
    ItemsSource = new[] { "Home", "Library", "Reports", "2026" },
    MaxItems = 3,
    Separator = "/",
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Breadcrumb()` | Initializes a new instance of the `Breadcrumb` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SeparatorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `SeparatorTemplate` property. |
| `CollapsedLabelProperty` | `StyledProperty<string>` | Identifies the `CollapsedLabel` property. |
| `SeparatorProperty` | `StyledProperty<object?>` | Identifies the `Separator` property. |
| `MaxItemsProperty` | `StyledProperty<int>` | Identifies the `MaxItems` property. |
| `IsExpandedProperty` | `StyledProperty<bool>` | Identifies the `IsExpanded` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollapsedLabel` | `string` | Gets or sets the label of the collapsed-middle expansion affordance. The default is `"…"`. |
| `Command` | `ICommand?` | Gets or sets the command run, with the pressed crumb's item as its parameter, when a crumb is pressed. |
| `IsExpanded` | `bool` | Gets or sets whether a collapsed path has been expanded. |
| `MaxItems` | `int` | Gets or sets how many crumbs show before the middle collapses. |
| `Separator` | `object?` | Gets or sets what sits between crumbs. The default is `"/"`. |
| `SeparatorTemplate` | `IDataTemplate?` | Gets or sets the template used to render the separator. The default is `null`. |

## Methods

| Name | Description |
| --- | --- |


## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ItemInvoked` | `BreadcrumbEventArgs` | Occurs when a crumb other than the current page is pressed. |

## Inherited members

From [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl): see the documentation for the members it declares.

## See also

- [Breadcrumb component](/components/breadcrumb)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
