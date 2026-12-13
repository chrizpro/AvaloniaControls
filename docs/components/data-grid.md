# Data Grid

## Overview

A table with sorting, filtering, paging, selection, pinned/hidden columns, grouped headers and rows,
expandable row details, draft cell editors, aggregation, and summary rows. Headers stay fixed during
vertical scrolling. Cell, header, group, and summary templates compose other controls into it.

## Examples

```xml
<kit:DataGrid ItemsSource="{Binding Orders}"
              SelectedItem="{Binding Selected}"
              FilterText="{Binding Search}"
              PageSize="20"
              IsStriped="True">
    <kit:DataGridColumn Header="Order" Binding="{Binding Id}" Width="96" />
    <kit:DataGridColumn Header="Customer" Binding="{Binding Customer}" Flex="2" />
    <kit:DataGridColumn Header="Placed" Binding="{Binding Placed}" Format="d MMM yyyy" />
    <kit:DataGridColumn Header="Total" Binding="{Binding Total}" Format="C2" Alignment="Right" />
</kit:DataGrid>
```

The rows are a `ListBox`, so selection, keyboard navigation and virtualization are the framework's
rather than a reimplementation. What is new is everything a list does not have: the columns, the
header, and the view — filter, then sort, then page — that sits between your collection and the rows.

It is not a wrapper around `Avalonia.Controls.DataGrid`. That control ships in its own package, and
this library references only the core `Avalonia` package so that one assembly loads on every target.

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same grid starts running in place, compiled to WebAssembly.
:::

### Sorting and search

Press a header to sort by it: ascending, then descending, then back to the order of the source. Hold
Ctrl (Command on macOS) while pressing another header to append it to the ordered sort. Text is
compared ignoring case, everything else by its natural order, and rows that compare equal keep the
order they arrived in.

<Example
  example="data-grid-basics"
  poster="/snapshots/fig-data-grid-basics-light.png"
  posterDark="/snapshots/fig-data-grid-basics-dark.png"
  :height="620"
  caption="Sorted by Total, descending. Type in the search field to filter across every column." />

`FilterText` is the quick search. A row is kept when **every** whitespace-separated term appears in
the text of **at least one** column, so `oslo paid` finds rows that are both. It searches what the
cell shows — a date column formatted `d MMM yyyy` matches `mar`, not `03`.

```xml
<kit:SearchBar Text="{Binding Search, Mode=TwoWay}" />
<kit:DataGrid ItemsSource="{Binding Orders}" FilterText="{Binding Search}" />
```

`Filter` is a predicate for anything a text box cannot express, and the two compose: the predicate
runs first. Sorting from code is `Sort(column, direction)` and `ClearSort()`. Pass `append: true` to
add a secondary sort, or replace the full ordered set with `ApplySorts()`.

```csharp
grid.Filter = item => ((Order)item).Total > 1000;
grid.Sort(grid.Columns[3], DataGridSortDirection.Descending);
grid.Sort(grid.Columns[1], DataGridSortDirection.Ascending, append: true);
```

`SortDescriptions` exposes the active descriptors in priority order and `SortChanged` observes
changes. Set `CanUserMultiSort="False"` to make modifier-click replace the current sort while
leaving programmatic multi-sort available.

`Size` sets the row density, `IsStriped` tints every other row, and `GridLines` chooses between no
separators, a rule under each row, or a full lattice.

### Columns

A column is not a control. It describes cells and the grid builds them, which is why a column has no
`DataContext` of its own.

<Example
  example="data-grid-columns"
  poster="/snapshots/fig-data-grid-columns-light.png"
  posterDark="/snapshots/fig-data-grid-columns-dark.png"
  :height="620"
  caption="Drag the edge of a header to resize. Status uses a cell template and is not resizable." />

**Where the value comes from.** `Binding` in XAML, or `ValueSelector` in code. Inside a `DataGrid`
the binding is compiled against the item type of `ItemsSource`, so there is no `x:DataType` to repeat
on every column and nothing reflects over your rows at runtime — which matters on a trimmed
WebAssembly build.

```csharp
new DataGridColumn { Header = "Total", ValueSelector = item => ((Order)item).Total, Format = "C2" }
```

**How it is shown.** `Format` takes either a format specifier (`C2`, `N0`, `d MMM yyyy`) or a whole
composite string (`{0:N0} units`). `Alignment` moves the header and the cells together; numbers read
best on the right. For anything that is not text, give the column a `CellTemplate`:

```xml
<kit:DataGridColumn Header="Status" Binding="{Binding Status}" Width="108">
    <kit:DataGridColumn.CellTemplate>
        <DataTemplate>
            <kit:Badge Content="{Binding Status}" />
        </DataTemplate>
    </kit:DataGridColumn.CellTemplate>
</kit:DataGridColumn>
```

The `Binding` is still worth setting on a templated column. The template decides what the cell looks
like; the binding is what sorting compares and quick search reads.

**How wide it is.** A column with a `Width` is that wide. The rest share what is left by `Flex`, each
inside its own `MinWidth` and `MaxWidth` — a column pinned at its limit gives the room back to the
others. Dragging a header's edge sets `Width`, so a resized column stops flexing. When the columns
cannot fit, the grid scrolls sideways with the header moving in step.

### Selection

`SelectedItem` binds two-way. `SelectedItems` holds every selected row, and `SelectionChanged` is
raised when either moves.

<Example
  example="data-grid-selection"
  poster="/snapshots/fig-data-grid-selection-light.png"
  posterDark="/snapshots/fig-data-grid-selection-dark.png"
  :height="620"
  caption="Double-click a row, or select one and press Enter, to raise RowActivated." />

| `SelectionMode` | Behavior |
| --- | --- |
| `None` | Rows cannot be selected. |
| `Single` | One row at a time. The default. |
| `Multiple` | Several rows, extended with Ctrl and Shift. |
| `Toggle` | Several rows, each press toggling one. The mode that works with a finger. |

Selection follows the item, not the position: sort the grid and the same row is still selected.
Filter that row out, or page away from it, and the selection is released rather than kept for a row
nobody can see.

`RowActivated` is the "open this" gesture — a double-click, or Enter on the selected row — kept
separate from selection so that arrowing through a list does not open everything it passes.

### Paging, loading and empty

`PageSize` turns paging on and adds the footer. `PageIndex` binds two-way, and `PageCount`,
`ItemCount` and `PageSummary` are there to build a pager of your own from.

<Example
  example="data-grid-paging"
  poster="/snapshots/fig-data-grid-paging-light.png"
  posterDark="/snapshots/fig-data-grid-paging-dark.png"
  :height="620"
  caption="Set rows per page to 0 to turn paging off. Search for something absent to see the empty state." />

Paging is the last step of the view, so it pages what the filter left and in the order the sort put
it. Changing the filter, the sort or the page size returns to the first page, because "page 4" of a
different result set is not a place anyone meant to be.

<Figure src="/snapshots/fig-data-grid-states-light.png" dark="/snapshots/fig-data-grid-states-dark.png" alt="A grid showing its empty content after a search that matches nothing, beside a grid covered by its loading scrim" />

`IsLoading` covers the rows with a scrim and a progress ring. `EmptyContent` is shown when there are
no rows — including when a filter matches nothing, which is the case worth wording specifically.

### Live data

If `ItemsSource` raises `INotifyCollectionChanged`, the grid follows it, keeping the sort, the filter
and the selection. The grid listens only while it is on screen, so a long-lived collection does not
keep a closed view alive.

A bound text cell follows `INotifyPropertyChanged` on its item. The row's *position* does not: if a
change should re-sort or re-filter, call `Refresh()`.

### Independent column filters

<Example example="data-grid" poster="/snapshots/fig-data-grid-basics-light.png" posterDark="/snapshots/fig-data-grid-basics-dark.png" :height="840" caption="All options: combine column filters, sorting, paging, visibility, and selection." />

```csharp
grid.Columns[2].FilterText = "Nordics";
grid.Columns[4].Filter = value => value is decimal total && total >= 1000m;
grid.ClearFilters();
```

Column `FilterText` matches a case-insensitive substring of the formatted cell. Column `Filter`
receives the raw cell value, including null. Global filters and every column filter combine with
AND before sorting and paging. Hidden columns retain their active filters; `IsSearchable` applies
only to global quick search. Changing a column filter returns to page zero.

Compose filter editors with fields, selection controls, or custom templates. A column has no inherited
DataContext; set its filter from application code or bind with an explicit source. Call `Refresh()`
when captured predicate state changes. `ClearFilters()` clears all global and column filters while
preserving sort and selection; `column.ClearFilter()` clears just one column.

### Typed filters

<Example example="grid-filters" poster="/snapshots/fig-data-grid-basics-light.png" posterDark="/snapshots/fig-data-grid-basics-dark.png" :height="800" caption="A filter on the Budget column: choose AND or OR, a comparison and its values, then apply. Save the layout, change the filter, and restore it." />

The text and predicate filters above cover a search box. For a filter people build themselves, the grid has a **column filter editor**: typed, staged constraints for a column, joined with AND or OR.

```csharp
var amount = new DataGridColumn
{
    Key = "budget", Header = "Budget", FilterValueKind = FilterValueKind.Number,
    FilterCriteria = new(FilterJoin.And,
    [
        new(FilterOperator.Between,
            new(FilterValueKind.Number, Number: 100),
            new(FilterValueKind.Number, Number: 500)),
    ]),
};
grid.Columns.Add(amount);

var editor = grid.CreateFilterEditor(amount);   // a ColumnFilterEditor for this column
```

`FilterValueKind` says what the column holds: text, number, boolean, date, timestamp or time. The editor offers the comparisons that make sense for that kind, such as Between for numbers and dates, and shows the right input for each. A column with `FilterChoices` offers labeled choices instead of free input.

Edits are staged in a draft. **Apply** checks the draft and, if it is valid, replaces the column's `FilterCriteria`. **Clear** removes the criteria and resets the editor. Accepted criteria are part of the grid's query, so a remote `DataSource` receives them, and they are saved and restored with the layout:

```csharp
string saved = grid.ExportViewStateJson();   // the layout and every filter
grid.ImportViewStateJson(saved);             // and bring them back
grid.ClearFilters();
```

See the [Data workflows guide](/guide/data-workflows) for the selection and query contracts and what your application is responsible for.

### Pinning and column visibility

<Example example="data-grid-pinning" poster="/snapshots/fig-data-grid-pinning-light.png" posterDark="/snapshots/fig-data-grid-pinning-dark.png" :height="580" caption="Choose one column to pin, unpin, show, or hide, then scroll sideways." />

Pinning uses `FrozenPosition`: `Left`, `Right`, or `None`. `IsVisible` controls whether the column
is shown. The example's toolbar uses `PinColumn()` and `SetColumnVisibility()`; hiding a column keeps
its filters, group membership, aggregate settings, and pin position.

```csharp
grid.PinColumn(totalColumn, DataGridFrozenPosition.Right);
grid.SetColumnVisibility(customerColumn, false);
grid.PinColumn(totalColumn, DataGridFrozenPosition.None); // Unpin.
```

### Column header groups

