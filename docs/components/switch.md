# Switch

Use a switch for a setting that applies immediately; use a checkbox when a form requires explicit submission.

```xml
<kit:Switch IsChecked="{Binding Notifications}" />
```

<Example example="forms" poster="/snapshots/form-controls-light.png" posterDark="/snapshots/form-controls-dark.png" :height="720" />

`Switch` derives from Avalonia's `ToggleSwitch`, retaining its nullable checked state, commands, automation, keyboard behavior, and two-way `IsChecked` binding. `Size` uses the shared `ControlSize` ramp.


