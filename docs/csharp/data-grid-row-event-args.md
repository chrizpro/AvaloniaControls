# DataGridRowEventArgs Class

Carries the row an event on a `DataGrid` is about.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [DataGridRowEventArgs](/csharp/data-grid-row-event-args)

```csharp
public sealed class DataGridRowEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid();
control.RowActivated += (sender, e) =>
{
    // e is a DataGridRowEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | `object` | The item behind the row. |


## Used by

- [`DataGrid.RowActivated`](/csharp/data-grid)
