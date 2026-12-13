# DataGridEditContext Class

A single-cell draft. Editor templates bind Value rather than mutate the row.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridEditContext](/csharp/data-grid-edit-context)

```csharp
public sealed class DataGridEditContext : AvaloniaObject
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | `DataGridColumn` | The edited column. |
| `ErrorText` | `string?` | Validation message on a rejected commit. |
| `Item` | `object` | The row item. |
| `OriginalValue` | `object?` | The value before editing. |
| `Value` | `object?` | Staged value; changing it never calls the column setter. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Cancel()` | `bool` | Cancels this context if it is still active. |
| `Commit()` | `bool` | Commits this context if it is still active. |


## Used by

- [`DataGrid.SaveEditAsync`](/csharp/data-grid)
- [`DataGridCellEditEventArgs.Context`](/csharp/data-grid-cell-edit-event-args)
