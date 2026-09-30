# List item

A touch-friendly application row with leading, supporting, and trailing slots.

```xml
<kit:ListItem LeadingContent="●" SupportingText="Manage notification preferences." TrailingContent="›">Notifications</kit:ListItem>
```

<Figure src="/snapshots/fig-list-item-light.png" dark="/snapshots/fig-list-item-dark.png" alt="Four list items on a surface: plain, with leading and trailing content, and selected" />

`ListItem` exposes `LeadingContent`, `SupportingText`, `TrailingContent`, and two-way `IsSelected`.
`Select()`, `Deselect()`, and `ToggleSelection()` preserve that binding. `SelectionChanged` and
`OnSelectionChanged` provide observation and inheritance without turning the row into a button.

```xml
<kit:ListItem Content="Storage" SupportingText="12.4 GB of 15 GB used" LeadingContent="▤" TrailingContent="83%" />
<kit:ListItem Content="Selected row" SupportingText="IsSelected is two-way" IsSelected="{Binding IsCurrent}" />
```

Every slot is optional; a row with no leading or trailing content closes up around its text.
