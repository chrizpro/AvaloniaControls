# Alert

## Overview

`Alert` is a message with a meaning: information, success, a warning or an error. It can have a title,
an action and a close button. In the flow of a page it sits beside the content it explains, and stays until it is closed. For a message that
floats over the screen and goes away by itself, see [Toast and snackbar](/components/toast-host).

## Examples

```xml
<kit:Alert Severity="Warning" Title="Storage nearly full" IsClosable="True">
    Free space before uploading more files.
</kit:Alert>
```

<Example example="alert"
  poster="/snapshots/fig-alert-severities-light.png"
  posterDark="/snapshots/fig-alert-severities-dark.png"
  :height="560"
  caption="Change severity, edit the message, or close the live alert." />

`Severity` is `Info`, `Success`, `Warning` or `Error`, and sets the colors and the icon. Use a `Title` for a
scannable summary and the content for the next useful detail. An inline alert is a state, not an event: it stays
beside what it is about until the situation changes or it is closed.

### Presentation and behavior options

<Example example="alert-options" poster="/snapshots/fig-alert-options-light.png" posterDark="/snapshots/fig-alert-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Alert Title="Saved" ShowIcon="False" IsClosable="True" CloseButtonText="Dismiss notification">
  <kit:Alert.ActionContent>
    <kit:Button Content="Undo" Command="{Binding UndoCommand}" />
  </kit:Alert.ActionContent>
  Your changes were saved.
</kit:Alert>
```

`Icon` replaces the built-in severity glyph; `ShowIcon="False"` hides either kind. `ActionContent` is independent
of the close button, and its commands own their behavior. `IconTemplate` and `ActionContentTemplate` render
view-model data in those slots. `CloseButtonText` gives the close button a localizable accessible name.

### Opening and closing

`IsOpen` is true by default, so an alert shows as soon as it exists. Bind it two-way to show and hide the
alert from your view model, or call `Open()` and `Close()` from code.

```xml
<kit:Alert IsOpen="{Binding ShowBanner, Mode=TwoWay}" IsClosable="True">
    Your trial ends in three days.
