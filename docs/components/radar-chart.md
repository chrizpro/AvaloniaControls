# Radar Chart

## Overview

`RadarChart` compares values across category axes arranged around a shared center. Use it for
profiles such as quality, speed, support, and value, with every category on the same scale.

## Examples

<Example example="radar-chart" poster="/snapshots/fig-radar-chart-light.png" posterDark="/snapshots/fig-radar-chart-dark.png" :height="680" caption="Category labels, radial grids, markers, and overlapping comparison series." />

```xml
<kit:RadarChart Values="{Binding Scores}" Labels="{Binding Categories}"
                Minimum="0" Maximum="100" Height="360" />
```

### Multiple profiles

```csharp
chart.Labels = new[] { "Quality", "Speed", "Support", "Value", "Reliability", "Reach" };
chart.Minimum = 0;
chart.Maximum = 100;
chart.Series.Add(new ChartSeries { Label = "Current", Values = new double[] { 85, 65, 90, 75, 55, 80 } });
chart.Series.Add(new ChartSeries { Label = "Comparison", Values = new double[] { 70, 85, 65, 80, 90, 60 } });
```

A nonempty `Series` collection replaces `Values`. Visible series share category angles and the
same radial scale. Each series supports `Label`, `Brush`, `Fill`, and `IsVisible`; hiding a series
keeps its original palette index. Compose a legend from the series labels and visibility properties.
The chart does not supply a legend or pointer tooltip. `TryGetPoint()` exposes marker coordinates
for application annotations, using original series collection indexes, or index zero for `Values`.

### Grid and presentation

```xml
<kit:RadarChart Values="{Binding Scores}" Labels="{Binding Categories}"
                GridShape="Circle" ShowFill="False" ShowMarkers="True"
                StartAngle="-90" Clockwise="True" />
```

`GridShape` selects polygon or circular rings. `ShowGridLines` controls rings; `ShowAxisLines`
independently controls spokes. Both use `GridLineBrush` and `GridLineThickness`. `GridLineCount`
counts rings outside the center. `StartAngle` is in degrees, with -90 at the top; `Clockwise`
controls category direction.

`ShowFill`, `Fill`, and `FillOpacity` control polygon interiors. A chart-wide `Fill` overrides each
series fill; opacity multiplies the brush's own opacity. `StrokeThickness="0"` hides outlines;
`MarkerSize="0"` or `ShowMarkers="False"` hides markers. `ShowLabels`, `LabelFontSize`, `LabelBrush`,
and `LabelGap` control category captions. Labels reserve plot space and long captions use ellipsis.

## Usage notes

- The number of axes is the larger of the label count and the longest visible series. Missing
  captions use one-based axis numbers. At least three axes are required to draw a radar plot.
- Values outside the shared range clamp to the center or outer ring. Fix the range when comparing
  percentages or profiles across charts; otherwise visible finite values determine the scale,
  including zero, consistently with the other category charts.
- NaN, infinity, and absent trailing observations retain their category positions. Missing data
  suppresses that series' filled polygon; only adjacent finite observations connect,
  and finite observations still show markers. Missing values are never replaced with zero.
- Observable labels, values, series collections, and series property changes redraw while attached.
  Replace plain arrays/lists or call `Refresh()` after editing them in place. Call `SetValues()` and
  `ClearValues()` for the fallback list; these do not change a nonempty `Series` collection.
- Radar charts work best with a small number of comparable categories. Normalize measurements with
  different units before plotting them; each axis uses the same scale. Supply a textual summary or
  accompanying data table when users need precise values or accessible data.

## API

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | First-series color override. |
| `ChartSeries.Label / Values / Brush / Fill / IsVisible` | `string? / IReadOnlyList<double> / IBrush? / IBrush? / bool` | `null / Empty / null / null / true` | Series data and styling, shared with bar, line, and area charts. |
| `Clockwise` | `bool` | `true` | Direction of category progression. |
| `Fill` | `IBrush?` | `null` | Chart-wide polygon fill override. |
| `FillOpacity` | `double` | `1` | Additional fill opacity, clamped to 0–1. |
| `GridLineBrush` | `IBrush?` | `null` | Ring and spoke brush; null uses the outline token. |
| `GridLineCount` | `int` | `5` | Number of rings, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Ring and spoke width; zero hides both. |
| `GridShape` | [`RadarGridShape`](/csharp/radar-grid-shape) | `Polygon` | Polygon or Circle rings. |
| `LabelBrush` | `IBrush?` | `null` | Caption brush; null uses muted foreground. |
| `LabelFontSize` | `double` | `12` | Caption size, clamped to 1–96. |
| `LabelGap` | `double` | `8` | Space between captions and the outer ring. |
| `Labels` | `IReadOnlyList<string>` | `Empty` | Category captions in observation order. |
| `MarkerSize` | `double` | `6` | Marker diameter in pixels. |
| `Minimum / Maximum` | `double` | `NaN` | Explicit shared radial scale bounds; NaN chooses automatic bounds. |
| `PlotPadding` | `Thickness` | `12` | Space around the chart, before label reservation. |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `Empty` | Named, styled, visible/hidden profiles sharing the scale. |
| `ShowAxisLines` | `bool` | `true` | Spoke visibility, independently of rings. |
| `ShowFill` | `bool` | `true` | Fills complete polygons. |
| `ShowGridLines` | `bool` | `true` | Concentric ring visibility. |
| `ShowLabels` | `bool` | `true` | Caption visibility and space reservation. |
| `ShowMarkers` | `bool` | `true` | Finite observation marker visibility. |
| `StartAngle` | `double` | `-90` | First axis angle in degrees; normalized modulo 360. |
| `StrokeThickness` | `double` | `2` | Profile outline width; zero hides strokes. |
| `Values` | `IReadOnlyList<double>` | `Empty` | Single-profile fallback when Series is empty. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears fallback Values. |
| `GetValueRange()` | `(double Minimum, double Maximum)` | Shared finite bounds across visible series and explicit overrides. |
| `Refresh()` | `void` | Redraws after in-place edits and raises DataChanged. |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces fallback Values and raises DataChanged. |
| `TryGetPoint(int seriesIndex, int categoryIndex, out Point point)` | `bool` | Gets a visible finite observation in local coordinates; false for missing data, hidden series, fewer than three axes, or no plot room. |
| `TryGetValue(int index, out double value)` | `bool` | Queries the fallback list, independent of Series. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Explicit data methods, series changes, and notifying label/value/series updates while attached. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|RadarChart`. Entries written as `RadarChart:state` are selector forms: append the pseudo-class to the type selector, such as `kit|RadarChart:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `RadarChart` | Style the custom-drawn chart through its public properties. |
| `KitBrushPrimary / KitBrushPrimarySubtle` | Default first-series stroke and subtle fill. |
| `KitBrushSuccess / KitBrushWarning / KitBrushDanger / KitBrushInfo` | Stable comparison-series palette. |
| `KitBrushOutline` | Default rings and spokes. |
| `KitBrushForegroundMuted` | Default category captions. |
| `ChartSeries.Brush / Fill` | Per-profile semantic colors and polygon fill. |
