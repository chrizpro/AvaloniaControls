# RipplePresenter Class

A clipped activation ripple used by the default button template.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [RipplePresenter](/csharp/ripple-presenter)

```csharp
public sealed class RipplePresenter : Control
```

## Constructors

| Name | Description |
| --- | --- |
| `RipplePresenter()` | Initializes a new instance of the `RipplePresenter` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `RippleBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `RippleBrush` property. |
| `FallbackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `FallbackBrush` property. |
| `CornerRadiusProperty` | `StyledProperty<CornerRadius>` | Identifies the `CornerRadius` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CornerRadius` | `CornerRadius` | Gets or sets the clipping corners, matching the button surface. |
| `FallbackBrush` | `IBrush?` | Gets or sets the template foreground, used when no explicit ripple color is supplied. |
| `RippleBrush` | `IBrush?` | Gets or sets the color of the ripple. |

## Inherited members

From [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
