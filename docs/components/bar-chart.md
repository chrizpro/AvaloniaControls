# Bar Chart

## Overview

Use `BarChart` to compare discrete categories. Each value becomes a separate vertical bar.

## Examples

<Example example="bar-chart" poster="/snapshots/fig-bar-chart-light.png" posterDark="/snapshots/fig-bar-chart-dark.png" :height="620" />

```xml
<kit:BarChart Values="{Binding QuarterlyRevenue}" ShowGridLines="True" />
```

Set `Accent` to give the series a semantic color; otherwise the active theme's primary color is used.

All chart types inherit `SetValues()`, `ClearValues()`, `TryGetValue()`, and `DataChanged`. These are
useful for streaming or imperative data sources while `Values` remains the normal bindable API.

### Variations

```xml
<kit:BarChart Values="{Binding Revenue}" Orientation="Horizontal" />
<kit:BarChart Values="{Binding Margin}" Minimum="-10" Maximum="20" />
<kit:BarChart Values="{Binding Revenue}" BarCornerRadius="0" BarWidthRatio="0.35" ShowGridLines="False" />
```

With a fixed `Minimum` below zero, bars grow up or down from the zero line rather than from the
bottom of the plot.

### Grouped and stacked bars

Set `Layout="Grouped"` (the default) for side-by-side series, or `Layout="Stacked"` for cumulative bars. Positive and negative values stack separately from zero. Both orientations support either layout. Stacks use square joining edges; `BarCornerRadius` applies to grouped bars. Missing entries keep their category slot and draw no bar.

Use `TryGetBarBounds()` to compose a custom hover target or tooltip. The series index refers to the original collection, including hidden series; bounds are in chart-local coordinates after layout.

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

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. |
| `BarCornerRadius` | `double` | `4` | Corner radius of each bar. |
| `BarWidthRatio` | `double` | `0.62` | Fraction of a category slot occupied by its bar, clamped to 0.05–1. |
| `ChartSeries.Brush` | `IBrush?` | `null` | Stroke/bar override; null selects a stable theme palette color. |
| `ChartSeries.Fill` | `IBrush?` | `null` | Area fill override; null selects a translucent series color. |
| `ChartSeries.IsVisible` | `bool` | `true` | Includes the series in rendering and automatic scale calculation. |
| `ChartSeries.Label` | `string?` | `null` | Name for application-supplied legends and tooltips. |
| `ChartSeries.Values` | `IReadOnlyList<double>` | `Empty collection` | Observations at category indexes; nonfinite values are missing data. |
| `GridLineBrush` | `IBrush?` | `null` | Reference-line brush. Uses the active theme outline brush when unset. |
| `GridLineCount` | `int` | `5` | Number of reference lines, clamped to 2–12. |
| `GridLineThickness` | `double` | `1` | Reference-line width; zero hides the lines. |
| `Layout` | [`BarChartLayout`](/csharp/bar-chart-layout) | `Grouped` | Grouped or Stacked series, with separate positive/negative stacks. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. |
| `Orientation` | [`ChartOrientation`](/csharp/chart-orientation) | `Vertical` | Vertical or horizontal layout. |
| `PlotPadding` | `Thickness` | `12,12,12,12` | Insets the plotting area from the control bounds. |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `Empty collection` | Named series; when nonempty, replaces Values. Each chart owns its default collection. |
| `ShowGridLines` | `bool` | `true` | Shows reference lines behind the data. |
| `Values` | `IReadOnlyList<double>` | `Empty collection` | Ordered observations. Replace the list or use SetValues() to update the chart. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears the values through SetValues(). |
| `GetValueRange()` | `(double Minimum, double Maximum)` | Shared visible-series scale, including explicit overrides. |
| `Refresh()` | `void` | Redraws after an in-place data edit and raises DataChanged. |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces the values, preserves the binding, and raises DataChanged. |
| `TryGetBarBounds(int seriesIndex, int categoryIndex, out Rect bounds)` | `bool` | Returns chart-local bar bounds; false for hidden, missing, or absent entries. |
| `TryGetValue(int index, out double value)` | `bool` | Returns whether the index exists and writes the value to the out parameter. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by data-update methods and observed series/value changes while attached. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|BarChart`. Entries written as `BarChart:state` are selector forms: append the pseudo-class to the type selector, such as `kit|BarChart:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `BarChart` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
