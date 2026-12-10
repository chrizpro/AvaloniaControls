# DialogOpeningEventArgs Class

Cancelable arguments for a dialog opening.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs?view=net-9.0) → [DialogOpeningEventArgs](/csharp/dialog-opening-event-args)

```csharp
public sealed class DialogOpeningEventArgs : CancelEventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog();
control.Opening += (sender, e) =>
{
    // e is a DialogOpeningEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | `DialogCloseReason` | Why the close was requested. |


## Used by

- [`Dialog.Opening`](/csharp/dialog)
