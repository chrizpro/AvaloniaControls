# Context menu and menu flyout

`ContextMenu` opens at the user's point of intent; `MenuFlyout` opens from an explicit button or
flyout host. Both use the same `MenuItem`, including icons, shortcuts, check/radio state, submenus
and destructive styling.

```xml
<Border ContextMenuOpening="OnOpening">
  <Border.ContextMenu>
    <kit:ContextMenu>
      <kit:MenuItem Header="Copy" Icon="⧉" InputGesture="Ctrl+C"
                    Command="{Binding CopyCommand}" />
      <kit:MenuItem Header="-" />
      <kit:MenuItem Header="Delete" IsDestructive="True"
                    Command="{Binding DeleteCommand}" />
    </kit:ContextMenu>
  </Border.ContextMenu>
</Border>
```

<Example example="context-menu" poster="/snapshots/fig-context-menu-light.png" posterDark="/snapshots/fig-context-menu-dark.png" :height="480" caption="Right-click or press and hold the surface in the live example." />

A header of `-` is rendered as a separator. Nest `MenuItem` values for a submenu. All normal
Avalonia menu properties remain available: `Command`, `CommandParameter`, `Icon`, `InputGesture`,
`ToggleType`, `GroupName`, `IsChecked` and `StaysOpenOnClick`.

## API added by the kit

<Api :rows="[
  { name: 'MenuItem.IsDestructive', type: 'bool', default: 'false', summary: 'Gives irreversible actions the danger treatment.' },
  { name: 'MenuItem.GestureText', type: 'string?', summary: 'Read-only, localized display text calculated from InputGesture.' },
]" />

`ContextMenu`, `MenuFlyout`, their presenter, and `MenuItem` derive from Avalonia's corresponding
classes. That preserves keyboard navigation, placement, opening/closing events and data-driven
`ItemsSource` composition while leaving every template replaceable.
