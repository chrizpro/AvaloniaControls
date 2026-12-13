# Dial

## Overview

An instrument face with a needle and visible scale. Choose it when the position of a value within
a range is part of what the user needs to read: temperature, bearing, pressure, or a target level.
For a tactile rotary control, use [Knob](/components/knob).

## Examples

<Example
  example="dial"
  poster="/snapshots/fig-dial-light.png"
  posterDark="/snapshots/fig-dial-dark.png"
  :height="480"
  caption="The needle points to the current value. Tick marks and the arc provide scale." />

```xml
<kit:Dial Label="Heating" Minimum="10" Maximum="30" Value="{Binding Temperature}"
          TickFrequency="2" IsSnapToTickEnabled="True" FormatString="{}{0:0}°" />
```

`Dial` derives from Avalonia `RangeBase`, so `Minimum`, `Maximum`, `Value`, `SmallChange` and
`LargeChange` work as expected. `Value` binds two-way. A drag follows the pointer's angle around
the face; arrow keys, Page Up/Down and Home/End provide keyboard input. The wheel changes the value
only while the control has focus. A drag past the open ends of the scale stops at the end rather
than wrapping around.

The scale shows eleven positions by default. Set `TickFrequency` to place marks at value intervals;
`IsSnapToTickEnabled` also constrains selection to those intervals. `StartAngle` and `SweepAngle`
control the scale's arc. `FormatString` accepts a numeric format or a composite string.

The face is a replaceable `DialFace` in `PART_Gauge`; the same range behavior can be paired with a
different control template.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Policy applied to pointer, keyboard, wheel, and method requests. |
| `Diameter` | `double` | `80` | Theme dimensions that can be overridden. |
| `FormatString` | `string` | `0.##` | Value display format. |
| `Fraction` | `double` | `—` | Derived display state for templates. |
| `IsSnapToTickEnabled` | `bool` | `false` | Constrains changes to tick values. |
| `Label` | `string?` | `null` | Caption below the face. |
| `LargeChange` | `double` | `10` | Keyboard step sizes. |
| `Maximum` | `double` | `100` | Range bounds. |
| `Minimum` | `double` | `0` | Range bounds. |
| `ShowValue` | `bool` | `true` | Displays the numeric value below the face. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Face and type scale. |
| `SmallChange` | `double` | `1` | Keyboard step sizes. |
| `StartAngle` | `double` | `-135` | Scale arc in degrees clockwise from twelve o’clock. |
| `SweepAngle` | `double` | `270` | Scale arc in degrees clockwise from twelve o’clock. |
| `TickCount` | `int` | `—` | Derived display state for templates. |
| `TickFrequency` | `double` | `0` | Value interval between ticks; zero uses the default visual scale. |
| `TrackThickness` | `double` | `6` | Theme dimensions that can be overridden. |
| `Value` | `double` | `0` | Two-way range value. |
| `ValueText` | `string` | `—` | Derived display state for templates. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Decrease()` | `bool` | Moves one effective step. |
| `Increase()` | `bool` | Moves one effective step. |
| `SetDialValue(double value)` | `bool` | Requests a value through snapping, clamping, and policy. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised after an accepted change; subclasses can override OnValueCommitted. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Dial`. Entries written as `Dial:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Dial:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Dial` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `Dial:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `Dial:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `Dial:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Dial:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Dial:small` | State selector maintained by the control; use it in styles to customize that state. |
