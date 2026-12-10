# ButtonShape Enum

Corner treatment for a `Button`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ButtonShape](/csharp/button-shape)

```csharp
public enum ButtonShape
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Button { Shape = ButtonShape.Rounded };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Rounded` | 0 | Rounded corners from the `KitRadiusMd` token. |
| `Pill` | 1 | Fully rounded ends. |
| `Square` | 2 | Square corners. |

## Used by

- [`Button.Shape`](/csharp/button)
