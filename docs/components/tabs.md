# Tabs

`Tabs` puts a strip of equal-width tabs above the content of whichever is selected. Swipe the content
sideways to move between them.

<Example
  example="tabs"
  poster="/snapshots/fig-tabs-light.png"
  posterDark="/snapshots/fig-tabs-dark.png"
  :height="600"
  caption="Swipe the page, or press a tab. The button inside the first page still takes an ordinary press."
  phoneOnly />

```xml
<kit:Tabs SelectedIndex="{Binding Tab}">
    <kit:Tab Header="Overview"><views:OverviewView /></kit:Tab>
    <kit:Tab Header="Activity"><views:ActivityView /></kit:Tab>
    <kit:Tab Header="Files"><views:FilesView /></kit:Tab>
</kit:Tabs>
```

`Tabs` derives from `TabControl` and `Tab` from `TabItem`, so `ItemsSource`, `SelectedItem`,
`SelectedIndex`, `ContentTemplate` and keyboard navigation are the framework's.

The swipe takes the pointer only once a drag has clearly become horizontal. A press on a button in the
page is still a press, and a mostly vertical drag is left for a list to scroll.

Call `SelectIndex`, `SelectNext`, or `SelectPrevious` for intent-driven navigation. Set
`CanSelectIndex` to reject a destination for swipe and method calls without subclassing; override
`OnSelectionCommitted` when building a reusable tab family.

## Not in this version

A strip that scrolls when there are more tabs than fit, and content that follows the finger during
the swipe. Use three to five tabs; past that, a `NavigationDrawer` is the better shape.

## API

<Api :rows="[
  { name: 'Tab.Header', type: 'object?', default: 'null', summary: 'What the tab shows in the strip.' },
  { name: 'Tab.Content', type: 'object?', default: 'null', summary: 'What the tab selects.' },
  { name: 'SelectedIndex / SelectedItem', type: '—', summary: 'Inherited from TabControl, along with ItemsSource and ContentTemplate.' },
  { name: 'CanSelectIndex', type: 'Func<int, bool>?', default: 'null', summary: 'Composable policy for swipe and imperative tab selection.' },
]" />

### Methods and events

<Api kind="methods" :rows="[
  { name: 'SelectIndex(index)', type: 'bool', summary: 'Selects an allowed tab.' },
  { name: 'SelectNext() / SelectPrevious()', type: 'bool', summary: 'Moves one tab without crossing an edge.' },
]" />

<Api kind="events" :rows="[
  { name: 'SelectionCommitted', type: 'IndexSelectionChangedEventArgs', summary: 'The selected tab changed, with previous and current indexes.' },
]" />
