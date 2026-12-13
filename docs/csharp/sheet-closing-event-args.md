# SheetClosingEventArgs Class

Cancelable arguments for sheet closing.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs?view=net-9.0) → [SheetClosingEventArgs](/csharp/sheet-closing-event-args)

```csharp
public sealed class SheetClosingEventArgs : CancelEventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sheet();
control.Closing += (sender, e) =>
{
    // e is a SheetClosingEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | `SheetCloseReason` | Why closing was requested. |


## Used by

- [`Sheet.Closing`](/csharp/sheet)
