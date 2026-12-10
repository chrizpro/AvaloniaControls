# EmptyState Class

What a screen shows in place of content it does not have: an icon, a title, a line of explanation and a way forward.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [EmptyState](/csharp/empty-state)

```csharp
public class EmptyState : ContentControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var empty = new EmptyState
{
    Title = "No results",
    Description = "Try a different search term.",
};
```

## Constructors

| Name | Description |
| --- | --- |
| `EmptyState()` | Initializes a new instance of the `EmptyState` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IconSizeProperty` | `StyledProperty<double>` | Identifies the `IconSize` property. |
| `ContentSpacingProperty` | `StyledProperty<double>` | Identifies the `ContentSpacing` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `DescriptionProperty` | `StyledProperty<string?>` | Identifies the `Description` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ContentSpacing` | `double` | Gets or sets the gap between the empty-state content sections. The default is `8`. |
| `Description` | `string?` | Gets or sets the explanation of why nothing is shown, and what to do about it. |
| `Icon` | `object?` | Gets or sets a glyph or image above the title. |
| `IconSize` | `double` | Gets or sets the size of the illustration surface. The default is `64`. |
| `IconTemplate` | `IDataTemplate?` | Gets or sets the template for the illustration or icon. The default is `null`. |
| `Title` | `string?` | Gets or sets what is missing, in a few words. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [EmptyState component](/components/empty-state)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
