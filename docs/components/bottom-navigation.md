# Bottom Navigation

## Overview

Use `BottomNavigation` for three to five peer destinations. Items accept an icon, label, and
optional badge while selection follows Avalonia's standard `ListBox` model.

## Examples

<Example example="bottom-navigation" poster="/snapshots/fig-bottom-navigation-light.png" posterDark="/snapshots/fig-bottom-navigation-dark.png" :height="560" phoneOnly />

```xml
<kit:BottomNavigation SelectedIndex="0">
  <kit:BottomNavigationItem Icon="⌂" Label="Home" />
  <kit:BottomNavigationItem Icon="✉" Label="Inbox" Badge="3" />
</kit:BottomNavigation>
```

`SelectIndex()` provides an intent path that preserves `SelectedIndex` bindings and runs the
optional `CanSelectIndex` policy. `SelectionCommitted` reports previous/current indexes for both
method and ordinary selection changes.

The figure shows four destinations with an unread badge, and three with the middle one selected.
Keep to three to five: two is a segmented control, and six will not fit a phone's width with legible
labels.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BottomNavigationItem.Badge` | `string?` | `null` | Optional short badge displayed on the destination. |
| `BottomNavigationItem.Content` | `object?` | `null` | Inherited from ContentControl. |
| `BottomNavigationItem.Icon` | `object?` | `null` | Content displayed beside the destination label. |
| `BottomNavigationItem.Label` | `string?` | `null` | Text naming the destination. |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Optional predicate consulted by SelectIndex() before committing a selection. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `SelectedIndex` | `int` | `—` | Inherited from SelectingItemsControl. |
| `SelectedItem` | `object?` | `—` | Inherited from SelectingItemsControl. |
| `SelectedItems` | `IList?` | `—` | Inherited from ListBox. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects a valid destination index when CanSelectIndex allows it, preserving the selection binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Reports the previous and current selection after a committed change. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|BottomNavigation`. Entries written as `BottomNavigation:state` are selector forms: append the pseudo-class to the type selector, such as `kit|BottomNavigation:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `BottomNavigation`, `BottomNavigationItem` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `BottomNavigationItem:has-badge` | State selector maintained by the control; use it in styles to customize that state. |
