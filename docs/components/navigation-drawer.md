# Navigation drawer

`NavigationDrawer` slides a panel in from the leading edge, over a scrim, for the top-level
destinations that do not fit in a `BottomNavigation`.

<Example
  example="navigation-drawer"
  poster="/snapshots/fig-navigation-drawer-light.png"
  posterDark="/snapshots/fig-navigation-drawer-dark.png"
  :height="600"
  caption="Press outside the drawer, or Escape, to close it. The menu button opens it again."
  phoneOnly />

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

## Not in this version

Dragging the drawer open from the edge, and a permanently docked rail at desktop widths.

## API

<Api :rows="[
  { name: 'Drawer', type: 'object?', default: 'null', summary: 'What the drawer holds.' },
  { name: 'DrawerTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Builds the drawer when Drawer is not a control.' },
  { name: 'IsOpen', type: 'bool', default: 'false', summary: 'Whether the drawer is showing. Binds two-way.' },
  { name: 'DrawerWidth', type: 'double', default: '288', summary: 'Width of the panel.' },
  { name: 'IsDismissable', type: 'bool', default: 'true', summary: 'Whether a press on the scrim, or Escape, closes it.' },
]" />

### Lifecycle

`Open()` and `Close()` preserve the `IsOpen` binding. `Opening` and `Closing` are cancellable;
`Opened` and `Closed` observe committed state. Override the corresponding `On…` methods for a
reusable drawer family.

`Toggle()` switches between open and closed, while `OpenCommand` and `CloseCommand` provide actions
whose `CanExecute` follows the drawer state. Bind a menu button to `OpenCommand` when the drawer
itself owns that interaction.
