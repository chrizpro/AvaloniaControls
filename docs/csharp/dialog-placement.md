# DialogPlacement Enum

Where a `Dialog` sits on its scrim.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DialogPlacement](/csharp/dialog-placement)

```csharp
public enum DialogPlacement
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog { Placement = DialogPlacement.Top };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Center` | 0 | In the middle. The default. |
| `Top` | 1 | Against the top edge, as a command palette or a search sits. |
| `Bottom` | 2 | Against the bottom edge. |

## Used by

- [`Dialog.Placement`](/csharp/dialog)
