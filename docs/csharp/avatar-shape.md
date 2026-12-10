# AvatarShape Enum

Outline shape of an `Avatar`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [AvatarShape](/csharp/avatar-shape)

```csharp
public enum AvatarShape
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Avatar { Shape = AvatarShape.Circle };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Circle` | 0 | A circular avatar. |
| `Square` | 1 | A rounded-square avatar. |

## Used by

- [`Avatar.Shape`](/csharp/avatar)
