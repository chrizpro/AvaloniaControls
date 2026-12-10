# CardActionsAlignment Enum

Horizontal arrangement of a `Card`'s action strip.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [CardActionsAlignment](/csharp/card-actions-alignment)

```csharp
public enum CardActionsAlignment
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Card { ActionsAlignment = CardActionsAlignment.Start };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Start` | 0 | Packed to the leading edge. |
| `Center` | 1 | Centered. |
| `End` | 2 | Packed to the trailing edge. The default, matching platform dialog convention. |
| `Stretch` | 3 | Stretched to fill the available width. |

## Used by

- [`Card.ActionsAlignment`](/csharp/card)
