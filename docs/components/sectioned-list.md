# Sectioned List

## Overview

`SectionedList` is a scrolling list of captioned groups that asks for more as its end comes into view
and says so when it has nothing to show. Settings, contacts and feeds are all built from it.

## Examples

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
        <kit:ListItem Value="On">Notifications</kit:ListItem>
        <kit:ListItem Value="Auto">Sync</kit:ListItem>
    </kit:ListSection>
</kit:SectionedList>
```

### ListSection

A `ListSection` is a header, a group of rows on one raised surface, and an optional footer line. It
derives from `HeaderedItemsControl`, so it takes `ItemsSource` and `ItemTemplate` as well as rows
written inline.

### Loading more

`LoadMoreCommand` runs, and `LoadMoreRequested` is raised, when the list is scrolled to within
`LoadMoreThreshold` pixels of its end. Set `IsLoadingMore` while the request is out: it shows a
progress ring under the last section and holds further requests until it clears. A list whose content
does not fill the viewport has no end to scroll to and never asks.

### EmptyState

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

`RequestLoadMore()` begins a load from scroll or code and suppresses duplicates until
`CompleteLoadMore()` is called. Both preserve bindings and return whether state changed.

## Usage notes

### Not in this version

Section headers that stick to the top while their section scrolls, and virtualization. Every row is
realized, which is right for settings and wrong for ten thousand contacts; for a long flat list use a
`ListBox`, or the [Data Grid](/components/data-grid).

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `EmptyContent` | `object?` | `null` | Shown when there are no sections. |
| `EmptyState.Content` | `object?` | `null` | An action, usually a button. |
| `EmptyState.Description` | `string?` | `null` | Why, and what to do about it. |
| `EmptyState.Icon` | `object?` | `null` | A glyph or image above the title. |
| `EmptyState.Title` | `string?` | `null` | What is missing, in a few words. |
| `IsLoadingMore` | `bool` | `false` | Shows a progress ring and holds further requests. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `ListSection.Footer` | `string?` | `null` | Explanatory text under the group. |
| `ListSection.Header` | `object?` | `null` | Caption above the group. |
| `ListSection.ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ListSection.ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `LoadMoreCommand` | `ICommand?` | `null` | Run when the list is scrolled near its end. |
| `LoadMoreCommandParameter` | `object?` | `null` | Passed to LoadMoreCommand. |
| `LoadMoreThreshold` | `double` | `120` | How close to the end, in pixels, counts as reaching it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CompleteLoadMore()` | `bool` | Ends the current load-more operation. |
| `RequestLoadMore()` | `bool` | Requests another page and marks the list busy until CompleteLoadMore. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `LoadMoreRequested` | `EventArgs` | Raised alongside LoadMoreCommand. |
| `LoadMoreCompleted` | `EventArgs` | CompleteLoadMore ended the busy state. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|SectionedList`. Entries written as `SectionedList:state` are selector forms: append the pseudo-class to the type selector, such as `kit|SectionedList:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `SectionedList`, `ListSection` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `SectionedList:loading-more` | State selector maintained by the control; use it in styles to customize that state. |
