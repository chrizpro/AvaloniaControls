# Navigation Drawer

## Overview

`NavigationDrawer` slides a panel in from the leading edge, over a scrim, for the top-level
destinations in desktop, mobile, and browser layouts. It provides overlay navigation that opens
from a menu button; it can also complement `BottomNavigation` in compact layouts.

## Examples

<Example
  example="navigation-drawer"
  poster="/snapshots/fig-navigation-drawer-light.png"
  posterDark="/snapshots/fig-navigation-drawer-dark.png"
  :height="600"
  caption="Press outside the drawer, or Escape, to close it. The menu button opens it again."
  />

```xml
<kit:NavigationDrawer IsOpen="{Binding IsMenuOpen}">
    <kit:NavigationDrawer.Drawer>
        <StackPanel>
            <kit:ListItem LeadingContent="⌂" IsSelected="True">Home</kit:ListItem>
            <kit:ListItem LeadingContent="✉">Inbox</kit:ListItem>
        </StackPanel>
    </kit:NavigationDrawer.Drawer>

    <views:HomeView />
</kit:NavigationDrawer>
```

The content of the control is the page; `Drawer` is what slides over it. `IsOpen` binds two-way, so
the view model that opens the drawer also hears when a press on the scrim closed it.

Like `Sheet` and `Dialog`, the drawer is in the tree rather than in a popup, which is what lets it
cover its whole host on every target including WebAssembly. Wrap the root of a screen in it.

`Open()` and `Close()` preserve the `IsOpen` binding. `Opening` and `Closing` are cancelable;
`Opened` and `Closed` observe committed state. Override the corresponding `On…` methods for a
reusable drawer family.

`Toggle()` switches between open and closed, while `OpenCommand` and `CloseCommand` provide actions
whose `CanExecute` follows the drawer state. Bind a menu button to `OpenCommand` when the drawer
itself owns that interaction.

## Usage notes

### Not in this version

Dragging the drawer open from the edge, and a permanently docked rail at desktop widths.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CloseCommand` | `ICommand` | `—` | Closes the drawer from an MVVM command. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Drawer` | `object?` | `null` | What the drawer holds. |
| `DrawerTemplate` | `IDataTemplate?` | `null` | Builds the drawer when Drawer is not a control. |
| `DrawerWidth` | `double` | `288` | Width of the panel. |
| `FinalFocusControl` | `Control?` | `null` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | `null` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | `true` | Whether a press on the scrim, or Escape, closes it. |
| `IsOpen` | `bool` | `false` | Whether the drawer is showing. Binds two-way. |
| `OpenCommand` | `ICommand` | `—` | Opens the drawer from an MVVM command. |
| `RestoreFocus` | `bool` | `true` | Returns focus to the trigger or FinalFocusControl when closed. |
| `TrapFocus` | `bool` | `true` | Cycles Tab and Shift+Tab within the open surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close()` | `bool` | Closes the drawer regardless of IsDismissable. |
| `Open()` | `bool` | Opens the drawer. |
| `Toggle()` | `bool` | Opens or closes the drawer, preserving an existing IsOpen binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opening` | `CancelEventArgs` | Raised before opening or closing. Set Cancel to reject the transition. |
| `Closing` | `CancelEventArgs` | Cancelable notification before the drawer closes. |
| `Opened` | `EventArgs` | Raised after opening. |
| `Closed` | `EventArgs` | Raised after closing. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|NavigationDrawer`. Entries written as `NavigationDrawer:state` are selector forms: append the pseudo-class to the type selector, such as `kit|NavigationDrawer:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `NavigationDrawer` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushScrim` | Scrim brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitShadow4` | Shadow4 theme metric. |
| `NavigationDrawer:open` | State selector maintained by the control; use it in styles to customize that state. |
