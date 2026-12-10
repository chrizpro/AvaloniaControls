# Toast and Snackbar

## Overview

A toast, also called a snackbar, is a short message that floats over the screen to say that something just happened: "Changes saved", "Message archived", "Conversation deleted · Undo". It goes away by itself. There are two ways to show one:

- **`ToastHost`** shows many messages, from anywhere in the app. You call `Show`, and it queues what does not fit and removes each toast after its time.
- **`Alert` as a snackbar** is one message whose open state you own and can bind. It suits a view model that raises "archived" by setting a property.

Use a toast for an event. For a message that stays true on the screen until something changes, such as "This form has errors", use an inline [Alert](/components/alert).

## Examples

### Many messages, from anywhere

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

`ToastHost` is the call-and-forget half: many messages, from anywhere, none of which the caller has to close.

`Show` returns the toast, and `Dismiss` takes it away early. A duration of `TimeSpan.Zero` keeps a
toast until it is dismissed, for a message that must be acknowledged. Pressing the action runs it and
dismisses the toast.

The host is a method call, not a binding, because a toast is an event rather than a state. Have the
view call `Show` in response to something the view model raises.

`CanShowToast` is the composition point for suppression or deduplication. `ToastQueued`,
`ToastPresented`, and `ToastDismissed` expose the queue lifecycle; dismissal reports whether it
timed out, its action ran, its close affordance was pressed, or the host was cleared. Derive and
override `CreateToast` when a product needs its own `ToastItem` subtype.

### One snackbar you bind

<Example
  example="alert-snackbar"
  poster="/snapshots/fig-snackbar-light.png"
  posterDark="/snapshots/fig-snackbar-dark.png"
  :height="640"
  caption="Try automatic closing and the pause options. Best on a phone."
  phoneOnly />

```xml
<kit:Alert x:Name="Archived" Presentation="Snackbar" IsOpen="False"
           AutoHideDuration="0:0:5"
           ActionText="Undo"
           ActionCommand="{Binding UndoCommand}"
           ActionCommandParameter="{Binding ArchivedItem}">
    Message archived
</kit:Alert>
```

```csharp
Archived.Open();
```

A snackbar is an [`Alert`](/components/alert) at its quietest: an inverted bar, centered at the bottom of the space it is given, with the message on the left and one action on the right. Start it closed with `IsOpen="False"`, and open it by calling `Open()` or by binding `IsOpen` two-way to your view model. The `Severity` still shows, as a colored icon, but it no longer tints the bar, and an `Info` snackbar shows no icon at all. Snackbars are made for phones; on a wide screen, an inline alert or a dialog usually fits better. `IsFullWidth` stretches the bar across the space, up to `MaxWidth`, which is 560 by default.

Reach for the host when messages come from many places or can arrive faster than people read them. Reach for a bound snackbar when one screen has one message and a view model decides when it shows.

**The action.** `ActionText` adds a button, and `ActionCommand` with `ActionCommandParameter` runs when it is used. `InvokeAction()` checks `CanExecute`, passes the parameter, raises `ActionInvoked` and, by default, closes the alert with the reason `Action`. Set `DismissOnAction="False"` when the result arrives later. `ActionContent` replaces the built-in button with any control; it owns its own interactions, and calling `InvokeAction()` from it uses the standard behavior.

**Closing by itself.** `AutoHideDuration` is how long the message stays, such as `0:0:5` for five seconds. Zero, the default, leaves it open until closed. The timer waits while the pointer is over the snackbar (`PauseOnPointerOver`), while focus is inside it (`PauseOnFocus`) and while the window is in the background (`PauseWhenWindowInactive`), all on by default. `ResumeHideDuration` replaces the time that was left after a pause when it is greater than zero. `RestartAutoHide()` starts the interval again, `PauseAutoHide()` and `ResumeAutoHide()` pause it by hand, and changing the content or calling `Open()` on an open snackbar restarts it. A timeout that `Closing` cancels does not retry on its own.

**Escape.** `CloseOnEscape` is true by default and lets Escape close a snackbar, a closable alert or one with an `AutoHideDuration`.

