# Tabs

## Overview

`Tabs` puts a strip of equal-width tabs above the content of whichever is selected. Swipe the content
sideways to move between them. It works on desktop, mobile, and browser targets; swiping is an
optional interaction, and pressing a tab selects its page directly.

## Examples

<Example
  example="tabs"
  poster="/snapshots/fig-tabs-light.png"
  posterDark="/snapshots/fig-tabs-dark.png"
  :height="600"
  caption="Swipe the page, or press a tab. The button inside the first page still takes an ordinary press."
  />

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

### Variants and strip placement

<Figure src="/snapshots/fig-tabs-variants-light.png" dark="/snapshots/fig-tabs-variants-dark.png" alt="Tabs in the line, pills and enclosed variants, and tabs with the strip on the left" />

```xml
<kit:Tabs Variant="Pills">
    <kit:Tab Header="Overview" />
    <kit:Tab Header="Activity" />
</kit:Tabs>

<kit:Tabs Variant="Line" TabStripPlacement="Left">...</kit:Tabs>
```

`Variant` has three values. `Line`, the default, draws a rule along the strip with a bar under the selected tab. `Pills` removes the rule and tints the selected tab as a pill. `Enclosed` puts the strip in a shallow track and raises the selected tab out of it.

`TabStripPlacement` moves the strip to the `Top`, `Bottom`, `Left` or `Right`. The rule and the selection bar move to the side that faces the content.

## Usage notes

### Not in this version

A strip that scrolls when there are more tabs than fit, and content that follows the finger during
the swipe. Use three to five tabs; past that, a `NavigationDrawer` is the better shape.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActivationMode` | [`TabActivationMode`](/csharp/tab-activation-mode) | `Automatic` | Automatic activation selects on arrow navigation. Manual activation waits for Enter or Space. |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Composable policy for swipe and imperative tab selection. |
| `IsFitted` | `bool` | `true` | Stretches headers to equal widths. False sizes each header to its content. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `LoopFocus` | `bool` | `true` | Arrow navigation wraps when true and skips disabled tabs. |
| `SelectedIndex` | `int` | `—` | Inherited from TabControl, along with ItemsSource and ContentTemplate. |
| `SelectedItem` | `object?` | `—` | Inherited from TabControl, along with ItemsSource and ContentTemplate. |
| `Tab.Content` | `object?` | `null` | What the tab selects. |
| `Tab.Header` | `object?` | `null` | What the tab shows in the strip. |
| `Variant` | [`TabsVariant`](/csharp/tabs-variant) | `Line` | Line, Pills or Enclosed. Each tab inherits it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects an allowed tab. |
| `SelectNext()` | `bool` | Moves one tab without crossing an edge. |
| `SelectPrevious()` | `bool` | Moves one tab without crossing an edge. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | The selected tab changed, with previous and current indexes. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Tabs`. Entries written as `Tabs:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Tabs:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:pills`, `:enclosed` | Pseudo-classes on `Tabs` and `Tab`, set from `Variant`. |
| `:strip-left`, `:strip-right`, `:strip-bottom` | Pseudo-classes on `Tab`, set from `TabStripPlacement`. |
| `Tabs` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