</kit:Alert>
```

`Opening` and `Closing` can cancel a method call or a bound change, and `Opened` and `Closed` observe the
result. The arguments to `Closing` are `AlertClosingEventArgs`, whose `Reason` says why: `Programmatic`,
`Timeout`, `Action`, `EscapeKey` or `CloseButton`. `LastCloseReason` keeps the most recent one, including
inside `Closed`. Derived alerts can override `OnOpening`, `OnOpened`, `OnClosing` and `OnClosed`.

### Closing by itself

`AutoHideDuration` is how long the alert stays open, such as `0:0:5` for five seconds. Zero, the default, leaves it open until it is closed. It works on any alert. The timer waits while the pointer is over the alert, while focus is inside it and while the window is in the background. The [Toast and snackbar](/components/toast-host#one-snackbar-you-bind) page covers the timer, the pause options and the action in full.

### As a snackbar

Set `Presentation="Snackbar"` and the alert becomes a short-lived bar at the bottom of the screen: a message that something just happened. That is a toast you bind, so it is documented with the other toasts, on [Toast and snackbar](/components/toast-host#one-snackbar-you-bind).

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

### Appearance, neutral and loading

<Figure src="/snapshots/fig-alert-appearance-light.png" dark="/snapshots/fig-alert-appearance-dark.png" alt="Alerts in the subtle, solid and outline appearances, a neutral alert, and an alert with a spinner" />

```xml
<kit:Alert Severity="Warning" Appearance="Solid" Title="Maintenance tonight" />
<kit:Alert Severity="Neutral" Title="Draft saved" />
<kit:Alert Severity="Info" IsLoading="True" Title="Importing 1,204 rows…" />
```

`Appearance` decides how strongly the severity color is used. `Subtle`, the default, tints the surface. `Solid` fills it with the severity color for a banner that must be seen. `Outline` draws only the border and the text. A snackbar is always the inverted bar and ignores `Appearance`.

`AlertSeverity.Neutral` is a plain gray notice, for something that is not news. `IsLoading` shows a spinner in place of the icon, for a message about work that is still going on.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActionCommand` | `ICommand?` | `null` | Command run by the built-in action. |
| `ActionCommandParameter` | `object?` | `null` | Parameter passed to the command. |
| `ActionContent` | `object?` | `null` | Replaces the built-in action button with any control. |
| `ActionContentTemplate` | `IDataTemplate?` | `null` | Template for action content. |
| `ActionText` | `string?` | `null` | Caption of the built-in action button. Empty hides it. |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Subtle` | Subtle tint, solid fill or outline. |
| `AutoHideDuration` | `TimeSpan` | `00:00:00` | Delay before the alert closes itself. Zero disables the timer. |
| `CloseButtonText` | `string` | `Dismiss` | Accessible label for the close button. |
| `CloseOnEscape` | `bool` | `true` | Allows Escape inside the alert to close it. |
| `Content` | `object?` | `null` | Inherited message content. |
| `DismissOnAction` | `bool` | `true` | Whether using the action closes the alert. |
| `Icon` | `object?` | `null` | Custom icon replacing the severity glyph. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template for custom icon content. |
| `IsClosable` | `bool` | `false` | Shows a close button. |
| `IsFullWidth` | `bool` | `false` | Stretches across the available width, up to the inherited MaxWidth. |
| `IsLoading` | `bool` | `false` | Shows a spinner in place of the icon. |
| `IsOpen` | `bool` | `true` | Whether the message is shown. Binds two-way. |
| `LastCloseReason` | [`AlertCloseReason`](/csharp/alert-close-reason) | `—` | The reason of the most recently committed close. Read-only. |
| `PauseOnFocus` | `bool` | `true` | Pauses auto-hide while keyboard focus is inside the alert. |
| `PauseOnPointerOver` | `bool` | `true` | Pauses auto-hide while the pointer is over the alert. |
| `PauseWhenWindowInactive` | `bool` | `true` | Pauses auto-hide while the window is in the background. |
| `Presentation` | [`AlertPresentation`](/csharp/alert-presentation) | `Inline` | `Inline` in the page, or `Snackbar`, a floating bar. See [Toast and snackbar](/components/toast-host#one-snackbar-you-bind). |
| `ResumeHideDuration` | `TimeSpan` | `00:00:00` | Delay after resuming. Zero uses the time remaining when paused. |
| `Severity` | [`AlertSeverity`](/csharp/alert-severity) | `Info` | Info, Success, Warning or Error semantic treatment. |
| `ShowIcon` | `bool` | `true` | Whether severity or custom icons are shown. |
| `Title` | `string?` | `null` | Optional heading above the message. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close()` | `bool` | Closes the alert. False if already closed or canceled. |
| `Close(AlertCloseReason reason)` | `bool` | Closes the alert with an explicit reason. |
| `InvokeAction()` | `bool` | Runs the action when executable and applies DismissOnAction. |
| `Open()` | `bool` | Opens the alert, or restarts its timer if already open. False if canceled. |
| `PauseAutoHide()` | `void` | Pauses the timer until ResumeAutoHide is called. |
| `RestartAutoHide()` | `void` | Restarts the interval without reopening. |
| `ResumeAutoHide()` | `void` | Resumes timing once other pauses have ended. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opening` | `CancelEventArgs` | Cancelable, before opening. |
| `Opened` | `EventArgs` | Raised after opening. |
| `Closing` | `CancelEventArgs` | Cancelable, before closing. The arguments are `AlertClosingEventArgs` with a `Reason`. |
| `Closed` | `EventArgs` | Raised after closing. |
| `ActionInvoked` | `RoutedEventArgs` | Raised after the action is used. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Alert`. Entries written as `Alert:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Alert:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Info uses the primary subtle surface. Success, warning and error map to `KitBrushSuccessSubtle`, `KitBrushWarningSubtle` and `KitBrushDangerSubtle`; override those semantic tokens to retheme alerts consistently. A snackbar uses `KitBrushForeground` for the bar and `KitBrushSurface` for its text.

| Token or style target | Purpose |
| --- | --- |
| `:neutral`, `:solid`, `:outline`, `:loading` | Pseudo-classes set from `Severity`, `Appearance` and `IsLoading`. |
| `Alert` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushForeground` | The snackbar bar. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushSuccess` | Success brush from the active theme. |
| `KitBrushSuccessSubtle` | Success Subtle brush from the active theme. |
| `KitBrushSurface` | The snackbar text. |
| `KitBrushWarning` | Warning brush from the active theme. |
| `KitBrushWarningSubtle` | Warning Subtle brush from the active theme. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `Alert:snackbar` | State selector maintained by the control; use it in styles to customize the snackbar presentation. |
| `Alert:closed` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:closable` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:custom-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:custom-action` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:error` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:full-width` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:has-action` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:has-title` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:info` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:no-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:success` | State selector maintained by the control; use it in styles to customize that state. |
| `Alert:warning` | State selector maintained by the control; use it in styles to customize that state. |
