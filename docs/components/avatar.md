# Avatar

## Overview

A person or entity representation with image, initials fallback, and optional presence status.

## Examples

### Presentation and behavior options


<Example example="avatar-options" poster="/snapshots/fig-avatar-options-light.png" posterDark="/snapshots/fig-avatar-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Avatar Initials="AM" ImageStretch="Uniform" FallbackContent="●" />
```

`Source` takes precedence over `FallbackContent`, which takes precedence over `Initials`. Use `FallbackContentTemplate` for an avatar illustration or arbitrary view-model content. `ImageStretch` only affects the image; it does not change the avatar shape. Image loading remains application-owned: supply a decoded `IImage`, or switch to fallback content after a load failure.

A compact person or entity representation with image, initials fallback, shape and presence status.

```xml
<kit:Avatar Initials="CW" Status="Success" />
```

When `Source` is supplied it fills the avatar; `Initials` remains the lightweight fallback for unavailable images.

<Example example="avatar"
  poster="/snapshots/fig-avatar-light.png"
  posterDark="/snapshots/fig-avatar-dark.png"
  :height="500"
  caption="Change initials, shape, status and size in the live control." />

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

### Diameter and automatic color

<Figure src="/snapshots/fig-avatar-colors-light.png" dark="/snapshots/fig-avatar-colors-dark.png" alt="Avatars with a different color for each person, and avatars at diameters from 24 to 112 pixels" />

```xml
<kit:Avatar Initials="GH" AutoColor="True" ColorSeed="Grace Hopper" />
<kit:Avatar Initials="AL" Diameter="80" />
```

`Diameter` sets an exact width and height in pixels and scales the text to fit, for sizes between and beyond small, medium and large. `AutoColor` chooses a background and text color from the person, so a list of people without photos is not a row of identical circles. The same seed always gets the same color on every run and every machine. `ColorSeed` is what it chooses from, such as a full name or an id. Unset, it uses `Initials`.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoColor` | `bool` | `false` | Picks the colors from the person. |
| `ColorSeed` | `string?` | `null` | What `AutoColor` chooses from. Unset, it uses `Initials`. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Diameter` | `double` | `NaN` | Exact size in pixels. Not a number uses `Size`. |
| `FallbackContent` | `object?` | `null` | Content used instead of initials when there is no image. |
| `FallbackContentTemplate` | `IDataTemplate?` | `null` | Template for fallback content. |
| `ImageStretch` | `Stretch` | `Stretch.UniformToFill` | Scaling applied to the avatar image. |
| `Initials` | `string?` | `null` | Short textual fallback, normally one or two initials. |
| `Shape` | [`AvatarShape`](/csharp/avatar-shape) | `Circle` | Circle or rounded Square. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small (30px), Medium (38px) or Large (46px). |
| `Source` | `IImage?` | `null` | Image shown when present. |
| `Status` | [`AvatarStatus`](/csharp/avatar-status) | `None` | None, Success, Warning or Danger presence indicator. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Avatar`. Entries written as `Avatar:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Avatar:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


The fallback surface uses `KitBrushPrimarySubtle`; status dots use `KitBrushSuccess`, `KitBrushWarning` and `KitBrushDanger` and remain legible against `KitBrushSurface`.

| Token or style target | Purpose |
| --- | --- |
| `:tone-1` to `:tone-4` | Pseudo-classes set by `AutoColor`. The default tone uses the primary tint. |
| `Avatar` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushSuccess` | Success brush from the active theme. |
| `KitBrushSurface` | Surface brush from the active theme. |
| `KitBrushWarning` | Warning brush from the active theme. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitRadiusPill` | Radius Pill theme metric. |
| `Avatar:circle` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:has-fallback` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:has-source` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:has-status` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:small` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:square` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:status-danger` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:status-success` | State selector maintained by the control; use it in styles to customize that state. |
| `Avatar:status-warning` | State selector maintained by the control; use it in styles to customize that state. |
