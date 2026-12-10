# ChartDataItem Record

Provides chart data item.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ChartDataItem](/csharp/chart-data-item)

```csharp
public record ChartDataItem
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Index` | `int` |  |
| `Item` | `ChartDataItem?` | The data item, or null when the highlight is cleared. |
| `Label` | `string` |  |
| `Position` | `Point` |  |
| `SeriesId` | `string` |  |
| `Value` | `double` |  |


## Used by

- `ChartItemEventArgs.Item`
- [`ChartBase.TooltipFormatter`](/csharp/chart-base)
- [`ChartBase.DataItemsProvider`](/csharp/chart-base)
- [`ChartBase.HighlightedItem`](/csharp/chart-base)
- [`ChartBase.GetAccessibleData`](/csharp/chart-base)
