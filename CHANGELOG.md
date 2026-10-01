# Changelog

All notable changes to AvaloniaControls.Kit are recorded here. This project follows
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added
- Validation — rules for any form control (`kit:Validation.Rules`, or the short form
  `kit:Validation.Rule="required|email|min:8"`): required, min/max length, pattern, email, url,
  range, matches, custom and asynchronous rules; Eager, Aggressive, Lazy and Passive interaction
  modes; `Form`, `ValidationSummary` and `ValidationMessage`.
- `Badge` — `Count` capped at `MaxCount` (shown as `99+`) and hidden at zero unless `ShowZero`,
  and `Variant` (Danger, Primary, Neutral, Success, Warning).
- `Divider` — `Label` for a labelled break in a horizontal divider.
- `Switch` — `Content` is shown as the setting's name beside the track.
- `LinearProgress` — `Label`, `ShowValue`, `Fraction` and `ValueText`; the indeterminate state animates.
- Documentation: one-component figures for every component page, and pages for `LinearProgress`
  and `Tooltip`. The combined lists-and-feedback page is retired in their favour.

### Fixed
- `PinField.HasError` never reached the boxes: the error style lost to the boxes' own styles.
- `LinearProgress` bound its fill width to `Value`, so a value of 50 drew fifty pixels.
- Charts looked their theme brushes up without walking the tree and always drew in fallback colours.
- `Rating` stars did not render; they are now drawn paths bound to the theme.
- `Badge` stretched to the height of its row.
- The checkmark overflowed a small `CheckBox`.
- The `Snackbar` action was an unstyled framework button, unreadable on the snackbar surface.
- `TopAppBar` reserved an empty navigation slot beside a bare title.

- `Button` — `Variant` (Filled, Tonal, Outlined, Text, Danger, DangerOutlined), `Size`, `Shape`,
  `Icon`/`IconTemplate`/`IconPlacement`, `IsLoading`, `IsFullWidth`.
- `Dropdown` — `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, `Icon`, `IsClearable`,
  `IsLoading`, `ClearSelection()`, imperative open/close, selection policy and lifecycle hooks.
- `Dialog` — imperative `Open()` / `Close()`, cancellable opening and closing lifecycle, close
  reasons, custom header/footer regions, and protected virtual hooks for derived dialogs.
- `DataGrid` — ordered multi-column sorting through `SortDescriptions`, additive `Sort`,
  `ApplySorts`, `SortChanged`, and Ctrl/Command-header interaction.
- API depth pass for `Sheet`, `NavigationStack`, `Tabs`, `Pager`, `Stepper`, `PinField`,
  `ToastHost`, `Alert`, `Snackbar`, and `Card`: intent methods, lifecycle events, composable
  policies, detailed reasons, and protected virtual hooks where the control owns behavior.
- Library-wide API depth pass for fields, range controls, mobile selection and gesture controls,
  date/time/color pickers, `RichTextEditor`, lists, progress, and charts. Passive primitives and
  native Avalonia toggles remain intentionally declarative and framework-native.
- `Card` — header/media/body/expandable/footer/actions slots, `Variant` and `Elevation`,
  `IsClickable` with `Command`, `IsSelectable`/`IsSelected`, `IsExpandable`/`IsExpanded`,
  `IsLoading`, `IsBusy`, `EmptyContent`.
- Adaptive axis — `KitAdaptive` with the `FormFactor` (Compact/Medium/Expanded) and `InputMode`
  (Pointer/Touch) inherited attached properties, plus the `:width-compact`, `:width-medium`,
  `:width-expanded`, `:touch` and `:pointer` pseudo-classes on every control. Layout switches on
  window width and input modality, never on the operating system.
- On touch, every interactive control is raised to the `KitTouchTargetMin` (44px) floor and hover
  styles are suppressed rather than fired by a tap.
- `Dropdown` — `Presentation` (Auto/Popup/Sheet) and `SheetTitle`. In a compact window the anchored
  popup is replaced by a bottom sheet.
- `Slider` — `Size`, `Label`, `ShowValue`, `ValueFormat`, `ValueSuffix`, `DisplayValue`,
  `HelperText`, `ErrorText`, `ShowTicks`, `ShowValueTooltip`. Both orientations are templated, and
  the thumb grows from 18px to 26px on touch.
- `Sheet` — a bottom sheet with `IsOpen` (two-way), `Title`, `Detent` (Content/Half/Large),
  `ShowHandle`, `IsDismissable` and drag-to-dismiss. The first mobile-first control in the library.
  `SelectionSheet` now derives from it, so `Dropdown`'s sheet gained the drag for free.
- `RichTextEditor` — a markdown editor with a formatting toolbar, Ctrl+B/I/K shortcuts, a live
  preview and Edit/Split/Preview modes. `MarkdownSyntax` is public, so formatting can be applied
  from your own commands.
- `ProgressRing`, `Skeleton` and `SelectionSheet` primitives.
- Design token set with light and dark theme dictionaries, and `KitTheme` as the entry point.
- Documentation site with a live playground per control, each with a device frame that runs the
  playground at real phone and tablet dimensions with the mobile code path forced.

### Known gaps
- `RichTextEditor` stores markdown rather than a formatted-run document, and its preview renders a
  subset: no tables, nested lists, footnotes or inline HTML.
- `Sheet` has one resting detent, not a set of stops to drag between, and does not yet inset itself
  for safe areas.
- `Slider` is single-value. A range slider is a different value model, not a flag on this one.
- `Dropdown` has no type-ahead search and no multi-select. Both change the selection model rather
  than the template, so they are deliberately left out rather than half-built.
