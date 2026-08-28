# Changelog

All notable changes to AvaloniaControls.Kit are recorded here. This project follows
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added
- `Button` — `Variant` (Filled, Tonal, Outlined, Text, Danger, DangerOutlined), `Size`, `Shape`,
  `Icon`/`IconTemplate`/`IconPlacement`, `IsLoading`, `IsFullWidth`.
- `Dropdown` — `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, `Icon`, `IsClearable`,
  `IsLoading`, `ClearSelection()`.
- `Card` — header/media/body/expandable/footer/actions slots, `Variant` and `Elevation`,
  `IsClickable` with `Command`, `IsSelectable`/`IsSelected`, `IsExpandable`/`IsExpanded`,
  `IsLoading`, `IsBusy`, `EmptyContent`.
- `ProgressRing` and `Skeleton` primitives.
- Design token set with light and dark theme dictionaries, and `KitTheme` as the entry point.
- Documentation site with a live playground per control.

### Known gaps
- `Dropdown` has no type-ahead search and no multi-select. Both change the selection model rather
  than the template, so they are deliberately left out rather than half-built.
