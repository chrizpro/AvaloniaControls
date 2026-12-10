# BreadcrumbItem Class

One crumb of a Breadcrumb.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Button](/csharp/button) → [BreadcrumbItem](/csharp/breadcrumb-item)

```csharp
public class BreadcrumbItem : Avalonia.Controls.Button
```

## Constructors

| Name | Description |
| --- | --- |
| `BreadcrumbItem()` | Initializes a new instance of the `BreadcrumbItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SeparatorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `SeparatorTemplate` property. |
| `CollapsedLabelProperty` | `StyledProperty<string>` | Identifies the `CollapsedLabel` property. |
| `SeparatorProperty` | `StyledProperty<object?>` | Identifies the `Separator` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollapsedLabel` | `string` | Gets or sets the expansion label inherited from the breadcrumb. |
| `IsCurrent` | `bool` | Gets whether this crumb is the current page. |
| `IsEllipsis` | `bool` | Gets whether this crumb stands in for the collapsed middle of the path. |
| `Separator` | `object?` | Gets or sets what is drawn before this crumb. The default is `"/"`. |
| `SeparatorTemplate` | `IDataTemplate?` | Gets or sets the template for the separator, inherited from the breadcrumb. |

## Inherited members

From [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
