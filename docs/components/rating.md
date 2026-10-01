# Rating

## Presentation and behavior options

Related design reference: [MUI Rating API](https://mui.com/material-ui/api/rating/). These options use Avalonia properties and templates rather than React slots.

<Example example="rating-options" poster="/snapshots/fig-rating-options-light.png" posterDark="/snapshots/fig-rating-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Rating Value="{Binding Score}" AllowClear="False" ToggleOnClick="True"
            ActiveBrush="DeepPink" InactiveBrush="LightGray" />
```

`AllowClear=false` rejects zero through pointer, keyboard, and imperative rating requests; it does not reject an externally bound zero used to represent missing data. `ToggleOnClick=true` clears a repeated pointer selection only when clearing is allowed. `ActiveBrush`, `InactiveBrush`, and `SymbolGeometry` replace the star appearance without replacing keyboard handling. Null brushes keep theme-resource colors; null geometry uses the default star. Ratings remain whole-number steps.

<Api :rows="[
  { name: 'AllowClear', type: 'bool', default: 'true', summary: 'Allows interaction to clear the rating to zero.' },
  { name: 'ToggleOnClick', type: 'bool', default: 'false', summary: 'Clicking the selected rating clears it when AllowClear is enabled.' },
  { name: 'ActiveBrush', type: 'IBrush?', default: 'null', summary: 'Custom brush for selected symbols.' },
  { name: 'InactiveBrush', type: 'IBrush?', default: 'null', summary: 'Custom brush for unselected symbols.' },
  { name: 'SymbolGeometry', type: 'Geometry?', default: 'null', summary: 'Custom vector geometry replacing the star.' },
]" />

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

## API

<Api :rows="[
  { name: 'Value', type: 'int', default: '0', summary: 'Two-way selected value, clamped to zero through Maximum.' },
  { name: 'Maximum', type: 'int', default: '5', summary: 'Number of rating steps; coerced to at least one.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large star scale.' },
  { name: 'IsReadOnly', type: 'bool', default: 'false', summary: 'Keeps the current value visible while disabling pointer and keyboard changes.' },
  { name: 'CanRate', type: 'Func<int, bool>?', default: 'null', summary: 'Policy shared by pointer, keyboard, and imperative rating requests.' },
]" />

`SetRating()` and `ClearRating()` preserve the binding and report whether a request committed.
`RatingCommitted` observes successful requests; derived ratings can override `OnRatingCommitted`.

## Styling

Filled stars use `KitBrushPrimary`; empty stars use `KitBrushOutlineStrong`. Hover and focus resolve through the same semantic interaction tokens as the rest of the Kit.

