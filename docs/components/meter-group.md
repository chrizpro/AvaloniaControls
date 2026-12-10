# Meter Group

## Overview

`MeterGroup` is one bar divided into labeled segments, each a share of a whole: storage by kind of file, a
budget by category, the stages of a pipeline. A legend names the segments. It answers "what is this made of?",
where [Progress](/components/progress) answers "how far along is it?".

## Examples

<Example example="meter-group" poster="/snapshots/fig-meter-group-light.png" posterDark="/snapshots/fig-meter-group-dark.png" :height="560" caption="Change the values, the whole, the legend and the thickness." />

```xml
<kit:MeterGroup Maximum="128" ValueSuffix=" GB">
  <kit:MeterItem Label="Apps" Value="34" />
  <kit:MeterItem Label="Photos" Value="28" />
  <kit:MeterItem Label="Music" Value="12" />
  <kit:MeterItem Label="System" Value="18" />
</kit:MeterGroup>
```

Each `MeterItem` has a `Label`, a `Value` and an optional `Brush`. Segments run along the bar in the order they are
listed, and an item changing its value redraws the bar and the legend. Unset, a segment takes the next color from the
palette the charts use, so a meter group and a chart on the same page agree.

### The whole

`Maximum` is the whole the segments are shares of. With a `Maximum` of 128 and 92 gigabytes of items, the bar is
72 percent full and the rest stays empty, which is how a disk shows free space. If the items add up to more than the
whole, they are scaled down to fit. Set `Maximum` to 0 and the segments fill the bar, each as its share of their
own total.

### Legend

`LegendPlacement` puts the legend under the bar, the default, above it, before it or after it, or hides it with
`None`. Above and below, it wraps. Beside a bar, it lists top to bottom. `ShowValues` adds each value after its
label, formatted with `ValueFormat` and followed by `ValueSuffix`.

```xml
<kit:MeterGroup Orientation="Vertical" LegendPlacement="End" Thickness="14" ShowValues="False" Height="160">
  <kit:MeterItem Label="Rent" Value="40" />
  <kit:MeterItem Label="Food" Value="25" />
</kit:MeterGroup>
```

### Thickness and gaps

`Thickness` sets how thick the bar is, in pixels, and `SegmentGap` the space between segments. `Orientation` runs the
bar across, the default, or down. A vertical bar needs a height, from its container or from `Height`.

## Usage notes

Keep to five or six segments, and give each a different color. Color alone is a poor way to tell segments apart, so
leave the legend on unless the bar sits beside text that names them. For one value toward a goal, use
[Progress](/components/progress). For shares of a whole with many categories, a [Pie Chart](/components/pie-chart) or
[Bar Chart](/components/bar-chart) has room for more.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `AvaloniaList<`[`MeterItem`](/csharp/meter-item)`>` | empty | The segments, in the order they run along the bar. This is the content property. |
| `LegendPlacement` | [`MeterLegendPlacement`](/csharp/meter-legend-placement) | `Bottom` | `Bottom`, `Top`, `Start`, `End` or `None`. |
| `Maximum` | `double` | `100` | The whole the segments are shares of. Zero uses the total of the items. |
| `MeterItem.Brush` | `IBrush?` | `null` | The segment and legend color. Unset takes the next palette color. |
| `MeterItem.Label` | `string?` | `null` | What the share is. Shown in the legend. |
| `MeterItem.Value` | `double` | `0` | How much of the whole this is. |
| `Orientation` | `Orientation` | `Horizontal` | A bar that runs across, or one that runs down. |
| `SegmentGap` | `double` | `2` | The space between segments. |
| `ShowValues` | `bool` | `true` | Shows each value next to its label in the legend. |
| `Thickness` | `double` | `10` | How thick the bar is, in pixels. |
| `Total` | `double` | `—` | The total of all item values. Negative values count as zero. Read-only. |
| `ValueFormat` | `string` | `0.##` | Standard .NET numeric format for the values in the legend. |
| `ValueSuffix` | `string?` | `null` | Text after each value, such as " GB" or "%". |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|MeterGroup`. Entries written as `MeterGroup:state` are selector forms: append the pseudo-class to the type selector, such as `kit|MeterGroup:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `MeterGroup` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushSurfaceVariant` | The empty part of the bar. |
| `KitBrushPrimary`, `KitBrushSuccess`, `KitBrushWarning`, `KitBrushDanger`, `KitBrushInfo` | The default segment colors, in that order. |
| `KitBrushForegroundMuted` | The values in the legend. |
| `MeterGroup:vertical` | State selector maintained by the control; use it in styles to customize a vertical bar. |
