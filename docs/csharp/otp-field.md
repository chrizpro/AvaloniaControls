# OtpField Class

A one-time code or PIN entered into a row of single-character boxes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [OtpField](/csharp/otp-field)

```csharp
public class OtpField : TextBox
```

## Remarks

Derives from TextBox and keeps a real, invisible text presenter, so the soft keyboard and paste are the platform's. The boxes are a drawing of Text, not separate fields with focus hopping between them.

## Constructors

| Name | Description |
| --- | --- |
| `OtpField()` | Initializes a new instance of the `OtpField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LengthProperty` | `StyledProperty<int>` | Identifies the `Length` property. |
| `IsMaskedProperty` | `StyledProperty<bool>` | Identifies the `IsMasked` property. |
| `DigitsOnlyProperty` | `StyledProperty<bool>` | Identifies the `DigitsOnly` property. |
| `HasErrorProperty` | `StyledProperty<bool>` | Identifies the `HasError` property. |
| `CellsProperty` | `DirectProperty<OtpField, IReadOnlyList<OtpCell>>` | Identifies the `Cells` property. |
| `AutoSubmitProperty` | `StyledProperty<bool>` | Identifies the AutoSubmit property. |
| `BlurOnCompleteProperty` | `StyledProperty<bool>` | Identifies the BlurOnComplete property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoSubmit` | `bool` | Submits a completed code while the field has focus. Restoring a value without focus does not submit. |
| `BlurOnComplete` | `bool` | Removes focus after completion, letting the platform dismiss its input keyboard. |
| `Cells` | `IReadOnlyList<OtpCell>` | Gets the boxes, as the template draws them. |
| `DigitsOnly` | `bool` | Accepts digits alone, and asks the platform for its numeric keyboard. The default is `true`. |
| `HasError` | `bool` | Switches the boxes to their error appearance, for a code that was rejected. |
| `IsComplete` | `bool` | Gets whether every box is filled. |
| `IsMasked` | `bool` | Shows a dot in place of each character. |
| `Length` | `int` | Gets or sets how many characters the code has. The default is `6`. |

## Methods

| Name | Description |
| --- | --- |
| `ClearCode(bool)` | Clears the code and, optionally, its error state without replacing bindings. |
| `protected virtual OnCompleted()` | Raises Completed. |
| `protected virtual OnSubmitted()` | Raises Submitted. |
| `SetCode(string?)` | Sets a pasted or restored code through the same sanitization path as user input. |
| `TrySubmit()` | Submits the current code when complete. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | Occurs when the last box is filled. |
| `Submitted` | `EventArgs` | Occurs when TrySubmit accepts a complete code. |

## Inherited members

From [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox): see the documentation for the members it declares.

## See also

- [OtpField component](/components/otp-field)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
