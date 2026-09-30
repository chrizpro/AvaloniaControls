# Toast host

`ToastHost` is where toasts appear. Put one last in the root panel of a screen and call `Show`; it
queues what does not fit and dismisses each after its time.

<Example
  example="toast-host"
  poster="/snapshots/fig-toast-host-light.png"
  posterDark="/snapshots/fig-toast-host-dark.png"
  :height="600"
  caption="Press the buttons quickly: three show at once and the rest take a place as one leaves."
  phoneOnly />

```xml
<Panel>
    <views:InboxView />
    <kit:ToastHost x:Name="Toasts" />
</Panel>
```

```csharp
Toasts.Show("Changes saved.", AlertSeverity.Success);

Toasts.Show("Conversation deleted.", AlertSeverity.Error,
    actionText: "Undo", action: () => Restore(conversation));
```

`Snackbar` is one message whose open state you own. `ToastHost` is the other half: many messages,
from anywhere, none of which the caller has to close.

`Show` returns the toast, and `Dismiss` takes it away early. A duration of `TimeSpan.Zero` keeps a
toast until it is dismissed, for a message that must be acknowledged. Pressing the action runs it and
dismisses the toast.

The host is a method call, not a binding, because a toast is an event rather than a state. Have the
view call `Show` in response to something the view model raises.

`CanShowToast` is the composition point for suppression or deduplication. `ToastQueued`,
`ToastPresented`, and `ToastDismissed` expose the queue lifecycle; dismissal reports whether it
timed out, its action ran, its close affordance was pressed, or the host was cleared. Derive and
override `CreateToast` when a product needs its own `ToastItem` subtype.

## Not in this version

Enter and exit animation, swipe to dismiss, and a safe-area inset: on a phone with a home indicator,
give the host a bottom margin for now.

## API

### Properties

<Api :rows="[
  { name: 'MaxVisible', type: 'int', default: '3', summary: 'How many toasts show at once. The rest queue.' },
  { name: 'Duration', type: 'TimeSpan', default: '4s', summary: 'How long a toast stays when Show is not given a duration.' },
  { name: 'PendingCount', type: 'int', summary: 'How many toasts are waiting for room.' },
  { name: 'CanShowToast', type: 'Func<ToastItem, bool>?', default: 'null', summary: 'Composable suppression or deduplication policy.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Show(message, severity, duration, actionText, action)', type: 'ToastItem', summary: 'Shows a message, or queues it.' },
  { name: 'Dismiss(toast, reason)', type: 'bool', summary: 'Removes a visible or queued toast and reports whether it was found.' },
  { name: 'Clear()', type: 'void', summary: 'Removes every toast.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'ToastQueued', type: 'ToastEventArgs', summary: 'A toast is waiting for room.' },
  { name: 'ToastPresented', type: 'ToastEventArgs', summary: 'A toast became visible.' },
  { name: 'ToastDismissed', type: 'ToastDismissedEventArgs', summary: 'A toast left the host, including its reason.' },
]" />
