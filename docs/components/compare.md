# Compare

## Overview

`Compare` puts two pieces of content in the same space and lets people drag a divider to reveal one or the
other. Use it for a before-and-after photo, two versions of a design, a light and a dark theme, or any pair
where seeing them in the same place is the point.

## Examples

<Example example="compare" poster="/snapshots/fig-compare-light.png" posterDark="/snapshots/fig-compare-dark.png" :height="620" caption="Drag the divider, or press anywhere on the picture. Focus it and use the arrow keys." />

```xml
<kit:Compare FirstLabel="Before" SecondLabel="After" Width="440" Height="260">
  <kit:Compare.First><Image Source="before.jpg" Stretch="UniformToFill" /></kit:Compare.First>
  <kit:Compare.Second><Image Source="after.jpg" Stretch="UniformToFill" /></kit:Compare.Second>
</kit:Compare>
```

`First` shows on the left and `Second` on the right. Both are laid out at the full size of the control, so they
line up exactly and neither is squeezed as the divider moves. Give both the same size and stretch, as in the
example, and a photo stays put while the divider passes over it.

`Position` runs from 0, with the divider at the left edge and only `Second` showing, to 1, with the divider at the
right edge and only `First` showing. It binds two-way. `PositionCommitted` fires once when a drag or a key press
finishes, with the final position, which is the moment to save it.

```xml
<kit:Compare Position="{Binding Split, Mode=TwoWay}" Orientation="Vertical" ShowHandle="False" />
```

### Direction and handle

`Orientation` sets how the two contents are arranged. Horizontal, the default, puts them side by side with an
upright divider. Vertical stacks them, `First` on top, with a flat divider that moves up and down.
`ShowHandle` turns off the round grip when you want a plain line, as in a hero banner.

### Labels

`FirstLabel` and `SecondLabel` draw a small caption in the corner of each side and give screen readers the name of
each. They are clipped with their side, so a label never floats over the other picture.

### Keyboard, touch and read-only

The control takes focus when pressed. **Left** and **Right** move the divider for a horizontal comparison, **Up** and
**Down** for a vertical one, by `KeyboardStep` of the whole. **Page Up** and **Page Down** move four steps, and
**Home** and **End** jump to the edges. The whole surface is the drag target, so a thumb does not have to find a
thin line. `IsReadOnly` shows the position but ignores the pointer and keyboard, while a binding can still move it.

## Usage notes

Make the two contents the same size and shape, or the comparison will mislead. For more than two things to
compare, use [Tabs](/components/tabs) or a [Carousel](/components/carousel). When the pointer should not be able to
drag over interactive content, such as buttons inside `First`, set `IsReadOnly` and move the divider with a
[Slider](/components/slider) bound to `Position`.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `First` | `object?` | `null` | What shows on the left, or on the top when vertical. It fills the whole control. |
| `FirstLabel` | `string?` | `null` | A short caption for the first side, such as "Before". |
| `IsReadOnly` | `bool` | `false` | Ignores the pointer and keyboard. Bindings can still move the divider. |
| `KeyboardStep` | `double` | `0.05` | How far an arrow key moves the divider, as a fraction of the whole. |
| `Orientation` | `Orientation` | `Horizontal` | Side by side with an upright divider, or stacked with a flat one. |
| `Position` | `double` | `0.5` | Where the divider sits, from 0 to 1. Binds two-way. |
| `Second` | `object?` | `null` | What shows on the right, or on the bottom. It fills the whole control. |
| `SecondLabel` | `string?` | `null` | A short caption for the second side, such as "After". |
| `ShowHandle` | `bool` | `true` | Shows the round grip on the divider. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `PositionCommitted` | [`CompareEventArgs`](/csharp/compare-event-args) | Raised when a drag or key press finishes moving the divider, with the final `Position`. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Compare`. Entries written as `Compare:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Compare:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Compare` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushOutline` | The border around the comparison. |
| `KitBrushForegroundOnAccent` | The divider line. |
| `KitBrushSurfaceRaised` | The round grip. |
| `KitBrushFocusRing` | The border and grip when focused from the keyboard. |
| `Compare:vertical` | State selector maintained by the control; use it in styles to customize a stacked comparison. |
| `Compare:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `Compare:readonly` | State selector maintained by the control; use it in styles to customize that state. |
| `Compare:no-handle` | State selector maintained by the control; use it in styles to customize a comparison without the grip. |
