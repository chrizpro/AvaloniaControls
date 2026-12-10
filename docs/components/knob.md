# Knob

## Overview

A rotary control with a raised disc and a short indicator line. Choose it when the user is setting
a value by turning something, such as volume or a mixer level. For an instrument-like scale and
needle, use [Dial](/components/dial).

## Examples

<Example
  example="knob"
  poster="/snapshots/fig-knob-light.png"
  posterDark="/snapshots/fig-knob-dark.png"
  :height="480"
  caption="The disc is the thing to turn; its indicator shows where it sits on the surrounding arc." />

```xml
<kit:Knob Label="Volume" Minimum="0" Maximum="100"
          Value="{Binding Volume}" FormatString="{}{0:0}%" />
```

`Knob` derives from `Dial` so the interaction and range API are shared: two-way `Value`, bounds,
tick snapping, keyboard and focused wheel input, `CanChangeValue`, and `ValueCommitted`. Its own
control theme draws a `KnobFace` instead of a needle. The value and label sit below the disc.

All [Dial properties, methods and events](/components/dial#api) apply. The knob also offers a
name-specific convenience method:

For a custom appearance, replace the `Knob` control theme. Its `PART_Gauge` is a `KnobFace` by
default; `Diameter`, `TrackThickness`, and the range display properties are available to templates.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Composable policy for pointer, keyboard, wheel, and imperative value requests. |
| `Diameter` | `double` | `80` | Width and height of the dial face. Set by Size through the theme. |
| `FormatString` | `string` | `0.##` | Numeric format for the value in the middle. A composite string such as {0:0}% works too. |
| `Fraction` | `double` | `—` | How far along the arc the value is, from 0 to 1. |
| `IsSnapToTickEnabled` | `bool` | `false` | Makes the value land on tick marks only. |
| `Label` | `string?` | `null` | Caption under the dial. |
| `LargeChange` | `double` | `10` | Inherited from RangeBase. |
| `Maximum` | `double` | `100` | Inherited from RangeBase. |
| `Minimum` | `double` | `0` | Inherited from RangeBase. |
| `ShowValue` | `bool` | `true` | Whether the value is written in the middle of the dial. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Diameter, stroke and type scale. Defaults to Medium. |
| `SmallChange` | `double` | `1` | Inherited from RangeBase. |
| `StartAngle` | `double` | `-135` | Where the arc begins, in degrees clockwise from twelve o'clock. |
| `SweepAngle` | `double` | `270` | How far round the arc runs, from 30 to 360 degrees. |
| `TickCount` | `int` | `—` | How many tick marks TickFrequency produces. |
| `TickFrequency` | `double` | `0` | Distance between tick marks, in value units. Zero, the default, draws none. |
| `TrackThickness` | `double` | `6` | Stroke width of the arc. |
| `Value` | `double` | `0` | Inherited from RangeBase. |
| `ValueText` | `string` | `—` | The value as the dial shows it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Decrease()` | `bool` | Moves one effective step counter-clockwise. |
| `Increase()` | `bool` | Moves one effective step clockwise. |
| `SetDialValue(double value)` | `bool` | Requests a value through snapping, clamping, and the configured policy. |
| `SetKnobValue(double value)` | `bool` | Requests a value through the shared snapping, clamping, and policy. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised after a dial value request commits. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Knob`. Entries written as `Knob:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Knob:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Knob` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitFontSize2Xl` | Font Size2Xl theme metric. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `Knob:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `Knob:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `Knob:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Knob:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Knob:small` | State selector maintained by the control; use it in styles to customize that state. |
