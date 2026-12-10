# CompareEventArgs Class

Carries where the divider of a `Compare` came to rest.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [CompareEventArgs](/csharp/compare-event-args)

```csharp
public sealed class CompareEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Compare();
control.PositionCommitted += (sender, e) =>
{
    // e is a CompareEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Position` | `double` | The position, from 0 to 1. |


## Used by

- [`Compare.PositionCommitted`](/csharp/compare)
