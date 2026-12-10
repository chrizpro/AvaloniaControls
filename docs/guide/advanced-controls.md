# Advanced controls

This page covers the richer inputs, selection controls, data features and chart interactions in the
kit. Each one is built for Avalonia and uses ordinary properties, events and templates.

## Try them

These examples run the real controls. Pick one, press **Try it**, and interact with it.

| Example | What to try |
| --- | --- |
| [Inputs](/playground/index.html?control=input-depth) | Date shortcuts, typed drafts, Apply/Cancel, unavailable time choices, adornments, automatic textarea sizing, fractional ratings and slider marks. |
| [Ranges](/playground/index.html?control=range-examples) | Two-thumb and logarithmic sliders, date ranges, date-and-time values, overnight time ranges and timestamp ranges. |
| [Autocomplete](/playground/index.html?control=autocomplete-examples) | Asynchronous search, duplicate labels with distinct keys, multiple selection, collapsed tokens and free text tags. |
| [Data Grid](/playground/index.html?control=remote-grid) | Remote pages, selection across pages, asynchronous editing, cell selection/copy, CSV, column chooser and saved layouts. |
| [Tree](/playground/index.html?control=tree-examples) | Lazy children, propagated checks, indeterminate parents and F2 label editing. |
| [Charts](/playground/index.html?control=chart-interaction) | Tooltips, keyboard highlights, legend toggles, wheel zoom, Ctrl+drag pan, Shift+drag region selection, reference labels and composed bars/lines. |
| [Composition](/playground/index.html?control=composition-examples) | Avatar overflow, badge placement, button groups, step states, focus tooltips, reduced motion, data pagination and searchable transfer lists. |

<Example example="input-depth" poster="/images/advanced-examples.svg" :height="760" caption="Drafts, validation and richer field presentations." />

## What each control offers

