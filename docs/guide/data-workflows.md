# Data workflows

This page covers six features for working with data: structured filters, hierarchical selection,
data views, a command palette, record editing and a tree grid. Each has a live example. They reuse
the grid's columns, its query and paging contracts, the validation rules and the dialog.

## At a glance

| Addition | Implementation | Live example |
| --- | --- | --- |
| Structured filters | Typed operands, comparison operators, inclusive ranges, boolean/enum choices, AND/OR constraints, staged Apply/Clear, remote descriptors and persisted view state. | [Grid filters](/playground/index.html?control=grid-filters) |
| Hierarchical selection | Shared hierarchy model, stable selected/excluded/expanded keys, ancestor-preserving search, single/independent/leaf/subtree selection and lazy loading with errors/retry/cancellation. | [Hierarchy](/playground/index.html?control=hierarchy-examples) |
| Data views | Shared query/page contracts for cards and lists; search/sort/filter, paging, append/prepend, stable selection, unknown counts, loading/cancel/error/retry/end states. | [Cards and lists](/playground/index.html?control=data-view-examples) |
| Command palette | Grouped actions, keyword search, accent folding, fuzzy ranking, custom scoring, keyboard activation, command policies and asynchronous execution. Composes with the existing dialog. | [Commands](/playground/index.html?control=command-palette-examples) |
| Record editing | Isolated drafts, change tracking, validation, asynchronous persistence, retained failures, save/cancel/restore, read-only policy and whole-row grid editors. | [Record and row editing](/playground/index.html?control=record-editing) |
| Tree grid | The same hierarchy model rendered through native grid columns, lazy expansion, sibling sorting and filters that retain ancestor paths. | [Tree grid](/playground/index.html?control=hierarchy-examples) |

## Structured grid filters

```csharp
var budget = new DataGridColumn
{
    Key = "budget",
    Header = "Budget",
    ValueSelector = item => ((Project)item).Budget,
    FilterValueKind = FilterValueKind.Number,
    FilterCriteria = new ColumnFilter(FilterJoin.And,
    [
        new FilterRule(FilterOperator.Between,
            new FilterValue(FilterValueKind.Number, Number: 100),
            new FilterValue(FilterValueKind.Number, Number: 500)),
    ]),
};
grid.Columns.Add(budget);
var editor = grid.CreateFilterEditor(budget);
```

`FilterChoices` supplies labeled typed values for enum-like fields; booleans get True/False
choices automatically. Text, finite numbers, calendar dates, UTC instants and time spans have
explicit comparison semantics. Empty means null or an empty string. `Between` includes both
bounds. Columns combine with AND; rules within a column use its `FilterJoin`.

Editors stage changes until Apply. Invalid values or reversed bounds display an error.
`ClearFilters()` removes text, predicate and structured filters. `ExportViewStateJson()` and
`ImportViewStateJson()` include structured criteria and use source-generated JSON metadata.
Older view-state JSON without criteria remains valid.

For remote grids, `DataGridQueryFilter.Criteria` carries the same model as local evaluation.
The application loader must apply those criteria **before paging**. It can use `Matches`
in memory or translate the operators to its service query. Local delegates are not serialized.
Use invariant input (`yyyy-MM-dd`, decimal point `.` and timestamps with an explicit offset).

## One hierarchy model, several views

```csharp
var model = new HierarchyModel { SelectionMode = HierarchySelectionMode.Subtree };
var department = new HierarchyNode("engineering", "Engineering");
department.Children.Add(new HierarchyNode("platform", "Platform"));
model.Roots.Add(department);

var selector = new TreeSelect { Model = model, SelectionMode = model.SelectionMode };
var tree = new HierarchicalTree { Model = model };
var grid = new TreeGrid { Model = model };
grid.Columns.Add(new DataGridColumn
{
    Key = "detail", Header = "Detail",
    ValueSelector = item => ((HierarchyNode)item).Data,
});
```

Keys must be unique and stable. Cycles and reused nodes are rejected. Children and labels
are observed. Single selects one node; Independent selects nodes separately; Leaf allows
loaded leaves only. Subtree stores included roots and excluded branches, so selecting a
parent also includes children loaded later. Partial checks summarize **loaded** selectable
nodes; they do not claim knowledge of unseen server data.

Search and filters retain ancestor paths and temporarily expand them. Clearing the query
restores the saved expansion keys. Search covers loaded nodes and does not fetch every branch.
Set `HasUnloadedChildren` and `LoadChildrenAsync` for lazy nodes. Errors retain the branch and
offer Retry; `CancelLoads()` cancels pending requests. A host owns the shared model's lifetime.

In `HierarchicalTree`, native Up/Down moves the active row; Right expands or enters children,
Left collapses or moves to the parent, and Space/Enter changes selection. TreeGrid uses
native grid cell navigation; its expansion buttons support native keyboard activation.
Sorts apply among siblings. TreeGrid selectors/templates receive `HierarchyNode`, not its
`Data` payload. The underlying `Grid` is exposed for column and view-state features.
Share a model when selection, expansion and the query should be shared between views.

