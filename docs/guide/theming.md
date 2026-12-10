# Theming

For practical examples of applying these tokens, sharing styles, and customizing individual
controls, start with the [Styling guide](/guide/styling).

No control template in this library contains a literal color. Every value a control draws resolves
through a named token, which means restyling the whole set is a matter of redefining a handful of
resources rather than forking a template.

::: tip Every swatch below is live
The values are read from the resolved CSS custom properties, which the test suite generates from
the library's own resource dictionaries. Toggle the site theme and watch them change.
:::

## Surfaces and outlines

<Tokens :tokens="[
  { name: 'kit-brush-surface', desc: 'Page background' },
  { name: 'kit-brush-surface-raised', desc: 'Cards, popups, anything lifted off the page' },
  { name: 'kit-brush-surface-sunken', desc: 'Wells and inset areas' },
  { name: 'kit-brush-surface-variant', desc: 'Tinted fills and filled fields' },
  { name: 'kit-brush-outline', desc: 'Hairline borders' },
  { name: 'kit-brush-outline-strong', desc: 'Borders that need to carry weight' },
  { name: 'kit-brush-popup-background', desc: 'Dropdown popup surface' },
  { name: 'kit-brush-popup-border', desc: 'Dropdown popup border' },
]" />

## Foreground

<Tokens :tokens="[
  { name: 'kit-brush-foreground', desc: 'Body and heading text' },
  { name: 'kit-brush-foreground-muted', desc: 'Secondary text' },
  { name: 'kit-brush-foreground-subtle', desc: 'Placeholders and captions' },
  { name: 'kit-brush-foreground-on-accent', desc: 'Text on a filled accent surface' },
]" />

## Accent and status

<Tokens :tokens="[
  { name: 'kit-brush-primary', desc: 'Filled buttons, active borders' },
  { name: 'kit-brush-primary-hover', desc: 'Hover step' },
  { name: 'kit-brush-primary-pressed', desc: 'Pressed step' },
  { name: 'kit-brush-primary-subtle', desc: 'Tonal fills, selected rows' },
  { name: 'kit-brush-primary-text', desc: 'Accent-colored text and outlines' },
  { name: 'kit-brush-danger', desc: 'Destructive fills' },
  { name: 'kit-brush-danger-subtle', desc: 'Destructive tints' },
  { name: 'kit-brush-danger-text', desc: 'Error messages' },
  { name: 'kit-brush-success', desc: 'Confirmation' },
  { name: 'kit-brush-warning', desc: 'Caution' },
]" />

## States

<Tokens :tokens="[
  { name: 'kit-brush-hover', desc: 'Neutral hover overlay' },
  { name: 'kit-brush-pressed', desc: 'Neutral pressed overlay' },
  { name: 'kit-brush-focus-ring', desc: 'Keyboard focus' },
  { name: 'kit-brush-selection-ring', desc: 'Selected card' },
  { name: 'kit-brush-disabled-background', desc: 'Disabled fill' },
  { name: 'kit-brush-disabled-foreground', desc: 'Disabled text' },
  { name: 'kit-brush-scrim', desc: 'Busy overlay' },
  { name: 'kit-brush-skeleton-base', desc: 'Loading placeholder' },
]" />

## Metrics

Spacing, radii, type sizes, control heights, elevation and motion follow the same rule and use the
same override mechanism.

| Family | Keys |
| --- | --- |
| Spacing | `KitSpacing1`–`KitSpacing8` (2px to 32px) |
| Padding | `KitPaddingCompact`, `KitPaddingDefault`, `KitPaddingComfortable`, `KitCardPadding` |
| Radii | `KitRadiusNone`, `Sm`, `Md`, `Lg`, `Xl`, `Pill` |
| Type | `KitFontSizeXs`–`KitFontSize2Xl` |
| Heights | `KitControlHeightSm` (30), `Md` (38), `Lg` (46) |
| Elevation | `KitShadow0`–`KitShadow4` |
| Motion | `KitDurationInstant`, `Fast`, `Normal`, `Slow`, `Shimmer` |

`KitControlHeightLg` is the only size that clears the 44px touch-target floor, which is why
`Size="Large"` is the recommendation for primary actions on mobile.

## Overriding a token

Declare a resource with the same key in your application resources. Because the control themes
resolve tokens dynamically, the change applies everywhere at once.

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF0E7C66" />
                <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#FF0B6754" />
                <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#FF0B6754" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Dark">
                <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF2AA189" />
                <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#FF3FB89F" />
                <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#FF3FB89F" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

::: warning Two tokens, not one
`KitBrushPrimary` is a *fill* and `KitBrushPrimaryText` is a *text and outline* color. They differ
because a hue readable as text on a page background is usually too light to carry white label text,
and the reverse. Override both, and check the contrast of each in its own role.
:::

## Where the site's palette comes from

The colors on this page are not transcribed from the AXAML. A test resolves every token through
the live theme — the same lookup a running control uses — and writes them out as CSS custom
properties. The site's palette is a projection of the library's, so the two cannot drift.
