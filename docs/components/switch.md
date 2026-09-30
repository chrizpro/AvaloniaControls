# Switch

Use a switch for a setting that applies immediately; use a checkbox when a form requires explicit submission.

```xml
<kit:Switch IsChecked="{Binding Notifications}" />
```

<Example example="switch" poster="/snapshots/fig-switch-states-light.png" posterDark="/snapshots/fig-switch-states-dark.png" :height="360" />

`Switch` derives from Avalonia's `ToggleSwitch`, retaining its nullable checked state, commands, automation, keyboard behavior, and two-way `IsChecked` binding. `Size` uses the shared `ControlSize` ramp.

## With a label

Set `Content` and the switch becomes the whole row: the name of the setting on the left, the track
on the right. Stretch it across a settings screen and every track lines up at the same edge.

<Figure src="/snapshots/fig-switch-labelled-light.png" dark="/snapshots/fig-switch-labelled-dark.png" alt="Three labelled switches stacked, their tracks aligned on the right" />

```xml
<kit:Switch Content="Notifications" IsChecked="{Binding Notifications}" HorizontalAlignment="Stretch" />
<kit:Switch Content="Sync over mobile data" IsChecked="{Binding SyncOnCellular}" HorizontalAlignment="Stretch" />
```

The track keeps its size whether or not there is a label, so a bare switch and a labelled one sit at
the same height in a form.

## Sizes

<Figure src="/snapshots/fig-switch-sizes-light.png" dark="/snapshots/fig-switch-sizes-dark.png" alt="Small, medium and large switches, all on" />

## API

<Api :rows="[
  { name: 'IsChecked', type: 'bool?', default: 'false', summary: 'Inherited from ToggleSwitch. Binds two-way.' },
  { name: 'Content', type: 'object?', default: 'null', summary: 'The name of the setting, shown to the left of the track.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large track.' },
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Inherited. Runs when the switch is toggled.' },
]" />
