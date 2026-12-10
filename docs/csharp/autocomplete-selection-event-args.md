# AutocompleteSelectionEventArgs Class

Value changes caused by selecting or removing a search option.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [AutocompleteSelectionEventArgs](/csharp/autocomplete-selection-event-args)

```csharp
public sealed class AutocompleteSelectionEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Autocomplete();
control.SelectionCommitted += (sender, e) =>
{
    // e is a AutocompleteSelectionEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `PreviousValue` | `object?` | Provides previous value. |
| `Value` | `object?` | Provides value. |


## Used by

- `Autocomplete.SelectionCommitted`
