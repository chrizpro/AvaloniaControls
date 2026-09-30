# Rating

A keyboard-operable, bounded star rating.

```xml
<kit:Rating Value="{Binding Score}" Maximum="5" />
```

`Value` is two-way and always constrained from zero through `Maximum`. Click a star or use arrow keys; Home clears and End selects the maximum.

<Example example="rating"
  poster="/snapshots/feedback-components-light.png"
  posterDark="/snapshots/feedback-components-dark.png"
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


