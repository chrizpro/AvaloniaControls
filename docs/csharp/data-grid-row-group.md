# DataGridRowGroup Class

A filtered-data row group. Groups span pages; headers repeat on each page.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [DataGridRowGroup](/csharp/data-grid-row-group)

```csharp
public sealed class DataGridRowGroup
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Groups` | `IReadOnlyList<DataGridRowGroup>` | Nested groups. |
| `Header` | `string` | The formatted descriptor/key caption. |
| `Items` | `IReadOnlyList<object>` | All matching group rows before paging, in display order. |
| `Key` | `object?` | The grouping key, possibly null. |
| `Level` | `int` | Zero-based nesting level. |
| `Summary` | `DataGridSummaryContext` | Column aggregates across all matching group rows before paging. |


## Used by

- [`DataGridRowGroup.Groups`](/csharp/data-grid-row-group)
- [`DataGridColumn.RowGroups`](/csharp/data-grid-column)
- [`DataGrid.RowGroups`](/csharp/data-grid)
