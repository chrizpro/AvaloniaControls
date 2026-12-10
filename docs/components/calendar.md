# Calendar

## Overview

`Calendar` is a month at a glance that stays on the page. People choose a day, several days or a stretch of days,
and you can mark the days that have something on them. Use it for scheduling, booking and planning screens. For a
single date in a form, [Date and Time Field](/components/date-time-field) opens the same kind of calendar from a
field.

## Examples

<Example example="calendar" poster="/snapshots/fig-calendar-light.png" posterDark="/snapshots/fig-calendar-dark.png" :height="860" caption="Choose a day, switch to a range, and press the month title to jump to another month or year." />

```xml
<kit:Calendar SelectedDate="{Binding Due, Mode=TwoWay}" />
```

`SelectedDate` is two-way. Pressing a day sets it, and setting it from a binding shows that day's month, so a bound
value is never out of sight. If the date you bind carries a time of day, pressing another day keeps that time.

### Choosing days

`SelectionMode` sets how days are chosen.

| Mode | What it does |
| --- | --- |
| `Single` | One day, in `SelectedDate`. The default. |
| `Multiple` | Any number of separate days, in `SelectedDates`. Pressing a chosen day clears it. |
| `Range` | A run of days. Press the first day and then the last, in either order. The range is in `RangeStart` and `RangeEnd`, and a third press starts again. |
| `None` | Days cannot be chosen. The calendar only shows dates and markers. |

```xml
<kit:Calendar SelectionMode="Range"
              RangeStart="{Binding From, Mode=TwoWay}"
              RangeEnd="{Binding To, Mode=TwoWay}" />
```

While the first day of a range is chosen and the last is not, the days under the pointer preview the range.
`SelectionChanged` fires whenever the choice changes, from the person or from code, and `ClearSelection()` empties it.

### Moving around

The previous and next buttons step by a month. Press the title to switch to a grid of months, and press it again
for a grid of years, so a date years away takes a few presses and not a hundred. Pressing a month or a year drops
back down. `DisplayDate` is any date in the month on show, and binds two-way so you can move the calendar from
code. `GoToToday()` shows this month and, in single mode, chooses today. `ShowTodayButton` adds a button that does the same.

### Limits and unavailable days

`Minimum` and `Maximum` set the first and last day that can be chosen. `DisabledDates` lists days that cannot, such
as holidays. For anything else, `DateFilter` is a rule asked once for each shown day: return false and the day is
shown dimmed and cannot be chosen.

```csharp
calendar.Minimum = DateTimeOffset.Now;
calendar.DateFilter = day => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
```

The previous button stops at the month of `Minimum`, and the next button at the month of `Maximum`.

### Markers

`Markers` puts up to three small dots under a day: an appointment, a deadline, a day with something on it.

```csharp
calendar.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 12, 0, 0, 0, TimeSpan.Zero), label: "Dentist"));
calendar.Markers.Add(new CalendarMarker(date, Brushes.Orange));
```

A marker has a `Date`, an optional `Brush` and an optional `Label`. Only the date counts, not the time. The labels are
read by screen readers along with the date.

### Layout

`FirstDayOfWeek` defaults to the current culture's. `ShowWeekNumbers` adds a column of ISO week numbers.
`ShowOutsideDays` shows the dimmed days of the neighboring months that fill the first and last weeks, and hides them
when off. `Size` scales the day cells and their text.

### Keyboard

Focus the calendar and use the **arrow keys** to move by a day or a week, **Home** and **End** to go to the start and end
of the week, **Page Up** and **Page Down** to change the month, and **Shift** with them to change the year. **Enter** or
**Space** chooses the focused day. **Escape** leaves the month and year grids. `IsReadOnly` shows the
dates but ignores the pointer and keyboard.

## Usage notes

Show a calendar when the month itself is useful, as in a booking screen or a planner. When a date is one field among
many, use [Date and Time Field](/components/date-time-field), which keeps the form short. `Calendar` works in whole
days. For a time of day, pair it with [Time Field](/components/time-field).

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `SelectionMode` | [`DateSelectionMode`](/csharp/date-selection-mode) | `Single` | `Single`, `Multiple`, `Range` or `None`. |
| `SelectedDate` | `DateTimeOffset?` | `null` | The chosen day in single mode. Binds two-way. |
| `SelectedDates` | `AvaloniaList<DateTimeOffset>` | empty | The chosen days in multiple mode. |
| `RangeStart` | `DateTimeOffset?` | `null` | The first day of the range. Binds two-way. |
| `RangeEnd` | `DateTimeOffset?` | `null` | The last day of the range. Empty while only the first is chosen. Binds two-way. |
| `DisplayDate` | `DateTimeOffset?` | `null` | Any date in the month on show. Unset shows the chosen day's month, or this month. Binds two-way. |
| `Minimum` | `DateTimeOffset?` | `null` | The earliest day that can be chosen. |
| `Maximum` | `DateTimeOffset?` | `null` | The latest day that can be chosen. |
| `DisabledDates` | `AvaloniaList<DateTimeOffset>` | empty | Days that cannot be chosen. |
| `DateFilter` | `Func<DateTimeOffset, bool>?` | `null` | A rule for the days that can be chosen. Return false for a day that cannot. |
| `Markers` | `AvaloniaList<`[`CalendarMarker`](/csharp/calendar-marker)`>` | empty | Days that have something on them. Each shows up to three dots. |
| `FirstDayOfWeek` | `DayOfWeek` | culture | The day each week starts on. |
| `ShowWeekNumbers` | `bool` | `false` | Adds a column of ISO week numbers. |
| `ShowOutsideDays` | `bool` | `true` | Shows the dimmed days of the neighboring months. |
| `ShowTodayButton` | `bool` | `false` | Adds a Today button below the days. |
| `IsReadOnly` | `bool` | `false` | Ignores the pointer and keyboard. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Size of the day cells and their text. |
| `CalendarMarker.Date` | `DateTimeOffset` | — | The day the marker belongs to. |
| `CalendarMarker.Brush` | `IBrush?` | `null` | The color of the dot. Unset uses the primary color. |
| `CalendarMarker.Label` | `string?` | `null` | What is on that day. Read by screen readers. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearSelection()` | `void` | Clears the chosen day, days or range. |
| `GoToToday()` | `void` | Shows this month and, in single mode, chooses today when it can be chosen. |
| `IsSelectable(DateTimeOffset)` | `bool` | Whether a day is inside the limits, not disabled and allowed by `DateFilter`. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `EventArgs` | Raised when the chosen day, days or range changes, by the person or by code. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Calendar`. Entries written as `Calendar:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Calendar:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Calendar` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushSurface`, `KitBrushOutline` | The calendar surface and its border. |
| `KitBrushPrimary` | The chosen day and the ring around today. |
| `KitBrushPrimarySubtle` | The band behind a range. |
| `KitBrushHover` | A day under the pointer. |
| `KitBrushFocusRing` | The focused day, from the keyboard. |
| `KitBrushForegroundSubtle` | Days of the neighboring months and week numbers. |
| `Calendar:small`, `Calendar:medium`, `Calendar:large` | State selectors maintained by the control; use them in styles to customize a size. |
| `Calendar:readonly` | State selector maintained by the control; use it in styles to customize that state. |
| `Border.cell:selected`, `:today`, `:outside`, `:disabled`, `:in-range`, `:range-start`, `:range-end`, `:focused` | State selectors on each day cell, month cell and year cell. Match them as descendants of the calendar. |
