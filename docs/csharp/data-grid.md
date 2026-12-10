# DataGrid Class

A table of rows and columns with sorting, filtering, paging, selection and resizable columns.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [DataGrid](/csharp/data-grid)

```csharp
public class DataGrid : TemplatedControl
```

## Remarks

The rows are a ListBox, so selection, keyboard navigation and virtualization are the framework's rather than a reimplementation. What is new is everything a list does not have: the columns, the header, and the view (filter, then sort, then page) between the source and the rows. The library references only the core Avalonia package, which is why this is not a wrapper around Avalonia.Controls.DataGrid.

## Constructors

| Name | Description |
| --- | --- |
| `DataGrid()` | Initializes a new instance of the `DataGrid` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. |
| `SelectedItemProperty` | `StyledProperty<object?>` | Identifies the `SelectedItem` property. |
| `SelectionModeProperty` | `StyledProperty<DataGridSelectionMode>` | Identifies the `SelectionMode` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `IsStripedProperty` | `StyledProperty<bool>` | Identifies the `IsStriped` property. |
| `GridLinesProperty` | `StyledProperty<DataGridLines>` | Identifies the `GridLines` property. |
| `ShowHeaderProperty` | `StyledProperty<bool>` | Identifies the `ShowHeader` property. |
| `CanUserSortProperty` | `StyledProperty<bool>` | Identifies the `CanUserSort` property. |
| `CanUserMultiSortProperty` | `StyledProperty<bool>` | Identifies the `CanUserMultiSort` property. |
| `CanUserResizeColumnsProperty` | `StyledProperty<bool>` | Identifies the `CanUserResizeColumns` property. |
| `FilterTextProperty` | `StyledProperty<string?>` | Identifies the `FilterText` property. |
| `FilterProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `Filter` property. |
| `PageSizeProperty` | `StyledProperty<int>` | Identifies the `PageSize` property. |
| `PageIndexProperty` | `StyledProperty<int>` | Identifies the `PageIndex` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `EmptyContentProperty` | `StyledProperty<object?>` | Identifies the `EmptyContent` property. |
| `PageCountProperty` | `DirectProperty<DataGrid, int>` | Identifies the `PageCount` property. |
| `ItemCountProperty` | `DirectProperty<DataGrid, int>` | Identifies the `ItemCount` property. |
| `PageSummaryProperty` | `DirectProperty<DataGrid, string>` | Identifies the `PageSummary` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanUserMultiSort` | `bool` | Gets or sets whether Ctrl/Command plus a header press adds that column to the current sort. The default is `true`. |
| `CanUserResizeColumns` | `bool` | Gets or sets whether columns can be resized by dragging the edge of their header. The default is `true`. |
| `CanUserSort` | `bool` | Gets or sets whether pressing a header sorts by it. The default is `true`. |
| `Columns` | `AvaloniaList<DataGridColumn>` | Gets the columns, in display order. |
| `EmptyContent` | `object?` | Gets or sets the shown in place of the rows when there are none, including when a filter matches nothing. The default is `"No rows to show"`. |
| `Filter` | `Func<object, bool>?` | Gets or sets a predicate applied before FilterText. |
| `FilterText` | `string?` | Gets or sets the quick search. |
| `GridLines` | `DataGridLines` | Gets or sets which separators are drawn. The default is `DataGridLines.Horizontal`. |
| `IsLoading` | `bool` | Covers the rows with a scrim and a progress ring, and stops them taking input. |
| `IsStriped` | `bool` | Tints every other row. |
| `ItemCount` | `int` | Gets the number of rows after filtering, across every page. |
| `ItemsSource` | `IEnumerable?` | Gets or sets the rows. |
| `PageCount` | `int` | Gets the number of pages. |
| `PageIndex` | `int` | Gets or sets the zero-based page being shown. |
| `PageSize` | `int` | Rows per page. |
| `PageSummary` | `string` | Gets the range on the current page, as the footer words it: 11–20 of 42. |
| `SelectedItem` | `object?` | Gets or sets the selected row's item, or the first of them when several are selected. |
| `SelectedItems` | `IList` | Gets the every selected row's item. |
| `SelectionMode` | `DataGridSelectionMode` | Gets or sets how rows respond to selection input. The default is `DataGridSelectionMode.Single`. |
| `ShowHeader` | `bool` | Gets or sets whether the header row is shown. The default is `true`. |
| `Size` | `ControlSize` | Gets or sets the row density. The default is `ControlSize.Medium`. |
| `SortColumn` | `DataGridColumn?` | Gets the column the rows are sorted by, if any. |
| `SortDescriptions` | `IReadOnlyList<DataGridSortDescriptor>` | Gets the active sorts in priority order. |
| `SortDirection` | `DataGridSortDirection` | Gets the direction of the current sort. |
| `View` | `IReadOnlyList<object>` | Gets the rows currently shown: filtered, sorted, and cut to the current page. |

## Methods

| Name | Description |
| --- | --- |
| `ApplySorts(IEnumerable<DataGridSortDescriptor>)` | Replaces the active sorts with the supplied descriptors, in priority order. |
| `ClearFilters()` | Clears global and column filters while preserving sorting and selection. |
| `ClearSort()` | Restores the source order. |
| `NextPage()` | Goes to the next page, if there is one. |
| `PreviousPage()` | Goes to the previous page, if there is one. |
| `Refresh()` | Rebuilds the view from the source: filter, then sort, then page. |
| `ScrollIntoView(object)` | Scrolls a row on the current page into view. |
| `Sort(DataGridColumn?, DataGridSortDirection, bool)` | Sorts by a column. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RowActivated` | `DataGridRowEventArgs` | Occurs when a row is double-tapped, or Enter is pressed on the selected row. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Occurs when the selected rows change. |
| `SortChanged` | `EventArgs` | Occurs after the ordered set of sort descriptors changes. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [DataGrid component](/components/data-grid)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