| Component | New behavior and APIs |
| --- | --- |
| `DateTimeField` | `IncludeTime` (a time picker under the date, so one value carries both), `Is24Hour`, `MinuteIncrement`, `UseTextEntry`, `RequireConfirmation`, `PreserveInvalidValue`, `ReferenceValue`, `DraftValue`, `ValidationReason`, `Shortcuts`, `PreviewChanged`, `Accepted`, `Canceled`, `ValidationChanged`; past/future and year/month exclusions. Up/Down changes the date section under the caret. Calendar exclusions are evaluated around the displayed month. |
| `TimeField` | The same draft/accept/cancel lifecycle, text entry and shortcuts; `UseDigitalList`, `DigitalIncrement`, `HideUnavailableTimes`. Disabled choices enforce existing bounds/exclusions. Overnight minimum/maximum intervals are supported. |
| `DateRangeField`, `TimeRangeField`, `DateTimeRangeField` | Atomic endpoint pairs, read-only state, duration bounds and acceptance/cancellation. Date ranges allow configurable open endpoints; time ranges optionally cross midnight. Timestamp duration measures elapsed time across DST. Configure endpoint fields through `Start` and `End`. |
| `ColorField` | `RequireConfirmation`, `DraftColor`, `CanSelectColor`, preview/accept/cancel events and Apply/Cancel actions. Live selection remains the default. |
| `TextField` | Leading/trailing content and templates, `IsRequired`, `RequiredMarker`, `ReserveHelperSpace`. The required marker describes the field; attach a validation rule to enforce required input. |
| `TextArea` | `AutoSize`, `MinRows`, `MaxRows`; wrapped text grows the editor within its bounds. |
| `Rating` | Fractional `Precision`, hover value/event, empty geometry, selected-symbol-only emphasis and value formatting. A native range-value automation provider exposes the value. |
| `Slider` | Named marks, marks-only snapping, label presentation modes, track presentation modes and display formatting/scaling. Native gestures produce previews and one completion event with a source; Escape cancels an active gesture. |
| `Slider` (range) | `IsRange` adds a second thumb: `UpperValue`, `MinimumDistance`, `AllowThumbSwap`, a logarithmic `Mapping`, atomic preview, commit and cancel events, and a separate automation value for each thumb. F6 switches the keyboard thumb. |
| `Autocomplete`, `TagsInput` | Separate query/highlight/selection, stable item keys, asynchronous loading with cancellation/debounce/stale-response protection, loading/error/retry, option templates, group label prefixes, custom values, disabled-option policies, multiple selection and removable tokens. `MaximumSelections` limits values; `TokenLimit` controls collapsed display. Focus, Escape, Tab and popup policies are configurable. |
| `Tabs` | Overflow scroll buttons and header scrollbar policy; selected tabs are brought into view. |
| `Progress` | Four variants (`Linear`, `Circular`, `Gauge`, `Segmented`), `BufferValue` and `BufferBrush` on a bar, and `Minimum`/`Maximum` normalization through `Fraction`. |
| `Skeleton` | `Animation` (wave, pulse, none) and size inference from control content without rendering that content. |
| `Alert` | The snackbar presentation, with `AutoHideDuration`, pausing while the pointer, focus or the window is away, and an action. |
| `Breadcrumb` | Configurable items before/after the collapsed segment and an accessible expand label. |
| `Steps`, `StepItem` | Explicit completed, skipped and optional states, plus vertical presentation. |
| `NavigationDrawer` | Four edges; overlay, persistent, permanent and rail modes; rail content, responsive breakpoint and optional edge swipe. Focus trapping applies to overlay mode. |
| `TopAppBar` | Optional elevation/hiding driven by a `ScrollSource`. |
| `BottomNav` | Always, selected-only or hidden labels while retaining accessible names. |
| `SpeedDial` | Open icon, focus/hover opening options and arrow/Home/End navigation between actions. |
| `Tooltip` | Focus opening, delayed leaving, recent-open timing, touch hold/leave delays, pointer access to the tooltip, accessible description and Escape dismissal. |
| `AvatarGroup`, `BadgeDecorator`, `ButtonGroup` | Avatar overlap/surplus counts, a content badge anchored to a corner, and shared button size/variant/orientation with joined corners. |
| `Popover` | A Kit entry point over Avalonia's native `Flyout`, with `OpenFor`, lifecycle events, placement and cancelable closing. |
| `DataPaginator` | Rows per page, first/previous/next/last, row-count summaries and unknown-total support. Separate from page-content navigation. |
| `Carousel`, `PageIndicator` | Dot, text and progress presentations; keyboard index selection on the indicator. |
| `PickList` | Search fields, selected/visible counts and select-all-visible actions. Move-all acts on visible filtered items. |
| `Timeline` | Left, right and alternating alignment, with opposite content/template. |
| `DataGrid` | Remote query/page loading, cache/reload, loading failures, stable include/exclude row selection, asynchronous save, cell-range selection/copy/paste, CSV, column chooser, keyboard column reordering, view-state persistence and row-specific heights. |
| `TreeNode` | Checkboxes with partial parent state and loaded-child propagation, lazy child loading with cancellation/error state, validated asynchronous renaming and guarded moves of mutable node collections. |
| Charts | Shared axis/category labels and formatting, logarithmic value normalization, reference lines/labels, stable series IDs, hit tooltips, axis tooltips, keyboard highlight/activation, accessible data text, legend visibility, linked highlights, zoom/pan and rectangular region selection. `ComposedChart` combines bar, line and area series. |
| Shared preferences | Inherited `KitPreferences.ReduceMotion` for loading animations and `KitPreferences.Strings` for selected default action/status labels. |

## Using the new contracts

### Picker drafts and acceptance

```csharp
var date = new DateTimeField
{
    UseCalendar = true,
    UseTextEntry = true,
    RequireConfirmation = true,
    DisablePast = true,
    DateFormat = "yyyy-MM-dd",
};
date.Shortcuts.Add(new PickerShortcut<DateTimeOffset>(
    "Next week", () => DateTimeOffset.Now.AddDays(7), Accept: false));
date.Accepted += (_, change) => SaveDate(change.Value);
date.ValidationChanged += (_, validation) => ShowReason(validation.Reason);
```

