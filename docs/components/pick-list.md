# Pick list

Moves an ordered subset between available and chosen collections. It suits permission editors,
report columns and assignment screens where the resulting order matters.

```xml
<kit:PickList SourceItems="{Binding AvailableColumns}"
              TargetItems="{Binding ReportColumns}"
              SourceHeader="Available columns"
              TargetHeader="In the report"
              Moved="OnColumnsMoved" />
```

<Example example="pick-list" poster="/snapshots/fig-pick-list-light.png" posterDark="/snapshots/fig-pick-list-dark.png" :height="500" caption="Move one or many items between lists, then reorder the chosen collection." />

The control edits both supplied `IList` instances in place, so use mutable collections. Double-click
also moves an item. `ItemTemplate` is shared by both sides. Set `CanReorder="False"` when target
order has no meaning.

## API

<Api :rows="[
  { name: 'SourceItems / TargetItems', type: 'IList?', default: 'null', summary: 'Mutable available and chosen collections.' },
  { name: 'ItemTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Shared row template.' },
  { name: 'SourceHeader / TargetHeader', type: 'object?', default: 'Available / Chosen', summary: 'Content above each list.' },
  { name: 'CanReorder', type: 'bool', default: 'true', summary: 'Shows target ordering actions.' },
]" />

<Api kind="methods" :rows="[
  { name: 'MoveToTarget() / MoveToSource()', type: 'bool', summary: 'Moves selected items.' },
  { name: 'MoveAllToTarget() / MoveAllToSource()', type: 'bool', summary: 'Moves a whole collection.' },
  { name: 'MoveItems(items, direction)', type: 'bool', summary: 'Moves specified items programmatically.' },
  { name: 'MoveUp() / MoveDown()', type: 'bool', summary: 'Reorders selected target items.' },
]" />

<Api kind="events" :rows="[
  { name: 'Moved', type: 'EventHandler<PickListMovedEventArgs>', summary: 'Reports moved items and direction after the collections change.' },
]" />
