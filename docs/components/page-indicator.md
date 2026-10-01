# Page indicator

A row of dots showing the current position in a short sequence. It is built into [Pager](/components/pager)
and can also be used on its own.

```xml
<kit:PageIndicator Count="5" SelectedIndex="{Binding CurrentPage, Mode=TwoWay}" />
```

<Example example="page-indicator" poster="/snapshots/fig-page-indicator-light.png" posterDark="/snapshots/fig-page-indicator-dark.png" :height="300" caption="Press a dot to select its page." />

The whole dot row takes pointer presses, including the spaces between dots. Bind `SelectedIndex`
to the page currently shown. `CanSelectIndex` can reject a pointer or method request when some
pages are locked.

## API

<Api :rows="[
  { name: 'Count', type: 'int', default: '0', summary: 'Number of pages.' },
  { name: 'SelectedIndex', type: 'int', default: '0', summary: 'Two-way current page index.' },
  { name: 'DotSize / Spacing', type: 'double', default: '8 / 8', summary: 'Dot diameter and gap in pixels.' },
  { name: 'CanSelectIndex', type: 'Func<int, bool>?', default: 'null', summary: 'Optional selection policy.' },
]" />

<Api kind="methods" :rows="[
  { name: 'SelectIndex(index)', type: 'bool', summary: 'Selects a valid, allowed index.' },
]" />

<Api kind="events" :rows="[
  { name: 'SelectionCommitted', type: 'IndexSelectionChangedEventArgs', summary: 'Reports previous and new index after selection through the control.' },
]" />
