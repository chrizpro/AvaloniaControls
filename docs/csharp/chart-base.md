# ChartBase Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ChartBase](/csharp/chart-base)
**Derived:** `BoxPlot`, `HeatMap`, `BubbleMap`, `CategoryChartBase`, `Histogram`, `PieChart`, `ScatterPlot`

```csharp
public abstract class ChartBase : Control
```

## Constructors

| Name | Description |
| --- | --- |
| `ChartBase()` | Initializes a new instance of the `ChartBase` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ValuesProperty` | `StyledProperty<IReadOnlyList<double>>` | Identifies the `Values` property. |
| `AccentProperty` | `StyledProperty<IBrush?>` | Identifies the `Accent` property. |
| `ShowGridLinesProperty` | `StyledProperty<bool>` | Identifies the `ShowGridLines` property. |
| `GridLineCountProperty` | `StyledProperty<int>` | Identifies the `GridLineCount` property. |
| `GridLineBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `GridLineBrush` property. |
| `GridLineThicknessProperty` | `StyledProperty<double>` | Identifies the `GridLineThickness` property. |
| `PlotPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `PlotPadding` property. |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Accent` | `IBrush?` | Gets or sets the  |
| `GridLineBrush` | `IBrush?` | Gets or sets the  |
| `GridLineCount` | `int` | Gets or sets the  The default is `5`. |
| `GridLineThickness` | `double` | Gets or sets the  The default is `1`. |
| `Maximum` | `double` | Gets or sets the  The default is `double.NaN`. |
| `Minimum` | `double` | Gets or sets the  The default is `double.NaN`. |
| `PlotPadding` | `Thickness` | Gets or sets the  The default is `new Thickness(12`. |
| `ShowGridLines` | `bool` | Gets or sets the  The default is `true`. |
| `Values` | `IReadOnlyList<double>` | Gets or sets the  The default is `Array.Empty<double>(`. |

## Methods

| Name | Description |
| --- | --- |
| `ClearValues()` | Removes all values. |
| `protected DrawGrid(DrawingContext, bool)` | Draws the grid lines behind the plot. |
| `protected Normalize(double)` | Maps a value to a fraction of the axis range. |
| `protected virtual OnDataChanged()` | Raises the DataChanged event. |
| `protected PointAt(int, double)` | Gets the plot-area point for an index and a value. |
| `protected ResourceBrush(string, IBrush)` | Gets a theme brush by resource key, or the fallback brush if the key is missing. |
| `SetValues(IEnumerable<double>?)` | Replaces the values. |
| `TryGetValue(int, out double)` | Gets the value at an index. Returns false if there is none. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Occurs when DataChanged. |

## Inherited members

From [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
