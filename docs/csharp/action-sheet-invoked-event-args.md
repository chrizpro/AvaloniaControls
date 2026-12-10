# ActionSheetInvokedEventArgs Class

Arguments raised when an action-sheet item is invoked.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [ActionSheetInvokedEventArgs](/csharp/action-sheet-invoked-event-args)

```csharp
public sealed class ActionSheetInvokedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new ActionSheet();
control.ActionInvoked += (sender, e) =>
{
    // e is a ActionSheetInvokedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | `ActionSheetItem` | The invoked item. |


## Used by

- [`ActionSheet.ActionInvoked`](/csharp/action-sheet)
