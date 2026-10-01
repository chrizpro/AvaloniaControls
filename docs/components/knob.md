# Knob

A rotary control with a raised disc and a short indicator line. Choose it when the user is setting
a value by turning something, such as volume or a mixer level. For an instrument-like scale and
needle, use [Dial](/components/dial).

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

## API

All [Dial properties, methods and events](/components/dial#api) apply. The knob also offers a
name-specific convenience method:

<Api kind="methods" :rows="[
  { name: 'SetKnobValue(value)', type: 'bool', summary: 'Requests a value through the shared snapping, clamping, and policy.' },
]" />

For a custom appearance, replace the `Knob` control theme. Its `PART_Gauge` is a `KnobFace` by
default; `Diameter`, `TrackThickness`, and the range display properties are available to templates.
