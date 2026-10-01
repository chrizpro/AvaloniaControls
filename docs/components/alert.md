# Alert

## Presentation and behavior options

Related design reference: [MUI Alert API](https://mui.com/material-ui/api/alert/). These options use Avalonia properties and templates rather than React slots.

<Example example="alert-options" poster="/snapshots/fig-alert-options-light.png" posterDark="/snapshots/fig-alert-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Alert Title="Saved" ShowIcon="False" IsClosable="True" CloseButtonText="Dismiss notification">
  <kit:Alert.ActionContent>
    <kit:Button Content="Undo" Command="{Binding UndoCommand}" />
  </kit:Alert.ActionContent>
  Your changes were saved.
</kit:Alert>
```

`Icon` replaces the built-in severity glyph; `ShowIcon=false` hides either kind. `ActionContent` is independent of the close affordance, and its commands own their behavior. `IconTemplate` and `ActionContentTemplate` render view-model data in those slots. `CloseButtonText` supplies a localizable accessible name. Existing dismissal cancellation and subclass hooks remain available.

<Api :rows="[
  { name: 'ShowIcon', type: 'bool', default: 'true', summary: 'Whether severity or custom icons are shown.' },
  { name: 'Icon', type: 'object?', default: 'null', summary: 'Custom icon replacing the severity glyph.' },
  { name: 'IconTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for custom icon content.' },
  { name: 'ActionContent', type: 'object?', default: 'null', summary: 'Optional action displayed beside the message.' },
  { name: 'ActionContentTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for action content.' },
  { name: 'CloseButtonText', type: 'string', default: 'Dismiss', summary: 'Accessible label for the close button.' },
]" />

An in-context semantic message for information, success, warnings and errors.

```xml
<kit:Alert Severity="Warning" Title="Storage nearly full" IsClosable="True">
    Free space before uploading more files.
</kit:Alert>
```

`Alert` is not a toast: it stays beside the content it explains. Use a title for a scannable summary and the content for the next useful detail.

Call `Dismiss()` when dismissal is an application intent and `Restore()` when the same alert should
return. `Dismissing` is cancellable; derived alert families can override `OnDismissing`,
`OnDismissed`, and `OnRestored` while ordinary screens use events.

<Example example="alert"
  poster="/snapshots/fig-alert-severities-light.png"
  posterDark="/snapshots/fig-alert-severities-dark.png"
  :height="560"
  caption="Change severity, edit the message, or dismiss the live alert." />

## API

<Api :rows="[
  { name: 'Severity', type: 'AlertSeverity', default: 'Info', summary: 'Info, Success, Warning or Error semantic treatment.' },
  { name: 'Title', type: 'string?', default: 'null', summary: 'Optional heading above the message.' },
  { name: 'Content', type: 'object?', default: 'null', summary: 'Inherited message content.' },
  { name: 'IsClosable', type: 'bool', default: 'false', summary: 'Shows a close action.' },
  { name: 'IsDismissed', type: 'bool', default: 'false', summary: 'Two-way dismissed state; hides the alert when true.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Dismiss()', type: 'bool', summary: 'Requests dismissal and reports whether it committed.' },
  { name: 'Restore()', type: 'bool', summary: 'Makes a dismissed alert visible again.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Dismissing', type: 'CancelEventArgs', summary: 'Cancelable event before dismissal.' },
  { name: 'Dismissed', type: 'RoutedEvent', summary: 'Raised after IsDismissed becomes true.' },
  { name: 'Restored', type: 'event', summary: 'Raised after a dismissed alert becomes visible again.' },
]" />

## Styling

Info uses the primary subtle surface. Success, warning and error map to `KitBrushSuccessSubtle`, `KitBrushWarningSubtle` and `KitBrushDangerSubtle`; override those semantic tokens to retheme alerts consistently.

