# List item

A touch-friendly application row with leading, supporting, and trailing slots.

```xml
<kit:ListItem LeadingContent="●" SupportingText="Manage notification preferences." TrailingContent="›">Notifications</kit:ListItem>
```

![List item](/snapshots/list-item-light.png)

`ListItem` exposes `LeadingContent`, `SupportingText`, `TrailingContent`, and two-way `IsSelected`.
`Select()`, `Deselect()`, and `ToggleSelection()` preserve that binding. `SelectionChanged` and
`OnSelectionChanged` provide observation and inheritance without turning the row into a button.
