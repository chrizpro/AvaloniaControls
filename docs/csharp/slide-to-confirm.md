# SlideToConfirm Class

A pill-shaped track with a circle you drag from the left to the right, and hold at the far end, before the action happens.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [SlideToConfirm](/csharp/slide-to-confirm)

```csharp
public class SlideToConfirm : ContentControl
```

## Remarks

For actions that are hard to undo and easy to trigger by accident on a touch screen. A tap does nothing, a half-finished drag springs back, and `Confirmed` fires only after the circle has been held at the end for `HoldDuration`. Enter or Space confirms from the keyboard.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var slider = new SlideToConfirm
{
    Content = "Slide to pay",
    ConfirmedContent = "Paid",
    HoldDuration = TimeSpan.FromMilliseconds(600),
};
slider.Confirmed += (_, _) => Pay();
```

## Constructors

| Name | Description |
| --- | --- |
| `SlideToConfirm()` | Initializes a new instance of the `SlideToConfirm` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ConfirmedContentProperty` | `StyledProperty<object?>` | Identifies the `ConfirmedContent` property. |
| `HoldDurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `HoldDuration` property. |
| `IsConfirmedProperty` | `StyledProperty<bool>` | Identifies the `IsConfirmed` property. |
| `AutoResetProperty` | `StyledProperty<bool>` | Identifies the `AutoReset` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `CommandParameterProperty` | `StyledProperty<object?>` | Identifies the `CommandParameter` property. |
| `ProgressProperty` | `DirectProperty<SlideToConfirm, double>` | Identifies the `Progress` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoReset` | `bool` | Slides back to the start shortly after confirming. |
| `Command` | `ICommand?` | Executed when the action is confirmed. |
| `CommandParameter` | `object?` | Passed to `Command`. |
| `ConfirmedContent` | `object?` | What the track says once confirmed. |
| `HoldDuration` | `TimeSpan` | How long the circle must be held at the far end before the action fires. The default is 600 milliseconds. |
| `IsConfirmed` | `bool` | True once confirmed. Binds two-way. |
| `IsReadOnly` | `bool` | Prevents dragging and keyboard confirmation. |
| `Progress` | `double` | How far the circle is along the track, from 0 to 1. |
| `Size` | `ControlSize` | Height of the track and size of the circle. |

## Methods

| Name | Description |
| --- | --- |
| `Confirm()` | Confirms as if the circle had been dragged to the end and held. |
| `protected virtual OnConfirmed()` | Raises `Confirmed`. |
| `Reset()` | Slides the circle back to the start and clears `IsConfirmed`. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Confirmed` | `EventArgs` | Occurs once the action is confirmed. |
| `ResetCompleted` | `EventArgs` | Occurs when the circle has slid back to the start. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [SlideToConfirm component](/components/slide-to-confirm)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
