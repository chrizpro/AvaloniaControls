# List item

## Presentation and behavior options

Related design reference: [MUI ListItem API](https://mui.com/material-ui/api/list-item/). These options use Avalonia properties and templates rather than React slots.

<Example example="list-item-options" poster="/snapshots/fig-list-item-options-light.png" posterDark="/snapshots/fig-list-item-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:ListItem Content="Design review" SupportingText="Today at 10:00"
              LeadingContent="AM" TrailingContent="Today" IsDense="True" />
```

`LeadingContentTemplate` and `TrailingContentTemplate` render arbitrary slot data. `IsDense=true` reduces padding while retaining a 44px minimum row height. This is a presentation row: it does not add automatic collection selection or a click command. Use [List](/components/list) and `ListRow` for list-owned selection.

<Api :rows="[
  { name: 'LeadingContentTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for leading content.' },
  { name: 'TrailingContentTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for trailing content.' },
  { name: 'IsDense', type: 'bool', default: 'false', summary: 'Uses compact row spacing.' },
]" />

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