<Example example="data-grid-headers" poster="/snapshots/fig-data-grid-headers-light.png" posterDark="/snapshots/fig-data-grid-headers-dark.png" :height="600" caption="Nested spanning headers adjust when you resize or hide their columns." />

```csharp
grid.Columns[0].FrozenPosition = DataGridFrozenPosition.Left;
grid.Columns[^1].FrozenPosition = DataGridFrozenPosition.Right;
grid.HeaderGroups.Add(new DataGridColumnGroup
{
    Header = "Customer",
    Columns = { grid.Columns[0], grid.Columns[1] },
});
grid.HeaderGroups.Add(new DataGridColumnGroup
{
    Header = "Sales",
    Groups = { new() { Header = "Amounts", Columns = { grid.Columns[2], grid.Columns[3] } } },
});
```

Frozen columns move to their chosen edge, retaining order within the left, scrolling, and right
regions. Header and body positions stay aligned during scrolling, resizing, and hiding columns.
Scrolling cells are clipped out of the frozen regions. If frozen widths exceed the viewport,
the left region takes priority and the remaining right region is clipped.

Groups reference the actual columns; they do not create new data columns. Nested groups produce
multiple header rows. Their widths follow visible descendants, and shorter or ungrouped header
paths span the remaining rows. Sorting and resize grips stay on leaf headers. A group crossing a
frozen boundary or separated by other columns is rendered as separate labeled spans.

Use `HeaderTemplate` on columns or groups for custom header content. Group templates instantiate
independently for each span; use reusable header data/templates rather than sharing a Control
instance across spans. Columns belong to the first group path referencing them; repeated/cyclic
group references are ignored. This is **column-header grouping**, separate from grouping data rows.

### Expandable row details

<Example example="data-grid-details" poster="/snapshots/fig-data-grid-details-light.png" posterDark="/snapshots/fig-data-grid-details-dark.png" :height="660" caption="Open an order's details and change its notification setting." />

```xml
<kit:DataGridColumn Header="" Width="48" MinWidth="40" IsRowExpander="True" />
```

Set `RowDetailsTemplate` on the grid to a `DataTemplate` whose DataContext is the row item.
The expander uses `ExpandedItems`; application code can also call `ExpandRow()`, `CollapseRow()`,
or `ToggleRowExpansion()`. Details are built lazily for realized expanded rows, wrap to the visible
viewport, and remain anchored during horizontal scrolling. Expansion follows item identity across
sorting, filtering, and paging; removing an item from the source removes its expansion state.

### Cell editing and validation

<Example example="data-grid-editing" poster="/snapshots/fig-data-grid-editing-light.png" posterDark="/snapshots/fig-data-grid-editing-dark.png" :height="630" caption="Text, numeric, and dropdown editors with commit, cancel, and validation." />

```csharp
var customer = grid.Columns[1];
customer.IsReadOnly = false;
customer.ValueSetter = (row, draft) => ((Order)row).Customer = (string)draft!;
customer.EditValidator = (_, draft) =>
    string.IsNullOrWhiteSpace(draft as string) ? "Customer is required" : null;
```

Double-click a writable cell or press F2 to begin an edit. Enter commits and Escape cancels.
F2 on a selected row begins its first writable cell. Starting a different edit first attempts to
commit the active one. An invalid draft remains open with `ErrorText`; a successful commit calls
`ValueSetter` and refreshes sorting/filtering. Paging or filtering an edited row out, hiding its
column, disabling editing, or detaching the grid cancels its draft.

The default editor is a text field. For numeric fields, checkboxes, dropdowns, dates, or other controls,
set `EditTemplate` with `DataGridEditContext` as its DataContext:

```xml
<kit:DataGridColumn.EditTemplate>
  <DataTemplate x:DataType="kit:DataGridEditContext">
    <kit:NumericField Maximum="10000" Value="{Binding Value, Mode=TwoWay}"
                      ErrorText="{Binding ErrorText}" />
  </DataTemplate>
</kit:DataGridColumn.EditTemplate>
```

Bind draft editors to `Value`, rather than writing `Item` directly, to preserve cancellation.
Drafts stage replacement values; custom editors for mutable complex objects must copy those objects
before mutating them. `ValueSetter` performs application-specific conversion/writing without
reflection and should validate before mutating the model. `EditValidator` and the cancelable
`CellEditCommitting` event can reject a commit. Numeric input is parsed before committing, and
binding/attached validation errors or pending validation block the write.

`CommitEditOnLostFocus` is opt-in; leaving it false suits compound or popup editors. Enter in a
multiline text editor keeps its normal behavior, and an open dropdown gets its own Enter/Escape
keys. Editors can call `DataGridEditContext.Commit()` or `Cancel()` for explicit action buttons.

Always-visible controls belong in `CellTemplate`, with the row as DataContext. A two-way-bound
checkbox there edits a boolean directly; it does not create a draft. Bind such a control's enabled
or read-only state explicitly when it should follow `CanUserEdit`.

### Whole-row editing

<Example example="record-editing" poster="/snapshots/fig-record-editor-light.png" posterDark="/snapshots/fig-record-editor-dark.png" :height="800" caption="Edit the record and Save, tick the failing save to keep your draft, or Cancel to restore it. Below it, a grid row edited the same way." />

Cell editing saves one cell at a time. To save a whole record in one step, with several fields checked together, the grid edits a **draft** of the row. Nothing is written to your data until the draft is saved.

```csharp
grid.CanUserEdit = true;
grid.SaveRowAsync = async (draft, token) =>
{
    await api.SaveAsync(draft, token);   // validate and persist the whole record
    return null;                          // or return a message to keep the draft open
};

var editor = grid.CreateRowEditor(selectedPerson);   // fields for the writable columns
```

