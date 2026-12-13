# Color Picker

## Overview

`ColorPicker` chooses a color three ways at once: a saturation and brightness square with a hue
strip, a hex field, and a palette of swatches. All of them edit the one `Color`.

## Examples

<Example
  example="color-picker"
  poster="/snapshots/fig-color-picker-light.png"
  posterDark="/snapshots/fig-color-picker-dark.png"
  :height="600"
  caption="Drag in the square, move the hue strip, type a hex value or press a swatch." />

```xml
<kit:ColorPicker Color="{Binding Accent}" IsAlphaEnabled="True" />
```

Avalonia has a color picker of its own, but it ships in a separate package. This library references
only the core one, so this picker is built from the core's `HsvColor` and nothing else — the same
reason the [Data Grid](/components/data-grid) is not a wrapper.

### The parts

`ShowSpectrum`, `ShowHex` and `ShowPalette` turn each part off. A palette on its own is often the
whole of what a phone screen wants: a label color, a calendar color, a theme.

```xml
<!-- Swatches only. -->
<kit:ColorPicker Color="{Binding LabelColor}" ShowSpectrum="False" ShowHex="False"
                 Palette="{Binding BrandColors}" />
```

`Palette` is any sequence of `Color`. A color that is not among the swatches selects none of them,
rather than the nearest.

**The hex field** accepts `RGB`, `RRGGBB` and — with alpha enabled — `AARRGGBB`, with or without the
hash. Half-typed text is waited on rather than rejected, and text that does parse is left as it was
typed: rewriting `#1e8` to `#11EE88` under the caret would fight the person typing it.

**Opacity** is off by default. With `IsAlphaEnabled` a second strip appears and the hex field gains
two digits. Without it the color is always opaque: a color set with an alpha channel has it
removed, rather than carrying a value nothing on screen can edit.

### Grays keep their hue

A gray has no hue, and black has no saturation, so converting either back from RGB gives zero. If the
picker took that at face value, dragging the thumb to the gray edge of a blue square and back would
come out red.

It does not. The square and the strips are the source of truth while they are what is being dragged,
and an incoming color only moves them when they do not already describe it. `Hue`, `Saturation`,
`Brightness` and `Alpha` are there to read, or to bind to controls of your own.

### ColorField

`ColorField` is the form-sized version: a field showing the color and its hex value, which opens the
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

