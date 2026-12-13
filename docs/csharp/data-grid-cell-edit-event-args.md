# DataGridCellEditEventArgs Class

Cell edit event. Starting/committing handlers can cancel the operation.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs?view=net-9.0) → [DataGridCellEditEventArgs](/csharp/data-grid-cell-edit-event-args)

```csharp
public sealed class DataGridCellEditEventArgs : CancelEventArgs
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Context` | `DataGridEditContext` | The row, column, draft, original value, and error feedback. |
