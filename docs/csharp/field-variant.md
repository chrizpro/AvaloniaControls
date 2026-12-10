# FieldVariant Enum

Field treatment for a `TextField`, `Dropdown` and the controls built on them.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [FieldVariant](/csharp/field-variant)

```csharp
public enum FieldVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dropdown { Variant = FieldVariant.Outlined };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Outlined` | 0 | Transparent fill with an outline. |
| `Filled` | 1 | Tinted fill with no outline until focused. |
| `Flushed` | 2 | Only a line under the text, flush with the surface: no fill, no side or top outline and no side padding. The line thickens and takes the focus color when the field is focused, and turns red for an error. |

## Used by

- [`Dropdown.Variant`](/csharp/dropdown)
- [`TextField.Variant`](/csharp/text-field)
- [`Autocomplete.Variant`](/components/autocomplete)
- [`OtpField.Variant`](/csharp/otp-field)
