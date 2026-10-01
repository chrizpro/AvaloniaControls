# Dial

An instrument face with a needle and visible scale. Choose it when the position of a value within
a range is part of what the user needs to read: temperature, bearing, pressure, or a target level.
For a tactile rotary control, use [Knob](/components/knob).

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

## API

<Api :rows="[
  { name: 'Value', type: 'double', default: '0', summary: 'Two-way range value.' },
  { name: 'Minimum / Maximum', type: 'double', default: '0 / 100', summary: 'Range bounds.' },
  { name: 'SmallChange / LargeChange', type: 'double', default: '1 / 10', summary: 'Keyboard step sizes.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Face and type scale.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption below the face.' },
  { name: 'ShowValue', type: 'bool', default: 'true', summary: 'Displays the numeric value below the face.' },
  { name: 'FormatString', type: 'string', default: '0.##', summary: 'Value display format.' },
  { name: 'StartAngle / SweepAngle', type: 'double', default: '-135 / 270', summary: 'Scale arc in degrees clockwise from twelve o’clock.' },
  { name: 'TickFrequency', type: 'double', default: '0', summary: 'Value interval between ticks; zero uses the default visual scale.' },
  { name: 'IsSnapToTickEnabled', type: 'bool', default: 'false', summary: 'Constrains changes to tick values.' },
  { name: 'Diameter / TrackThickness', type: 'double', default: '80 / 6', summary: 'Theme dimensions that can be overridden.' },
  { name: 'Fraction / TickCount / ValueText', type: 'read-only', summary: 'Derived display state for templates.' },
  { name: 'CanChangeValue', type: 'Func<double, bool>?', default: 'null', summary: 'Policy applied to pointer, keyboard, wheel, and method requests.' },
]" />

<Api kind="methods" :rows="[
  { name: 'SetDialValue(value)', type: 'bool', summary: 'Requests a value through snapping, clamping, and policy.' },
  { name: 'Increase() / Decrease()', type: 'bool', summary: 'Moves one effective step.' },
]" />

<Api kind="events" :rows="[
  { name: 'ValueCommitted', type: 'RangeValueCommittedEventArgs', summary: 'Raised after an accepted change; subclasses can override OnValueCommitted.' },
]" />

The face is a replaceable `DialFace` in `PART_Gauge`; the same range behavior can be paired with a
different control template.
