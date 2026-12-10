# RangeValueCommittedEventArgs Class

Arguments raised after an imperative range value commits.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [RangeValueCommittedEventArgs](/csharp/range-value-committed-event-args)

```csharp
public sealed class RangeValueCommittedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dial();
control.ValueCommitted += (sender, e) =>
{
    // e is a RangeValueCommittedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `PreviousValue` | `double` | The previous value. |
| `Source` | `InputChangeSource` | Origin of the accepted edit. |
| `Value` | `double` | The committed value. |


## Used by

- [`Dial.ValueCommitted`](/csharp/dial)
- [`Slider.ValueCommitted`](/csharp/slider)
- [`Slider.PreviewChanged`](/csharp/slider)
