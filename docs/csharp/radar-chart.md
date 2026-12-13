# RadarChart Class

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [CategoryChartBase](https://github.com/chrizpro/AvaloniaControls/blob/main/AvaloniaControls.Kit/Controls/CategoryChartBase.cs) → [RadarChart](/csharp/radar-chart)

```csharp
public sealed class RadarChart : CategoryChartBase
```

Compares observations along radial category axes. See the [RadarChart component](/components/radar-chart)
for examples and the complete API, including inherited chart properties.

## Constructors

| Name | Description |
| --- | --- |
| `RadarChart()` | Creates a radar chart with polygon rings, labels, fills, and markers. |

## Properties

Each property below has a corresponding public static `StyledProperty<T>` field named `<Name>Property`.

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `Clockwise` | `bool` | `true` | Direction of successive axes. |
| `Fill` | `IBrush?` | `null` | Optional fill override for every series. |
| `FillOpacity` | `double` | `1` | Additional fill opacity, from zero to one. |
| `GridShape` | `RadarGridShape` | `Polygon` | Polygon or circular concentric grid. |
| `LabelBrush` | `IBrush?` | `null` | Caption color; null uses the theme. |
| `LabelFontSize` | `double` | `12` | Caption text size. |
| `LabelGap` | `double` | `8` | Distance from the outer ring to captions. |
| `Labels` | `IReadOnlyList<string>` | Empty | Category captions in observation order. |
| `MarkerSize` | `double` | `6` | Marker diameter. |
| `ShowAxisLines` | `bool` | `true` | Show radial spokes. |
| `ShowFill` | `bool` | `true` | Fill complete observation polygons. |
| `ShowLabels` | `bool` | `true` | Show category captions. |
| `ShowMarkers` | `bool` | `true` | Show finite observation markers. |
| `StartAngle` | `double` | `-90` | First axis angle in degrees. |
| `StrokeThickness` | `double` | `2` | Series outline width. |

## Methods

| Name | Return type | Description |
| --- | --- | --- |
| `TryGetPoint(int seriesIndex, int categoryIndex, out Point point)` | `bool` | Find a finite observation in local coordinates. Original series indexes are retained; the `Values` fallback uses index zero. |

## Inherited members

`CategoryChartBase` supplies `Values`, `Series`, the shared value scale, series brushes, grid settings,
`GetValueRange()`, `Refresh()`, and the `DataChanged` event. Observable data and label collections redraw
automatically while the control is attached.

## RadarGridShape Enum

| Value | Description |
| --- | --- |
| `Polygon` | Grid rings follow the category axes. |
| `Circle` | Grid rings are circular. |

## See also

- [RadarChart component](/components/radar-chart)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
