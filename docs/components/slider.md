# Slider

A value along a range. A label with a live readout, helper and error text, three sizes, tick marks
with optional snapping, both orientations, and a value bubble that follows the thumb while you drag
it.

```xml
<kit:Slider Label="Volume"
            Minimum="0" Maximum="100"
            Value="{Binding Volume}"
            ShowValue="True"
            ValueSuffix="%" />
```

`Slider` derives from Avalonia's own `Slider`, so the range model, keyboard navigation, snapping and
drag handling are the framework's rather than a reimplementation — `Minimum`, `Maximum`, `Value`,
`SmallChange`, `LargeChange`, `TickFrequency`, `Ticks` and `IsSnapToTickEnabled` all behave as you
already expect.

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same controls start running in place, compiled to WebAssembly — and the
**Desktop / Tablet / Phone** switch runs that same example at real device dimensions with the touch
code path forced. One example runs at a time, so the page stays light.
:::

## Anatomy

A bare slider is a number with no units and no name. The three pieces of furniture around the track
are what turn it into a setting someone can understand: a `Label`, a value readout, and helper text.

<Example
  example="slider-anatomy"
  poster="/snapshots/slider-anatomy-light.png"
  posterDark="/snapshots/slider-anatomy-dark.png"
  :height="640"
  caption="Drag the thumb — the bubble above it shows the value the readout will settle on." />

`ShowValue` puts the current value at the trailing end of the label row. `ValueFormat` is a standard
.NET numeric format string, and `ValueSuffix` is appended after it — for a unit that has no business
inside a format string:

```xml
<kit:Slider Label="Storage" Maximum="512" ShowValue="True" ValueSuffix=" GB" />
<kit:Slider Label="Opacity" Maximum="1" ShowValue="True" ValueFormat="P0" />
<kit:Slider Label="Budget"  Maximum="500" ShowValue="True" ValueFormat="C0" />
```

::: tip The default format is `0.##`, not round-trip
A drag that lands between two floating-point steps produces a value like `42.000000000000004`.
Printing that would be honest and useless, so the readout rounds to two decimal places unless you
ask for something else.
:::

**`ShowValueTooltip`** is on by default: while the thumb is being dragged, the value appears in a
bubble above it. On touch this matters more than it looks — a finger covers the thumb, and the
readout it covers is the one thing you need to see.

## Size

`Size` moves the track thickness and the thumb together — a 3/14, 4/18 or 6/22 pixel pair.

<Example
  example="slider-sizing"
  poster="/snapshots/slider-sizes-light.png"
  posterDark="/snapshots/slider-sizes-dark.png"
  :height="480" />

## Ticks

`ShowTicks` draws marks along the track from `TickFrequency`, or from an explicit `Ticks`
collection. It is a **display switch only** — snapping is `IsSnapToTickEnabled`, and the two are
deliberately independent.

<Example
  example="slider-ticks"
  poster="/snapshots/slider-ticks-light.png"
  posterDark="/snapshots/slider-ticks-dark.png"
  :height="560"
  caption="Turn snapping on and drag: the thumb lands on ticks whether or not they are drawn." />

Keeping them separate covers the two cases that actually come up. A volume slider snapping to
five-unit steps does not want ten tick marks cluttering the track; a temperature scale wants the
marks as a reading aid without forcing the value onto them.

```xml
<!-- Marks, no snapping -->
<kit:Slider ShowTicks="True" TickFrequency="10" />

<!-- Snapping, no marks -->
<kit:Slider TickFrequency="5" IsSnapToTickEnabled="True" />
```

## Orientation

<Example
  example="slider-orientation"
  poster="/snapshots/slider-orientation-light.png"
  posterDark="/snapshots/slider-orientation-dark.png"
  :height="430" />

`Orientation="Vertical"` is fully templated, not an afterthought. It is worth saying why: the
property is inherited from the base control, so a consumer can set it whatever this library does. A
control theme covering only the horizontal case would not produce an *unsupported* vertical slider,
it would produce a visibly broken one — a thumb floating with no track behind it.

A vertical slider takes its length from `Height`; leave `Width` alone and it sizes itself.

```xml
<kit:Slider Orientation="Vertical" Height="180" Value="{Binding Gain}" />
```

## Validation and disabled

<Example
  example="slider-states"
  poster="/snapshots/slider-states-light.png"
  posterDark="/snapshots/slider-states-dark.png"
  :height="520" />

