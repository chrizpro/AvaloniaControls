# Avatar Class

A person or entity representation with image, initials fallback, and optional presence status.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avatar](/csharp/avatar)

```csharp
public class Avatar : ContentControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var avatar = new Avatar
{
    Initials = "AM",
    Size = ControlSize.Large,
    Shape = AvatarShape.Circle,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Avatar()` | Initializes a new instance of the `Avatar` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ImageStretchProperty` | `StyledProperty<Stretch>` | Identifies the `ImageStretch` property. |
| `FallbackContentProperty` | `StyledProperty<object?>` | Identifies the `FallbackContent` property. |
| `FallbackContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FallbackContentTemplate` property. |
| `SourceProperty` | `StyledProperty<IImage?>` | Identifies the `Source` property. |
| `InitialsProperty` | `StyledProperty<string?>` | Identifies the `Initials` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `ShapeProperty` | `StyledProperty<AvatarShape>` | Identifies the `Shape` property. |
| `StatusProperty` | `StyledProperty<AvatarStatus>` | Identifies the `Status` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FallbackContent` | `object?` | Gets or sets the content used instead of initials when there is no image. The default is `null`. |
| `FallbackContentTemplate` | `IDataTemplate?` | Gets or sets the template for fallback content. The default is `null`. |
| `ImageStretch` | `Stretch` | Gets or sets the scaling applied to the avatar image. The default is `Stretch.UniformToFill`. |
| `Initials` | `string?` | Gets or sets the short textual fallback, usually one or two initials. |
| `Shape` | `AvatarShape` | Gets or sets the circle or rounded-square presentation. The default is `AvatarShape.Circle`. |
| `Size` | `ControlSize` | Gets or sets the diameter and type scale. The default is `ControlSize.Medium`. |
| `Source` | `IImage?` | Gets or sets the image rendered when present; initials and content remain fallbacks. |
| `Status` | `AvatarStatus` | Gets or sets the optional presence indicator. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Avatar component](/components/avatar)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
