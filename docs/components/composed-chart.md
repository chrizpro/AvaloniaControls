# Composed Chart

## Overview

Bar, line and area series share category positions. A series can use a separate numeric value scale; separate axis furniture is not drawn.

## Examples

<Example example="chart-interaction" poster="/images/advanced-examples.svg" :height="760" caption="Run the example to try these features." />

## Usage notes

See the [Advanced controls guide](/guide/advanced-controls) for interaction contracts, application responsibilities and remaining gaps.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| CategoryLabels | `IReadOnlyList<string>` | empty | Category labels. |
| ChartSeries.Axis | ChartAxis? | null | Optional per-series value scale. |
| ChartSeries.Kind | ChartSeriesKind | Line | Bar, line or area presentation. |
| EnableBrushSelection | bool | false | Shift+drag region selection. |
| EnableZoom | bool | false | Cartesian zoom and pan. |
| Series | `ObservableCollection<`[`ChartSeries`](/csharp/chart-series)`>` | empty | Stable IDs, labels and values. |
| ShowAxisLabels | bool | false | Draw value and category labels. |
| ValueAxis | ChartAxis? | null | Shared formatting and scale. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| GetAccessibleData() | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Labels, values and positions for data alternatives. |
| Highlight(seriesId, index) | void | Link highlights across charts. |
| Refresh() | void | Redraw after plain object settings change. |
| ResetView() | void | Reset zoom and pan. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| HighlightChanged | ChartItemEventArgs | Highlighted point changed. |
| ItemActivated | ChartItemEventArgs | Pointer or keyboard activation. |
| RegionSelected | ChartRegionEventArgs | Selected plot region. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|ComposedChart`. Entries written as `ComposedChart:state` are selector forms: append the pseudo-class to the type selector, such as `kit|ComposedChart:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |
