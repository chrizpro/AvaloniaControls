# CardMediaPlacement Enum

Where a `Card`'s media sits relative to its body.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [CardMediaPlacement](/csharp/card-media-placement)

```csharp
public enum CardMediaPlacement
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Card { MediaPlacement = CardMediaPlacement.Top };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Top` | 0 | Above the header, bleeding to the card's edges. |
| `Left` | 1 | To the left of the body, for list-style cards. |
| `Right` | 2 | To the right of the body. |
| `Bottom` | 3 | Below the body, above the footer. |

## Used by

- [`Card.MediaPlacement`](/csharp/card)
