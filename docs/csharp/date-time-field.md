# DateTimeField Class

A labeled date picker, with an optional time of day: wheels or a calendar behind a field.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field) → [DateTimeField](/csharp/date-time-field)

```csharp
public class DateTimeField : PickerField
```

## Remarks

Uses the framework's touch-friendly DatePicker wheels by default. `UseCalendar` offers a calendar with unavailable dates disabled. Both modes enforce bounds and exclusion rules. `IncludeTime` adds a time picker under the date, so `SelectedDate` carries the time of day too. To pick a time with no date, use `TimeField`.

## Constructors

| Name | Description |
| --- | --- |
| `DateTimeField()` | Initializes a new instance of the `DateTimeField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SelectedDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `SelectedDate` property. |
| `MinYearProperty` | `StyledProperty<DateTimeOffset>` | Identifies the `MinYear` property. |
| `MaxYearProperty` | `StyledProperty<DateTimeOffset>` | Identifies the `MaxYear` property. |
| `MinDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the MinDate property. |
| `MaxDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the MaxDate property. |
| `IsDateUnavailableProperty` | `StyledProperty<Func<DateTimeOffset, bool>?>` | Identifies the IsDateUnavailable property. |
| `UseCalendarProperty` | `StyledProperty<bool>` | Identifies the UseCalendar property. |
| `PlaceholderProperty` | `StyledProperty<string?>` | Identifies the Placeholder property. |
| `FirstDayOfWeekProperty` | `StyledProperty<DayOfWeek>` | Identifies the FirstDayOfWeek property. |
| `DateFormatProperty` | `StyledProperty<string?>` | Identifies the DateFormat property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the IsClearable property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DateFormat` | `string?` | Custom .NET date format in calendar mode, or null for the culture's short format. |
| `ExcludedDates` | `ObservableCollection<DateTimeOffset>` | Dates unavailable for selection. Changes refresh constraints automatically. |
| `FirstDayOfWeek` | `DayOfWeek` | First weekday in calendar mode. |
| `IncludeTime` | `bool` | Adds a time picker under the date, so `SelectedDate` carries the time of day too. |
| `Is24Hour` | `bool` | Uses a 24-hour clock for the time picker. |
| `IsClearable` | `bool` | Offers a button to clear the selected date. |
| `IsDateUnavailable` | `Func<DateTimeOffset, bool>?` | Returns true for a date that cannot be selected, such as a weekend. Call RefreshConstraints after external rule data changes. |
| `MaxDate` | `DateTimeOffset?` | Inclusive latest date. Only the local calendar date is compared. |
| `MaxYear` | `DateTimeOffset` | Gets or sets the latest year offered. Defaults to 2100. |
| `MinDate` | `DateTimeOffset?` | Inclusive earliest date. Only the local calendar date is compared. |
| `MinuteIncrement` | `int` | Step between the minutes offered by the time picker. |
| `MinYear` | `DateTimeOffset` | Gets or sets the earliest year offered. Defaults to 1900. |
| `Placeholder` | `string?` | Empty calendar field prompt. |
| `SelectedDate` | `DateTimeOffset?` | Gets or sets the chosen date, or null. |
| `UseCalendar` | `bool` | Shows a calendar with unavailable days disabled. False preserves the wheel picker. |

## Methods

| Name | Description |
| --- | --- |
| `ClearDate()` | Clears the selected date. |
| `IsDateSelectable(DateTimeOffset)` | Checks all date constraints. |
| `protected virtual OnDateCommitted()` | Raises DateCommitted. |
| `RefreshConstraints()` | Refreshes calendar blackout dates and clears a selection made unavailable by changed rule data. |
| `SetDate(DateTimeOffset?)` | Requests a date satisfying year bounds, exact bounds and exclusion rules; respects read-only state. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `DateCommitted` | `EventArgs` | Occurs after an imperative date request commits. |

## Inherited members

From [PickerField](/csharp/picker-field): see the documentation for the members it declares.

## See also

- [DateTimeField component](/components/date-time-field)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
