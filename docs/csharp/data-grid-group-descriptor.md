# DataGridGroupDescriptor Class

A level of row grouping. Keys use value equality, including a null key.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridGroupDescriptor](/csharp/data-grid-group-descriptor)

```csharp
public sealed class DataGridGroupDescriptor : AvaloniaObject
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Comparer` | `IComparer?` | Orders group keys, independently of equality; null uses the column default comparer. |
| `Header` | `string?` | Prefix such as Status or Region. |
| `KeySelector` | `Func<object, object?>?` | Returns a stable key for a row. Null disables this descriptor. |
| `SortDirection` | `DataGridSortDirection` | None preserves first occurrence in the sorted data; ascending/descending orders group keys. |


## Used by

- [`DataGridColumn.GroupDescriptions`](/csharp/data-grid-column)
- [`DataGrid.GroupDescriptions`](/csharp/data-grid)
