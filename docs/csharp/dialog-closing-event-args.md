# DialogClosingEventArgs Class

Cancelable arguments for a dialog closing.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs?view=net-9.0) → [DialogClosingEventArgs](/csharp/dialog-closing-event-args)

```csharp
public sealed class DialogClosingEventArgs : CancelEventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog();
control.Closing += (sender, e) =>
{
    // e is a DialogClosingEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | `DialogCloseReason` | Why the close was requested. |


## Used by

- [`Dialog.Closing`](/csharp/dialog)
