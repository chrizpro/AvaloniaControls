# SkeletonVariant Enum

Shape of a skeleton placeholder.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [SkeletonVariant](/csharp/skeleton-variant)

```csharp
public enum SkeletonVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Skeleton { Variant = SkeletonVariant.Rounded };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Rounded` | 0 | A rectangle with theme-rounded corners. |
| `Rectangular` | 1 | A rectangle with square corners. |
| `Circular` | 2 | An ellipse; use equal width and height for a circle. |

## Used by

- [`Skeleton.Variant`](/csharp/skeleton)
