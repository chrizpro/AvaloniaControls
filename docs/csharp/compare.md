# Compare Class

Shows two pieces of content in the same space, with a draggable divider that reveals one or the other.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Compare](/csharp/compare)

```csharp
public class Compare : TemplatedControl
```

## Remarks

Both contents are laid out at the full size of the control and the second is clipped to what is past the divider, so they line up exactly. `CompareEventArgs.Position` carries the final position.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var compare = new Compare
{
    First = new Image { Source = before },
    Second = new Image { Source = after },
    FirstLabel = "Before",
    SecondLabel = "After",
    Position = 0.5,
};
compare.PositionCommitted += (_, e) => Save(e.Position);
```

## Constructors

| Name | Description |
| --- | --- |
| `Compare()` | Initializes a new instance of the `Compare` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FirstProperty` | `StyledProperty<object?>` | Identifies the `First` property. |
| `SecondProperty` | `StyledProperty<object?>` | Identifies the `Second` property. |
| `FirstLabelProperty` | `StyledProperty<string?>` | Identifies the `FirstLabel` property. |
| `SecondLabelProperty` | `StyledProperty<string?>` | Identifies the `SecondLabel` property. |
| `PositionProperty` | `StyledProperty<double>` | Identifies the `Position` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `ShowHandleProperty` | `StyledProperty<bool>` | Identifies the `ShowHandle` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `KeyboardStepProperty` | `StyledProperty<double>` | Identifies the `KeyboardStep` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `First` | `object?` | Gets or sets what shows on the left, or on the top when vertical. |
| `FirstLabel` | `string?` | Gets or sets the caption for the first side. |
| `IsReadOnly` | `bool` | Gets or sets whether the pointer and keyboard are ignored. |
| `KeyboardStep` | `double` | Gets or sets how far an arrow key moves the divider. The default is `0.05`. |
| `Orientation` | `Orientation` | Gets or sets whether the contents sit side by side or stacked. |
| `Position` | `double` | Gets or sets where the divider sits, from 0 to 1. The default is `0.5`. |
| `Second` | `object?` | Gets or sets what shows on the right, or on the bottom. |
| `SecondLabel` | `string?` | Gets or sets the caption for the second side. |
| `ShowHandle` | `bool` | Gets or sets whether the round grip shows. The default is `true`. |

## Methods

| Name | Description |
| --- | --- |
| `protected virtual OnPositionCommitted(CompareEventArgs)` | Raises PositionCommitted. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `PositionCommitted` | `CompareEventArgs` | Occurs when a drag or key press finishes moving the divider. |

