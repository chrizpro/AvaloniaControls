# Divider

## Overview

A visual separator for groups of related content.

## Examples

### Presentation and behavior options


<Example example="divider-options" poster="/snapshots/fig-divider-options-light.png" posterDark="/snapshots/fig-divider-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Divider Label="OR" LineThickness="2" LabelAlignment="Left" />
```

`LineThickness` applies to horizontal and vertical separators, including lines beside a label. `LabelAlignment` supports Left, Center, and Right on horizontal labeled dividers; Stretch uses the centered layout. Inherited `Background` is the line brush. Negative or non-finite thickness becomes zero.

A horizontal or vertical rule between groups of related content.

```xml
<kit:Divider />
<kit:Divider Label="OR" />
<kit:Divider Orientation="Vertical" Height="20" />
```

<Figure src="/snapshots/fig-divider-light.png" dark="/snapshots/fig-divider-dark.png" alt="Dividers between groups, with a label, vertical between actions, and as a date in a thread" />

Use a divider between logical groups, not as a replacement for spacing: two groups that are simply
far apart need margin, not a line.

### With a label

`Label` breaks a horizontal divider in the middle for a short piece of text: `OR` between two ways to
sign in, or a day between two days of messages. It has no effect on a vertical divider.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Label` | `string?` | `null` | Text in a break in the middle of a horizontal divider. |
| `LabelAlignment` | `HorizontalAlignment` | `HorizontalAlignment.Center` | Positions the label at the left, center, or right of the line. |
| `LineThickness` | `double` | `1d` | Thickness of the separator in device-independent pixels. |
| `Orientation` | `Orientation` | `Horizontal` | Horizontal stretches across its container; Vertical down it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Divider`. Entries written as `Divider:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Divider:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Divider` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `Divider:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `Divider:horizontal` | State selector maintained by the control; use it in styles to customize that state. |
| `Divider:vertical` | State selector maintained by the control; use it in styles to customize that state. |
