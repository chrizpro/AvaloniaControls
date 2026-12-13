# Skeleton Class

A shimmering placeholder block, used to sketch the shape of content that has not loaded yet. Card composes several of these to mirror its own slot layout while IsLoading is set.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Skeleton](/csharp/skeleton)

```csharp
public class Skeleton : TemplatedControl
```

## Constructors

| Name | Description |
| --- | --- |
| `Skeleton()` | Initializes a new instance of the `Skeleton` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<SkeletonVariant>` | Identifies the `Variant` property. |
| `IsAnimatedProperty` | `StyledProperty<bool>` | Identifies the `IsAnimated` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsAnimated` | `bool` | Gets or sets whether the shimmer sweep runs. The default is `true`. |
| `Variant` | `SkeletonVariant` | Gets or sets the placeholder shape: Rounded, Rectangular, or Circular. The default is `SkeletonVariant.Rounded`. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [Skeleton component](/components/skeleton)
-[AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
