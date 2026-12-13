# TimeField Class

A labeled time picker: hour and minute wheels behind a field.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field) → [TimeField](/csharp/time-field)

```csharp
public class TimeField : PickerField
```

## Constructors

| Name | Description |
| --- | --- |
| `TimeField()` | Initializes a new instance of the `TimeField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SelectedTimeProperty` | `StyledProperty<TimeSpan?>` | Identifies the `SelectedTime` property. |
| `MinuteIncrementProperty` | `StyledProperty<int>` | Identifies the `MinuteIncrement` property. |
| `Is24HourProperty` | `StyledProperty<bool>` | Identifies the `Is24Hour` property. |
| `ClockIdentifierProperty` | `DirectProperty<TimeField, string>` | Identifies the `ClockIdentifier` property. |
| `MinTimeProperty` | `StyledProperty<TimeSpan?>` | Identifies the MinTime property. |
| `MaxTimeProperty` | `StyledProperty<TimeSpan?>` | Identifies the MaxTime property. |
| `IsTimeUnavailableProperty` | `StyledProperty<Func<TimeSpan, bool>?>` | Identifies the IsTimeUnavailable property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the IsClearable property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ClockIdentifier` | `string` | Gets what the inner picker is told, derived from Is24Hour. |
| `ExcludedTimes` | `ObservableCollection<TimeSpan>` | Times unavailable for selection. Changes refresh constraints automatically. |
| `Is24Hour` | `bool` | Uses a 24-hour clock instead of AM and PM. |
| `IsClearable` | `bool` | Offers a button to clear the selected time. |
| `IsTimeUnavailable` | `Func<TimeSpan, bool>?` | Returns true for an unavailable time, such as a booked appointment. |
| `MaxTime` | `TimeSpan?` | Inclusive latest accepted time. |
| `MinTime` | `TimeSpan?` | Inclusive earliest accepted time. An earlier maximum makes an overnight interval. |
| `MinuteIncrement` | `int` | Gets or sets the step between the minutes offered: 5 or 15 for appointments. The default is `1`. |
| `SelectedTime` | `TimeSpan?` | Gets or sets the chosen time of day, or null. |

## Methods

| Name | Description |
| --- | --- |
| `ClearTime()` | Clears the selected time. |
| `IsTimeSelectable(TimeSpan)` | Checks all time constraints, including overnight bounds. |
| `protected virtual OnTimeCommitted()` | Raises TimeCommitted. |
| `RefreshConstraints()` | Clears a selection made unavailable by changed rule data. |
| `SetTime(TimeSpan?)` | Requests a valid time of day satisfying bounds and exclusions; respects read-only state. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `TimeCommitted` | `EventArgs` | Occurs after an imperative time request commits. |

## Inherited members

From [PickerField](/csharp/picker-field): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
