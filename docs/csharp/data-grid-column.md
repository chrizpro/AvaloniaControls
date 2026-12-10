# DataGridColumn Class

One column of a `DataGrid`: where a cell's value comes from and how it is shown.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridColumn](/csharp/data-grid-column)

```csharp
public class DataGridColumn : AvaloniaObject
```

## Constructors

| Name | Description |
| --- | --- |
| `DataGridColumn()` | Initializes a new instance of the `DataGridColumn` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `WidthProperty` | `StyledProperty<double>` | Identifies the `Width` property. |
| `FlexProperty` | `StyledProperty<double>` | Identifies the `Flex` property. |
| `MinWidthProperty` | `StyledProperty<double>` | Identifies the `MinWidth` property. |
| `MaxWidthProperty` | `StyledProperty<double>` | Identifies the `MaxWidth` property. |
| `AlignmentProperty` | `StyledProperty<HorizontalAlignment>` | Identifies the `Alignment` property. |
| `FormatProperty` | `StyledProperty<string?>` | Identifies the `Format` property. |
| `CellTemplateProperty` | `StyledProperty<Avalonia.Controls.Templates.IDataTemplate?>` | Identifies the `CellTemplate` property. |
| `IsSortableProperty` | `StyledProperty<bool>` | Identifies the `IsSortable` property. |
| `IsResizableProperty` | `StyledProperty<bool>` | Identifies the `IsResizable` property. |
| `IsSearchableProperty` | `StyledProperty<bool>` | Identifies the `IsSearchable` property. |
| `IsVisibleProperty` | `StyledProperty<bool>` | Identifies the `IsVisible` property. |
| `ActualWidthProperty` | `DirectProperty<double>` | Identifies the `ActualWidth` property. |
| `SortDirectionProperty` | `DirectProperty<DataGridSortDirection>` | Identifies the `SortDirection` property. |
| `FilterTextProperty` | `StyledProperty<string?>` | Identifies the `FilterText` property. |
| `FilterProperty` | `StyledProperty<Func<object?, bool>?>` | Identifies the `Filter` property. |
| `ValueProperty` | `StyledProperty<object?>` | Identifies the `Value` property. |
| `ValueProperty` | `StyledProperty<object?>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActualWidth` | `double` | The width the grid settled on. |
| `Alignment` | `HorizontalAlignment` | Alignment of the header and the cells. Numbers read best on the right. |
| `Binding` | `Avalonia.Data.IBinding?` | The binding, against a row's item, that produces the cell's value. Inside a `DataGrid` it is compiled against the item type of `ItemsSource`. |
| `CellTemplate` | `Avalonia.Controls.Templates.IDataTemplate?` | Builds the cell from the row's item, in place of text. |
| `Column` | `DataGridColumn?` | The column this cell belongs to. |
| `Column` | `DataGridColumn?` | The column this header belongs to. |
| `Comparer` | `IComparer?` | Orders this column's values. Null uses natural ordering, with text compared ignoring case. |
| `Filter` | `Func<object?, bool>?` | Cell-value predicate combined with all other filters. Call grid.Refresh when captured state changes. |
| `FilterText` | `string?` | Case-insensitive substring filter on formatted cells, including hidden columns. |
| `Flex` | `double` | This column's share of the leftover width, relative to the other flexible columns. |
| `Format` | `string?` | How the value becomes text: a format specifier such as `C2` or `d MMM yyyy`, or a composite string such as `{0:N0} units`. |
| `Header` | `object?` | What the header shows. Usually a string. |
| `IsResizable` | `bool` | Whether the column can be resized by dragging its header's edge. |
| `IsSearchable` | `bool` | Whether `FilterText` looks in this column. |
| `IsSortable` | `bool` | Whether pressing the header sorts by this column. |
| `IsVisible` | `bool` | Whether the column is shown. |
| `MaxWidth` | `double` | The widest the column gets. |
| `MinWidth` | `double` | The narrowest the column gets, by layout or by dragging. |
| `SortDirection` | `DataGridSortDirection` | How the grid is sorted by this column. Set through `Sort`. |
| `Value` | `object?` |  |
| `Value` | `object?` | The value the column produced for this cell's row. |
| `ValueSelector` | `Func<object, object?>?` | The code-side alternative to `Binding`. Takes precedence when both are set. |
| `Width` | `double` | A fixed width in pixels. `NaN`, the default, shares leftover room by `Flex`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearFilter()` | `void` | Clears this column's filters while preserving bindings. |
| `FormatValue()` | `string` | Turns a value into the cell's text, through `Format`. |
| `GetCellText()` | `string` | The text this column shows for an item: what quick search looks in. |
| `GetCellValue()` | `object?` | The value this column shows for an item: what sorting compares. |


## Used by

- `ColumnFilterEditor.Column`
- [`DataGrid.Columns`](/csharp/data-grid)
- [`DataGrid.SortColumn`](/csharp/data-grid)
- [`DataGridColumn.Column`](/csharp/data-grid-column)
- [`DataGridCell.Column`](/csharp/data-grid-cell)
- [`DataGridColumnHeader.Column`](/csharp/data-grid-column-header)
- [`DataGridSummaryRow.ValueSelector`](/csharp/data-grid-summary-row)
- [`DataGridSummaryContext.Values`](/csharp/data-grid-summary-context)
- [`DataGridColumnGroup.Columns`](/csharp/data-grid-column-group)
- [`DataGridEditContext.Column`](/csharp/data-grid-edit-context)
- `DataGridRowDraft.Values`
- `TreeGrid.Columns`
