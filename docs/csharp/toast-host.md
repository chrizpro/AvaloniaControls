# ToastHost Class

Where toasts appear. Put one last in the root panel of a screen and call Show; it queues what does not fit and dismisses each after its time.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [ToastHost](/csharp/toast-host)

```csharp
public class ToastHost : ItemsControl
```

## Remarks

An Alert in its snackbar presentation is one message whose open state you own. This is the other half: many messages, from anywhere, none of which the caller has to close.

## Constructors

| Name | Description |
| --- | --- |
| `ToastHost()` | Initializes a new instance of the `ToastHost` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MaxVisibleProperty` | `StyledProperty<int>` | Identifies the `MaxVisible` property. |
| `DurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `Duration` property. |
| `CanShowToastProperty` | `StyledProperty<Func<ToastItem, bool>?>` | Identifies the `CanShowToast` property. |
| `PauseOnPointerOverProperty` | `StyledProperty<bool>` | Identifies the PauseOnPointerOver property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanShowToast` | `Func<ToastItem, bool>?` | Gets or sets the composable policy for suppressing or deduplicating a toast before it is queued. |
| `Duration` | `TimeSpan` | Gets or sets how long a toast stays when Show is not given a duration. The default is `TimeSpan.FromSeconds(4`. |
| `MaxVisible` | `int` | Gets or sets how many toasts show at once. The default is `3`. |
| `PauseOnPointerOver` | `bool` | Keeps hovered messages available; leaving resumes their remaining lifetime. |
| `PendingCount` | `int` | Gets how many toasts are waiting for room. |

## Methods

| Name | Description |
| --- | --- |
| `Clear()` | Removes every toast, showing and queued. |
| `protected virtual CreateToast(object, AlertSeverity, TimeSpan, string?)` | Creates the item used by Show. |
| `Dismiss(ToastItem, ToastDismissReason)` | Removes a toast now, whether it is showing or still queued. |
| `protected virtual OnToastDismissed(ToastDismissedEventArgs)` | Raises ToastDismissed. |
| `protected virtual OnToastPresented(ToastEventArgs)` | Raises ToastPresented. |
| `protected virtual OnToastQueued(ToastEventArgs)` | Raises ToastQueued. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ToastDismissed` | `ToastDismissedEventArgs` | Occurs after a visible or queued toast is removed. |
| `ToastPresented` | `ToastEventArgs` | Occurs when a toast becomes visible. |
| `ToastQueued` | `ToastEventArgs` | Occurs when a toast is waiting for room. |

## Inherited members

From [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl): see the documentation for the members it declares.

## See also

- [ToastHost component](/components/toast-host)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
