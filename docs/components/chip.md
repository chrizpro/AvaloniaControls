# Chip

A `Chip` is a compact pill for a filter, a choice, or an entered value.

<Example
  example="chip"
  poster="/snapshots/fig-chip-light.png"
  posterDark="/snapshots/fig-chip-dark.png"
  :height="600"
  caption="Filter chips toggle. Input chips do not, and carry a remove button." />

```xml
<!-- A filter: toggles, and binds like a checkbox. -->
<kit:Chip Content="Unread" IsChecked="{Binding ShowUnread}" />

<!-- An entered value: does not toggle, can be removed. -->
<kit:Chip Content="mara@example.com" IsSelectable="False" IsRemovable="True"
          RemoveCommand="{Binding RemoveRecipientCommand}" RemoveCommandParameter="{Binding}" />
```

`Chip` derives from `ToggleButton`, so `IsChecked`, `Command` and `Click` are the framework's. Lay a
set of them out in a `WrapPanel`.

The remove button raises `Removed` and runs `RemoveCommand`. The chip does not remove itself: it does
not own the collection it is in. A press on the remove button is not a press on the chip, so removing
never toggles.

## API

<Api :rows="[
  { name: 'Icon', type: 'object?', default: 'null', summary: 'Content shown before the label.' },
  { name: 'IsSelectable', type: 'bool', default: 'true', summary: 'Whether a press toggles IsChecked.' },
  { name: 'IsRemovable', type: 'bool', default: 'false', summary: 'Shows a remove button after the label.' },
  { name: 'RemoveCommand', type: 'ICommand?', default: 'null', summary: 'Run when the remove button is pressed.' },
  { name: 'RemoveCommandParameter', type: 'object?', default: 'null', summary: 'Passed to RemoveCommand.' },
  { name: 'IsChecked', type: 'bool?', default: 'false', summary: 'Inherited from ToggleButton, along with Command and Click.' },
]" />

### Methods

`RequestRemove()` checks removability, enabled state, and command executability before running the
same command/event path as the template button. Override `OnRemoved` for a reusable chip family.

### Events

<Api kind="events" :rows="[
  { name: 'Removed', type: 'RoutedEventArgs', summary: 'The remove button was pressed.' },
]" />
