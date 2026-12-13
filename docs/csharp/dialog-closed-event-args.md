# DialogClosedEventArgs Class

Arguments raised after a dialog closes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [DialogClosedEventArgs](/csharp/dialog-closed-event-args)

```csharp
public sealed class DialogClosedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog();
control.Closed += (sender, e) =>
{
    // e is a DialogClosedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | `DialogCloseReason` | Why the dialog closed. |


## Used by

- [`Dialog.Closed`](/csharp/dialog)
