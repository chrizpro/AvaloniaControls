# Histogram

Use `Histogram` for frequency counts across continuous bins. Adjacent bars touch to communicate
that the ranges are continuous rather than independent categories.

<Example example="histogram" poster="/snapshots/histogram-light.png" posterDark="/snapshots/histogram-dark.png" :height="620" />

```xml
<kit:Histogram Values="{Binding BinCounts}" />
```

## API

`BinGap` controls separation between bins from `0` through `0.8`. `Outline` and
`OutlineThickness` style bin edges. The shared `Minimum`, `Maximum`, `Accent`, `PlotPadding`,
`ShowGridLines`, `GridLineCount`, `GridLineBrush`, and `GridLineThickness` properties control the
scale and plotting surface.
