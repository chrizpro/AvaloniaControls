# DataGridSummaryContext Class

A calculated summary exposed to footer templates.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [DataGridSummaryContext](/csharp/data-grid-summary-context)

```csharp
public sealed class DataGridSummaryContext
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Header` | `string?` | The summary caption. |
| `Items` | `IReadOnlyList<object>` | The data rows included in this calculation. |
| `Values` | `IReadOnlyDictionary<DataGridColumn, object?>` | Results keyed by actual column instances, including hidden columns. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `GetValue()` | `object?` | The result for a column, or null when it has no result. |


## Used by

- [`DataGridRowGroup.Summary`](/csharp/data-grid-row-group)
- [`DataGridColumn.Summaries`](/csharp/data-grid-column)
- [`DataGrid.Summaries`](/csharp/data-grid)
