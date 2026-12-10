# Top App Bar

## Overview

`TopAppBar` anchors back navigation, a concise screen title, and screen-level actions. Enable
`IsElevated` when content scrolls beneath it.

## Examples

<Example example="top-app-bar" poster="/snapshots/fig-top-app-bar-light.png" posterDark="/snapshots/fig-top-app-bar-dark.png" :height="560" phoneOnly />

```xml
<kit:TopAppBar IsElevated="True" NavigationContent="←" Actions="⋮">Inbox</kit:TopAppBar>
```

The figure shows the three arrangements screens use: a title alone, a title between back navigation
and actions, and an elevated bar over content that has scrolled beneath it.

```xml
<kit:TopAppBar Content="Design review">
    <kit:TopAppBar.NavigationContent>
        <kit:Button Icon="‹" Variant="Text" Shape="Pill" Command="{Binding Stack.BackCommand}" />
    </kit:TopAppBar.NavigationContent>
    <kit:TopAppBar.Actions>
        <StackPanel Orientation="Horizontal">
            <kit:Button Icon="☆" Variant="Text" Shape="Pill" />
            <kit:Button Icon="⋮" Variant="Text" Shape="Pill" />
        </StackPanel>
    </kit:TopAppBar.Actions>
</kit:TopAppBar>
```

Without `NavigationContent` the title moves to the leading edge rather than leaving a gap where the
back button would be. Bind the back button to a [Navigation Stack](/components/navigation-stack)'s
`BackCommand` and it disables itself on the root page.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Actions` | `object?` | `null` | Trailing action content, commonly icon buttons. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `IsElevated` | `bool` | `false` | Adds the theme elevation treatment to the app bar. |
| `NavigationContent` | `object?` | `null` | Leading navigation content, commonly a back or menu button. |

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

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|TopAppBar`. Entries written as `TopAppBar:state` are selector forms: append the pseudo-class to the type selector, such as `kit|TopAppBar:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `TopAppBar` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitShadow2` | Shadow2 theme metric. |
| `TopAppBar:elevated` | State selector maintained by the control; use it in styles to customize that state. |
| `TopAppBar:has-actions` | State selector maintained by the control; use it in styles to customize that state. |
| `TopAppBar:has-navigation` | State selector maintained by the control; use it in styles to customize that state. |
