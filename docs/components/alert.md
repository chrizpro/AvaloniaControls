# Alert

An in-context semantic message for information, success, warnings and errors.

```xml
<kit:Alert Severity="Warning" Title="Storage nearly full" IsClosable="True">
    Free space before uploading more files.
</kit:Alert>
```

`Alert` is not a toast: it stays beside the content it explains. Use a title for a scannable summary and the content for the next useful detail.

<Example example="alert"
  poster="/snapshots/feedback-components-light.png"
  posterDark="/snapshots/feedback-components-dark.png"
  :height="560"
  caption="Change severity, edit the message, or dismiss the live alert." />

## API

<Api :rows="[
  { name: 'Severity', type: 'AlertSeverity', default: 'Info', summary: 'Info, Success, Warning or Error semantic treatment.' },
  { name: 'Title', type: 'string?', default: 'null', summary: 'Optional heading above the message.' },
  { name: 'Content', type: 'object?', default: 'null', summary: 'Inherited message content.' },
  { name: 'IsClosable', type: 'bool', default: 'false', summary: 'Shows a close action.' },
  { name: 'IsDismissed', type: 'bool', default: 'false', summary: 'Two-way dismissed state; hides the alert when true.' },
  { name: 'Dismissed', type: 'RoutedEvent', summary: 'Raised by the close action after IsDismissed becomes true.' },
]" />

## Styling

Info uses the primary subtle surface. Success, warning and error map to `KitBrushSuccessSubtle`, `KitBrushWarningSubtle` and `KitBrushDangerSubtle`; override those semantic tokens to retheme alerts consistently.


