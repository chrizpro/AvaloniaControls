# Appearance Enum

How strongly a control is colored, independent of which color it is.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [Appearance](/csharp/appearance)

```csharp
public enum Appearance
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new CheckBox { Appearance = Appearance.Subtle };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Solid` | 0 | A solid primary fill. The default, and the strongest. |
| `Subtle` | 1 | A soft primary tint, with the mark in the primary text color. |
| `Outline` | 2 | A neutral surface with only the border and the mark in the primary color. |

## Used by

- [`CheckBox.Appearance`](/csharp/check-box)
- [`RadioButton.Appearance`](/csharp/radio-button)
- [`Alert.Appearance`](/csharp/alert)
- [`Badge.Appearance`](/csharp/badge)
