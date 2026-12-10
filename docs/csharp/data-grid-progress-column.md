# DataGridProgressColumn Class

A DataGrid column that shows each row's number as a Progress: a bar, ring, gauge or row of segments instead of text.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridColumn](/csharp/data-grid-column) → [DataGridProgressColumn](/csharp/data-grid-progress-column)

```csharp
public sealed class DataGridProgressColumn : DataGridColumn
```

## Remarks

It is an ordinary column with a ready-made `CellTemplate`, so sorting, resizing, hiding and pinning work as they do for any other column, and sorting and searching use the number from `Binding`.

## Constructors

| Name | Description |
| --- | --- |
| `DataGridProgressColumn()` | Creates a column that draws each value as a linear progress bar with its percentage. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Diameter` | `double` | Size of a circular or gauge cell. |
| `Maximum` | `double` | The value that counts as full. |
| `Minimum` | `double` | The value that counts as empty. |
| `SegmentCount` | `int` | Number of segments in a segmented cell. |
| `ShowValue` | `bool` | Whether each cell also shows its percentage. |
| `ValueFormat` | `string` | Composite format for the percentage. |
| `Variant` | `ProgressVariant` | Which look to draw in each cell. Linear by default. |

## See also

- [Progress component](/components/progress)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
