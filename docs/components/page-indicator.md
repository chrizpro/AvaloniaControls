# Page Indicator

## Overview

A row of dots showing the current position in a short sequence. It is built into [Carousel](/components/carousel)
and can also be used on its own.

## Examples

```xml
<kit:PageIndicator Count="5" SelectedIndex="{Binding CurrentPage, Mode=TwoWay}" />
```

<Example example="page-indicator" poster="/snapshots/fig-page-indicator-light.png" posterDark="/snapshots/fig-page-indicator-dark.png" :height="300" caption="Press a dot to select its page." />

The whole dot row takes pointer presses, including the spaces between dots. Bind `SelectedIndex`
to the page currently shown. `CanSelectIndex` can reject a pointer or method request when some
pages are locked.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Optional selection policy. |
| `Count` | `int` | `0` | Number of pages. |
| `DotSize` | `double` | `8` | Dot diameter and gap in pixels. |
| `SelectedIndex` | `int` | `0` | Two-way current page index. |
| `Spacing` | `double` | `8` | Dot diameter and gap in pixels. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects a valid, allowed index. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Reports previous and new index after selection through the control. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|PageIndicator`. Entries written as `PageIndicator:state` are selector forms: append the pseudo-class to the type selector, such as `kit|PageIndicator:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

| Token or style target | Purpose |
| --- | --- |
| `PageIndicator` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
