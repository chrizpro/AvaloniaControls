# Pager

`Pager` shows full-width pages one at a time, moved between by swiping, with a row of dots underneath.
Onboarding, image galleries and card carousels are all this.

<Example
  example="pager"
  poster="/snapshots/pager-light.png"
  posterDark="/snapshots/pager-dark.png"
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

## PageIndicator

The dots are a control of their own, for when the pages are something else: bind `Count` and
`SelectedIndex` and place it wherever the design wants it. Pressing a dot selects its page.

```xml
<kit:PageIndicator Count="4" SelectedIndex="{Binding Step}" />
```

## API

<Api :rows="[
  { name: 'ShowIndicator', type: 'bool', default: 'true', summary: 'Whether the row of dots is shown.' },
  { name: 'SelectedIndex', type: 'int', default: '0', summary: 'Inherited from Carousel, along with ItemsSource, PageTransition, Next() and Previous().' },
  { name: 'PageIndicator.Count', type: 'int', default: '0', summary: 'How many dots.' },
  { name: 'PageIndicator.SelectedIndex', type: 'int', default: '0', summary: 'The marked dot. Binds two-way.' },
  { name: 'PageIndicator.DotSize / Spacing', type: 'double', default: '8', summary: 'Diameter of a dot, and the gap between them.' },
]" />