`CreateRowEditor(item)` builds the editor from the grid's writable columns, honoring each column's `EditTemplate`, parsing and `EditValidator`. `EditValueCopy` on a column isolates cell values that are mutable objects. Save checks the draft, calls `SaveRowAsync`, and only then accepts the values. If the callback returns a message, the draft stays open with the message shown, so nothing is lost. Cancel restores the accepted values. Remote grids need `SaveRowAsync`, because the callback is what updates your model.

#### The same editor outside a grid

The editor is not tied to a grid. `EditSession<T>` holds the accepted value and the draft, and a `RecordEditor` shows any fields you give it with Save and Cancel:

```csharp
var session = new EditSession<Person>(person, draft => new(draft.Name, draft.Age))
{
    ValidateAsync = (draft, _) => Task.FromResult<string?>(
        string.IsNullOrWhiteSpace(draft.Name) ? "A name is required." : null),
    SaveDraftAsync = async (draft, token) => { await api.SaveAsync(draft, token); return null; },
};
var editor = new RecordEditor { Session = session, EditorTemplate = personTemplate };
```

The copy you supply must isolate mutable members as deeply as you need. A draft that implements `INotifyPropertyChanged` updates its dirty state on its own; call `MarkChanged()` for any other model. Validation runs before saving, a second save while one is running is ignored, and a draft changed while saving is not accepted over the newer edits. Supply `AreEqual` to detect a return to the original values.

### Checkbox and radio selection

<Example example="data-grid-controls" poster="/snapshots/fig-data-grid-controls-light.png" posterDark="/snapshots/fig-data-grid-controls-dark.png" :height="590" caption="Switch between checkbox and radio selection without other grid features getting in the way." />

```xml
<kit:DataGridColumn Header="Select" Width="58" MinWidth="40"
                    SelectionControl="CheckBox" IsSortable="False" />
```

`SelectionControl` provides checkboxes or radio buttons connected to grid selection. Checkbox
headers select/clear the current page and show partial selection; select-all is enabled in Multiple
or Toggle mode. Radio buttons keep one selected row. These differ from boolean model checkboxes
and compose with editable cells without row activation. Selection keeps the grid's existing rule:
rows filtered or paged out are deselected.

### Row grouping, aggregation, and summary rows

<Example example="data-grid-grouping" poster="/snapshots/fig-data-grid-groups-focused-light.png" posterDark="/snapshots/fig-data-grid-groups-focused-dark.png" :height="860" caption="Status groups and subtotals, with matching-data and selected-row totals below a scrolling body." />

Grouping data rows is independent of spanning column headers. Add one or more `GroupDescriptions`:
each callback reads a stable key from the original row. Keys use value equality, including null.
Filtering runs first, then column sorting, grouping, and paging. Group order can follow first
occurrence or explicitly sort the group keys. Column sorts continue to order rows inside groups.

```csharp
grid.GroupDescriptions.Add(new DataGridGroupDescriptor
{
    Header = "Status",
    KeySelector = item => ((Order)item).Status,
    SortDirection = DataGridSortDirection.Ascending,
});
// Add another descriptor for a nested grouping level.
grid.ShowGroupFooters = true;

totalColumn.Aggregate = DataGridAggregate.Sum;
totalColumn.AggregateFormat = "C2";
grid.SummaryRows.Add(new DataGridSummaryRow { Header = "All matching orders" });
grid.SummaryRows.Add(new DataGridSummaryRow
{
    Header = "This page", Scope = DataGridSummaryScope.CurrentPage,
});
grid.SummaryRows.Add(new DataGridSummaryRow
{
    Header = "Selected orders", Scope = DataGridSummaryScope.SelectedRows,
});
```

Group headers repeat at the start of a page's group segment. Subtotals include **all matching rows
in that group before paging**, so a group spanning pages has the same subtotal on each page.
`ItemCount`, `PageSize`, selection, and keyboard navigation count data rows; group headers and
subtotals are presentation attached to those rows. `RowGroups` exposes the complete filtered group
tree, each group's key, nesting level, data items, children, and calculated `Summary`.

The fixed table summary area appears below the body, above the pager. Each declaration explicitly
chooses `FilteredRows` (the default), `CurrentPage`, or `SelectedRows`. Selection retains the grid's
current-page rule. A selection summary updates immediately when selection changes, including when
filtering or paging removes selected items.

Supported aggregates are `Count`, `Sum`, `Average`, `Minimum`, `Maximum`, and `Custom`. Count counts
non-null cell values. Sum/average ignore null, nonnumeric, and nonfinite values; decimal/integral-only
inputs retain decimal arithmetic, while floating inputs use double arithmetic. An empty sum is zero;
an empty average/minimum/maximum is null. Min/max use the column comparer. `AggregateCalculator`
receives original data rows for custom calculations; `DataGridSummaryRow.ValueSelector` can override
the calculation per column for a particular summary row. `AggregateFormat` overrides regular `Format`.

```csharp
approvedColumn.Aggregate = DataGridAggregate.Custom;
approvedColumn.AggregateCalculator = items => items.Count(item => ((Order)item).Approved);
approvedColumn.AggregateFormat = "{0} approved";
```

`GroupHeaderTemplate` and `GroupFooterTemplate` receive `DataGridRowGroup`; `SummaryTemplate` receives
`DataGridSummaryContext`. Default summary cells follow column widths, pinning, visibility, and alignment.
All column aggregate values remain available through `GetValue(column)`, including hidden columns.
Observable source changes and committed edits recalculate the results. While grouping or summaries are
enabled, rows implementing `INotifyPropertyChanged` also refresh the view and calculations automatically.
For other row models or changed callback captures, call `Refresh()`.

