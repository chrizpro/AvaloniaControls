# Dial

A rotary knob: a bounded value set by dragging round an arc. It suits a value people think of as a
turn — volume, temperature, a bearing — and takes less room than a slider of the same precision.

<Example
  example="dial"
  poster="/snapshots/fig-dial-light.png"
  posterDark="/snapshots/fig-dial-dark.png"
  :height="460"
  caption="Drag round a dial. Heating snaps to its ticks; Bearing goes all the way round." />

```xml
<kit:Dial Label="Volume" Maximum="100" FormatString="{}{0:0}%" Value="{Binding Volume}" />

<kit:Dial Label="Heating" Minimum="10" Maximum="30"
          TickFrequency="2" IsSnapToTickEnabled="True" Value="{Binding Target}" />
```

`Dial` derives from `RangeBase`, so `Minimum`, `Maximum`, `Value`, `SmallChange` and `LargeChange` are
the framework's and `Value` binds two-way.

## How it turns

The value follows the **angle** of the pointer from the centre, not the distance it has travelled.
That keeps the thumb under the finger, and it means a press anywhere on the face goes straight to
that value.

Two things follow from an arc having ends:

- **The gap belongs to the nearer end.** A press in the opening at the bottom gives the minimum or the
  maximum, whichever is closer.
- **A drag does not wrap.** Carry on round past the maximum and the dial stays at the maximum, rather
  than coming out at the minimum on the other side of the gap.

From the keyboard, the arrow keys step by `SmallChange` (or by a tick, when snapping), Page Up and
Page Down by `LargeChange`, and Home and End go to the ends. The mouse wheel turns the dial only
while it has focus: a dial that turned whenever the page scrolled over it would change values nobody
meant to change.

## Shape

`StartAngle` is where the arc begins, in degrees clockwise from twelve o'clock, and `SweepAngle` is
how far round it runs. The defaults, -135 and 270, give the usual knob with its opening at the bottom.
A full circle is `StartAngle="0" SweepAngle="360"`, which is the one to use for a bearing or a hue.

`TickFrequency` draws tick marks that far apart in value; `IsSnapToTickEnabled` makes the value land
on them. `Size` sets the diameter, the stroke and the type together.

`FormatString` takes a numeric format (`0.0`) or a composite string (`{0:0}%`). In XAML a value that
starts with a brace needs the `{}` escape in front of it, as above.

## Not in this version

A fine-adjustment mode where dragging further from the centre turns more slowly, and a range dial with
two thumbs.

## API

<Api :rows="[
  { name: 'Value', type: 'double', default: '0', summary: 'The value. Binds two-way, kept between Minimum and Maximum.' },
  { name: 'Minimum / Maximum', type: 'double', default: '0 / 100', summary: 'The bounds.' },
  { name: 'SmallChange / LargeChange', type: 'double', default: '1 / 10', summary: 'Arrow-key and page-key steps.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Diameter, stroke and type scale.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption under the dial.' },
  { name: 'ShowValue', type: 'bool', default: 'true', summary: 'Whether the value is written in the middle.' },
  { name: 'FormatString', type: 'string', default: '0.##', summary: 'A numeric format or a composite format string.' },
  { name: 'StartAngle', type: 'double', default: '-135', summary: 'Where the arc begins, in degrees clockwise from twelve.' },
  { name: 'SweepAngle', type: 'double', default: '270', summary: 'How far round the arc runs, from 30 to 360.' },
  { name: 'TickFrequency', type: 'double', default: '0', summary: 'Distance between tick marks, in value units. Zero draws none.' },
  { name: 'IsSnapToTickEnabled', type: 'bool', default: 'false', summary: 'Makes the value land on tick marks only.' },
  { name: 'Diameter / TrackThickness', type: 'double', default: '80 / 6', summary: 'Set by Size through the theme; override for a custom size.' },
  { name: 'Fraction', type: 'double', summary: 'How far along the arc the value is, from 0 to 1.' },
  { name: 'ValueText', type: 'string', summary: 'The value as the dial shows it.' },
  { name: 'CanChangeValue', type: 'Func<double, bool>?', default: 'null', summary: 'Policy shared by pointer, wheel, keyboard, and imperative requests.' },
]" />

`SetDialValue()`, `Increase()`, and `Decrease()` run through snapping, clamping, and
`CanChangeValue`. `ValueCommitted` and `OnValueCommitted` provide event and inheritance routes.

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Drag, arrow keys, Page Up/Down, Home/End, and the wheel while focused.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>Use <code>Medium</code> or <code>Large</code>: the whole face takes the press, but a 56px dial is a small thing to turn with a thumb.</span>
  </div>
</div>
