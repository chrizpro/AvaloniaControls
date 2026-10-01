# Snackbar

## Timing and customization

Inspired by [MUI Snackbar](https://mui.com/material-ui/api/snackbar/), dismissal policies are independent of appearance.

<Example example="snackbar" poster="/snapshots/fig-snackbar-light.png" posterDark="/snapshots/fig-snackbar-dark.png" :height="640" caption="Try automatic dismissal and pause policies." />

Set `AutoHideDuration="0:0:5"` for a five-second timeout; its default `TimeSpan.Zero` disables automatic dismissal. `PauseOnPointerOver` and `PauseOnFocus` default to true. `ResumeHideDuration` defaults to zero (preserve remaining time); a positive duration replaces the remaining interval after a pause. Timing runs only while attached to the visual tree.

`RestartAutoHide()` resets the interval. `PauseAutoHide()` and `ResumeAutoHide()` control manual pausing independently of hover/focus. Calling `Open()` while already open, or changing the message, restarts the interval.

`CloseOnEscape` defaults to true and handles Escape routed through the snackbar. `Close(SnackbarCloseReason)` supports Programmatic, Timeout, Action, and EscapeKey reasons. The existing `Closing` event receives `SnackbarClosingEventArgs`, derived from `CancelEventArgs`; inspect its `Reason` to cancel particular dismissals. A cancelled timeout does not repeatedly retry: explicitly restart timing. `LastCloseReason` reports the last committed close, including in `Closed` handlers.

`ActionContent` and `ActionContentTemplate` replace the built-in action button. Custom content owns its interactions; call `InvokeAction()` to use the standard action command/event/dismissal policy. `IsFullWidth` stretches horizontally while respecting `MaxWidth`. Inherited horizontal/vertical alignment determines placement; background, foreground, padding and corner radius customize appearance.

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