#### Pinning, visibility, and sticky headers

Pinning uses the existing `DataGridColumn.FrozenPosition` property: `Left`, `Right`, or `None`.
Use `PinColumn(column, position)` and `SetColumnVisibility(column, visible)` to build application
toolbars or column choosers; the live example includes controls for any column. Hiding keeps filters,
group membership, aggregate results, and pin position. Showing restores the column in its original
region order. These methods preserve existing property bindings and return false for foreign columns.

```csharp
grid.PinColumn(totalColumn, DataGridFrozenPosition.Right);
grid.SetColumnVisibility(customerColumn, false);
grid.PinColumn(totalColumn, DataGridFrozenPosition.None); // Unpin.
```

Headers, including every level of column groups, stay fixed while the grid body scrolls vertically.
Give the grid a bounded height to create a body viewport. `ShowHeader` controls visibility. Table
summaries stay fixed too; data-row group headers and group subtotals scroll with their adjoining rows.

## Usage notes


### Not in this version

Stated so they read as decisions rather than oversights:

- **Column reordering and collapsible data-row groups.** Nested row subheaders and subtotals are supported; drag ordering, merged group cells, and group collapse are follow-on work.
- **Server-side paging.** The view is built from the collection it is given. For a remote source,
  leave `PageSize` at zero and hand the grid one page at a time.

### Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Arrow keys and Home/End move through the rows; Enter activates. Sortable headers are focusable and sort on Enter or Space.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>Rows and headers rise to the 44px touch floor whatever <code>Size</code> says, and hover tints are not applied. Use <code>SelectionMode="Toggle"</code> for multi-select, and keep to the columns that fit: a grid that scrolls both ways is hard work with a thumb.</span>
  </div>
