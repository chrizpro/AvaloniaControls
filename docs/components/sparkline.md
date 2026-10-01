# Sparkline

A compact trend drawn beside a number or label, without axes or chart furniture. It can show a
line, filled area, or bars. Use a full [line chart](/components/line-chart) when precise values and
axis context matter.

```xml
<kit:Sparkline Values="{Binding WeeklyOrders}" Width="150" Height="48" />
<kit:Sparkline Values="{Binding Revenue}" Kind="Bar" Width="150" Height="48" />
```

<Example example="sparkline" poster="/snapshots/fig-sparkline-light.png" posterDark="/snapshots/fig-sparkline-dark.png" :height="510" caption="Line, area, and bar treatments use the same values API." />

The vertical range comes from the supplied values. Collections implementing
`INotifyCollectionChanged` redraw as values are added or removed. Call `Refresh()` after editing a
plain array or list in place. Values that are not finite are ignored.

## API

<Api :rows="[
  { name: 'Values', type: 'IReadOnlyList<double>?', default: 'null', summary: 'Ordered series; notifying collections redraw automatically.' },
  { name: 'Kind', type: 'SparklineKind', default: 'Line', summary: 'Line, Area, or Bar.' },
  { name: 'Stroke / Fill', type: 'IBrush?', summary: 'Line/bar color and optional area color.' },
  { name: 'StrokeThickness', type: 'double', default: '2.5', summary: 'Line width.' },
  { name: 'ShowLastPoint', type: 'bool', default: 'true', summary: 'Marks the newest value on line and area views.' },
]" />

<Api kind="methods" :rows="[
  { name: 'Refresh()', type: 'void', summary: 'Redraws after editing a non-notifying series in place.' },
]" />
