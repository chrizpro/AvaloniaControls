# ButtonVariant Enum

Visual emphasis of a `Button`, from most to least prominent.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ButtonVariant](/csharp/button-variant)

```csharp
public enum ButtonVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Button { Variant = ButtonVariant.Filled };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Filled` | 0 | Solid primary fill. The single highest-emphasis action on a screen. |
| `Tonal` | 1 | Soft primary tint. Secondary actions that still need to read as primary-colored. |
| `Outlined` | 2 | Transparent fill with an outline. Neutral secondary actions. |
| `Text` | 3 | No fill, no outline. Tertiary or inline actions. |
| `Danger` | 4 | Solid danger fill, for destructive confirmation. |
| `DangerOutlined` | 5 | Outlined in the danger color, for destructive actions that are not the focus. |

## Used by

- [`Button.Variant`](/csharp/button)
- `ButtonGroup.Variant`
- [`SplitButton.Variant`](/csharp/split-button)