The picker opens in a popup under the field, or in a [Sheet](/components/sheet) when the window is
compact — the same switch [`Dropdown`](/components/dropdown#choosing-on-a-phone) makes, for the same
reason. The color is applied as it changes; there is no confirm step to forget.

### ColorPalette

The swatches are a control of their own. `ColorPalette` derives from `ListBox`, takes `Color` values
as its items, and exposes the choice as a two-way `SelectedColor`.

```xml
<kit:ColorPalette ItemsSource="{Binding BrandColors}" SelectedColor="{Binding LabelColor}" />
```

`ColorField.Open()` / `Close()` control the adaptive popup or sheet, `ClearColor()` selects
transparent, and `Opened` / `Closed` observe presentation state.

## Usage notes

### Not in this version

RGB and HSL number fields, an eyedropper, recent colors, and named colors in the hex field.

### Platform notes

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

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Alpha` | `double` | `1` | Each 0 to 1. |
| `Brightness` | `double` | `From Color` | Brightness, 0–1. Initially derived from the default Color. |
| `CanSelectColor` | `Func<Color, bool>?` | `null` | Composable policy for imperative color requests. |
| `Color` | `Color` | `#5B4BD6` | The chosen color. Binds two-way. |
| `ColorField.Color` | `Color` | `#5B4BD6` | The chosen color. Binds two-way. |
| `ColorField.ErrorText` | `string?` | `null` | As on every other field. |
| `ColorField.HelperText` | `string?` | `null` | As on every other field. |
| `ColorField.HexText` | `string` | `—` | The current color as the field writes it. |
| `ColorField.IsAlphaEnabled` | `bool` | `false` | Offers opacity in the picker. |
| `ColorField.IsOpen` | `bool` | `false` | Whether the picker is showing. Binds two-way. |
| `ColorField.IsReadOnly` | `bool` | `false` | Prevents user editing, opening, and clearing. |
| `ColorField.Label` | `string?` | `null` | As on every other field. |
| `ColorField.Palette` | `IEnumerable<Color>` | `16 colors` | The swatches offered in the picker. |
| `ColorField.PreviewBrush` | `IBrush` | `—` | A brush of the current color, for the swatch in the field. |
| `ColorField.SupportingText` | `string?` | `—` | The line under the picker: the error if there is one, the helper text otherwise. |
| `ColorField.UsesSheet` | `bool` | `—` | Whether the picker would open in a sheet right now. |
| `ColorPalette.DefaultColors` | `IReadOnlyList<Color>` | `—` | Static. The default sixteen. |
| `ColorPalette.ItemsSource` | `IEnumerable?` | `16 items` | The swatches, as Color values. |
| `ColorPalette.ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `ColorPalette.SelectedColor` | `Color?` | `null` | The chosen swatch. Binds two-way. |
| `ColorPalette.SelectedIndex` | `int` | `—` | Inherited from SelectingItemsControl. |
| `ColorPalette.SelectedItem` | `object?` | `—` | Inherited from SelectingItemsControl. |
| `ColorPalette.SelectedItems` | `IList?` | `—` | Inherited from ListBox. |
| `HexText` | `string?` | `#5B4BD6` | The color as hex. Editing it edits the color. |
| `Hue` | `double` | `From Color` | Hue in degrees, 0–360. Initially derived from the default Color. |
| `IsAlphaEnabled` | `bool` | `false` | Adds an opacity strip and keeps the alpha channel. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `OpaqueColor` | `Color` | `—` | The current color at full opacity: what the opacity strip fades from. |
| `Palette` | `IEnumerable<Color>` | `16 colors` | The swatches offered. |
| `PreviewBrush` | `IBrush` | `—` | A brush of the current color, for the preview. |
| `Saturation` | `double` | `From Color` | Saturation, 0–1. Initially derived from the default Color. |
| `ShowHex` | `bool` | `true` | Whether the hex field is shown. |
| `ShowPalette` | `bool` | `true` | Whether the swatches are shown. |
| `ShowSpectrum` | `bool` | `true` | Whether the square and the strips are shown. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ColorField.ClearColor()` | `void` | Clears the selected color to transparent. |
| `ColorField.Close()` | `bool` | Closes the picker presentation. |
| `ColorField.Open()` | `bool` | Opens the adaptive picker presentation. |
| `CommitHex(string? text)` | `bool` | Parses and commits a hex color. |
| `SetColor(Color color)` | `bool` | Commits an allowed color while preserving bindings. |
| `ToHex(Color color, bool withAlpha)` | `string` | Static. Formats a color as the hex field does. |
| `TryParseHex(string? text, out Color color)` | `bool` | Static. Reads what the hex field accepts. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ColorChanged` | `EventArgs` | The color changed, whichever part changed it. |
| `ColorCommitted` | `EventArgs` | An imperative color request committed. |
| `ColorField.Opened` | `EventArgs` | Raised after the picker opens. |
| `ColorField.Closed` | `EventArgs` | Raised after the picker closes. |
| `ColorPalette.SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|ColorPicker`. Entries written as `ColorPicker:state` are selector forms: append the pseudo-class to the type selector, such as `kit|ColorPicker:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `ColorPicker`, `ColorField`, `ColorPalette` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPopupBackground` | Popup Background brush from the active theme. |
| `KitBrushPopupBorder` | Popup Border brush from the active theme. |
| `KitColorFieldButton` | Color Field Button theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
