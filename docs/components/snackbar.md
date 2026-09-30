# Snackbar

A transient, application-owned message with one optional recovery action. Bind `IsOpen` when its
visibility is state, or use `Open()` and `Close()` when responding directly to UI intent.

```xml
<kit:Snackbar x:Name="ArchivedMessage"
              ActionText="Undo"
              ActionCommand="{Binding UndoCommand}"
              ActionCommandParameter="{Binding ArchivedItem}">
    Message archived
</kit:Snackbar>
```

`Opening` and `Closing` can cancel either a method call or a bound state change. `Opened` and
`Closed` observe the committed state. `InvokeAction()` checks `CanExecute`, passes
`ActionCommandParameter`, raises `ActionInvoked`, and closes by default; set
`DismissOnAction="False"` when the result arrives asynchronously.

For reusable variants, override `OnOpening`, `OnOpened`, `OnClosing`, `OnClosed`, or
`OnActionInvoked`. For many fire-and-forget messages, use [`ToastHost`](/components/toast-host)
instead.

<Figure src="/snapshots/fig-snackbar-light.png" dark="/snapshots/fig-snackbar-dark.png" alt="A snackbar with a message, and one with an Undo action" />

## API

<Api :rows="[
  { name: 'IsOpen', type: 'bool', default: 'false', summary: 'Whether the message is shown. Binds two-way.' },
  { name: 'ActionText', type: 'string?', default: 'null', summary: 'Caption for the optional action.' },
  { name: 'ActionCommand / ActionCommandParameter', type: 'ICommand? / object?', default: 'null', summary: 'Action and its parameter.' },
  { name: 'DismissOnAction', type: 'bool', default: 'true', summary: 'Whether a successful action closes the snackbar.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Open() / Close()', type: 'bool', summary: 'Requests a state transition and reports whether it committed.' },
  { name: 'InvokeAction()', type: 'bool', summary: 'Runs the action when executable and applies DismissOnAction.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Opening / Closing', type: 'CancelEventArgs', summary: 'Cancelable events before state changes.' },
  { name: 'Opened / Closed', type: 'event', summary: 'Raised after state changes.' },
  { name: 'ActionInvoked', type: 'RoutedEvent', summary: 'Raised after the optional action executes.' },
]" />
