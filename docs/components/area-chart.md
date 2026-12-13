# Area Chart

## Overview

`AreaChart` combines a trend line with a filled baseline, making accumulated magnitude easier to
scan while preserving the shape of change.

## Examples

<Example example="area-chart" poster="/snapshots/fig-area-chart-light.png" posterDark="/snapshots/fig-area-chart-dark.png" :height="620" />

```xml
<kit:AreaChart Values="{Binding RequestsPerMinute}" ShowGridLines="False" />
```

`StrokeThickness` controls the trend edge and `AreaFill` replaces the theme's subtle fill brush.
The shared scale, accent, padding, and complete grid-line API remain available.

### Variations

```xml
<kit:AreaChart Values="{Binding Utilization}" Minimum="0" Maximum="100" GridLineCount="3" />
```

Fix `Minimum` and `Maximum` when the values are a percentage, so a quiet day does not fill the plot
the way a busy one does.

### Fill baseline

```xml
<kit:AreaChart Values="{Binding ProfitChanges}" Minimum="-20" Maximum="40" Baseline="0" />
```

`Baseline` is a value in the chart's Y scale. Its default, `double.NaN`, fills to the bottom of the
plot, preserving the original behavior. Set it to zero for positive and negative changes, or to
another reference value for deviations from a target. A baseline outside the scale is clamped to
the plot edge; it does not expand the automatic scale. Set `Minimum` and `Maximum` to include a
reference value that should be visible inside the plot.

The stroke follows only the trend edge. The closing edges and baseline have no outline, and
`StrokeThickness="0"` draws only the fill.

### Stepped trends and gaps

```xml
<kit:AreaChart Values="{Binding Inventory}" Interpolation="StepAfter" SpanGaps="False" />
```

Area and line charts share `Interpolation`, `SpanGaps`, and `StrokeDashArray`. Choose `Linear`,
`StepBefore`, `StepAfter`, or `StepCenter`. Dash lengths use stroke-width units; the fill remains
solid. See [Line chart styling](/components/line-chart#stroke-and-marker-styling).

NaN and infinity observations are excluded from the scale and split the fill into separate runs.
Each run closes to the baseline at its own first and last X position, leaving missing regions
empty. Set `SpanGaps="True"` to connect and fill across those regions. A run with only one
observation has no area to fill.

### Multiple series and shared scale

```csharp
chart.Series.Add(new ChartSeries { Label = "Current", Values = new double[] { 20, 35, 28 } });
chart.Series.Add(new ChartSeries { Label = "Previous", Values = new double[] { 15, 40, 24 } });
// Hide a series without changing its palette index:
chart.Series[1].IsVisible = false;
```

Area series overlap rather than stack. A chart-wide `AreaFill` overrides every series fill; otherwise each series uses `ChartSeries.Fill` or its translucent color.

An empty `Series` collection uses `Values`. A nonempty collection replaces it; hiding all series
leaves an empty plot. Visible series share one scale and category positions based on the longest
visible series. Shorter series leave unused trailing positions. NaN and infinity represent missing data.

`ChartSeries.Brush` overrides its line/bar color and `Fill` overrides its area fill. Theme palette
colors keep their original collection index when a series is hidden. `Accent` supplies the first
series color when that series has no explicit brush. Compose application-specific legends using
`Label` and bind visibility controls to `IsVisible`.

`SetValues()`, `ClearValues()`, and `TryGetValue()` operate on the fallback `Values` list.
For multiple series, update or inspect each `ChartSeries.Values` instead.

While attached, charts observe notifying series/value collections and series property changes.
Replace plain arrays/lists, or call `Refresh()` after editing them in place. `GetValueRange()`
returns the shared bounds for application-supplied labels or annotations.

## Usage notes

### Current scope

Multiple series overlap their fills on a shared scale. Stacked areas, axis labels, built-in legends, tooltips,
zooming, and smooth curves belong to the next shared chart layer in the
[component depth roadmap](/releases/roadmap#component-depth).

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `AreaFill` | `IBrush?` | `null` | Area fill brush; null uses the theme primary subtle brush. |
| `Baseline` | `double` | `NaN` | Reference value to fill toward. NaN fills to the plot bottom; explicit values are clamped to the plot. |
| `ChartSeries.Brush` | `IBrush?` | `null` | Stroke/bar override; null selects a stable theme palette color. |
| `ChartSeries.Fill` | `IBrush?` | `null` | Area fill override; null selects a translucent series color. |
| `ChartSeries.IsVisible` | `bool` | `true` | Includes the series in rendering and automatic scale calculation. |
| `ChartSeries.Label` | `string?` | `null` | Name for application-supplied legends and tooltips. |
| `ChartSeries.Values` | `IReadOnlyList<double>` | `Empty collection` | Observations at category indexes; nonfinite values are missing data. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `Interpolation` | [`ChartInterpolation`](/csharp/chart-interpolation) | `Linear` | How observations are connected. Defaults to straight lines. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `Empty collection` | Named series; when nonempty, replaces Values. Each chart owns its default collection. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |
| `SpanGaps` | `bool` | `false` | Connect across NaN and infinity values. Missing positions still occupy their original X slot. |
| `StrokeDashArray` | `IReadOnlyList<double>` | `Empty collection` | Alternating dash and gap lengths in stroke-width units. Empty means solid. Replace the list to update it. |
| `StrokeThickness` | `double` | `3` | Width of the series stroke. |
| `Values` | `IReadOnlyList<double>` | `Empty collection` | Ordered observations. Replace the list or use SetValues() to update the chart. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears the values through SetValues(). |
| `GetValueRange()` | `(double Minimum, double Maximum)` | Shared visible-series scale, including explicit overrides. |
| `Refresh()` | `void` | Redraws after an in-place data edit and raises DataChanged. |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces the values, preserves the binding, and raises DataChanged. |
| `TryGetValue(int index, out double value)` | `bool` | Returns whether the index exists and writes the value to the out parameter. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by data-update methods and observed series/value changes while attached. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|AreaChart`. Entries written as `AreaChart:state` are selector forms: append the pseudo-class to the type selector, such as `kit|AreaChart:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `AreaChart` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
