# Alert Class

A message with an optional title, action and close button: inline in a page, or a transient snackbar bar.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Alert](/csharp/alert)

```csharp
public class Alert : ContentControl
```

## Remarks

With `Presentation` set to `AlertPresentation.Snackbar` the alert becomes a transient bar that hides itself. Timing, pausing, the action and the open and close lifecycle work in either presentation. For many queued messages, use `ToastHost`.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var alert = new Alert
{
    Severity = AlertSeverity.Warning,
    Title = "Heads up",
    Content = "Your trial ends in 3 days.",
    IsClosable = true,
};

var snackbar = new Alert
{
    Presentation = AlertPresentation.Snackbar,
    IsOpen = false,
    Content = "Message archived",
    ActionText = "Undo",
    AutoHideDuration = TimeSpan.FromSeconds(5),
};
snackbar.ActionInvoked += (_, _) => Restore();
snackbar.Open();
```

## Constructors

| Name | Description |
| --- | --- |
| `Alert()` | Initializes a new instance of the `Alert` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `PresentationProperty` | `StyledProperty<AlertPresentation>` | Identifies the `Presentation` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `ShowIconProperty` | `StyledProperty<bool>` | Identifies the `ShowIcon` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `ActionContentProperty` | `StyledProperty<object?>` | Identifies the `ActionContent` property. |
| `ActionContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ActionContentTemplate` property. |
| `ActionTextProperty` | `StyledProperty<string?>` | Identifies the `ActionText` property. |
| `ActionCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `ActionCommand` property. |
| `ActionCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `ActionCommandParameter` property. |
| `DismissOnActionProperty` | `StyledProperty<bool>` | Identifies the `DismissOnAction` property. |
| `CloseButtonTextProperty` | `StyledProperty<string>` | Identifies the `CloseButtonText` property. |
| `SeverityProperty` | `StyledProperty<AlertSeverity>` | Identifies the `Severity` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `IsClosableProperty` | `StyledProperty<bool>` | Identifies the `IsClosable` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. |
| `AutoHideDurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `AutoHideDuration` property. |
| `ResumeHideDurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `ResumeHideDuration` property. |
| `PauseOnPointerOverProperty` | `StyledProperty<bool>` | Identifies the `PauseOnPointerOver` property. |
| `PauseOnFocusProperty` | `StyledProperty<bool>` | Identifies the `PauseOnFocus` property. |
| `PauseWhenWindowInactiveProperty` | `StyledProperty<bool>` | Identifies the `PauseWhenWindowInactive` property. |
| `CloseOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `CloseOnEscape` property. |
| `LastCloseReasonProperty` | `DirectProperty<Alert, AlertCloseReason>` | Identifies the `LastCloseReason` property. |
| `ActionInvokedEvent` | `RoutedEvent<RoutedEventArgs>` | Identifies the `ActionInvoked` routed event. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActionCommand` | `ICommand?` | The command run by the built-in action. |
| `ActionCommandParameter` | `object?` | The parameter passed to `ActionCommand`. |
| `ActionContent` | `object?` | A replacement for the built-in action button. |
| `ActionContentTemplate` | `IDataTemplate?` | The template for action content. |
| `ActionText` | `string?` | The caption of the built-in action button. |
| `AutoHideDuration` | `TimeSpan` | The delay before the alert closes itself. Zero disables the timer. |
| `CloseButtonText` | `string` | The accessible label for the close button. The default is `"Dismiss"`. |
| `CloseOnEscape` | `bool` | Allows Escape inside the alert to close it. |
| `DismissOnAction` | `bool` | Whether using the action closes the alert. The default is `true`. |
| `Icon` | `object?` | A custom icon replacing the severity glyph. |
| `IconTemplate` | `IDataTemplate?` | The template for custom icon content. |
| `IsClosable` | `bool` | Whether the template exposes a close button. |
| `IsFullWidth` | `bool` | Stretches across the available width, up to the inherited MaxWidth. |
| `IsOpen` | `bool` | Whether the message is shown. The default is `true`. Binds two-way. |
| `LastCloseReason` | `AlertCloseReason` | The reason of the most recently committed close. |
| `PauseOnFocus` | `bool` | Pauses auto-hide while keyboard focus is inside the alert. |
| `PauseOnPointerOver` | `bool` | Pauses auto-hide while the pointer is over the alert. |
| `PauseWhenWindowInactive` | `bool` | Pauses auto-hide while the window is in the background. |
| `Presentation` | `AlertPresentation` | Inline in the page, or a floating snackbar bar. |
| `ResumeHideDuration` | `TimeSpan` | The delay after resuming from a pause. |
| `Severity` | `AlertSeverity` | The semantic message meaning. |
| `ShowIcon` | `bool` | Whether severity or custom icons are shown. |
| `Title` | `string?` | An optional heading displayed before the content. |

## Methods

| Name | Description |
| --- | --- |
| `Close()` | Closes the alert, returning false when already closed or canceled. |
| `Close(AlertCloseReason)` | Closes the alert with an explicit reason. |
| `InvokeAction()` | Runs the action and applies `DismissOnAction`. |
| `protected virtual OnActionInvoked()` | Raises `ActionInvoked`. |
| `protected virtual OnClosed()` | Raises `Closed`. |
| `protected virtual OnClosing(CancelEventArgs)` | Raises `Closing`. |
| `protected virtual OnOpened()` | Raises `Opened`. |
| `protected virtual OnOpening(CancelEventArgs)` | Raises `Opening`. |
| `Open()` | Opens the alert, returning false when opening is canceled. |
| `PauseAutoHide()` | Pauses the timer until `ResumeAutoHide`. |
| `RestartAutoHide()` | Restarts the interval without reopening. |
| `ResumeAutoHide()` | Resumes timing once other pauses have ended. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Opening` | `CancelEventArgs` | Occurs before opening. |
| `Opened` | `EventArgs` | Occurs after opening. |
| `Closing` | `CancelEventArgs` | Occurs before closing. The arguments are `AlertClosingEventArgs`. |
| `Closed` | `EventArgs` | Occurs after closing. |
| `ActionInvoked` | `RoutedEventArgs` | Occurs after the action is used. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Alert component](/components/alert)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
