# DropdownSelectionEventArgs Class

Carries a committed dropdown selection.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [DropdownSelectionEventArgs](/csharp/dropdown-selection-event-args)

```csharp
public sealed class DropdownSelectionEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dropdown();
control.SelectionCommitted += (sender, e) =>
{
    // e is a DropdownSelectionEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | `object?` | The item that was committed, or null when selection was cleared. |
| `PreviousItem` | `object?` | The item selected before the change. |


## Used by

- [`Dropdown.SelectionCommitted`](/csharp/dropdown)
