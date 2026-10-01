# Bubble map

Plot three numeric dimensions with `BubbleMap`: horizontal position is X, vertical position is Y, and bubble size represents a non-negative value.

<Example example="bubble-map" poster="/snapshots/fig-bubble-map-light.png" posterDark="/snapshots/fig-bubble-map-dark.png" :height="620" />

```xml
<kit:BubbleMap Points="{Binding RevenueByConversionAndLatency}" />
```

## API

Each `BubbleMapPoint` supplies `X`, `Y`, and `Value`. `MinimumX` and `MaximumX` fix the horizontal domain; inherited `Minimum` and `Maximum` fix the vertical domain. Otherwise each axis is inferred from the finite points. `MinimumBubbleSize`, `MaximumBubbleSize`, `BubbleFill`, and `BubbleOutline` style the markers. Inherited grid settings control both horizontal and vertical guides. `SetPoints`, `ClearPoints`, and `DataChanged` support imperative updates.

Non-finite coordinates and negative or non-finite values are ignored. Bubble diameter scales with the square root of value, so the represented area grows approximately with the value. This is an X/Y data visualization, not a geographic map.
