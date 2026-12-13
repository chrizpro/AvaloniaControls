# ToastDismissedEventArgs Class

Arguments raised after a toast is dismissed.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ToastEventArgs](/csharp/toast-event-args) → [ToastDismissedEventArgs](/csharp/toast-dismissed-event-args)

```csharp
public sealed class ToastDismissedEventArgs : ToastEventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new ToastHost();
control.ToastDismissed += (sender, e) =>
{
    // e is a ToastDismissedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | `ToastDismissReason` | Why the toast was removed. |


## Used by

- [`ToastHost.ToastDismissed`](/csharp/toast-host)
