# Date and Time Field

## Overview

`DateTimeField` puts a label, helper text and an error message around a date picker, so it sits in a
form like every other field in the library. By default it picks a date. Set `IncludeTime` and it
adds a time picker under the date, so one value carries both. To pick a time of day on its own, use
[`TimeField`](/components/time-field).

## Examples

<Example
  example="date-time-field"
  poster="/snapshots/fig-date-time-field-light.png"
  posterDark="/snapshots/fig-date-time-field-dark.png"
  :height="700"
  caption="Press a field to open its wheels. Turn on Include the time to add a time picker." />

```xml
<!-- A date -->
<kit:DateTimeField Label="Due date" SelectedDate="{Binding Due}" ErrorText="{Binding DueError}" />

<!-- A date and a time -->
<kit:DateTimeField Label="Appointment" IncludeTime="True" MinuteIncrement="15"
                   SelectedDate="{Binding Appointment}" />
```

The pickers inside are the framework's `DatePicker`, `CalendarDatePicker` and `TimePicker`. Their
wheels are already sized for a finger and already handle calendars, month lengths and clock formats,
which is a great deal not to reimplement. `SelectedDate` binds two-way and may be null.

### Adding the time

With `IncludeTime`, `SelectedDate` holds the time of day as well as the date. Picking a new date keeps
the time you already chose, and picking a new time keeps the date. A time chosen before any date
lands on `ReferenceValue`, or on today if that is not set. `Is24Hour` and `MinuteIncrement` shape
the time picker, and in text entry the default format gains the short time pattern.

`MinDate` and `MaxDate` compare calendar dates only. To limit the time of day, or to pick a time with
no date, use [`TimeField`](/components/time-field).

`ErrorText` works as it does on [`TextField`](/components/text-field): a non-empty value switches the
field to its error appearance and takes the place of `HelperText`.

`SetDate()` / `ClearDate()` enforce all date restrictions and raise `DateCommitted`. Picker
confirmations use the same acceptance path. Both preserve their two-way bindings and expose a
protected `OnDateCommitted` hook.

### Bounds, unavailable values, and read-only

<Example example="date-time-field"
  poster="/snapshots/fig-date-time-field-constraints-light.png"
  posterDark="/snapshots/fig-date-time-field-constraints-dark.png"
  :height="700"
  caption="Try date bounds, weekend exclusions, clear actions, and read-only." />

```csharp
var date = new DateTimeField
{
    Label = "Appointment",
    UseCalendar = true,
    IncludeTime = true,
    MinDate = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
    MaxDate = new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero),
    IsDateUnavailable = day => day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
    IsClearable = true,
};
date.ExcludedDates.Add(new DateTimeOffset(2026, 11, 26, 0, 0, 0, TimeSpan.Zero));
```

`IsReadOnly` prevents editing and clearing while valid application bindings still update the value.
`MinDate` / `MaxDate` compare calendar dates, independently of time and offset. `MinYear` / `MaxYear`
continue to constrain the offered years. Changing a bound or an exclusion clears an unavailable
selection. Call `RefreshConstraints()` after changing data captured by an exclusion callback.

`UseCalendar=true` offers disabled dates, a `Placeholder`, `FirstDayOfWeek`, and an optional
.NET `DateFormat`, such as `yyyy-MM-dd`. Calendar selection returns midnight UTC unless
`IncludeTime` is on; the field is a calendar-date editor, not a time zone conversion service.

## Usage notes

### Not in this version

The wheels are drawn by the application theme — `FluentTheme` in the usual setup — rather than by this
library's tokens, and they open in a popup rather than a sheet on a phone. Calendar mode also uses the
application theme. Unavailable calendar days are disabled. Wheel mode retains the framework choices and
rejects unavailable values on confirmation with a message. Bounds, exclusion rules, and read-only
apply to both presentations.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `DateFormat` | `string?` | `null` | Custom .NET date format, or null for the culture's short format (plus its short time when `IncludeTime` is on). |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches to the error appearance and replaces HelperText. |
| `ExcludedDates` | `ObservableCollection<DateTimeOffset>` | empty | Unavailable calendar dates; collection changes refresh constraints. |
| `FirstDayOfWeek` | `DayOfWeek` | `Sunday` | First weekday in calendar mode. |
| `HelperText` | `string?` | `null` | Guidance below the picker. |
| `IncludeTime` | `bool` | `false` | Adds a time picker under the date, so `SelectedDate` carries the time of day too. |
| `Is24Hour` | `bool` | `false` | Uses a 24-hour clock for the time picker instead of AM and PM. |
| `IsClearable` | `bool` | `false` | Offers a button to clear the selected date. |
| `IsDateUnavailable` | `Func<DateTimeOffset, bool>?` | `null` | Returns true for a date that cannot be selected, such as a weekend. Call RefreshConstraints after external rule data changes. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | `null` | Caption above the picker. |
| `MaxDate` | `DateTimeOffset?` | `null` | Inclusive latest date. Only the local calendar date is compared. |
| `MaxYear` | `DateTimeOffset` | `12/31/2100 00:00:00 +00:00` | The range of years offered. |
| `MinDate` | `DateTimeOffset?` | `null` | Inclusive earliest date. Only the local calendar date is compared. |
| `MinuteIncrement` | `int` | `1` | Step between the minutes offered by the time picker. |
| `MinYear` | `DateTimeOffset` | `01/01/1900 00:00:00 +00:00` | The range of years offered. |
| `Placeholder` | `string?` | `Choose a date` | Empty calendar field prompt. |
| `SelectedDate` | `DateTimeOffset?` | `null` | The chosen date, with its time of day when `IncludeTime` is on. Binds two-way. |
| `SupportingText` | `string?` | `—` | The line under the picker: the error if there is one, the helper text otherwise. |
| `UseCalendar` | `bool` | `false` | Shows a calendar with unavailable days disabled. False preserves the wheel picker. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearDate()` | `bool` | Clears the selected date. |
| `IsDateSelectable(DateTimeOffset date)` | `bool` | Checks all bounds and exclusions. |
| `RefreshConstraints()` | `void` | Rechecks selection and unavailable calendar days. |
| `SetDate(DateTimeOffset? date)` | `bool` | Sets a date that satisfies all bounds and exclusions. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DateCommitted` | `EventArgs` | Raised after an imperative date request commits. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|DateandTimeField`. Entries written as `DateandTimeField:state` are selector forms: append the pseudo-class to the type selector, such as `kit|DateandTimeField:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `DateTimeField` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitTouchTargetMin` | Touch Target Min theme metric. |
