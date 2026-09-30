# Data grid

A table of rows and columns with sorting, quick search, paging, selection, resizable columns and
templated cells.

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

## Sorting and search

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

## Columns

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

## Selection

`SelectedItem` binds two-way. `SelectedItems` holds every selected row, and `SelectionChanged` is
raised when either moves.

<Example
  example="data-grid-selection"
  poster="/snapshots/fig-data-grid-selection-light.png"
  posterDark="/snapshots/fig-data-grid-selection-dark.png"
  :height="620"
  caption="Double-click a row, or select one and press Enter, to raise RowActivated." />

| `SelectionMode` | Behaviour |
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

## Paging, loading and empty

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

## Live data

If `ItemsSource` raises `INotifyCollectionChanged`, the grid follows it, keeping the sort, the filter
and the selection. The grid listens only while it is on screen, so a long-lived collection does not
keep a closed view alive.

A bound text cell follows `INotifyPropertyChanged` on its item. The row's *position* does not: if a
change should re-sort or re-filter, call `Refresh()`.

## Not in this version

Stated so they read as decisions rather than oversights:

- **In-place editing.** There is no edit mode or commit/cancel cycle. A `CellTemplate` can hold a
  `CheckBox` or a `TextField` bound two-way, which covers the common case without one.
- **Grouping, frozen columns and column reordering.** Each changes the layout model rather than
  merely adding another option.
- **Server-side paging.** The view is built from the collection it is given. For a remote source,
  leave `PageSize` at zero and hand the grid one page at a time.

## API

### DataGrid

#### Properties

<Api :rows="[
  { name: 'ItemsSource', type: 'IEnumerable?', default: 'null', summary: 'The rows. Followed live if it raises INotifyCollectionChanged.' },
  { name: 'Columns', type: 'AvaloniaList<DataGridColumn>', summary: 'The columns, in display order. They are the XAML content of the control.' },
  { name: 'SelectedItem', type: 'object?', default: 'null', summary: 'The item of the selected row. Binds two-way.' },
  { name: 'SelectedItems', type: 'IList', summary: 'The item of every selected row.' },
  { name: 'SelectionMode', type: 'DataGridSelectionMode', default: 'Single', summary: 'None, Single, Multiple or Toggle.' },
  { name: 'FilterText', type: 'string?', default: 'null', summary: 'Quick search. Every term must appear in some searchable column.' },
  { name: 'Filter', type: 'Func<object, bool>?', default: 'null', summary: 'Predicate applied before FilterText.' },
  { name: 'PageSize', type: 'int', default: '0', summary: 'Rows per page. Zero turns paging off.' },
  { name: 'PageIndex', type: 'int', default: '0', summary: 'The zero-based page shown. Two-way, clamped to the last page.' },
  { name: 'PageCount / ItemCount', type: 'int', summary: 'Pages, and rows after filtering.' },
  { name: 'PageSummary', type: 'string', summary: 'The range on the current page, as the footer words it.' },
  { name: 'View', type: 'IReadOnlyList<object>', summary: 'The rows currently shown: filtered, sorted and paged.' },
  { name: 'SortColumn / SortDirection', type: '—', summary: 'The most recently added active sort.' },
  { name: 'SortDescriptions', type: 'IReadOnlyList<DataGridSortDescriptor>', summary: 'Active sorts in priority order.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Row density. Raised to the 44px floor on touch.' },
  { name: 'IsStriped', type: 'bool', default: 'false', summary: 'Tints every other row.' },
  { name: 'GridLines', type: 'DataGridLines', default: 'Horizontal', summary: 'None, Horizontal or All.' },
  { name: 'ShowHeader', type: 'bool', default: 'true', summary: 'Whether the header row is shown.' },
  { name: 'CanUserSort', type: 'bool', default: 'true', summary: 'Whether pressing a header sorts.' },
  { name: 'CanUserMultiSort', type: 'bool', default: 'true', summary: 'Whether Ctrl/Command plus a header press appends a sort.' },
  { name: 'CanUserResizeColumns', type: 'bool', default: 'true', summary: 'Whether header edges can be dragged.' },
  { name: 'IsLoading', type: 'bool', default: 'false', summary: 'Scrim and progress ring over the rows.' },
  { name: 'EmptyContent', type: 'object?', default: 'No rows to show', summary: 'Shown when there are no rows.' },
]" />

#### Methods

<Api kind="methods" :rows="[
  { name: 'Sort(column, direction, append)', type: 'void', summary: 'Sorts from code; append adds a secondary sort. ClearSort() restores source order.' },
  { name: 'ApplySorts(descriptors)', type: 'void', summary: 'Replaces the active sorts with an ordered descriptor sequence.' },
  { name: 'NextPage() / PreviousPage()', type: 'void', summary: 'Moves one page, stopping at either end.' },
  { name: 'Refresh()', type: 'void', summary: 'Rebuilds the view. Needed only when state captured by Filter, or the sort key of a row, changes.' },
  { name: 'ScrollIntoView(item)', type: 'void', summary: 'Scrolls a row on the current page into view.' },
]" />

#### Events

<Api kind="events" :rows="[
  { name: 'RowActivated', type: 'event', summary: 'A row was double-tapped, or Enter pressed on the selected row.' },
  { name: 'SelectionChanged', type: 'event', summary: 'The selected rows changed.' },
  { name: 'SortChanged', type: 'event', summary: 'The ordered set of active sorts changed.' },
]" />

### DataGridColumn

<Api :rows="[
  { name: 'Header', type: 'object?', default: 'null', summary: 'What the header shows.' },
  { name: 'Binding', type: 'IBinding?', default: 'null', summary: 'Produces the cell value. Compiled against the item type of ItemsSource.' },
  { name: 'ValueSelector', type: 'Func<object, object?>?', default: 'null', summary: 'The code-side alternative to Binding. Wins when both are set.' },
  { name: 'Format', type: 'string?', default: 'null', summary: 'A format specifier or a composite format string.' },
  { name: 'CellTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Builds the cell from the item of the row, in place of text.' },
  { name: 'Width', type: 'double', default: 'NaN', summary: 'Fixed width. NaN shares the leftover room by Flex.' },
  { name: 'Flex', type: 'double', default: '1', summary: 'Share of the leftover width.' },
  { name: 'MinWidth / MaxWidth', type: 'double', default: '64 / ∞', summary: 'Limits for layout and for dragging.' },
  { name: 'ActualWidth', type: 'double', summary: 'The width the grid settled on.' },
  { name: 'Alignment', type: 'HorizontalAlignment', default: 'Left', summary: 'Aligns the header and the cells.' },
  { name: 'IsSortable', type: 'bool', default: 'true', summary: 'Whether pressing the header sorts by this column.' },
  { name: 'IsResizable', type: 'bool', default: 'true', summary: 'Whether the header edge can be dragged.' },
  { name: 'IsSearchable', type: 'bool', default: 'true', summary: 'Whether FilterText looks in this column.' },
  { name: 'IsVisible', type: 'bool', default: 'true', summary: 'Whether the column is shown.' },
  { name: 'Comparer', type: 'IComparer?', default: 'null', summary: 'Custom ordering for the values of this column.' },
  { name: 'SortDirection', type: 'DataGridSortDirection', summary: 'None, Ascending or Descending. Set through DataGrid.Sort.' },
]" />

## Platform notes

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
