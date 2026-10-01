# Settings row

## Presentation and behavior options

Related design reference: [MUI ListItem API](https://mui.com/material-ui/api/list-item/). These options use Avalonia properties and templates rather than React slots.

<Example example="settings-row-options" poster="/snapshots/fig-settings-row-options-light.png" posterDark="/snapshots/fig-settings-row-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:SettingsRow Content="Notifications" IsDense="True">
  <kit:SettingsRow.ValueContent>
    <kit:Switch IsChecked="{Binding NotificationsEnabled}" />
  </kit:SettingsRow.ValueContent>
</kit:SettingsRow>
```

`ValueContent` and `ValueContentTemplate` allow switches, badges, editors, or view-model value data. Precedence is `TrailingContent`, then `ValueContent`, then the existing text `Value`. Leading/trailing content templates and `IsDense` are inherited from List Item. Embedded controls own their commands and bindings; the row does not intercept their input.

<Api :rows="[
  { name: 'ValueContent', type: 'object?', default: 'null', summary: 'Custom value content replacing the text Value.' },
  { name: 'ValueContentTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for custom value content.' },
]" />

A settings-focused row with title, supporting text, and a trailing value.

```xml
<kit:SettingsRow SupportingText="Use your device preference." Value="System">Appearance</kit:SettingsRow>
```

<Figure src="/snapshots/fig-settings-row-light.png" dark="/snapshots/fig-settings-row-dark.png" alt="Three settings rows, each with a name, a description and a current value" />

Use `SettingsRow` for preference screens where the current selection should remain visible.
