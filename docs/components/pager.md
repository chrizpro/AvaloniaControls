# Pager

`Pager` shows full-width pages one at a time, moved between by swiping, with a row of dots underneath.
Onboarding, image galleries and card carousels are all this.

<Example
  example="pager"
  poster="/snapshots/fig-pager-light.png"
  posterDark="/snapshots/fig-pager-dark.png"
  :height="600"
  caption="Swipe between the pages, or press a dot."
  phoneOnly />

```xml
<kit:Pager SelectedIndex="{Binding Page}">
    <views:WelcomeView />
    <views:FeaturesView />
    <views:SignInView />
</kit:Pager>
```

`Pager` derives from `Carousel`, so items, selection, the slide transition and `Next()` /
`Previous()` are the framework's. What it adds is the swipe and the dots.

For explicit intent, `MoveTo`, `MoveNext`, and `MovePrevious` return whether a move committed.
`IsLooping` wraps those methods and swipe navigation at either end. `CanSelectIndex` is the
composable guard; `PageChanged` and `OnPageChanged` are the observation and inheritance routes.

## PageIndicator

The dots are a control of their own, for when the pages are something else: bind `Count` and
`SelectedIndex` and place it wherever the design wants it. Pressing a dot selects its page.

```xml
<kit:PageIndicator Count="4" SelectedIndex="{Binding Step}" />
```

## API

<Api :rows="[
  { name: 'ShowIndicator', type: 'bool', default: 'true', summary: 'Whether the row of dots is shown.' },
  { name: 'IsLooping', type: 'bool', default: 'false', summary: 'Wraps swipe and MoveNext/MovePrevious at either end.' },
  { name: 'CanSelectIndex', type: 'Func<int, bool>?', default: 'null', summary: 'Composable policy for swipe and imperative page selection.' },
  { name: 'SelectedIndex', type: 'int', default: '0', summary: 'Inherited from Carousel, along with ItemsSource, PageTransition, Next() and Previous().' },
  { name: 'PageIndicator.Count', type: 'int', default: '0', summary: 'How many dots.' },
  { name: 'PageIndicator.SelectedIndex', type: 'int', default: '0', summary: 'The marked dot. Binds two-way.' },
  { name: 'PageIndicator.DotSize / Spacing', type: 'double', default: '8', summary: 'Diameter of a dot, and the gap between them.' },
  { name: 'PageIndicator.CanSelectIndex', type: 'Func<int, bool>?', default: 'null', summary: 'Policy for pointer and imperative dot selection.' },
]" />

### Methods and events

<Api kind="methods" :rows="[
  { name: 'MoveTo(index)', type: 'bool', summary: 'Moves to an allowed page.' },
  { name: 'MoveNext() / MovePrevious()', type: 'bool', summary: 'Moves one page, respecting IsLooping.' },
  { name: 'PageIndicator.SelectIndex(index)', type: 'bool', summary: 'Selects an allowed dot and preserves its binding.' },
]" />

<Api kind="events" :rows="[
  { name: 'PageChanged', type: 'IndexSelectionChangedEventArgs', summary: 'The current page changed.' },
  { name: 'PageIndicator.SelectionCommitted', type: 'IndexSelectionChangedEventArgs', summary: 'A pointer or method selected a dot.' },
]" />
