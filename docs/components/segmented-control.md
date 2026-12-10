# Segmented Control

## Overview

`SegmentedControl` is a row of segments for a small choice: a view switcher, a time range, a unit. By
default exactly one segment is selected. Set `SelectionMode` and it becomes a row of toggles where
several segments, or none, can be on, such as bold, italic and underline.

## Examples

<Example
  example="segmented-control"
  poster="/snapshots/fig-segmented-control-light.png"
  posterDark="/snapshots/fig-segmented-control-dark.png"
  :height="600" />

```xml
<kit:SegmentedControl ItemsSource="{Binding Ranges}" SelectedItem="{Binding Range}" />
```

It derives from `ListBox`, so `SelectedItem`, `SelectedIndex` and `SelectionMode` bind the way you
expect, and keyboard navigation is the framework's.

### Several at once

<Figure src="/snapshots/fig-segmented-control-outlined-light.png" dark="/snapshots/fig-segmented-control-outlined-dark.png" alt="Outlined segments: one of a set, several toggles on at once, and a disabled row" />

```xml
<kit:SegmentedControl Variant="Outlined" SelectionMode="Multiple, Toggle">
    <kit:SegmentedControlItem Content="B" FontWeight="Bold" IsSelected="{Binding IsBold}" />
    <kit:SegmentedControlItem Content="I" FontStyle="Italic" IsSelected="{Binding IsItalic}" />
    <kit:SegmentedControlItem Content="U" IsSelected="{Binding IsUnderlined}" />
</kit:SegmentedControl>
```

`Variant` chooses the look. `Track`, the default, puts every segment on one shared track with the
selected one raised. `Outlined` draws each segment as its own bordered pill, which reads better for
toggles and toolbars. `SelectionMode="Multiple, Toggle"` lets a segment be switched on and off
independently; plain `Single` keeps exactly one chosen. Bind each segment's `IsSelected` to a view
model property to read or set one segment on its own.

### Sizes

<Figure src="/snapshots/fig-segmented-control-sizes-light.png" dark="/snapshots/fig-segmented-control-sizes-dark.png" alt="A segmented control at small, medium and large sizes" />

`Size` takes `Small`, `Medium` or `Large` and sets the height and text size of every segment.

Segments share the width equally. Keep to two to five short labels; past that a `Dropdown` reads
better.

`SelectIndex()`, `SelectNext()`, and `SelectPrevious()` return whether selection committed.
`SelectionCommitted` exposes previous/current indexes and `OnSelectionCommitted` is the protected
extension hook.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Composable policy for imperative segment selection. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `ItemsSource` | `IEnumerable?` | `null` | The segments. Inline SegmentedControlItem children work too. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Builds the content of a segment. |
| `SelectedIndex` | `int` | `—` | Inherited from ListBox. Both bind two-way. |
| `SelectedItem` | `object?` | `—` | Inherited from ListBox. Both bind two-way. |
| `SelectedItems` | `IList?` | `—` | Inherited from ListBox. |
| `SelectionMode` | `SelectionMode` | `Single` | Inherited from ListBox. `Multiple` and `Toggle` allow several segments, or none, to be on. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Visible height and typography scale of every segment. |
| `Variant` | [`SegmentedControlVariant`](/csharp/segmented-control-variant) | `Track` | `Track` shares one track; `Outlined` draws separate bordered segments. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects a segment by index. |
| `SelectNext()` | `bool` | Selects the next segment. |
| `SelectPrevious()` | `bool` | Selects the previous segment. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after the selected segment changes. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|SegmentedControl`. Entries written as `SegmentedControl:state` are selector forms: append the pseudo-class to the type selector, such as `kit|SegmentedControl:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `SegmentedControl` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitRadiusMd` | Radius Md theme metric. |
