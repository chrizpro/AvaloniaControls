# OtpCell Record

One box of a `OtpField`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [OtpCell](/csharp/otp-cell)

```csharp
public record OtpCell
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Cells` | `IReadOnlyList<OtpCell>` | The boxes, as the template draws them. |
| `DigitsOnly` | `bool` | Accepts digits alone, and asks the platform for its numeric keyboard. |
| `HasError` | `bool` | Switches the boxes to their error appearance, for a code that was rejected. |
| `IsActive` | `bool` |  |
| `IsComplete` | `bool` | Whether every box is filled. |
| `IsFilled` | `bool` |  |
| `IsMasked` | `bool` | Shows a dot in place of each character. |
| `Length` | `int` | How many characters the code has. |
| `Text` | `string` |  |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearCode()` | `void` | Clears the code and, optionally, its error state without replacing bindings. |
| `SetCode()` | `void` | Sets a pasted or restored code through the same sanitization path as user input. |
| `TrySubmit()` | `bool` | Submits the current code when complete. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Completed` | `EventHandler?` | Raised when the last box is filled. |
| `Submitted` | `EventHandler?` | Raised when `TrySubmit` accepts a complete code. |


## Used by

- [`OtpField.Cells`](/csharp/otp-field)
