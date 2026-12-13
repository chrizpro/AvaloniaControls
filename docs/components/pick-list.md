# Pick List

## Overview

Moves an ordered subset between available and chosen collections. It suits permission editors,
report columns and assignment screens where the resulting order matters.

## Examples

```xml
<kit:PickList SourceItems="{Binding AvailableColumns}"
              TargetItems="{Binding ReportColumns}"
              SourceHeader="Available columns"
              TargetHeader="In the report"
              Moved="OnColumnsMoved" />
```

<Example example="pick-list" poster="/snapshots/fig-pick-list-light.png" posterDark="/snapshots/fig-pick-list-dark.png" :height="500" caption="Move one or many items between lists, then reorder the chosen collection." />

The control edits both supplied `IList` instances in place, so use mutable collections. Double-click
also moves an item. `ItemTemplate` is shared by both sides. Set `CanReorder="False"` when target
order has no meaning.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanReorder` | `bool` | `true` | Shows target ordering actions. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Shared row template. |
| `SourceHeader` | `object?` | `Available` | Content above each list. |
| `SourceItems` | `IList?` | `null` | Mutable available and chosen collections. |
| `TargetHeader` | `object?` | `Chosen` | Content above each list. |
| `TargetItems` | `IList?` | `null` | Mutable available and chosen collections. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `MoveAllToSource()` | `bool` | Moves a whole collection. |
| `MoveAllToTarget()` | `bool` | Moves a whole collection. |
| `MoveDown()` | `bool` | Reorders selected target items. |
| `MoveItems(IEnumerable<object> items, PickListDirection direction)` | `bool` | Moves specified items programmatically. |
| `MoveToSource()` | `bool` | Moves selected items. |
| `MoveToTarget()` | `bool` | Moves selected items. |
| `MoveUp()` | `bool` | Reorders selected target items. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Moved` | [`PickListMovedEventArgs`](/csharp/pick-list-moved-event-args) | Reports moved items and direction after the collections change. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|PickList`. Entries written as `PickList:state` are selector forms: append the pseudo-class to the type selector, such as `kit|PickList:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `PickList` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitPickListButton` | Pick List Button theme metric. |
| `KitPickListList` | Pick List List theme metric. |
| `PickList:reorderable` | State selector maintained by the control; use it in styles to customize that state. |
