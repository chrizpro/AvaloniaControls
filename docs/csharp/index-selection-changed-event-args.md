# IndexSelectionChangedEventArgs Class

Arguments for an index-based selection commit.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [IndexSelectionChangedEventArgs](/csharp/index-selection-changed-event-args)

```csharp
public sealed class IndexSelectionChangedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new BottomNavigation();
control.SelectionCommitted += (sender, e) =>
{
    // e is a IndexSelectionChangedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Index` | `int` | The committed index. |
| `PreviousIndex` | `int` | The previous index. |


## Used by

- [`BottomNavigation.SelectionCommitted`](/csharp/bottom-navigation)
- [`SegmentedControl.SelectionCommitted`](/csharp/segmented-control)
- [`Tabs.SelectionCommitted`](/csharp/tabs)
- [`Carousel.PageChanged`](/csharp/carousel)
- [`PageIndicator.SelectionCommitted`](/csharp/page-indicator)
- [`Timeline.CurrentChanged`](/csharp/timeline)
