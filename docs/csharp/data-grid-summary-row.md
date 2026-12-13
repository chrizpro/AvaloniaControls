# DataGridSummaryRow Class

A summary row declaration. Calculations use column aggregates unless overridden.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridSummaryRow](/csharp/data-grid-summary-row)

```csharp
public sealed class DataGridSummaryRow : AvaloniaObject
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Header` | `string?` | A caption displayed above the aligned aggregate cells. |
| `Scope` | `DataGridSummaryScope` | FilteredRows, CurrentPage, or SelectedRows. |
| `ValueSelector` | `Func<DataGridColumn, IReadOnlyList<object>, object?>?` | Optional override for every column; null uses each column's aggregate. |


## Used by

- [`DataGridColumn.SummaryRows`](/csharp/data-grid-column)
- [`DataGrid.SummaryRows`](/csharp/data-grid)
