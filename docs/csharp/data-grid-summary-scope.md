# DataGridSummaryScope Enum

The rows included in a table summary.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DataGridSummaryScope](/csharp/data-grid-summary-scope)

```csharp
public enum DataGridSummaryScope
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridSummaryRow { Scope = DataGridSummaryScope.FilteredRows };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `FilteredRows` | 0 | All rows remaining after filtering, before paging. |
| `CurrentPage` | 1 | Only the current page. |
| `SelectedRows` | 2 | The selected data rows on the current page. |

## Used by

- [`DataGridSummaryRow.Scope`](/csharp/data-grid-summary-row)
