# Swipe Action Row

## Overview

`SwipeActionRow` reveals contextual actions with a horizontal drag. `RevealSide` is two-way, so a
view model can open or close either edge as well.

## Examples

<Example example="swipe-action-row" poster="/snapshots/fig-swipe-action-row-light.png" posterDark="/snapshots/fig-swipe-action-row-dark.png" :height="560" phoneOnly />

```xml
<kit:SwipeActionRow RevealSide="Trailing" TrailingActions="Delete">Message preview</kit:SwipeActionRow>
```

Use `RevealLeading()`, `RevealTrailing()`, or `CloseActions()` from code. `CanRevealSide` can reject
an edge—for example, suppressing Delete for a protected row—and `RevealChanged` plus
`OnRevealChanged` expose the committed state.

The figure shows a row at rest and with each edge revealed. Leading actions are for the gentle
action (mark as read, pin); trailing actions for the destructive one, so that the direction that is
easiest to swipe by accident is the one that asks before it deletes.

```xml
<kit:SwipeActionRow RevealSide="{Binding RevealSide}">
    <kit:SwipeActionRow.LeadingActions>
        <kit:Button Content="Read" Variant="Text" Command="{Binding MarkReadCommand}" />
    </kit:SwipeActionRow.LeadingActions>
    <kit:SwipeActionRow.TrailingActions>
        <kit:Button Content="Delete" Variant="Danger" Command="{Binding DeleteCommand}" />
    </kit:SwipeActionRow.TrailingActions>
    <views:MessagePreview />
</kit:SwipeActionRow>
```

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanRevealSide` | `Func<`[`SwipeRevealSide`](/csharp/swipe-reveal-side)`, bool>?` | `null` | Optional policy consulted before an action region is revealed or closed. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `LeadingActions` | `object?` | `null` | Content revealed at the leading edge of the row. |
| `RevealSide` | [`SwipeRevealSide`](/csharp/swipe-reveal-side) | `None` | Two-way state: None, Leading, or Trailing. |
| `TrailingActions` | `object?` | `null` | Content revealed at the trailing edge of the row. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CloseActions()` | `bool` | Requests the closed state through the reveal policy. |
| `Reveal(SwipeRevealSide side)` | `bool` | Requests a reveal side while preserving the binding. Returns false for an unchanged or rejected request. |
| `RevealLeading()` | `bool` | Requests the leading action region through the reveal policy. |
| `RevealTrailing()` | `bool` | Requests the trailing action region through the reveal policy. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RevealChanged` | `EventArgs` | Raised when RevealSide changes. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|SwipeActionRow`. Entries written as `SwipeActionRow:state` are selector forms: append the pseudo-class to the type selector, such as `kit|SwipeActionRow:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `SwipeActionRow` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushSuccessSubtle` | Success Subtle brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `SwipeActionRow:leading` | State selector maintained by the control; use it in styles to customize that state. |
| `SwipeActionRow:trailing` | State selector maintained by the control; use it in styles to customize that state. |
