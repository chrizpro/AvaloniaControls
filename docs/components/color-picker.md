# Color picker

`ColorPicker` chooses a colour three ways at once: a saturation and brightness square with a hue
strip, a hex field, and a palette of swatches. All of them edit the one `Color`.

<Example
  example="color-picker"
  poster="/snapshots/fig-color-picker-light.png"
  posterDark="/snapshots/fig-color-picker-dark.png"
  :height="600"
  caption="Drag in the square, move the hue strip, type a hex value or press a swatch." />

```xml
<kit:ColorPicker Color="{Binding Accent}" IsAlphaEnabled="True" />
```

Avalonia has a colour picker of its own, but it ships in a separate package. This library references
only the core one, so this picker is built from the core's `HsvColor` and nothing else — the same
reason the [data grid](/components/data-grid) is not a wrapper.

## The parts

`ShowSpectrum`, `ShowHex` and `ShowPalette` turn each part off. A palette on its own is often the
whole of what a phone screen wants: a label colour, a calendar colour, a theme.

```xml
<!-- Swatches only. -->
<kit:ColorPicker Color="{Binding LabelColor}" ShowSpectrum="False" ShowHex="False"
                 Palette="{Binding BrandColors}" />
```

`Palette` is any sequence of `Color`. A colour that is not among the swatches selects none of them,
rather than the nearest.

**The hex field** accepts `RGB`, `RRGGBB` and — with alpha enabled — `AARRGGBB`, with or without the
hash. Half-typed text is waited on rather than rejected, and text that does parse is left as it was
typed: rewriting `#1e8` to `#11EE88` under the caret would fight the person typing it.

**Opacity** is off by default. With `IsAlphaEnabled` a second strip appears and the hex field gains
two digits. Without it the colour is always opaque: a colour set with an alpha channel has it
removed, rather than carrying a value nothing on screen can edit.

## Greys keep their hue

A grey has no hue, and black has no saturation, so converting either back from RGB gives zero. If the
picker took that at face value, dragging the thumb to the grey edge of a blue square and back would
come out red.

It does not. The square and the strips are the source of truth while they are what is being dragged,
and an incoming colour only moves them when they do not already describe it. `Hue`, `Saturation`,
`Brightness` and `Alpha` are there to read, or to bind to controls of your own.

## ColorField

`ColorField` is the form-sized version: a field showing the colour and its hex value, which opens the
picker when pressed. It has the same `Label`, `HelperText` and `ErrorText` as every other field.

<Example
  example="color-field"
  poster="/snapshots/fig-color-field-light.png"
  posterDark="/snapshots/fig-color-field-dark.png"
  :height="440"
  caption="Press a field to open the picker. On a phone it opens in a sheet." />

```xml
<kit:ColorField Label="Accent" Color="{Binding Accent}" HelperText="Used for buttons and links." />
```

The picker opens in a popup under the field, or in a [sheet](/components/sheet) when the window is
compact — the same switch [`Dropdown`](/components/dropdown#choosing-on-a-phone) makes, for the same
reason. The colour is applied as it changes; there is no confirm step to forget.

## ColorPalette

The swatches are a control of their own. `ColorPalette` derives from `ListBox`, takes `Color` values
as its items, and exposes the choice as a two-way `SelectedColor`.

```xml
<kit:ColorPalette ItemsSource="{Binding BrandColors}" SelectedColor="{Binding LabelColor}" />
```

## Not in this version

RGB and HSL number fields, an eyedropper, recent colours, and named colours in the hex field.

## API

### ColorPicker

<Api :rows="[
  { name: 'Color', type: 'Color', default: '#5B4BD6', summary: 'The chosen colour. Binds two-way.' },
  { name: 'IsAlphaEnabled', type: 'bool', default: 'false', summary: 'Adds an opacity strip and keeps the alpha channel.' },
  { name: 'ShowSpectrum', type: 'bool', default: 'true', summary: 'Whether the square and the strips are shown.' },
  { name: 'ShowHex', type: 'bool', default: 'true', summary: 'Whether the hex field is shown.' },
  { name: 'ShowPalette', type: 'bool', default: 'true', summary: 'Whether the swatches are shown.' },
  { name: 'Palette', type: 'IEnumerable<Color>', default: '16 colours', summary: 'The swatches offered.' },
  { name: 'HexText', type: 'string?', summary: 'The colour as hex. Editing it edits the colour.' },
  { name: 'Hue', type: 'double', summary: '0 to 360.' },
  { name: 'Saturation / Brightness / Alpha', type: 'double', summary: 'Each 0 to 1.' },
  { name: 'CanSelectColor', type: 'Func<Color, bool>?', default: 'null', summary: 'Composable policy for imperative color requests.' },
]" />

#### Methods

<Api kind="methods" :rows="[
  { name: 'ToHex(color, withAlpha)', type: 'string', summary: 'Static. Formats a colour as the hex field does.' },
  { name: 'TryParseHex(text, out color)', type: 'bool', summary: 'Static. Reads what the hex field accepts.' },
  { name: 'SetColor(color)', type: 'bool', summary: 'Commits an allowed color while preserving bindings.' },
  { name: 'CommitHex(text)', type: 'bool', summary: 'Parses and commits a hex color.' },
]" />

#### Events

<Api kind="events" :rows="[
  { name: 'ColorChanged', type: 'EventArgs', summary: 'The colour changed, whichever part changed it.' },
  { name: 'ColorCommitted', type: 'EventArgs', summary: 'An imperative color request committed.' },
]" />

`ColorField.Open()` / `Close()` control the adaptive popup or sheet, `ClearColor()` selects
transparent, and `Opened` / `Closed` observe presentation state.

### ColorField

<Api :rows="[
  { name: 'Color', type: 'Color', default: '#5B4BD6', summary: 'The chosen colour. Binds two-way.' },
  { name: 'Label / HelperText / ErrorText', type: 'string?', default: 'null', summary: 'As on every other field.' },
  { name: 'IsAlphaEnabled', type: 'bool', default: 'false', summary: 'Offers opacity in the picker.' },
  { name: 'Palette', type: 'IEnumerable<Color>', default: '16 colours', summary: 'The swatches offered in the picker.' },
  { name: 'IsOpen', type: 'bool', default: 'false', summary: 'Whether the picker is showing. Binds two-way.' },
  { name: 'UsesSheet', type: 'bool', summary: 'Whether the picker would open in a sheet right now.' },
]" />

### ColorPalette

<Api :rows="[
  { name: 'ItemsSource', type: 'IEnumerable', default: '16 colours', summary: 'The swatches, as Color values.' },
  { name: 'SelectedColor', type: 'Color?', default: 'null', summary: 'The chosen swatch. Binds two-way.' },
  { name: 'DefaultColors', type: 'IReadOnlyList<Color>', summary: 'Static. The default sixteen.' },
]" />

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>The square and the strips take the arrow keys once focused; Shift makes the step larger.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span><code>ColorField</code> opens its picker in a sheet. Swatches are 36px and touch one another, so there is no dead space between them to miss into.</span>
  </div>
</div>
