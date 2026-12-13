# Sparkline

## Overview

A compact trend drawn beside a number or label, without axes or chart furniture. It can show a
line, filled area, or bars. Use a full [Line Chart](/components/line-chart) when precise values and
axis context matter. Sparkline is listed with the other charts in **Graphs**.

## Examples

```xml
<kit:Sparkline Values="{Binding WeeklyOrders}" Width="150" Height="48" />
<kit:Sparkline Values="{Binding Revenue}" Kind="Bar" Width="150" Height="48" />
```

<Example example="sparkline" poster="/snapshots/fig-sparkline-graphs-light.png" posterDark="/snapshots/fig-sparkline-graphs-dark.png" :height="510" caption="Choose line, area, or bar treatment for a compact trend beside a metric." />

The vertical range comes from the supplied values. Collections implementing
`INotifyCollectionChanged` redraw as values are added or removed. Call `Refresh()` after editing a
plain array or list in place. Values that are not finite are ignored.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Fill` | `IBrush?` | `null` | Line/bar color and optional area color. |
| `Kind` | [`SparklineKind`](/csharp/sparkline-kind) | `Line` | Line, Area, or Bar. |
| `ShowLastPoint` | `bool` | `true` | Marks the newest value on line and area views. |
| `Stroke` | `IBrush?` | `null` | Line/bar color and optional area color. |
| `StrokeThickness` | `double` | `2.5` | Line width. |
| `Values` | `IReadOnlyList<double>?` | `null` | Ordered series; notifying collections redraw automatically. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Refresh()` | `void` | Redraws after editing a non-notifying series in place. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Sparkline`. Entries written as `Sparkline:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Sparkline:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Sparkline` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
