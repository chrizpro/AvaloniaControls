# Timeline

## Overview

Events in order down a line: an order's progress, a deployment's history, an activity feed. Set
`Mode="Stepper"` and the same control becomes a stepper: numbered steps toward a goal, with the current one
highlighted and the ones before it marked done.

## Examples

### Presentation and behavior options


<Example example="timeline-options" poster="/snapshots/fig-timeline-options-light.png" posterDark="/snapshots/fig-timeline-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Timeline ItemSpacing="8" ShowConnectors="False">
  <kit:TimelineItem Header="Build completed" Time="09:41" Content="All checks passed." />
  <kit:TimelineItem Header="Published" Time="09:45" />
</kit:Timeline>
```

`ItemSpacing` and `ShowConnectors` inherit into each `TimelineItem`; a local item setting overrides the group value. Spacing does not add a gap after the final entry, and the final connector stays hidden. `TimelineItem.HeaderTemplate` and `MarkerTemplate` provide data-driven title and marker slots. Existing body templates and time-column sizing remain available.

Displays an ordered history with time, marker, heading and arbitrary detail content.

```xml
<kit:Timeline TimeWidth="88">
  <kit:TimelineItem Header="Ordered" Time="Mon 09:41" Variant="Success">
    Two items, paid by card.
  </kit:TimelineItem>
  <kit:TimelineItem Header="Out for delivery" Time="Today" />
  <kit:TimelineItem Header="Delivered" Variant="Neutral">Not yet.</kit:TimelineItem>
</kit:Timeline>
```

<Example example="timeline" poster="/snapshots/fig-timeline-light.png" posterDark="/snapshots/fig-timeline-dark.png" :height="520" caption="Status variants and custom markers communicate state without constraining the event body." />

Use `ItemsSource` and an `ItemTemplate` for data-driven histories. `TimeWidth` aligns timestamps
across the collection; each item inherits it unless explicitly overridden.

### As a stepper

<Example example="timeline-stepper" poster="/snapshots/fig-timeline-stepper-light.png" posterDark="/snapshots/fig-timeline-stepper-dark.png" :height="620" caption="Move through the steps with Back and Next, turn the layout, and let people press a step." />

```xml
<kit:Timeline Mode="Stepper" Orientation="Horizontal" CurrentIndex="{Binding Step}">
  <kit:TimelineItem Header="Cart">Review your items.</kit:TimelineItem>
  <kit:TimelineItem Header="Shipping">Where should it go?</kit:TimelineItem>
  <kit:TimelineItem Header="Payment" HasError="{Binding PaymentRejected}">Card or invoice.</kit:TimelineItem>
  <kit:TimelineItem Header="Confirm">One last look.</kit:TimelineItem>
</kit:Timeline>
```

In a stepper, each entry becomes a numbered step. `CurrentIndex` counts from zero and binds two-way. The steps before it
show a check mark and a filled line, the one at it is highlighted, and the rest are outlined and dimmed. Set it past
the last step, or call `Complete()`, and every step is done; set it to -1 and none has started. Each step takes its
title from `Header` and a line of detail from its content, so it needs no extra parts. `HasError` marks a step whose
work was rejected, in the danger color with an exclamation mark, without disturbing the steps around it. A
custom `Marker` replaces the number.

`Orientation` runs the steps across the page, each with an equal share of the width, or down it, which is
the default. A stepper across the page suits a few short steps; down the page suits longer titles and
details. Only a stepper turns across. A history of events always runs down, and `Time` and `Alignment` are
for histories.

**Moving.** The stepper shows where you are, and your application moves it: bind `CurrentIndex`, or call `Next()`,
`Back()` or `MoveTo(index)`. `CanGoNext` and `CanGoBack` say whether there is somewhere to go, and
`CanMoveTo` is a policy that can refuse a move, such as stepping forward over invalid input.
`CurrentChanged` reports the old and new step. Set `IsInteractive` and people can press a step to go to it,
through the same policy.

A stepper shows progress; it holds no content. When each step has a page of its own, with Back and Next and a
rule that steps are reached in order, use [`Steps`](/components/steps), the wizard.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanGoBack` | `bool` | `—` | Whether `Back()` has somewhere to go. Read-only. |
| `CanGoNext` | `bool` | `—` | Whether `Next()` has somewhere to go. Read-only. |
| `CanMoveTo` | `Func<int, bool>?` | `null` | Policy for moving to a step. |
| `CurrentIndex` | `int` | `0` | The step the work has reached, from zero. Steps before it are done. Binds two-way. |
| `IsInteractive` | `bool` | `false` | Lets people press a step to make it current. |
| `ItemSpacing` | `double` | `26d` | Space below each entry except the final entry. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `Mode` | [`TimelineMode`](/csharp/timeline-mode) | `Events` | `Events`, a history, or `Stepper`, numbered steps with a current one. |
| `Orientation` | `Orientation` | `Vertical` | Down the page or across it. Applies to a stepper only. |
| `ShowConnectors` | `bool` | `true` | Whether lines connect timeline entries. |
| `TimelineItem.Content` | `object?` | `null` | Inherited from ContentControl. |
| `TimelineItem.HasError` | `bool` | `false` | Marks a step whose work was rejected, in a stepper. |
| `TimelineItem.Header` | `object?` | `null` | The title of the entry. |
| `TimelineItem.HeaderTemplate` | `IDataTemplate?` | `null` | Template for the entry title. |
| `TimelineItem.ItemSpacing` | `double` | `26` | Inherited gap after this item; ignored for the final entry. |
| `TimelineItem.Marker` | `object?` | `null` | A glyph inside a larger marker. Without one the marker is a dot. |
| `TimelineItem.MarkerTemplate` | `IDataTemplate?` | `null` | Template for custom marker content. |
| `TimelineItem.ShowConnectors` | `bool` | `true` | Whether this item's connector is shown. |
| `TimelineItem.StepText` | `string` | `—` | What a stepper marker shows: the number, a check, or an exclamation mark. Read-only. |
| `TimelineItem.Time` | `string?` | `null` | When it happened, as it should read: 09:41, Yesterday, 12 Mar. |
| `TimelineItem.TimeWidth` | `double` | `88` | Width of the time column. Set by the timeline. |
| `TimelineItem.Variant` | [`TimelineVariant`](/csharp/timeline-variant) | `Primary` | The marker's color. |
| `TimeWidth` | `double` | `80` | Shared width of the time column. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Back()` | `bool` | Moves a stepper to the previous step. |
| `Complete()` | `void` | Marks every step done. |
| `MoveTo(int index)` | `bool` | Moves a stepper to a step, if the index is valid and the policy allows it. |
| `Next()` | `bool` | Moves a stepper to the next step. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `CurrentChanged` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after `CurrentIndex` changes, with the old and new step. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Timeline`. Entries written as `Timeline:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Timeline:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Timeline`, `TimelineItem` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushSuccess` | Success brush from the active theme. |
| `KitBrushSurface` | Surface brush from the active theme. |
| `KitBrushWarning` | Warning brush from the active theme. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `TimelineItem:danger` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:has-header` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:has-marker` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:last` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:neutral` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:primary` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:success` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:timed` | State selector maintained by the control; use it in styles to customize that state. |
| `TimelineItem:warning` | State selector maintained by the control; use it in styles to customize that state. |
| `Timeline:stepper` | State selector maintained by the control; use it in styles to customize a stepper. |
| `Timeline:horizontal` | State selector maintained by the control; use it in styles to customize a stepper across the page. |
| `TimelineItem:completed`, `:current`, `:upcoming`, `:error` | State selectors maintained by each step of a stepper. |
