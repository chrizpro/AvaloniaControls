# CalendarMarker Class

A small mark under a day of a `Calendar`: an appointment, a deadline, a day with something on it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CalendarMarker](/csharp/calendar-marker)

```csharp
public sealed class CalendarMarker
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brush` | `IBrush?` | The color of the dot. Unset, it uses the primary color. |
| `Date` | `DateTimeOffset` | The day the marker belongs to. Only the date counts, not the time. |
| `Label` | `string?` | What is on that day, such as "Dentist". Read by screen readers. |


## Used by

- [`CalendarMarker.brush`](/csharp/calendar-marker)
- [`Calendar.Markers`](/csharp/calendar)