`PreviewValue`, `Accept` and `Cancel` also support application-owned actions. Draft events include
the change source; shortcuts include their label. `Accepted` describes an acceptance action,
which can accept an unchanged value. Existing `SetDate`/`SetTime` and committed events remain
available for imperative changes. Binding updates are not user acceptance events.

Text entry is an additional editor beside the native picker. Parsing follows `DateFormat` or
`TimeFormat` and the current culture. Incomplete or malformed input reports a structured reason.
`PreserveInvalidValue` allows a bound invalid value to remain visible with validation feedback.

Range fields commit their parent value after both endpoints and the interval pass validation.
Their child fields can have independent drafts and actions; those child actions do not commit the
parent range. Date-only fields use calendar dates; timestamps use the configured timezone.

### Search and tags

```csharp
var people = new Autocomplete
{
    IsMultiple = true,
    MaximumSelections = 5,
    TokenLimit = 2,
    ItemKeySelector = item => ((Person)item).Id,
    ItemLabelSelector = item => ((Person)item).Name,
};
people.LoadItemsAsync = async (query, cancellation) =>
    (await repository.SearchPeople(query, cancellation)).Cast<object>().ToArray();
```

Return stable keys, including for objects recreated by each request. Set `OptionTemplate` for richer
result rows. `TagsInput` enables multiple selection and custom text by default. Plain callback
settings should be assigned before use; call `RefreshResults` after changing filtering callbacks.
The query is independent of a programmatically assigned selected item.

### Remote grid and persistence

Give every column a stable, unique `Key` and supply a `RowKeySelector` for persistent selection.
`DataSource` receives page, size, search, sort keys and column text filters and returns a
`DataGridPage`. A null total uses `HasNextPage` instead. The server owns sorting/filtering/paging;
the loaded page is not paged a second time. Arbitrary predicate filters and grouping callbacks
are not serialized into remote queries.

`SaveEditAsync` returns null on success or an error message. The callback owns persistence **and
updating the row model**. Rejected saves retain the edit draft. Refresh or call
`ReloadAsync(invalidateCache: true)` after changes that invalidate cached remote pages.

`SelectedRowKeys` represents included keys. `SelectAllMatchingRows` switches to an include-all
model with `ExcludedRowKeys`; the application should use the same query when applying bulk
actions and reset selection when switching datasets.

`CopySelectedCells` produces tab-separated text. Supply a column `PasteParser`, `ValueSetter` and
`EditValidator` for writable cells. Paste validates the complete block before writes;
`PasteCellsAsync` uses asynchronous save callbacks. Writes are sequential, **not a transaction**:
an exception, cancellation or rejected server save can leave earlier cells saved. Implement a
server batch transaction outside the grid if atomic persistence is required.

`ExportCsv` protects formula-like values by default. Client data exports filtered rows; remote
data exports the **loaded page**, not the entire remote dataset. `SaveViewState`/`RestoreViewState`
and their JSON helpers preserve column layout, sorting, filters and paging by column key.
`CreateColumnChooser` supplies keyboard-accessible visibility and reorder actions.

### Charts and accessibility

Set `ShowAxisLabels`, `CategoryLabels` and `ValueAxis`; reserve room with `PlotPadding`.
Use `ChartAxis.LabelFormatter` for units or dates represented by numeric values. Positive values
and positive bounds are required for logarithmic axes. `ComposedChart` shares category positions;
a series may use a separate value scale, but secondary axis furniture is not generated.

Use stable `ChartSeries.Id` values for linked highlights. A `ChartLegend` toggles series visibility.
`HighlightChanged` and `ItemActivated` support application actions; `Highlight(seriesId, index)`
links other charts. `GetAccessibleData` supplies values and labels for a text alternative. Keep a visible table or
text summary beside the chart when values are central to the task, as the playground does.

