# SheetClosedEventArgs Class

Arguments raised after a sheet closes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [SheetClosedEventArgs](/csharp/sheet-closed-event-args)

```csharp
public sealed class SheetClosedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sheet();
control.ClosedDetailed += (sender, e) =>
{
    // e is a SheetClosedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | `SheetCloseReason` | Why the sheet closed. |


## Used by

- [`Sheet.ClosedDetailed`](/csharp/sheet)
