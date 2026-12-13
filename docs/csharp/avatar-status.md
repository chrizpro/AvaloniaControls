# AvatarStatus Enum

Optional presence indicator on an `Avatar`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [AvatarStatus](/csharp/avatar-status)

```csharp
public enum AvatarStatus
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Avatar { Status = AvatarStatus.None };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No status indicator. |
| `Success` | 1 | Available or successful. |
| `Warning` | 2 | Away or needs attention. |
| `Danger` | 3 | Unavailable or in an error state. |

## Used by

- [`Avatar.Status`](/csharp/avatar)
