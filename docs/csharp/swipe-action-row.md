# SwipeActionRow Class

A mobile row that exposes contextual actions from either edge.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [SwipeActionRow](/csharp/swipe-action-row)

```csharp
public class SwipeActionRow : ContentControl
```

## Constructors

| Name | Description |
| --- | --- |
| `SwipeActionRow()` | Initializes a new instance of the `SwipeActionRow` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LeadingActionsProperty` | `StyledProperty<object?>` | Identifies the `LeadingActions` property. |
| `TrailingActionsProperty` | `StyledProperty<object?>` | Identifies the `TrailingActions` property. |
| `RevealSideProperty` | `StyledProperty<SwipeRevealSide>` | Identifies the `RevealSide` property. |
| `CanRevealSideProperty` | `StyledProperty<Func<SwipeRevealSide, bool>?>` | Identifies the `CanRevealSide` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanRevealSide` | `Func<SwipeRevealSide, bool>?` | Gets or sets the  |
| `LeadingActions` | `object?` | Gets or sets the  |
| `RevealSide` | `SwipeRevealSide` | Gets or sets the  |
| `TrailingActions` | `object?` | Gets or sets the  |

## Methods

| Name | Description |
| --- | --- |
| `CloseActions()` | Hides any revealed actions. |
| `protected virtual OnRevealChanged()` | Raises the RevealChanged event. |
| `Reveal(SwipeRevealSide)` | Reveals the actions on the given side. |
| `RevealLeading()` | Reveals the leading actions. |
| `RevealTrailing()` | Reveals the trailing actions. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RevealChanged` | `EventArgs` | Occurs when RevealChanged. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [SwipeActionRow component](/components/swipe-action-row)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
