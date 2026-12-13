# BadgeVariant Enum

Color treatment of a `Badge`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [BadgeVariant](/csharp/badge-variant)

```csharp
public enum BadgeVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Badge { Variant = BadgeVariant.Danger };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Danger` | 0 | Solid danger fill: unread counts and errors. The default. |
| `Primary` | 1 | Solid primary fill: new or highlighted items. |
| `Neutral` | 2 | Subtle neutral fill: counts that inform rather than demand attention. |
| `Success` | 3 | Solid success fill: online, complete, passing. |
| `Warning` | 4 | Solid warning fill: pending or degraded. |

## Used by

- [`Badge.Variant`](/csharp/badge)
