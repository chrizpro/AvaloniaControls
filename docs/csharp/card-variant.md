# CardVariant Enum

Surface treatment of a `Card`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [CardVariant](/csharp/card-variant)

```csharp
public enum CardVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Card { Variant = CardVariant.Elevated };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Elevated` | 0 | Raised surface with a drop shadow driven by `Elevation`. |
| `Outlined` | 1 | Flat surface with a border and no shadow. |
| `Filled` | 2 | Tinted surface with neither border nor shadow. |

## Used by

- [`Card.Variant`](/csharp/card)
