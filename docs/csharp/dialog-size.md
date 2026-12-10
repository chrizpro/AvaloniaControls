# DialogSize Enum

How wide a `Dialog` can be.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DialogSize](/csharp/dialog-size)

```csharp
public enum DialogSize
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog { Size = DialogSize.Large };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Small` | 0 | 360 pixels. A short question. |
| `Medium` | 1 | 480 pixels. The default. |
| `Large` | 2 | 680 pixels. A form. |
| `ExtraLarge` | 3 | 880 pixels. A table or a preview. |
| `Full` | 4 | The whole screen, with square corners. |

## Used by

- [`Dialog.Size`](/csharp/dialog)
