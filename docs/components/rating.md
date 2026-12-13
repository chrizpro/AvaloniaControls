# Rating

## Overview

An accessible, keyboard-operable rating selector rendered as a row of stars.

## Examples

### Presentation and behavior options


<Example example="rating-options" poster="/snapshots/fig-rating-options-light.png" posterDark="/snapshots/fig-rating-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Rating Value="{Binding Score}" AllowClear="False" ToggleOnClick="True"
            ActiveBrush="DeepPink" InactiveBrush="LightGray" />
```

`AllowClear=false` rejects zero through pointer, keyboard, and imperative rating requests; it does not reject an externally bound zero used to represent missing data. `ToggleOnClick=true` clears a repeated pointer selection only when clearing is allowed. `ActiveBrush`, `InactiveBrush`, and `SymbolGeometry` replace the star appearance without replacing keyboard handling. Null brushes keep theme-resource colors; null geometry uses the default star. Set `AllowHalf=true` to enable half values, half symbols and half-step keyboard selection.

A keyboard-operable, bounded star rating.

```xml
<kit:Rating Value="{Binding Score}" Maximum="5" />
```

`Value` is two-way and always constrained from zero through `Maximum`. Click a star or use arrow keys; Home clears and End selects the maximum.

<Example example="rating"
  poster="/snapshots/fig-rating-light.png"
  posterDark="/snapshots/fig-rating-dark.png"
  :height="520"
  caption="Try pointer and keyboard selection, then switch it to display-only." />

`SetRating()` and `ClearRating()` preserve the binding and report whether a request committed.
`RatingCommitted` observes successful requests; derived ratings can override `OnRatingCommitted`.

### Half ratings

<Example example="rating" poster="/snapshots/fig-rating-half-light.png"
  posterDark="/snapshots/fig-rating-half-dark.png" :height="520"
  caption="Enable half values and choose a fraction of a star." />

```xml
<kit:Rating Value="3.5" AllowHalf="True" />
```

`Value` and `CanRate` use `double`. Existing integer ratings still work, but models that need
half values should also use `double`. Turning `AllowHalf` off rounds to a whole star.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActiveBrush` | `IBrush?` | `null` | Custom brush for selected symbols. |
| `AllowClear` | `bool` | `true` | Allows interaction to clear the rating to zero. |
| `AllowHalf` | `bool` | `false` | Enables half-star values and half-step keyboard changes. |
| `CanRate` | `Func<double, bool>?` | `null` | Policy shared by pointer, keyboard, and imperative rating requests. |
| `InactiveBrush` | `IBrush?` | `null` | Custom brush for unselected symbols. |
| `IsReadOnly` | `bool` | `false` | Keeps the current value visible while disabling pointer and keyboard changes. |
| `Maximum` | `int` | `5` | Number of rating steps; coerced to at least one. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large star scale. |
| `SymbolGeometry` | `Geometry?` | `null` | Custom vector geometry replacing the star. |
| `ToggleOnClick` | `bool` | `false` | Clicking the selected rating clears it when AllowClear is enabled. |
| `Value` | `double` | `0` | Two-way selected value, clamped to zero through Maximum. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearRating()` | `bool` | Clears the rating to zero. |
| `SetRating(double value)` | `bool` | Requests a rating between zero and Maximum. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RatingCommitted` | `EventArgs` | Raised after a rating request commits. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Rating`. Entries written as `Rating:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Rating:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Filled stars use `KitBrushPrimary`; empty stars use `KitBrushOutlineStrong`. Hover and focus resolve through the same semantic interaction tokens as the rest of the Kit.

| Token or style target | Purpose |
| --- | --- |
| `Rating` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushHover` | Hover brush from the active theme. |
| `KitBrushPrimarySubtleHover` | Primary Subtle Hover brush from the active theme. |
| `KitControlHeightLg` | Control Height Lg theme metric. |
| `KitControlHeightMd` | Control Height Md theme metric. |
| `KitControlHeightSm` | Control Height Sm theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `Rating:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Rating:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Rating:readonly` | State selector maintained by the control; use it in styles to customize that state. |
| `Rating:small` | State selector maintained by the control; use it in styles to customize that state. |