## Data views and loading

```csharp
var model = new DataCollectionModel
{
    ItemKeySelector = item => ((Project)item).Id,
    SearchTextSelector = item => ((Project)item).Name,
    ValueSelector = (item, key) => key == "budget" ? ((Project)item).Budget : null,
    ItemsSource = projects,
};
var view = new DataView { Model = model, IncrementalLoading = true };
```

Local collections use `Sorts` and `Filters`. Remote loaders use the same `DataGridQuery` and
`DataGridPage` contracts as DataGrid. Set the loader and selectors before calling
`ReloadAsync()`. An unknown total is null, accompanied by `HasNextPage` in the returned page.
Search/filter/sort changes reset loading to the first page. Stable keys deduplicate appended
pages and retain selection independently of realized controls.

Manual Load more and Load previous are available in incremental mode. An optional pixel
`AutoLoadThreshold` enables forward scroll loading. Errors preserve loaded records and expose
Retry; cancellation also allows Retry. Request versions discard stale responses even when
a loader ignores cancellation. `CancelLoad()` and `Dispose()` belong to the host lifecycle.

List mode uses Avalonia's native vertical virtualization. Tiles use a wrapping panel and
are **not virtualized**. Prepending attempts to retain the list's previous scroll position;
variable-height content needs testing in your own app. Grid and DataView share query/page
contracts, not a shared remote cache. Remote sorting/filtering remains application-owned.

## Commands

```csharp
var palette = new CommandPalette();
palette.Commands.Add(new CommandEntry("export", "Export records",
    Group: "Actions", Keywords: "download csv",
    ExecuteAsync: async (_, token) => await ExportAsync(token)));
var dialog = palette.CreateDialog("Quick commands");
host.Children.Add(dialog);
dialog.IsOpen = true;
```

Search ranks label/keyword prefixes, substrings and fuzzy matches, with accent-insensitive
matching. `Score` can replace ranking; call `RefreshResults()` after changing its policy.
`ICommand.CanExecute` and optional `CanExecute` prevent unavailable actions. Command policy
changes refresh results. Up/Down chooses an enabled command, Enter runs it, double-click
activates it and Escape cancels/closes. Home/End retain caret behavior in the query field.

`CreateDialog` reuses modal focus trapping/restoration; add the returned dialog to the host.
The host chooses a global shortcut. For awaited completion, error reporting and cancellation,
supply `ExecuteAsync`; a plain `ICommand.Execute` has no awaitable completion contract.
Cancellation is cooperative and cannot undo an already-completed external side effect.

## Record and whole-row editing

```csharp
var session = new EditSession<Settings>(settings, value => value.DeepCopy())
{
    ValidateAsync = (draft, token) => ValidateSettingsAsync(draft, token),
    SaveDraftAsync = (draft, token) => SaveSettingsAsync(draft, token),
};
var editor = new RecordEditor { Session = session, EditorTemplate = settingsTemplate };
```

The copy strategy must isolate mutable members as deeply as the application needs.
Observable drafts update dirty state automatically; call `MarkChanged()` for other models.
Validation precedes persistence. Duplicate saves are prevented, failures retain the draft,
and accepted values change after success. Cancel restores accepted state and invalidates
pending acceptance; callbacks must respect cancellation. A draft changed while saving is
not accepted over the newer draft. Supply `AreEqual` to detect returning to original values.

`grid.CreateRowEditor(item)` builds a RecordEditor from writable columns, with custom
`EditTemplate`, parsing and `EditValidator` support. `EditValueCopy` isolates mutable cells.
Configure `PasteParser` for custom types or null cells whose type cannot be inferred.
Malformed default-editor text prevents saving.

Set `SaveRowAsync` to validate/persist the whole record in one application transaction;
the callback owns updating the row model. Remote grids require it. The convenience local
fallback calls each column setter and is not a rollback transaction. Configure the callback
when dependent setters, exceptions or concurrent changes require atomicity. The host decides
where to show the row editor; no extra edit column is inserted into every grid.

## Validation integration

Default value resolution now covers Autocomplete (including collection changes), TreeSelect,
range sliders and temporal range fields. Explicit `Validation.ValueProperty`
overrides take precedence. A range with both endpoints absent is empty for `required`.
Rules apply to accepted values; draft/domain errors remain the component's responsibility.
Autocomplete and temporal composites now expose a visible `ErrorText` slot, alongside
the existing attached errors and form summaries. A range slider remains a nonempty numeric pair;
use a custom rule for bounds or a required choice.

## Limits

There is no linked two-month calendar, month/year value contract, masked-field adapter, upload
transport adapter or persisted splitter. Small cosmetic variants and
specialist schedulers/Gantt/gallery controls are not included.

Hierarchy presentation uses native list/grid containers with labeled expand/check controls;
it does not introduce a full tree-specific automation peer. Test screen-reader, touch and keyboard behavior in your own app.
