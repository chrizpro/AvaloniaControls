# TimelineMode Enum

What a `Timeline` shows.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [TimelineMode](/csharp/timeline-mode)

```csharp
public enum TimelineMode
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Timeline { Mode = TimelineMode.Events };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Events` | 0 | Things that happened, in order: a history with times, dots and details. The default. |
| `Stepper` | 1 | Steps toward a goal: numbered markers, a current step, and the steps before it marked done. |

## Used by

- [`Timeline.Mode`](/csharp/timeline)