`Opening`, `Opened`, `Closing` and `Closed` report the open state, and `Closing` can cancel it. Its arguments carry a `Reason`: `Programmatic`, `Timeout`, `Action`, `EscapeKey` or `CloseButton`.

## Usage notes

### Not in this version

Enter and exit animation, swipe to dismiss, and a safe-area inset: on a phone with a home indicator,
give the host a bottom margin for now.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Alert.ActionCommand` | `ICommand?` | `null` | Command run by the action. |
| `Alert.ActionText` | `string?` | `null` | Caption of the built-in action button. |
| `Alert.AutoHideDuration` | `TimeSpan` | `00:00:00` | How long it stays. Zero leaves it open until closed. |
| `Alert.CloseOnEscape` | `bool` | `true` | Lets Escape close it. |
| `Alert.DismissOnAction` | `bool` | `true` | Whether using the action closes the snackbar. |
| `Alert.IsFullWidth` | `bool` | `false` | Stretches across the available width, up to `MaxWidth`. |
| `Alert.IsOpen` | `bool` | `true` | Whether the snackbar is shown. Binds two-way. |
| `Alert.PauseOnPointerOver`, `PauseOnFocus`, `PauseWhenWindowInactive` | `bool` | `true` | Pause the timer while the pointer is over it, focus is in it, or the window is in the background. |
| `Alert.Presentation` | [`AlertPresentation`](/csharp/alert-presentation) | `Inline` | Set to `Snackbar` for a floating bar. |
| `CanShowToast` | `Func<`[`ToastItem`](/csharp/toast-item)`, bool>?` | `null` | Composable suppression or deduplication policy. |
| `Duration` | `TimeSpan` | `4s` | How long a toast stays when Show is not given a duration. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `MaxVisible` | `int` | `3` | How many toasts show at once. The rest queue. |
| `PauseOnPointerOver` | `bool` | `true` | Keeps hovered messages available; leaving resumes their remaining lifetime. |
| `PendingCount` | `int` | `—` | How many toasts are waiting for room. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Alert.Close()` | `bool` | Closes it. False if it was already closed or the close was canceled. |
| `Alert.InvokeAction()` | `bool` | Runs the action when it can run and applies `DismissOnAction`. |
| `Alert.Open()` | `bool` | Opens the snackbar, or restarts its timer if it is already open. |
| `Clear()` | `void` | Removes every toast. |
| `Dismiss(ToastItem toast, ToastDismissReason reason = Programmatic)` | `bool` | Removes a visible or queued toast and reports whether it was found. |
| `Pause(ToastItem toast)` | `bool` | Pauses a visible timed toast with its remaining lifetime. |
| `Resume(ToastItem toast)` | `bool` | Resumes a paused toast. |
| `Show(object message, AlertSeverity severity = Info, TimeSpan? duration = null, string? actionText = null, Action? action = null)` | [`ToastItem`](/csharp/toast-item) | Shows a message, or queues it. |
| `Update(ToastItem toast, object message, AlertSeverity? severity = null)` | `bool` | Updates a visible or queued message without restarting its timer. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ToastQueued` | [`ToastEventArgs`](/csharp/toast-event-args) | A toast is waiting for room. |
| `ToastPresented` | [`ToastEventArgs`](/csharp/toast-event-args) | A toast became visible. |
| `ToastDismissed` | [`ToastDismissedEventArgs`](/csharp/toast-dismissed-event-args) | A toast left the host, including its reason. |
| `Alert.Opening`, `Alert.Closing` | `CancelEventArgs` | Cancelable, before the snackbar opens or closes. |
| `Alert.Opened`, `Alert.Closed` | `EventArgs` | After it opened or closed. |
| `Alert.ActionInvoked` | `RoutedEventArgs` | After the action was used. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|ToastandSnackbar`. Entries written as `ToastandSnackbar:state` are selector forms: append the pseudo-class to the type selector, such as `kit|ToastandSnackbar:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

| Token or style target | Purpose |
| --- | --- |
| `ToastHost` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