</div>

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanUserEdit` | `bool` | `true` | Allows cell draft editing in writable columns. |
| `CanUserMultiSort` | `bool` | `true` | Whether Ctrl/Command plus a header press appends a sort. |
| `CanUserResizeColumns` | `bool` | `true` | Whether header edges can be dragged. |
| `CanUserSort` | `bool` | `true` | Whether pressing a header sorts. |
| `ColumnFilterEditor.Column` | `DataGridColumn?` | `null` | The column whose criteria the editor edits. |
| `Columns` | `AvaloniaList<`[`DataGridColumn`](/csharp/data-grid-column)`>` | `—` | The columns, in display order. They are the XAML content of the control. |
| `CommitEditOnLostFocus` | `bool` | `false` | Optional commit when focus leaves an editor. |
| `DataGrid.SaveRowAsync` | `Func<DataGridRowDraft, CancellationToken, Task<string?>>?` | `null` | Validates and saves a whole-row draft in one transaction. Return a message to keep the draft open. |
| `DataGridColumn.ActualWidth` | `double` | `—` | The width the grid settled on. |
| `DataGridColumn.Aggregate` | [`DataGridAggregate`](/csharp/data-grid-aggregate) | `None` | None, Count, Sum, Average, Minimum, Maximum, or Custom. |
| `DataGridColumn.AggregateCalculator` | `Func<IReadOnlyList<object>, object?>?` | `null` | Original-data-row callback when Aggregate is Custom. |
| `DataGridColumn.AggregateFormat` | `string?` | `null` | Format specifier or composite string; null uses ordinary column Format. |
| `DataGridColumn.Alignment` | `HorizontalAlignment` | `Left` | Aligns the header and the cells. |
| `DataGridColumn.Binding` | `IBinding?` | `null` | Produces the cell value. Compiled against the item type of ItemsSource. |
| `DataGridColumn.CellTemplate` | `IDataTemplate?` | `null` | Builds the cell from the item of the row, in place of text. |
| `DataGridColumn.Comparer` | `IComparer?` | `null` | Custom ordering for the values of this column. |
| `DataGridColumn.EditTemplate` | `IDataTemplate?` | `null` | Editor with DataGridEditContext as DataContext; null uses a text field. |
| `DataGridColumn.EditValidator` | `Func<object, object?, string?>?` | `null` | Returns an error message or null to accept a draft. |
| `DataGridColumn.EditValueCopy` | `Func<object?, object?>?` | `null` | Copies a mutable cell value into a row draft. |
| `DataGridColumn.Filter` | `Func<object?, bool>?` | `null` | Raw cell-value predicate combined with all other filters. |
| `DataGridColumn.FilterChoices` | `IReadOnlyList<FilterChoice>?` | `null` | Optional typed choices, with display labels, for the filter editor. |
| `DataGridColumn.FilterCriteria` | `ColumnFilter?` | `null` | Accepted typed constraints. Included in the query and in the saved view state. |
| `DataGridColumn.FilterText` | `string?` | `null` | Substring filter on formatted cell text, including hidden columns. |
| `DataGridColumn.FilterValueKind` | `FilterValueKind` | `Text` | What the column holds: text, number, boolean, date, timestamp or time. |
| `DataGridColumn.Flex` | `double` | `1` | Share of the leftover width. |
| `DataGridColumn.Format` | `string?` | `null` | A format specifier or a composite format string. |
| `DataGridColumn.FrozenPosition` | [`DataGridFrozenPosition`](/csharp/data-grid-frozen-position) | `None` | None, Left, or Right; stable ordering within each region. |
| `DataGridColumn.Header` | `object?` | `null` | What the header shows. |
| `DataGridColumn.HeaderTemplate` | `IDataTemplate?` | `null` | Custom leaf-header content built from Header data. |
| `DataGridColumn.IsReadOnly` | `bool` | `true` | Blocks cell draft editing. Set false and provide ValueSetter to enable editing. |
| `DataGridColumn.IsResizable` | `bool` | `true` | Whether the header edge can be dragged. |
| `DataGridColumn.IsRowExpander` | `bool` | `false` | Displays a row-details toggle instead of ordinary content. |
| `DataGridColumn.IsSearchable` | `bool` | `true` | Whether FilterText looks in this column. |
| `DataGridColumn.IsSortable` | `bool` | `true` | Whether pressing the header sorts by this column. |
| `DataGridColumn.IsVisible` | `bool` | `true` | Whether the column is shown. |
| `DataGridColumn.MaxWidth` | `double` | `∞` | Limits for layout and for dragging. |
| `DataGridColumn.MinWidth` | `double` | `64` | Limits for layout and for dragging. |
| `DataGridColumn.SelectionControl` | [`DataGridSelectionControl`](/csharp/data-grid-selection-control) | `None` | Checkbox or radio selection controls; checkbox headers select the current page. |
| `DataGridColumn.SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | `—` | None, Ascending or Descending. Set through DataGrid.Sort. |
| `DataGridColumn.ValueSelector` | `Func<object, object?>?` | `null` | The code-side alternative to Binding. Wins when both are set. |
| `DataGridColumn.ValueSetter` | `Action<object, object?>?` | `null` | Explicit callback writing a validated draft to the model. |
| `DataGridColumn.Width` | `double` | `NaN` | Fixed width. NaN shares the leftover room by Flex. |
| `DataGridColumnGroup.Columns` | `AvaloniaList<`[`DataGridColumn`](/csharp/data-grid-column)`>` | `Empty collection` | References to columns immediately below this group. |
| `DataGridColumnGroup.Groups` | `AvaloniaList<`[`DataGridColumnGroup`](/csharp/data-grid-column-group)`>` | `Empty collection` | Nested groups. |
| `DataGridColumnGroup.Header` | `object?` | `null` | Group caption or header data. |
| `DataGridColumnGroup.HeaderTemplate` | `IDataTemplate?` | `null` | Builds custom controls separately for each group span. |
| `DataGridEditContext.Column` | [`DataGridColumn`](/csharp/data-grid-column) | `—` | Edited column. |
| `DataGridEditContext.ErrorText` | `string?` | `null` | Validation feedback on a rejected commit. |
| `DataGridEditContext.Item` | `object` | `—` | Edited row item. |
| `DataGridEditContext.OriginalValue` | `object?` | `—` | Value before editing. |
| `DataGridEditContext.Value` | `object?` | `—` | Two-way staged value; does not write the model until commit. |
| `DataGridGroupDescriptor.Comparer` | `IComparer?` | `null` | Custom group-key ordering, independent of key equality. |
| `DataGridGroupDescriptor.Header` | `string?` | `null` | Group caption prefix. |
| `DataGridGroupDescriptor.KeySelector` | `Func<object, object?>?` | `null` | Stable row key; null disables this level. |
| `DataGridGroupDescriptor.SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | `None` | First occurrence, ascending, or descending group-key ordering. |
| `DataGridRowGroup.Items / Groups / Summary` | `IReadOnlyList<object> / IReadOnlyList<`[`DataGridRowGroup`](/csharp/data-grid-row-group)`> / `[`DataGridSummaryContext`](/csharp/data-grid-summary-context) | `—` | Full matching group rows, nested groups, and subtotal before paging. |
| `DataGridRowGroup.Key / Header / Level` | `object? / string / int` | `—` | Key, formatted caption, and zero-based nesting level. |
| `DataGridSummaryContext.Header / Items / Values` | `string? / IReadOnlyList<object> / IReadOnlyDictionary<`[`DataGridColumn`](/csharp/data-grid-column)`, object?>` | `—` | Caption, included data rows, and calculated values including hidden columns. |
| `DataGridSummaryRow.Header` | `string?` | `Total` | Caption above the aligned aggregate cells. |
| `DataGridSummaryRow.Scope` | [`DataGridSummaryScope`](/csharp/data-grid-summary-scope) | `FilteredRows` | FilteredRows, CurrentPage, or SelectedRows. |
| `DataGridSummaryRow.ValueSelector` | `Func<`[`DataGridColumn`](/csharp/data-grid-column)`, IReadOnlyList<object>, object?>?` | `null` | Per-summary calculation override; null uses each column's aggregate. |
| `EditContext` | [`DataGridEditContext`](/csharp/data-grid-edit-context)`?` | `null` | Active staged cell value and validation feedback. |
| `EditSession<T>.AreEqual` | `Func<T, T, bool>?` | `null` | Detects a return to the original values. |
| `EditSession<T>.Draft` | `T` | a copy of the input | The isolated, editable draft. |
| `EditSession<T>.Error` | `string?` | `null` | The validation or save failure. |
| `EditSession<T>.IsEditing`, `IsDirty`, `IsSaving` | `bool` | `true`, `false`, `false` | Where the draft is in its life. |
| `EditSession<T>.SaveDraftAsync` | `Func<T, CancellationToken, Task<string?>>?` | `null` | Saves the draft. A returned message keeps the draft. |
| `EditSession<T>.ValidateAsync` | `Func<T, CancellationToken, Task<string?>>?` | `null` | Returns an error before anything is saved. |
| `EditSession<T>.Value` | `T` | the copied input | The last accepted record. |
| `EmptyContent` | `object?` | `No rows to show` | Shown when there are no rows. |
| `ExpandedItems` | `AvaloniaList<object>` | `Empty collection` | Expanded row identities; retained across sort/filter/page changes. |
| `Filter` | `Func<object, bool>?` | `null` | Predicate applied before FilterText. |
| `FilterText` | `string?` | `null` | Quick search. Every term must appear in some searchable column. |
| `GridLines` | [`DataGridLines`](/csharp/data-grid-lines) | `Horizontal` | None, Horizontal or All. |
| `GroupDescriptions` | `AvaloniaList<`[`DataGridGroupDescriptor`](/csharp/data-grid-group-descriptor)`>` | `Empty collection` | Ordered data-row grouping levels, after filtering/sorting and before paging. |
| `GroupFooterTemplate` | `IDataTemplate?` | `null` | Custom subtotal with DataGridRowGroup as context. |
| `GroupHeaderTemplate` | `IDataTemplate?` | `null` | Custom subheader with DataGridRowGroup as context. |
| `HeaderGroups` | `AvaloniaList<`[`DataGridColumnGroup`](/csharp/data-grid-column-group)`>` | `Empty collection` | Nested spanning headers referencing columns. |
| `IsLoading` | `bool` | `false` | Scrim and progress ring over the rows. |
| `IsStriped` | `bool` | `false` | Tints every other row. |
| `ItemCount` | `int` | `—` | Pages, and rows after filtering. |
| `ItemsSource` | `IEnumerable?` | `null` | The rows. Followed live if it raises INotifyCollectionChanged. |
| `PageCount` | `int` | `—` | Pages, and rows after filtering. |
| `PageIndex` | `int` | `0` | The zero-based page shown. Two-way, clamped to the last page. |
| `PageSize` | `int` | `0` | Rows per page. Zero turns paging off. |
| `PageSummary` | `string` | `—` | The range on the current page, as the footer words it. |
| `RecordEditor.EditorTemplate` | `IDataTemplate?` | `null` | The fields, built with the draft as their data context. |
| `RecordEditor.Session` | `IEditSession?` | `null` | The draft the editor shows. |
| `RowDetailsTemplate` | `IDataTemplate?` | `null` | Lazy expanded content with the row item as DataContext. |
| `RowGroups` | `IReadOnlyList<`[`DataGridRowGroup`](/csharp/data-grid-row-group)`>` | `—` | Complete filtered group tree before paging. |
| `SelectedItem` | `object?` | `null` | The item of the selected row. Binds two-way. |
| `SelectedItems` | `IList` | `—` | The item of every selected row. |
| `SelectionMode` | [`DataGridSelectionMode`](/csharp/data-grid-selection-mode) | `Single` | None, Single, Multiple or Toggle. |
| `ShowGroupFooters` | `bool` | `false` | Subtotals at each current-page group segment's end, calculated across the full matching group. |
| `ShowHeader` | `bool` | `true` | Whether the header row is shown. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Row density. Raised to the 44px floor on touch. |
| `SortColumn` | [`DataGridColumn`](/csharp/data-grid-column)`?` | `—` | The most recently added active sort. |
| `SortDescriptions` | `IReadOnlyList<`[`DataGridSortDescriptor`](/csharp/data-grid-sort-descriptor)`>` | `—` | Active sorts in priority order. |
| `SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | `—` | The most recently added active sort. |
| `Summaries` | `IReadOnlyList<`[`DataGridSummaryContext`](/csharp/data-grid-summary-context)`>` | `—` | Calculated table summaries in declaration order. |
| `SummaryRows` | `AvaloniaList<`[`DataGridSummaryRow`](/csharp/data-grid-summary-row)`>` | `Empty collection` | Fixed table summary declarations above the pager. |
| `SummaryTemplate` | `IDataTemplate?` | `null` | Custom fixed summary with DataGridSummaryContext as context. |
| `View` | `IReadOnlyList<object>` | `—` | The rows currently shown: filtered, sorted and paged. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ApplySorts(IEnumerable<DataGridSortDescriptor> sorts)` | `void` | Replaces the active sorts with an ordered descriptor sequence. |
| `BeginEdit(object item, DataGridColumn column)` | `bool` | Creates a current-page draft; an existing draft must commit first. |
| `CancelEdit()` | `bool` | Discards the draft without invoking the setter. |
| `ClearFilters()` | `void` | Clears global and column filters while preserving sort and selection. |
| `ClearRowSelection()` | `void` | Clears current-page selection. |
| `ClearSort()` | `void` | Restores the source order. |
| `CollapseAllRows()` | `void` | Clears expanded row state. |
| `CollapseRow(object item)` | `bool` | Collapses a row by item identity. |
| `ColumnFilterEditor.Apply()` | `bool` | Checks the draft and, if it is valid, replaces the column's accepted criteria. |
| `ColumnFilterEditor.Clear()` | `void` | Removes the structured criteria and resets the editor. |
| `CommitEdit()` | `bool` | Flushes input, validates, writes via ValueSetter, and refreshes the view. Rejection keeps the draft open. |
| `DataGrid.CreateFilterEditor(DataGridColumn column)` | `ColumnFilterEditor` | Builds a typed filter editor for a column. |
| `DataGrid.CreateRowEditor(object item)` | `RecordEditor` | Builds an editor for a row from the writable columns. |
| `DataGrid.ExportViewStateJson()` | `string` | The layout and every filter, as JSON. |
| `DataGrid.ImportViewStateJson(string json)` | `void` | Restores a layout and its filters from JSON. |
| `DataGridColumn.CalculateAggregate(IReadOnlyList<object> items)` | `object?` | Calculates the configured aggregate over original data rows. |
| `DataGridColumn.ClearFilter()` | `void` | Clears this column’s text and predicate filters. |
| `DataGridColumn.FormatAggregate(object? value)` | `string` | Formats a summary result with AggregateFormat or ordinary Format. |
| `DataGridColumn.FormatValue(object? value)` | `string` | Turns a value into the cell's text, through Format. |
| `DataGridColumn.GetCellText(object item)` | `string` | The text this column shows for an item: what quick search looks in. |
| `DataGridColumn.GetCellValue(object item)` | `object` | The value this column shows for an item: what sorting compares. |
| `DataGridEditContext.Cancel()` | `bool` | Cancels this context only while it is active. |
| `DataGridEditContext.Commit()` | `bool` | Commits this context only while it is active. |
| `DataGridSummaryContext.GetValue(DataGridColumn column)` | `object?` | Gets the result keyed by the actual column instance. |
| `EditSession<T>.BeginEdit()` | `bool` | Copies the accepted value into a fresh draft. |
| `EditSession<T>.Cancel()` | `void` | Restores the accepted values and ignores a save in progress. |
| `EditSession<T>.MarkChanged()` | `void` | Tells the session a draft that does not notify has changed. |
| `EditSession<T>.ResetValue(T value)` | `void` | Replaces the accepted value, for example after a reload. |
| `EditSession<T>.SaveAsync(CancellationToken token)` | `Task<bool>` | Validates, saves, and accepts the draft on success. |
| `ExpandRow(object item)` | `bool` | Expands a source row when a details template exists. |
| `IsRowExpanded(object item)` | `bool` | Whether a row item is expanded. |
| `NextPage()` | `void` | Moves one page, stopping at either end. |
| `PinColumn(DataGridColumn column, DataGridFrozenPosition position)` | `bool` | Pins/unpins an owned column and preserves its binding. |
| `PreviousPage()` | `void` | Moves one page, stopping at either end. |
| `Refresh()` | `void` | Rebuilds the view. Needed only when state captured by Filter, or the sort key of a row, changes. |
| `ScrollIntoView(object item)` | `void` | Scrolls a row on the current page into view. |
| `SelectAllRows()` | `bool` | Selects the current page in Multiple or Toggle mode. |
| `SetColumnVisibility(DataGridColumn column, bool visible)` | `bool` | Shows/hides an owned column without discarding its configuration. |
| `SetRowSelected(object item, bool selected = true)` | `bool` | Changes current-page row selection, respecting SelectionMode. |
| `Sort(DataGridColumn? column, DataGridSortDirection direction = Ascending, bool append = false)` | `void` | Sorts from code; append adds a secondary sort. ClearSort() restores source order. |
| `ToggleRowExpansion(object item)` | `bool` | Expands or collapses one row. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RowActivated` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | A row was double-tapped, or Enter pressed on the selected row. |
| `SelectionChanged` | `SelectionChangedEventArgs` | The selected rows changed. |
| `SortChanged` | `EventArgs` | The ordered set of active sorts changed. |
| `ColumnStateChanged` | `EventArgs` | A column's pinning or visibility changed. |
| `SummariesChanged` | `EventArgs` | Grouping and table summaries were recalculated, including selection changes. |
| `RowExpanded` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | A row became expanded. |
| `RowCollapsed` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | A row became collapsed, including when removed from the source. |
| `CellEditStarting` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Before creating an editor; set Cancel to veto. |
| `CellEditCommitting` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Before column validation and model write; set Cancel to reject. |
| `CellEditCommitted` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | After a successful model write. |
| `CellEditCanceled` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | After discarding the draft. |
| `ColumnFilterEditor.Applied` | `EventArgs` | Valid staged criteria were accepted. |
| `ColumnFilterEditor.Cleared` | `EventArgs` | Structured criteria were removed. |
| `EditSession<T>.Accepted` | `EventArgs` | A saved draft became the accepted value. |
| `EditSession<T>.Canceled` | `EventArgs` | The draft was canceled. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|DataGrid`. Entries written as `DataGrid:state` are selector forms: append the pseudo-class to the type selector, such as `kit|DataGrid:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `DataGrid` | Apply styles or replace the grid ControlTheme. Customize column content through DataGridColumn.CellTemplate. |
| `DataGridCell` | Style cell surfaces; CellTemplate and EditTemplate control display/editor content. |
| `DataGridColumnHeader` | Styles both leaf and group header cells; HeaderTemplate customizes content. |
| `DataGridRowDetailsPresenter` | Styles expanded content; RowDetailsTemplate controls its content. |
| `DataGridGroupBoundaryPresenter` | Styles group subheaders and subtotals adjoining data rows; GroupHeaderTemplate/GroupFooterTemplate customize content. |
| `DataGridSummaryPresenter` | Fixed table summary area; SummaryTemplate customizes content. |
| `DataGridSummaryCellsPresenter` | Aligned aggregate cells using the existing DataGridCell theme. |
| `DataGridViewportPresenter` | Keeps captions/custom group and summary content inside the horizontal viewport. |
| `PART_GroupHeaders / PART_GroupFooters` | Row template parts surrounding cells and details with group content. |
| `PART_Summaries` | Grid template part below the body and above the pager. |
| `PART_HorizontalScroll` | Grid template part used to coordinate sticky cells and header spans. |
| `PART_Details` | Row template part presenting lazy details below its cells. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushScrim` | Scrim brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitBrushSurfaceSunken` | Surface Sunken brush from the active theme. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `DataGrid:empty` | State selector maintained by the control; use it in styles to customize that state. |
| `DataGrid:loading` | State selector maintained by the control; use it in styles to customize that state. |
| `DataGrid:no-header` | State selector maintained by the control; use it in styles to customize that state. |
| `DataGrid:paged` | State selector maintained by the control; use it in styles to customize that state. |