`ErrorText` works exactly as it does on [Dropdown](/components/dropdown#validation): a non-empty
value replaces `HelperText` and switches the appearance — here the filled part of the track and the
thumb turn danger-coloured, so the error is visible without reading the message.

## On a phone

The thumb grows from 18px to 26px when the last input was a finger, and the row it sits in is raised
to the 44px floor. Switch any example above to **Phone** to see it.

The knob itself grows, not just an invisible hit area behind it. An 18px target a finger cannot aim
at should not pretend to be aimable, and a larger transparent target would move the thumb without
explaining why it moved.

<Figure
  src="/snapshots/slider-touch-light.png"
  dark="/snapshots/slider-touch-dark.png"
  alt="The same slider with a pointer and with touch, showing the larger knob and taller row"
  :width="420" />

## Not in this version

**A range slider** — two thumbs and a selected span between them — is the obvious gap. It is not a
template change but a different value model, so it belongs in a separate control rather than as a
flag on this one.

The drag bubble is drawn beside the thumb on a vertical slider rather than above it, which is the
right place for it but leaves less room for a long value.

## API

<Api :rows="[
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large. Moves the track thickness and the thumb together.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption above the track.' },
  { name: 'ShowValue', type: 'bool', default: 'false', summary: 'Shows the current value at the trailing end of the label row.' },
  { name: 'ValueFormat', type: 'string?', default: 'null', summary: 'Standard .NET numeric format string for the readout and the bubble. Defaults to 0.##.' },
  { name: 'ValueSuffix', type: 'string?', default: 'null', summary: 'Appended after the formatted value, for a unit that should not go through the format string.' },
  { name: 'DisplayValue', type: 'string', summary: 'Read-only. The formatted value with the suffix, used by both the readout and the bubble so they cannot disagree.' },
  { name: 'HelperText', type: 'string?', default: 'null', summary: 'Guidance below the track.' },
  { name: 'ErrorText', type: 'string?', default: 'null', summary: 'Validation message. Non-empty switches the appearance and replaces HelperText.' },
  { name: 'ShowTicks', type: 'bool', default: 'false', summary: 'Draws tick marks. Display only — snapping is IsSnapToTickEnabled.' },
  { name: 'ShowValueTooltip', type: 'bool', default: 'true', summary: 'Shows the value in a bubble above the thumb while it is dragged.' },
  { name: 'Orientation', type: 'Orientation', default: 'Horizontal', summary: 'Inherited. Both are fully templated.' },
  { name: 'Minimum / Maximum / Value', type: 'double', summary: 'Inherited from RangeBase, along with SmallChange and LargeChange.' },
  { name: 'TickFrequency / Ticks / IsSnapToTickEnabled', type: '—', summary: 'Inherited from Avalonia\'s Slider, along with IsDirectionReversed.' },
  { name: 'CanChangeValue', type: 'Func<double, bool>?', default: 'null', summary: 'Composable policy for imperative changes.' },
]" />

### Methods and events

`SetSliderValue()`, `Increase()`, and `Decrease()` preserve the `Value` binding and return whether
the request committed. `ValueCommitted` reports the previous and committed values;
`OnValueCommitted` is the subclass hook.

## Styling

| Token | Where it lands |
| --- | --- |
| `KitBrushPrimary` / `Pressed` / `Subtle` | The filled track, the pressed thumb and the hover halo. |
| `KitBrushSurfaceVariant` | The unfilled track. |
| `KitBrushDanger` / `DangerText` | The error appearance. |
| `KitSliderTrackSm` / `Md` / `Lg` | Track thickness — 3, 4 and 6. |
| `KitSliderThumbSm` / `Md` / `Lg` | Thumb diameter — 14, 18 and 22. |
| `KitSliderThumbTouch` | Thumb diameter on touch — 26. |

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>The thumb takes a soft halo on hover, drawn outside the knob so the knob's own size never changes — growing it would move the track's travel under the cursor mid-gesture. Arrow keys step by <code>SmallChange</code>, Page Up and Page Down by <code>LargeChange</code>, and Home and End jump to the ends.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>The knob grows to 26px and the row clears the 44px floor. The drag bubble earns its keep here: the thumb is under a finger for the whole gesture. See <a href="/guide/adaptive">the adaptive axis</a>.</span>
  </div>
</div>
