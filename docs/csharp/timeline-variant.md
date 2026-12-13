# TimelineVariant Enum

Color of a `TimelineItem`'s marker.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [TimelineVariant](/csharp/timeline-variant)

```csharp
public enum TimelineVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new TimelineItem { Variant = TimelineVariant.Primary };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Primary` | 0 | The primary color. The default. |
| `Neutral` | 1 | A quiet outline, for routine entries. |
| `Success` | 2 | Something finished or passed. |
| `Warning` | 3 | Something that needs attention. |
| `Danger` | 4 | Something that failed. |

## Used by

- [`TimelineItem.Variant`](/csharp/timeline-item)
