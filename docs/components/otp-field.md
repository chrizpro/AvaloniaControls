# OTP Field

## Overview

`OtpField` takes a one-time code or a PIN into a row of single-character boxes.

## Examples

<Example
  example="otp-field"
  poster="/snapshots/fig-otp-field-light.png"
  posterDark="/snapshots/fig-otp-field-dark.png"
  :height="600"
  caption="Type, paste a code with spaces in it, or turn masking on." />

```xml
<kit:OtpField Length="6" Text="{Binding Code}" Completed="OnCodeCompleted" />
```

The boxes are a drawing of `Text`, not six separate fields with focus hopping between them.
`OtpField` derives from `TextBox` and keeps a real, invisible text presenter, which is what makes the
things that matter on a phone work: the field asks for the numeric soft keyboard, and a pasted code
lands in every box at once.

What is typed or pasted is cleaned before it is kept. With `DigitsOnly`, anything that is not a digit
is dropped, so `123 456` and `123-456` both fill six boxes; whatever is left is cut to `Length`.
`Completed` is raised when the last box fills — the moment to verify, without a submit button.

Set `HasError` when a code is rejected. Clearing `Text` and leaving focus in the field lets the user
try again straight away.

For intent-driven flows, `SetCode()` routes restored or pasted input through the same sanitizer,
`ClearCode()` optionally clears the error state, and `TrySubmit()` succeeds only for a complete
code. Override `OnCompleted` or `OnSubmitted` for reusable verification behavior.

### Field variants

`Variant` styles each digit box as `Outlined`, the default, `Filled`, or `Flushed`, which draws only a line under each digit.

```xml
<kit:OtpField Length="6" Variant="Flushed" />
```

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoSubmit` | `bool` | `false` | Submits a completed code while the field has focus. Restoring a value without focus does not submit. |
| `BlurOnComplete` | `bool` | `false` | Removes focus after completion, letting the platform dismiss its input keyboard. |
| `Cells` | `IReadOnlyList<`[`OtpCell`](/csharp/otp-cell)`>` | `—` | The boxes as the template draws them. |
| `DigitsOnly` | `bool` | `true` | Accepts digits alone, and asks for the numeric keyboard. |
| `HasError` | `bool` | `false` | Switches the boxes to their error appearance. |
| `IsComplete` | `bool` | `—` | Whether every box is filled. |
| `IsMasked` | `bool` | `false` | Shows a dot in place of each character. |
| `Length` | `int` | `6` | How many boxes, from 1 to 12. |
| `Text` | `string?` | `null` | The code. Inherited from TextBox; binds two-way. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | The surface of each digit box. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearCode(bool clearError = true)` | `void` | Clears the code and optionally HasError without replacing bindings. |
| `SetCode(string? code)` | `void` | Sets a code through normal sanitization. |
| `TrySubmit()` | `bool` | Raises Submitted only when every box is filled. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | The last box was filled. |
| `Submitted` | `EventArgs` | TrySubmit accepted a complete code. |
| `TextChanged` | `TextChangedEventArgs` | Inherited from TextBox. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|OTPField`. Entries written as `OTPField:state` are selector forms: append the pseudo-class to the type selector, such as `kit|OTPField:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:field-outlined`, `:field-filled`, `:field-flushed` | Pseudo-classes set from `Variant`. |
| `OtpField` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitFontSizeXl` | Font Size Xl theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `OtpField:complete` | State selector maintained by the control; use it in styles to customize that state. |
| `OtpField:error` | State selector maintained by the control; use it in styles to customize that state. |
