# PickListMovedEventArgs Class

Carries what a `PickList` moved.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [PickListMovedEventArgs](/csharp/pick-list-moved-event-args)

```csharp
public sealed class PickListMovedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new PickList();
control.Moved += (sender, e) =>
{
    // e is a PickListMovedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Direction` | `PickListDirection` | Where they went. |
| `Items` | `IReadOnlyList<object>` | The items that moved. |


## Used by

- [`PickList.Moved`](/csharp/pick-list)
