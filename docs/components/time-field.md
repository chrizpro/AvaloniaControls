# Time Field

## Overview

`TimeField` puts a label, helper text and an error message around a time-of-day picker. It picks a
time and nothing else. To pick a date, or a date and a time together, use
[`DateTimeField`](/components/date-time-field).

## Examples

<Example
  example="time-field"
  poster="/snapshots/fig-time-field-light.png"
  posterDark="/snapshots/fig-time-field-dark.png"
  :height="600"
  caption="Press a field to open its wheels." />

```xml
<kit:TimeField Label="Reminder" SelectedTime="{Binding Reminder}" MinuteIncrement="5" />
<kit:TimeField Label="Departure" SelectedTime="{Binding Departure}" Is24Hour="True" />
```

The picker inside is the framework's `TimePicker`. Its wheels are already sized for a finger and
already handle clock formats. `SelectedTime` is a `TimeSpan?`: it binds two-way and may be null.

`ErrorText` works as it does on [`TextField`](/components/text-field): a non-empty value switches the
field to its error appearance and takes the place of `HelperText`.

`SetTime()` / `ClearTime()` enforce time-of-day restrictions and raise `TimeCommitted`. Picker
confirmations use the same acceptance path. Both preserve their two-way bindings and expose a
protected `OnTimeCommitted` hook.

### Bounds, unavailable values, and read-only

<Example example="time-field"
  poster="/snapshots/fig-time-field-constraints-light.png"
  posterDark="/snapshots/fig-time-field-constraints-dark.png"
  :height="600"
  caption="Try time bounds, clear actions, and read-only." />

```csharp
var time = new TimeField
{
    Label = "Office hours",
    MinTime = TimeSpan.FromHours(9),
    MaxTime = TimeSpan.FromHours(17),
    MinuteIncrement = 15,
    IsClearable = true,
};
time.ExcludedTimes.Add(TimeSpan.FromHours(12));
```

An earlier `MaxTime` than `MinTime` describes an overnight interval. `22:00` through `06:00`, for
example, includes late evening and early morning but excludes noon. `MinuteIncrement` controls
the wheel's choices; it does not round or reject externally supplied time values.

`IsReadOnly` prevents editing and clearing while valid application bindings still update the value.
Call `RefreshConstraints()` after changing data captured by an unavailable-time callback.

`UseDigitalList` swaps the wheels for a list of times at a fixed `DigitalIncrement`, which suits
appointment slots. `HideUnavailableTimes` leaves out the slots that cannot be chosen.

## Usage notes

### Not in this version

The wheels are drawn by the application theme — `FluentTheme` in the usual setup — rather than by this
library's tokens, and they open in a popup rather than a sheet on a phone. Wheel mode retains the
framework choices and rejects unavailable values on confirmation with a message.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ClockIdentifier` | `string` | `—` | What the inner picker is told, derived from Is24Hour. |
| `DigitalIncrement` | `TimeSpan` | `00:30:00` | Gap between the times in the list. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches to the error appearance and replaces HelperText. |
| `ExcludedTimes` | `ObservableCollection<TimeSpan>` | empty | Unavailable times of day; collection changes refresh constraints. |
| `HelperText` | `string?` | `null` | Guidance below the picker. |
| `HideUnavailableTimes` | `bool` | `false` | Leaves unavailable times out of the list. |
| `Is24Hour` | `bool` | `false` | Uses a 24-hour clock instead of AM and PM. |
| `IsClearable` | `bool` | `false` | Offers a button to clear the selected time. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing valid model updates. |
| `IsTimeUnavailable` | `Func<TimeSpan, bool>?` | `null` | Returns true for an unavailable time, such as a booked appointment. |
| `Label` | `string?` | `null` | Caption above the picker. |
| `MaxTime` | `TimeSpan?` | `null` | Inclusive latest accepted time. |
| `MinTime` | `TimeSpan?` | `null` | Inclusive earliest accepted time. An earlier maximum makes an overnight interval. |
| `MinuteIncrement` | `int` | `1` | Step between the minutes offered: 5 or 15 for appointments. |
| `SelectedTime` | `TimeSpan?` | `null` | The chosen time of day, or null. Binds two-way. |
| `SupportingText` | `string?` | `—` | The line under the picker: the error if there is one, the helper text otherwise. |
| `UseDigitalList` | `bool` | `false` | Shows a list of times instead of wheels. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearTime()` | `bool` | Clears the selected time. |
| `IsTimeSelectable(TimeSpan time)` | `bool` | Checks bounds, overnight ranges and exclusions. |
| `RefreshConstraints()` | `void` | Rechecks selection after external rule data changes. |
| `SetTime(TimeSpan? time)` | `bool` | Sets an available time of day inside the configured interval. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `TimeCommitted` | `EventArgs` | Raised after an imperative time request commits. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|TimeField`. Entries written as `TimeField:state` are selector forms: append the pseudo-class to the type selector, such as `kit|TimeField:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `TimeField` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitTouchTargetMin` | Touch Target Min theme metric. |
