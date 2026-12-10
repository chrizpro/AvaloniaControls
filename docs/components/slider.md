# Slider

## Overview

A value along a range, or two values that bound a range. A label with a live readout, helper and error text,
three sizes, tick marks with optional snapping, both orientations, and a value bubble that follows the thumb
while you drag it. Turn on `IsRange` and it gets a second thumb.

## Examples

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

### Anatomy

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

### Size

`Size` moves the track thickness and the thumb together — a 3/14, 4/18 or 6/22 pixel pair.

<Example
  example="slider-sizing"
  poster="/snapshots/slider-sizes-light.png"
  posterDark="/snapshots/slider-sizes-dark.png"
  :height="480" />

### Ticks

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

### Orientation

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

### Validation and disabled

<Example
  example="slider-states"
  poster="/snapshots/slider-states-light.png"
  posterDark="/snapshots/slider-states-dark.png"
  :height="520" />

`ErrorText` works exactly as it does on [Dropdown](/components/dropdown#validation): a non-empty
value replaces `HelperText` and switches the appearance — here the filled part of the track and the
thumb turn danger-colored, so the error is visible without reading the message.

### A range

<Example
  example="slider-range"
  poster="/snapshots/fig-slider-range-light.png"
  posterDark="/snapshots/fig-slider-range-dark.png"
  :height="560"
  caption="Drag either thumb. Press F6 to switch thumbs from the keyboard." />

```xml
<kit:Slider Label="Price" IsRange="True" Minimum="0" Maximum="500"
            Value="{Binding LowPrice}" UpperValue="{Binding HighPrice}"
            ShowValue="True" ValueSuffix=" USD" MinimumDistance="20" />
```

With `IsRange`, the slider has two thumbs. `Value` is the lower end and `UpperValue` is the upper end, and both bind
two-way. Everything else is the same: the label, the readout, which now reads "120 – 380 USD", the marks, the
sizes, the helper and error text. `Range` gives both ends as one pair when you want them together.

`MinimumDistance` is the nearest the thumbs may come to each other; zero lets them meet. `AllowThumbSwap` lets
one thumb be dragged past the other so they trade places, when the distance is zero. `CanChangeRange` is a
policy that can refuse a new pair.

**Events.** `RangePreviewChanged` fires continuously while a thumb is dragged or a key is held, `RangeCommitted`
fires once when the gesture ends and the range has changed, and `RangeInteractionCanceled` fires when
Escape cancels a gesture and the range goes back to where it began. All three carry `RangeSelectionEventArgs`:
the range before and after, and whether it came from the pointer or the keyboard. Both thumbs move
atomically, so a binding never sees a lower end above the upper end.

**Keyboard.** Tab onto the slider, then the arrow keys move the active thumb by `SmallChange`, Page Up and Page
Down by ten steps, and Home and End jump it to the ends. **F6** switches between the two thumbs, and **Escape**
cancels the gesture in progress. Screen readers announce each thumb as its own value.

**Uneven tracks.** `Mapping` spreads the values along the track. The default is even. With
`new LogarithmicSliderScale()` each step along the track is a multiple, which suits a range such as 1 to 10,000
where most of the interest is at the low end; the minimum must then be above zero. `Mapping` applies to range
mode. On a single-thumb slider, `Scale` only changes the number that is displayed.

`Marks` and `SnapToMarksOnly` work for a range as they do for a single value, so each thumb can be limited to
named stops.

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

`SetSliderValue()`, `Increase()`, and `Decrease()` preserve the `Value` binding and return whether
the request committed. `ValueCommitted` reports the previous and committed values;
`OnValueCommitted` is the subclass hook.

### Origin

<Figure src="/snapshots/fig-slider-origin-light.png" dark="/snapshots/fig-slider-origin-dark.png" alt="Sliders whose filled portion starts at the start, at the center, and at the end" />

```xml
<kit:Slider Minimum="-10" Maximum="10" Origin="Center" Value="4" />
<kit:Slider Minimum="0" Maximum="100" Origin="End" Value="30" />
```

`Origin` decides where the filled part of the rail starts. `Start`, the default, fills from the minimum to the thumb. `Center` fills from the middle of the range to the thumb on either side, which suits a balance, a pan or a change from zero. `End` fills from the thumb to the maximum. `Origin` applies to a single-value slider, not to a range.

## Usage notes

### Not in this version

**A range slider** — two thumbs and a selected span between them — is the obvious gap. It is not a
template change but a different value model, so it belongs in a separate control rather than as a
flag on this one.

The drag bubble is drawn beside the thumb on a vertical slider rather than above it, which is the
right place for it but leaves less room for a long value.

### Platform notes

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

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AllowThumbSwap` | `bool` | `false` | Lets a thumb pass the other, trading places, when the distance is zero. |
| `CanChangeRange` | `Func<SliderRange, bool>?` | `null` | Policy evaluated before a range changes. |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Composable policy for imperative changes. |
| `DisplayValue` | `string` | `—` | Read-only. The formatted value with the suffix, used by both the readout and the bubble so they cannot disagree. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches the appearance and replaces HelperText. |
| `HelperText` | `string?` | `null` | Guidance below the track. |
| `IsRange` | `bool` | `false` | Adds a second thumb. `Value` is the lower end and `UpperValue` the upper. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | `null` | Caption above the track. |
| `LargeChange` | `double` | `10` | Inherited from RangeBase. |
| `Mapping` | [`ISliderScale`](/csharp/i-slider-scale)`?` | `null` | How values are spread along a range track, such as `LogarithmicSliderScale`. |
| `Maximum` | `double` | `100` | Inherited from RangeBase, along with SmallChange and LargeChange. |
| `Minimum` | `double` | `0` | Inherited from RangeBase, along with SmallChange and LargeChange. |
| `MinimumDistance` | `double` | `0` | The nearest the two thumbs may come. |
| `Orientation` | `Orientation` | `Horizontal` | Inherited. Both are fully templated. |
| `Origin` | [`SliderOrigin`](/csharp/slider-origin) | `Start` | Where the filled portion of the rail starts. |
| `Range` | `SliderRange` | `—` | Both ends as one pair. Read-only. |
| `ShowTicks` | `bool` | `false` | Draws tick marks. Display only — snapping is IsSnapToTickEnabled. |
| `ShowValue` | `bool` | `false` | Shows the current value at the trailing end of the label row. |
| `ShowValueTooltip` | `bool` | `true` | Shows the value in a bubble above the thumb while it is dragged. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large. Moves the track thickness and the thumb together. |
| `SmallChange` | `double` | `1` | Inherited from RangeBase. |
| `UpperValue` | `double` | `100` | The upper end of a range. Binds two-way. |
| `Value` | `double` | `0` | Inherited from RangeBase, along with SmallChange and LargeChange. |
| `ValueFormat` | `string?` | `null` | Standard .NET numeric format string for the readout and the bubble. Defaults to 0.##. |
| `ValueSuffix` | `string?` | `null` | Appended after the formatted value, for a unit that should not go through the format string. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CancelRangeInteraction()` | `bool` | Abandons a range gesture in progress and restores the range it began with. |
| `Decrease()` | `bool` | Subtracts SmallChange. |
| `Increase()` | `bool` | Adds SmallChange. |
| `SetSliderValue(double value)` | `bool` | Requests a value, clamped and optionally snapped by the control's range model. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised after an imperative value change commits. |
| `RangePreviewChanged` | [`RangeSelectionEventArgs`](/csharp/range-selection-event-args) | Raised continuously while a thumb of a range is dragged or a key is held. |
| `RangeCommitted` | [`RangeSelectionEventArgs`](/csharp/range-selection-event-args) | Raised once when a range gesture ends with a changed range. |
| `RangeInteractionCanceled` | `EventArgs` | Raised when a range gesture is canceled and the range is restored. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Slider`. Entries written as `Slider:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Slider:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:origin-offset` | Pseudo-class set while the fill starts away from the minimum. |
| `KitBrushPrimary` / `Pressed` / `Subtle` | The filled track, the pressed thumb and the hover halo. |
| `KitBrushSurfaceVariant` | The unfilled track. |
| `KitBrushDanger` / `DangerText` | The error appearance. |
| `KitSliderTrackSm` / `Md` / `Lg` | Track thickness — 3, 4 and 6. |
| `KitSliderThumbSm` / `Md` / `Lg` | Thumb diameter — 14, 18 and 22. |
| `KitSliderThumbTouch` | Thumb diameter on touch — 26. |
| `Slider` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusPill` | Radius Pill theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `KitShadow2` | Shadow2 theme metric. |
| `KitSliderDecreaseTheme` | ControlTheme resource used by this component. |
| `KitSliderIncreaseTheme` | ControlTheme resource used by this component. |
| `KitSliderThumbLg` | Slider Thumb Lg theme metric. |
| `KitSliderThumbMd` | Slider Thumb Md theme metric. |
| `KitSliderThumbTheme` | ControlTheme resource used by this component. |
| `KitSliderTrackLg` | Slider Track Lg theme metric. |
| `KitSliderTrackMd` | Slider Track Md theme metric. |
| `KitTouchTargetMin` | Touch Target Min theme metric. |
| `Slider:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:error` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:has-helper` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:show-ticks` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:show-value` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:small` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:value-tooltip` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `Slider:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
