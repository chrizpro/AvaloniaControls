# Calendar Class

A month at a glance that stays on the page, for choosing a day, several days or a range, with markers for busy days.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Calendar](/csharp/calendar)

```csharp
public class Calendar : TemplatedControl
```

## Remarks

`CalendarMarker` has `Date`, `Brush` and `Label` properties. `DateSelectionMode` is `Single`, `Multiple`, `Range` or `None`. The enum is named `DateSelectionMode`, not `CalendarSelectionMode`, so it does not clash with the one in `Avalonia.Controls`.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var calendar = new Calendar
{
    SelectionMode = DateSelectionMode.Range,
    Minimum = DateTimeOffset.Now,
    ShowWeekNumbers = true,
};
calendar.Markers.Add(new CalendarMarker(DateTimeOffset.Now.AddDays(3), label: "Dentist"));
calendar.SelectionChanged += (_, _) => Update(calendar.RangeStart, calendar.RangeEnd);
```

## Constructors

| Name | Description |
| --- | --- |
| `Calendar()` | Initializes a new instance of the `Calendar` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SelectionModeProperty` | `StyledProperty<DateSelectionMode>` | Identifies the `SelectionMode` property. |
| `SelectedDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `SelectedDate` property. |
| `RangeStartProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `RangeStart` property. |
| `RangeEndProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `RangeEnd` property. |
| `DisplayDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `DisplayDate` property. |
| `MinimumProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `Minimum` property. |
| `MaximumProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `Maximum` property. |
| `DateFilterProperty` | `StyledProperty<Func<DateTimeOffset, bool>?>` | Identifies the `DateFilter` property. |
| `FirstDayOfWeekProperty` | `StyledProperty<DayOfWeek>` | Identifies the `FirstDayOfWeek` property. |
| `ShowWeekNumbersProperty` | `StyledProperty<bool>` | Identifies the `ShowWeekNumbers` property. |
| `ShowOutsideDaysProperty` | `StyledProperty<bool>` | Identifies the `ShowOutsideDays` property. |
| `ShowTodayButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowTodayButton` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DateFilter` | `Func<DateTimeOffset, bool>?` | Gets or sets a rule for the days that can be chosen. |
| `DisabledDates` | `AvaloniaList<DateTimeOffset>` | Gets the days that cannot be chosen. |
| `DisplayDate` | `DateTimeOffset?` | Gets or sets any date in the month on show. |
| `FirstDayOfWeek` | `DayOfWeek` | Gets or sets the day each week starts on. |
| `IsReadOnly` | `bool` | Gets or sets whether the pointer and keyboard are ignored. |
| `Markers` | `AvaloniaList<CalendarMarker>` | Gets the days that have something on them. |
| `Maximum` | `DateTimeOffset?` | Gets or sets the latest day that can be chosen. |
| `Minimum` | `DateTimeOffset?` | Gets or sets the earliest day that can be chosen. |
| `RangeEnd` | `DateTimeOffset?` | Gets or sets the last day of the range. |
| `RangeStart` | `DateTimeOffset?` | Gets or sets the first day of the range. |
| `SelectedDate` | `DateTimeOffset?` | Gets or sets the chosen day in single mode. |
| `SelectedDates` | `AvaloniaList<DateTimeOffset>` | Gets the chosen days in multiple mode. |
| `SelectionMode` | `DateSelectionMode` | Gets or sets how days are chosen: `Single`, `Multiple`, `Range` or `None`. |
| `ShowOutsideDays` | `bool` | Gets or sets whether days of the neighboring months show. The default is `true`. |
| `ShowTodayButton` | `bool` | Gets or sets whether a Today button shows. |
| `ShowWeekNumbers` | `bool` | Gets or sets whether ISO week numbers show. |
| `Size` | `ControlSize` | Gets or sets the size of the day cells. |

## Methods

| Name | Description |
| --- | --- |
| `ClearSelection()` | Clears the chosen day, days or range. |
| `GoToToday()` | Shows this month and, in single mode, chooses today when it can be chosen. |
| `IsSelectable(DateTimeOffset)` | Returns whether a day can be chosen. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionChanged` | `EventArgs` | Occurs when the chosen day, days or range changes. |

