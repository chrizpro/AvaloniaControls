# Splitter

## Overview

`Splitter` shows two panes side by side, or one above the other, with a divider that people drag to give more room
to one: a sidebar and its content, an editor and its preview, a list and its details.

## Examples

<Example example="splitter" poster="/snapshots/fig-splitter-light.png" posterDark="/snapshots/fig-splitter-dark.png" :height="600" caption="Drag the divider, press its button to collapse the first pane, or focus it and use the arrow keys." />

```xml
<kit:Splitter FirstSize="220" FirstMinSize="160" IsCollapsible="True">
  <kit:Splitter.First><ListBox ItemsSource="{Binding Folders}" /></kit:Splitter.First>
  <kit:Splitter.Second><ContentControl Content="{Binding Selected}" /></kit:Splitter.Second>
</kit:Splitter>
```

The first pane has a size, in pixels, that the divider changes. The second pane takes everything else, so a sidebar
keeps its width when the window grows. Neither pane can be dragged below its minimum, `FirstMinSize` and
`SecondMinSize`. Until the divider first moves, and while `FirstSize` is not set, the two panes share the space and
keep sharing it as the window changes size.

`FirstSize` binds two-way, so you can save the width when `ResizeCompleted` fires and set it again next time.

### Stacked panes

`Orientation="Vertical"` puts the first pane on top, with a flat divider that moves up and down, and `FirstSize` becomes
its height.

### Three or more panes

Put a splitter in a pane of another. The inner one divides the space its pane was given, and each divider moves on
its own, as in the stacked example above.

```xml
<kit:Splitter Orientation="Vertical" FirstSize="240">
  <kit:Splitter.First><TextBox AcceptsReturn="True" /></kit:Splitter.First>
  <kit:Splitter.Second>
    <kit:Splitter>
      <kit:Splitter.First><Preview /></kit:Splitter.First>
      <kit:Splitter.Second><Console /></kit:Splitter.Second>
    </kit:Splitter>
  </kit:Splitter.Second>
</kit:Splitter>
```

### Collapsing the first pane

Set `IsCollapsible` to put a small button on the divider. Pressing it, double pressing the divider, or pressing **Enter**
on it hides the first pane and gives all of the space to the second. Doing it again brings back the size it had.
`IsFirstCollapsed` reflects and sets the state, and binds two-way.

### Keyboard and accessibility

The control takes focus when the divider is pressed. The **arrow keys** across the divider's axis move it by
`KeyboardStep` pixels, **Page Up** and **Page Down** by five steps, and **Home** and **End** go to the smallest and
largest first pane. Screen readers find it as a slider, from `FirstMinSize` to the most the first pane can take.
`IsReadOnly` fixes the divider, and a binding can still move it.

## Usage notes

Use a splitter when people have a real reason to want a different split, such as reading long lines in a preview or
hiding a navigation pane. If the layout should not change, a plain grid is lighter. Give each pane a sensible
minimum so a divider can never hide something people need. `Splitter` is also the building block for resizable
layouts with several regions.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActualFirstSize` | `double` | `—` | The size the first pane has now. Zero while collapsed. Read-only. |
| `First` | `object?` | `null` | The pane on the left, or on the top when vertical. |
| `FirstMinSize` | `double` | `48` | The smallest the first pane can be dragged to. |
| `FirstSize` | `double` | `NaN` | Width of the first pane, or its height when vertical, in pixels. Not a number shares the space evenly. Binds two-way. |
| `IsCollapsible` | `bool` | `false` | Shows a collapse button and lets a double press or Enter collapse the first pane. |
| `IsFirstCollapsed` | `bool` | `false` | True while the first pane is hidden. Binds two-way. |
| `IsReadOnly` | `bool` | `false` | Keeps the divider where it is. Bindings can still move it. |
| `KeyboardStep` | `double` | `16` | How far an arrow key moves the divider, in pixels. |
| `Orientation` | `Orientation` | `Horizontal` | Side by side with an upright divider, or stacked with a flat one. |
| `Second` | `object?` | `null` | The pane on the right, or on the bottom. It takes the space the first pane leaves. |
| `SecondMinSize` | `double` | `48` | The smallest the second pane can be dragged to. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ResizeCompleted` | [`SplitterEventArgs`](/csharp/splitter-event-args) | Raised when a drag, a key press or a collapse finishes, with the first pane size and whether it is collapsed. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Splitter`. Entries written as `Splitter:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Splitter:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Splitter` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushOutline` | The line along the divider. |
| `KitBrushOutlineStrong` | The grip on the divider. |
| `KitBrushPrimary` | The line and grip while hovered or dragged. |
| `KitBrushPrimarySubtle` | The divider when focused from the keyboard. |
| `Splitter:vertical` | State selector maintained by the control; use it in styles to customize stacked panes. |
| `Splitter:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `Splitter:collapsed` | State selector maintained by the control; use it in styles to customize that state. |
| `Splitter:collapsible` | State selector maintained by the control; use it in styles to customize that state. |
| `Splitter:readonly` | State selector maintained by the control; use it in styles to customize that state. |
