# Line Chart

## Overview

Use `LineChart` when the order between observations matters, especially for change over time.

## Examples

<Example example="line-chart" poster="/snapshots/fig-line-chart-light.png" posterDark="/snapshots/fig-line-chart-dark.png" :height="620" />

```xml
<kit:LineChart Values="{Binding WeeklyActiveUsers}" />
```

Use `StrokeThickness`, `ShowMarkers`, and `MarkerSize` to tune the series. Scale, padding, accent,
and grid appearance come from the shared chart properties: `Minimum`, `Maximum`, `PlotPadding`,
`Accent`, `GridLineCount`, `GridLineBrush`, and `GridLineThickness`.

### Variations

```xml
<kit:LineChart Values="{Binding Latency}" ShowMarkers="False" StrokeThickness="2" />
```

Markers help when there are few points and each one matters; drop them for a long series, where
they turn the line into a row of beads.

### Interpolation and missing observations

```xml
<kit:LineChart Values="{Binding Inventory}"
               Interpolation="StepAfter" MarkerShape="Square" />
```

`Interpolation` accepts `Linear` (the default), `StepBefore`, `StepAfter`, and `StepCenter`.
Step-before changes at the earlier observation, step-after changes at the later one, and
step-center changes halfway between them. Steps suit quantities that stay constant until an event,
such as inventory or a configured limit.

Represent a missing observation with `double.NaN`. NaN and infinity values break the line by
default and are excluded from the automatic scale. Set `SpanGaps="True"` to connect the remaining
observations. Missing entries keep their X slots in either mode; removing them from the collection
would change the spacing. A single finite observation still draws its marker.

### Stroke and marker styling

```csharp
var chart = new LineChart
{
    Values = new double[] { 10, 18, double.NaN, 25, 22 },
    StrokeDashArray = new double[] { 4, 2 },
    MarkerShape = ChartMarkerShape.Diamond,
    MarkerFill = Brushes.Transparent,
    MarkerOutline = Brushes.Teal,
    MarkerOutlineThickness = 2,
};
```

`StrokeThickness="0"` leaves only markers. All styling properties can be bound; use the shared
theme brushes when custom colors should follow light and dark themes.

### Multiple series and shared scale

```csharp
chart.Series.Add(new ChartSeries { Label = "Current", Values = new double[] { 20, 35, 28 } });
chart.Series.Add(new ChartSeries { Label = "Previous", Values = new double[] { 15, 40, 24 } });
// Hide a series without changing its palette index:
chart.Series[1].IsVisible = false;
```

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

Series use evenly spaced category positions. For numeric X coordinates use `ScatterPlot`.
Axis labels, built-in legends, tooltips, zooming, and smooth curves are planned in the
[component depth roadmap](/releases/roadmap#component-depth).

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `ChartSeries.Brush` | `IBrush?` | `null` | Stroke/bar override; null selects a stable theme palette color. |
| `ChartSeries.Fill` | `IBrush?` | `null` | Area fill override; null selects a translucent series color. |
| `ChartSeries.IsVisible` | `bool` | `true` | Includes the series in rendering and automatic scale calculation. |
| `ChartSeries.Label` | `string?` | `null` | Name for application-supplied legends and tooltips. |
| `ChartSeries.Values` | `IReadOnlyList<double>` | `Empty collection` | Observations at category indexes; nonfinite values are missing data. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `Interpolation` | [`ChartInterpolation`](/csharp/chart-interpolation) | `Linear` | How observations are connected. Defaults to straight lines. |
| `MarkerFill` | `IBrush?` | `null` | Marker fill brush; null uses the series accent. |
| `MarkerOutline` | `IBrush?` | `null` | Marker outline brush. |
| `MarkerOutlineThickness` | `double` | `0` | Marker outline width; zero omits the outline. |
| `MarkerShape` | [`ChartMarkerShape`](/csharp/chart-marker-shape) | `Circle` | Circle, Square, or Diamond observation markers. |
| `MarkerSize` | `double` | `8` | Marker diameter in device-independent pixels. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `Empty collection` | Named series; when nonempty, replaces Values. Each chart owns its default collection. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |
| `ShowMarkers` | `bool` | `true` | Shows a marker at each finite observation. |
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

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|LineChart`. Entries written as `LineChart:state` are selector forms: append the pseudo-class to the type selector, such as `kit|LineChart:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `LineChart` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
