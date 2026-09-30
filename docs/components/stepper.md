# Stepper

`Stepper` moves a bounded number one step at a time with a minus and a plus button. It is for small
counts a thumb can reach — quantity, guests, copies — where typing would be slower than two taps.

<Example
  example="stepper"
  poster="/snapshots/stepper-light.png"
  posterDark="/snapshots/stepper-dark.png"
  :height="600" />

```xml
<kit:Stepper Minimum="1" Maximum="8" Value="{Binding Guests}" />
```

`Stepper` derives from `RangeBase`, so `Minimum`, `Maximum`, `Value` and `SmallChange` are the
framework's and `Value` binds two-way. Each button disables itself at its end of the range, and both
are 44px wide whatever the input.

Use [`NumericField`](/components/numeric-field) instead when the value is typed, or the range is wide
enough that stepping through it would be tedious.

## API

<Api :rows="[
  { name: 'Value', type: 'double', default: '0', summary: 'The number. Binds two-way, kept between Minimum and Maximum.' },
  { name: 'Minimum / Maximum', type: 'double', default: '0 / 100', summary: 'The bounds.' },
  { name: 'SmallChange', type: 'double', default: '1', summary: 'The size of one step.' },
  { name: 'FormatString', type: 'string', default: '0.##', summary: 'Numeric format for the value between the buttons.' },
  { name: 'ValueText', type: 'string', summary: 'The value as the control shows it.' },
  { name: 'Increase() / Decrease()', type: 'void', summary: 'Moves one step, stopping at the bound.' },
]" />
