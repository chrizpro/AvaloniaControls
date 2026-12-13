# ToastEventArgs Class

Arguments for toast host lifecycle events.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [ToastEventArgs](/csharp/toast-event-args)

```csharp
public class ToastEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new ToastHost();
control.ToastQueued += (sender, e) =>
{
    // e is a ToastEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Toast` | `ToastItem` | The affected toast. |


## Used by

- [`ToastHost.ToastQueued`](/csharp/toast-host)
- [`ToastHost.ToastPresented`](/csharp/toast-host)
