# Switch

Use a switch for a setting that applies immediately; use a checkbox when a form requires explicit submission.

```xml
<kit:Switch IsChecked="{Binding Notifications}" />
```

<Example example="switch" poster="/snapshots/switch-light.png" posterDark="/snapshots/switch-dark.png" :height="360" />

`Switch` derives from Avalonia's `ToggleSwitch`, retaining its nullable checked state, commands, automation, keyboard behavior, and two-way `IsChecked` binding. `Size` uses the shared `ControlSize` ramp.