Wheel or +/- zooms, Ctrl+drag pans, Escape resets, and Shift+drag selects a region when
`EnableBrushSelection` is enabled. Region X values are normalized category coordinates;
value bounds follow the value scale. This is a Cartesian interaction foundation, not a full
touch gesture or navigator subsystem.

## Limits

These are things the controls do not do today. They are listed here so you can plan around them.

| Component | Remaining gap / reason |
| --- | --- |
| Date/time fields | No full masked section editor, section-selection API, linked multi-month range calendar, week-number/day slots, alternate calendar engine or separate hour/minute/second digital columns. Text/caret editing and the native picker cover the first implementation. |
| Range fields | Independent endpoint surfaces rather than a single drag-to-select calendar. No timezone conversion for date-only ranges. |
| Text fields | No automatic form-wide required validation or full label-notching variant system. Required enforcement stays in the validation layer. |
| Rating | Value provider added, but no new live-region announcement subsystem or verified screen-reader interaction. |
| Slider | `Scale` on the existing slider transforms displayed values only. Use `Mapping` on a range slider for actual nonlinear mapping. Named-mark labels on the existing slider are horizontal; no vertical mark-label layout. |
| Search selection | Groups are label prefixes, not sticky group headings. No inline completion, drag-reordered tokens or custom token template. No claim of browser/native combobox automation parity. |
| Tabs | Scroll buttons and native scrolling; no overflow dropdown or custom animated indicator geometry. |
| Progress | Buffered loading added; no separate reverse-query progress animation. |
| Skeleton | Infers control size, not text/font/image semantics from arbitrary data objects. |
| Alert as a snackbar | Window-inactivity pausing applies to native windows. Browser document visibility is not wired into it. |
| Breadcrumb | Configurable collapse retained; no separate breadcrumb popup menu. |
| Steps | State/orientation added; application logic owns optional/skipped workflow and content panels. |
| Drawer | Basic edge press/release swipe, not velocity physics, swipe discovery or nested scroll gesture arbitration. |
| App bars / bottom navigation / speed dial | Scroll and navigation behavior added; no platform safe-area service or sophisticated scroll-hysteresis controller. |
| Tooltip | No pointer-following placement mode. |
| Avatar / badge / button grouping | No shape-specific circular badge offsets or automatic preservation/restoration of every local button style when grouping. |
| Popover / menus / dialog | Native flyout/menu behavior and the existing dialog focus/close policies remain the basis; no parallel positioning engine or web-style slot APIs. |
| Pagination / transfer list | No arbitrary pagination token renderer; transfer lists load their data locally rather than through a remote loader. |
| Segmented controls | Existing native `ListBox.SelectionMode`/`SelectedItems` already supplies multiple selection. No duplicate selection API was added. |
| Grid | No row/column spans, pointer-drag column reordering, spreadsheet formulas, XLSX or print exporter. The chooser supports keyboard reordering; CSV is the implemented export. Remote caches have explicit invalidation, not eviction/TTL policy. Clipboard batches are not transactional. |
| Tree | No model-wide checkbox aggregation across unloaded/unrealized children, drag-and-drop or keyboard structural reordering. `MoveTo` applies to mutable node collections; bound hierarchies must move through their model. Failed lazy loads expose `LoadError` and retry by collapse/re-expand, not a built-in retry row. |
| Charts | No dedicated time-axis engine, percent-stack layout, pie gap/label layout, multiple scatter-series model, secondary-axis rendering, touch pinch or navigator strip. Specialized/custom axes can use formatting/provider APIs but are not a full axis engine. Keyboard/text alternatives are added; a complete point-by-point automation tree is deferred. |
| Motion / localization | Applications forward platform motion settings. Reduce motion currently covers loading animations, not every transition. Default strings cover picker/color actions and search statuses, not all component messages or range action labels. |
