# Tooltip

## Overview

A descriptive tooltip surface, optionally installed through Avalonia's native tooltip service.

## Examples

### Presentation and behavior options


<Example example="tooltip-options" poster="/snapshots/fig-tooltip-options-light.png" posterDark="/snapshots/fig-tooltip-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<Button Content="Details" ToolTip.Placement="Top" ToolTip.ShowDelay="400">
  <ToolTip.Tip>
    <kit:Tooltip Content="Learn more about this setting." ShowArrow="True" />
  </ToolTip.Tip>
</Button>
```

`Tooltip` is a surface, not a competing hover service. Avalonia owns placement, show delay, popup lifecycle, and target tracking. `ShowArrow` adds a downward arrow centered on the surface: use it above a target; other placements do not automatically rotate the arrow. Inherited `MaxWidth`, padding, foreground, background, and corner radius control the wrapping surface.

In C#, `AttachTo(target, showDelay: 400, placement: PlacementMode.Top)` installs this surface on Avalonia’s native tooltip service. `ShowFor(target)` opens it only for an attached target that still owns this tooltip; `HideFor(target)` closes it without touching a replacement tooltip. Use a distinct tooltip instance per target.

#### Popup methods

Placement and timing use the [Avalonia ToolTip service](https://docs.avaloniaui.net/api/avalonia/controls/tooltip).

A compact dark surface for a word or a sentence of context: the label of an icon-only button, a
keyboard shortcut, or why something is unavailable.

```xml
<kit:Button Icon="⧉" Variant="Text">
    <ToolTip.Tip>
        <kit:Tooltip Content="Copy link" />
    </ToolTip.Tip>
</kit:Button>
```

<Figure src="/snapshots/fig-tooltip-light.png" dark="/snapshots/fig-tooltip-dark.png" alt="Tooltips holding a single label, a sentence, and a shortcut with its description" />

`Tooltip` is the surface, not the behavior: put it in `ToolTip.Tip` on any control and Avalonia
decides when to show it, or in a flyout of your own. In `ToolTip.Tip` the application theme still
draws its own tooltip frame around it; restyle `ToolTip` in your app if you want the kit surface
alone. `Content` can be any content, so a shortcut and
its description can sit on two lines.

Keep it short. A tooltip that needs a paragraph is help text, and belongs on the page where it can
be read without holding a pointer still.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | The text, or any content. |
| `ShowArrow` | `bool` | `false` | Shows a downward-pointing arrow on the tooltip surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AttachTo(Control target, int showDelay = 400, PlacementMode placement = Top)` | `void` | Installs this surface with the native hover service. Default delay: 400ms; placement: Top. |
| `HideFor(Control target)` | `bool` | Closes this surface without affecting a replacement tooltip. |
| `ShowFor(Control target)` | `bool` | Requests opening for an attached target that owns this surface. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Tooltip`. Entries written as `Tooltip:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Tooltip:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Tooltip` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushSurface` | Surface brush from the active theme. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `Tooltip:arrow` | State selector maintained by the control; use it in styles to customize that state. |
