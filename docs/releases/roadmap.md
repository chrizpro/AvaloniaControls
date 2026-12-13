# Roadmap and known gaps

**Known gaps** describe existing limits and the reasons behind them. **Component depth** separates
delivered options from proposed priorities for the next phase. Neither is a promise with a date.

## Known gaps, with the reason

Each of these changes a *model* rather than adding to a template, which is why they were left out
rather than half-built.

### Selection and input

| Gap | Why it is not there |
| --- | --- |
| **`Dropdown` has no type-ahead search and no multi-select.** | Both change the selection model, not just the template. [Dropdown](/components/dropdown#not-in-this-version) |
| **`Slider` is single-value.** | A range slider is a different value model, not a flag on this one. |
| **`Dial` has no fine-adjustment mode and no two-thumb range.** | Not built yet. [Dial](/components/dial) |
| **`ColorPicker` has no RGB or HSL number fields, eyedropper, recent colors or named colors.** | Not built yet. [Color Picker](/components/color-picker#not-in-this-version) |
| **`DateTimeField` and `TimeField` use the application theme's wheels, in a popup.** | They wrap the framework's pickers. Token-styled wheels in a sheet is the next step; the API will not change when it is done. [Date and Time Fields](/components/date-time-field#not-in-this-version) |

### Text

| Gap | Why it is not there |
| --- | --- |
| **`RichTextEditor` is a markdown editor, not a what-you-see editor.** | Avalonia has no `RichTextBox`, and building a formatted-run document means owning caret movement, selection across runs, input methods, undo, clipboard and accessibility — all of which come free from `TextBox`. [The reasoning, in full](/blog/markdown-not-wysiwyg) |
| **Its preview renders a subset of markdown.** | No tables, nested lists, footnotes or inline HTML. |

### Lists, grids and navigation

| Gap | Why it is not there |
| --- | --- |
| **`DataGrid` has no whole-row edit transaction.** | Cell drafts now have validation, commit and cancel. Transactions spanning multiple cells need a separate model. [Data Grid](/components/data-grid#not-in-this-version) |
| **`DataGrid` has no collapsible data-row groups or column reordering, and pages only the collection it is given.** | Nested row subheaders/subtotals, pinned/hidden columns, column-header groups, fixed headers/summaries and row details are available. For a remote source, hand it one page at a time. |
| **`SectionedList` has no sticky headers and no virtualization.** | Every row is realized, which is right for settings and wrong for ten thousand contacts; use a `ListBox` or the grid for those. |
| **`NavigationStack` has no edge swipe that follows the finger.** | The slide is a transition that runs to completion, not a gesture that tracks the pointer. [Navigation Stack](/components/navigation-stack#not-in-this-version) |
| **`NavigationDrawer` cannot be pulled open from the edge, and has no docked rail.** | Not built yet. [Navigation Drawer](/components/navigation-drawer#not-in-this-version) |
| **`Tabs` and `Carousel` commit a swipe on release.** | They do not drag the page. `Tabs` has no scrolling strip. |
| **`Sheet` has one resting detent at a time.** | You choose Content, Half or Large; there is no set of stops to drag between, because arbitrating "scroll the list" against "close the sheet" mid-gesture needs a gesture layer. |
| **`ActionSheet` is opened by setting `IsOpen`.** | Wiring that to a long press is left to the screen. |
| **`ToastHost` has no enter and exit animation or swipe to dismiss, and no safe-area inset.** | Not built yet. Give the host a bottom margin on a phone for now. [Toast Host](/components/toast-host#not-in-this-version) |

### Platform

| Gap | Why it is not there |
| --- | --- |
| **Nothing insets itself for a notch or a home indicator.** | It is the next piece of platform work, and the one thing the device frames on this site cannot show the absence of. Give a bottom-aligned control a margin for now. |

## Component depth

The next phase prioritizes options that help build different applications from the same controls.
A feature belongs in the library when it owns a value model, keyboard behavior, selection,
layout, or interaction that would otherwise be repeated in every application. Presentation and
application rules should be expressible through templates, slots, tokens, bindings, and callbacks.

### First delivered slice

Line and area charts now share linear and three stepped interpolation modes, missing-data handling,
and dashed strokes. Line charts also have circle, square, and diamond markers with independent fill
and outline. Area charts can fill to an explicit reference value and close separate runs across
missing observations. Their live examples expose interpolation and gap behavior.

See [Line Chart](/components/line-chart) and [Area Chart](/components/area-chart). These are available
options; the items below are proposed follow-on work, with no release dates.

### Added depth for beta testing

Bar, line, and area charts now accept named, styled, visible/hidden series on a shared category scale.
Bars support grouped and stacked layouts in both orientations, separate positive and negative
stacks, and application-accessible bar bounds. Area series overlap their fills.

Data-grid columns have independent text and cell-value predicate filters. Numeric fields support
commit timing, culture, rounding, keyboard stepping, and rejection of nonfinite input.
The grid also now supports pinned/hidden columns, nested spanning headers, nested row grouping with subtotals, fixed headers and summary rows, lazy expandable row details, validated cell drafts, and checkbox/radio row selection. Aggregate calculations include count, sum, average, min/max and callbacks; table summaries can cover filtered data, a page, or selected rows. Separate focused examples cover column pinning, header groups, details, editing, selection, and grouped totals.

Their live examples expose these options. Use the [manual testing guide](/releases/beta-testing)
to record behavior across desktop and browser before choosing a beta release.

### Priorities

| Order | Family | Behavior to build into the library | Extension points for application code |
| --- | --- | --- | --- |
| 1 | Charts | Extend the delivered category series model with axes; numeric and time X coordinates; tick labels; legend visibility; point hit testing with keyboard selection; tooltips; later zoom, pan and data decimation. | Tick and value formatters, tooltip templates, series styles, point activation commands, annotations supplied in data coordinates. |
| 2 | Selection and forms | Searchable selection, separate autocomplete and multi-select controls, asynchronous suggestions with cancellation, a range slider, date ranges and disabled-date rules. | Item and selected-value templates, suggestion providers, filtering predicates, validation rules and adornment slots. |
| 3 | Data grid and tree | Persisted column state, remote paging, whole-row edit transactions, collapsible row groups, column reordering and lazy tree expansion. Pinned/hidden columns, grouped headers and rows, subtotals, fixed headers/summaries, row details, cell drafts, column filters and multi-column sorting are delivered. | Filter editors and predicates, cell/group/summary/detail templates, group keys, aggregate callbacks, comparers, request callbacks, expansion loaders, edit validation. |
| 4 | Overlays and navigation | Focus restoration and dismissal policies where missing; docked drawers, scrolling tab strips, and shared gesture arbitration for sheets, pages and edge swipes. | Header/footer/action slots, content templates, commands and controlled open/selection state. |
| 5 | Specialized visualization | A separate node-and-edge graph model with pan/zoom, selection, node dragging and pluggable layouts, once a concrete graph use case is established. | Node/edge templates, supplied positions, layout providers, activation commands. |

For charts, build the shared coordinate and series layer before adding more chart names. That makes
legends, axes, tooltips, and selection consistent across line, area, bar, scatter, and bubble plots.
Smooth curves need an explicit interpolation choice that preserves extrema; they should not silently
imply values the data did not contain.

A remote grid needs an explicit request/result contract carrying sort, filter, page and total-count
state, together with cancellation. Handing the current local grid a server page is useful today,
but is not a replacement for that contract. Editing likewise needs commit/cancel and validation,
rather than only putting an editor in a cell.

### What users should be able to compose

Keep simple application-specific combinations in examples and recipes. Add a slot or callback to
an existing control when that is enough to support them.

| Need | Composition route |
| --- | --- |
| A button with an icon, count or custom label | Existing button content and icon slots, with a badge or text. |
| A user menu or account switcher | Avatar, dropdown/menu items and item templates. |
| A table status, action menu or always-visible editor | Existing `DataGridColumn.CellTemplate`, bound commands and a two-way editor. |
| Domain-specific filtering or ordering | Existing `DataGrid.Filter`, column comparers and `Refresh()` when captured state changes. |
| A settings group or summary surface | Card, list/settings rows, divider and existing header/footer content. |
| A brand-specific appearance | Token overrides and control themes. |
| A business validation rule | Existing custom or asynchronous validation callbacks. |

The library should still own difficult interaction. Multi-select, date ranges, graph navigation,
and remote paging have state and accessibility requirements that a few content slots cannot cover.

## Platform and release work

- **Safe-area insets.** `TopAppBar`, `BottomNavigation`, `Sheet`, `Alert` snackbars and `ToastHost` sit at
  screen edges. Insets and a screen keyboard covering a focused field remain platform priorities.
- **Shared gesture arbitration.** Edge swipes, drawer opening, pages following the finger and
  sheet drags from content need the same decision between scrolling and dragging.
- **A published release.** Pushing the `v0.1.0` tag; see [Versioning](/releases/versioning#releasing).

## What will not happen

Some absences are principles rather than gaps.

- **An operating-system switch.** Nothing in the library asks which OS it runs on, and nothing will.
  [The adaptive axis](/guide/adaptive).
- **A literal color in a template.** Every value resolves through a token.
- **A validation schema.** Rules live on controls; rules that belong to a model use
  `INotifyDataErrorInfo`. [Validation](/validation/).
- **A second implementation of what the framework already does.** Where Avalonia has the hard part —
  selection, virtualization, popups, tabs, trees — the control derives from it. [A blog post on why](/blog/derive-dont-rewrite).

## Asking for something

If you need something on this list, or something not on it, the most useful thing to say is what you
were trying to build. A missing model is a much better reason to add a control than a missing
property.
