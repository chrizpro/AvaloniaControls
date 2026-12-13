# ChipVariant Enum

The surface treatment of a chip.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ChipVariant](/csharp/chip-variant)

```csharp
public enum ChipVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Chip { Variant = ChipVariant.Outlined };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Outlined` | 0 | A transparent surface with an outline. |
| `Filled` | 1 | A solid neutral surface. |
| `Tonal` | 2 | A soft primary tint, with the text in the primary color. |
| `Solid` | 3 | A solid primary fill. The strongest chip. |

## Used by

- [`Chip.Variant`](/csharp/chip)
