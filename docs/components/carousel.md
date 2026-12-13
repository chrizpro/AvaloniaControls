# Carousel

## Overview

`Carousel` shows full-width pages one at a time. People move between them by swiping or dragging, by
pressing a dot, or, if you turn them on, with previous and next arrows. It can also move on its own.
Onboarding, image galleries, product highlights and card carousels are all this.

## Examples

<Example
  example="carousel"
  poster="/snapshots/fig-carousel-light.png"
  posterDark="/snapshots/fig-carousel-dark.png"
  :height="600"
  caption="Swipe or drag between the pages, press a dot, and try the arrows and automatic movement." />

```xml
<kit:Carousel SelectedIndex="{Binding Page}">
    <views:WelcomeView />
    <views:FeaturesView />
    <views:SignInView />
</kit:Carousel>
```

`Carousel` derives from Avalonia's own `Carousel`, so items, selection, the slide transition and
`Next()` / `Previous()` are the framework's. What it adds is the swipe, the dots, the arrows and
automatic movement.

For explicit intent, `MoveTo`, `MoveNext`, and `MovePrevious` return whether a move committed.
`IsLooping` wraps those methods and swipe navigation at either end. `CanSelectIndex` is the
composable guard; `PageChanged` and `OnPageChanged` are the observation and inheritance routes.

### Arrows

```xml
<kit:Carousel ShowArrows="True" IsLooping="True">
    ...
</kit:Carousel>
```

`ShowArrows` draws a previous and a next button over the pages. Swiping and the dots work either way;
the arrows are for people on a mouse or keyboard who expect something to press. Without
`IsLooping`, each arrow disables itself at its end. The arrows sit on top of the pages, so leave
about 44px of padding down each side of a page that has text near its edges.

### Automatic movement

```xml
<kit:Carousel AutoPlay="True" AutoPlayInterval="0:0:5" IsPaused="{Binding Paused}">
    ...
</kit:Carousel>
```

With `AutoPlay`, the carousel moves to the next page every `AutoPlayInterval` and wraps from the last
page to the first. It waits while the pointer is over it, focus is inside it or a finger is down, so a
page is never taken away mid-read, and a page someone chooses stays for a full interval. A small pause
button appears beside the dots; `IsPaused` is the same switch, two-way, so you can read or set it.
Automatic movement does not run at all when `KitPreferences.ReduceMotion` is on.

Motion that people cannot stop is an accessibility problem, so keep the pause button, and think twice
before autoplaying content people need to read.

### PageIndicator

The dots are a control of their own, for when the pages are something else: bind `Count` and
`SelectedIndex` and place it wherever the design wants it. Pressing a dot selects its page.

```xml
<kit:PageIndicator Count="4" SelectedIndex="{Binding Step}" />
```

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoPlay` | `bool` | `false` | Moves to the next page on a timer, wrapping at the end. Waits while hovered, focused or pressed, and is off under reduced motion. |
| `AutoPlayInterval` | `TimeSpan` | `00:00:05` | Time each page is shown. At least 200 milliseconds. |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Composable policy for swipe and imperative page selection. |
| `IsLooping` | `bool` | `false` | Wraps swipe and MoveNext/MovePrevious at either end. |
| `IsPaused` | `bool` | `false` | Holds automatic movement still. Two-way; the pause button toggles it. |
| `IsPlaying` | `bool` | `—` | True while the timer is actually advancing pages. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `PageIndicator.Count` | `int` | `0` | How many dots. |
| `SelectedIndex` | `int` | `0` | Inherited from Carousel, along with ItemsSource, PageTransition, Next() and Previous(). |
| `SelectedItem` | `object?` | `—` | Inherited from SelectingItemsControl. |
| `ShowArrows` | `bool` | `false` | Shows previous and next buttons over the pages. |
| `ShowIndicator` | `bool` | `true` | Whether the row of dots is shown. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AdvanceAutoPlay()` | `bool` | Moves one page forward the way a timer tick does, wrapping at the end. |
| `MoveNext()` | `bool` | Moves one page, respecting IsLooping. |
| `MovePrevious()` | `bool` | Moves one page, respecting IsLooping. |
| `MoveTo(int index)` | `bool` | Moves to an allowed page. |
| `PageIndicator.SelectIndex(int index)` | `bool` | Selects an allowed dot and preserves its binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `PageChanged` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | The current page changed. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |
| `PageIndicator.SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | A pointer or method selected a dot. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Carousel`. Entries written as `Carousel:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Carousel:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

| Token or style target | Purpose |
| --- | --- |
| `Carousel` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
