# Segmented control

`SegmentedControl` is a track of mutually exclusive segments, one of which is selected: a view
switcher, a time range, a unit.

<Example
  example="segmented-control"
  poster="/snapshots/fig-segmented-control-light.png"
  posterDark="/snapshots/fig-segmented-control-dark.png"
  :height="600" />

```xml
<kit:SegmentedControl ItemsSource="{Binding Ranges}" SelectedItem="{Binding Range}" />
```

It is the container [`SegmentedButton`](/components/segmented-button) never had. A row of
`SegmentedButton`s leaves the exclusivity to you; this derives from `ListBox`, so one segment is
selected, `SelectedItem` and `SelectedIndex` bind two-way, and keyboard navigation is the framework's.

Segments share the width equally. Keep to two to five short labels; past that a `Dropdown` reads
better.

## API

<Api :rows="[
  { name: 'ItemsSource', type: 'IEnumerable?', default: 'null', summary: 'The segments. Inline SegmentedControlItem children work too.' },
  { name: 'SelectedItem / SelectedIndex', type: '—', summary: 'Inherited from ListBox. Both bind two-way.' },
  { name: 'ItemTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Builds the content of a segment.' },
  { name: 'CanSelectIndex', type: 'Func<int, bool>?', default: 'null', summary: 'Composable policy for imperative segment selection.' },
]" />

`SelectIndex()`, `SelectNext()`, and `SelectPrevious()` return whether selection committed.
`SelectionCommitted` exposes previous/current indexes and `OnSelectionCommitted` is the protected
extension hook.
