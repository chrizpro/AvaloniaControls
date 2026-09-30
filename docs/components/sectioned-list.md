# Sectioned list

`SectionedList` is a scrolling list of captioned groups that asks for more as its end comes into view
and says so when it has nothing to show. Settings, contacts and feeds are all built from it.

<Example
  example="sectioned-list"
  poster="/snapshots/fig-sectioned-list-light.png"
  posterDark="/snapshots/fig-sectioned-list-dark.png"
  :height="600"
  caption="Scroll to the end and more sections arrive. Empty it to see the empty state."
  phoneOnly />

```xml
<kit:SectionedList LoadMoreCommand="{Binding LoadMoreCommand}" IsLoadingMore="{Binding IsLoading}">
    <kit:SectionedList.EmptyContent>
        <kit:EmptyState Icon="✉" Title="No messages" Description="New conversations appear here." />
    </kit:SectionedList.EmptyContent>

    <kit:ListSection Header="Account" Footer="Signed in as mara@example.com">
        <kit:SettingsRow Value="On">Notifications</kit:SettingsRow>
        <kit:SettingsRow Value="Auto">Sync</kit:SettingsRow>
    </kit:ListSection>
</kit:SectionedList>
```

## ListSection

A `ListSection` is a header, a group of rows on one raised surface, and an optional footer line. It
derives from `HeaderedItemsControl`, so it takes `ItemsSource` and `ItemTemplate` as well as rows
written inline.

## Loading more

`LoadMoreCommand` runs, and `LoadMoreRequested` is raised, when the list is scrolled to within
`LoadMoreThreshold` pixels of its end. Set `IsLoadingMore` while the request is out: it shows a
progress ring under the last section and holds further requests until it clears. A list whose content
does not fill the viewport has no end to scroll to and never asks.

## EmptyState

`EmptyState` is what a screen shows in place of content it does not have: an icon, a title, a line of
explanation, and — as its content — a way forward. It is the intended `EmptyContent`, and it is
useful on its own for a failed load or a search with no results.

```xml
<kit:EmptyState Icon="☁" Title="You are offline" Description="Check the connection and try again.">
    <kit:Button Content="Retry" Command="{Binding RetryCommand}" />
</kit:EmptyState>
```

<Figure src="/snapshots/fig-empty-state-light.png" dark="/snapshots/fig-empty-state-dark.png" alt="Two empty states: offline, and no search results with a Clear search action" />

```xml
<kit:EmptyState Icon="⌕" Title="No results" Description="Nothing matched “borealis”.">
    <kit:Button Content="Clear search" Variant="Tonal" Command="{Binding ClearSearchCommand}" />
</kit:EmptyState>
```

## Not in this version

Section headers that stick to the top while their section scrolls, and virtualization. Every row is
realized, which is right for settings and wrong for ten thousand contacts; for a long flat list use a
`ListBox`, or the [data grid](/components/data-grid).

## API

### Properties

<Api :rows="[
  { name: 'LoadMoreCommand', type: 'ICommand?', default: 'null', summary: 'Run when the list is scrolled near its end.' },
  { name: 'LoadMoreCommandParameter', type: 'object?', default: 'null', summary: 'Passed to LoadMoreCommand.' },
  { name: 'LoadMoreThreshold', type: 'double', default: '120', summary: 'How close to the end, in pixels, counts as reaching it.' },
  { name: 'IsLoadingMore', type: 'bool', default: 'false', summary: 'Shows a progress ring and holds further requests.' },
  { name: 'EmptyContent', type: 'object?', default: 'null', summary: 'Shown when there are no sections.' },
  { name: 'ListSection.Header', type: 'object?', default: 'null', summary: 'Caption above the group.' },
  { name: 'ListSection.Footer', type: 'string?', default: 'null', summary: 'Explanatory text under the group.' },
  { name: 'EmptyState.Icon', type: 'object?', default: 'null', summary: 'A glyph or image above the title.' },
  { name: 'EmptyState.Title', type: 'string?', default: 'null', summary: 'What is missing, in a few words.' },
  { name: 'EmptyState.Description', type: 'string?', default: 'null', summary: 'Why, and what to do about it.' },
  { name: 'EmptyState.Content', type: 'object?', default: 'null', summary: 'An action, usually a button.' },
]" />

### Methods

`RequestLoadMore()` begins a load from scroll or code and suppresses duplicates until
`CompleteLoadMore()` is called. Both preserve bindings and return whether state changed.

### Events

<Api kind="events" :rows="[
  { name: 'LoadMoreRequested', type: 'EventArgs', summary: 'Raised alongside LoadMoreCommand.' },
  { name: 'LoadMoreCompleted', type: 'EventArgs', summary: 'CompleteLoadMore ended the busy state.' },
]" />
