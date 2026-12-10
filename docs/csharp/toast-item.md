# ToastItem Class

One message in a `ToastHost`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [ToastItem](/csharp/toast-item)

```csharp
public class ToastItem : ContentControl
```

## Constructors

| Name | Description |
| --- | --- |
| `ToastItem()` | Initializes a new instance of the `ToastItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SeverityProperty` | `StyledProperty<AlertSeverity>` | Identifies the `Severity` property. |
| `ActionTextProperty` | `StyledProperty<string?>` | Identifies the `ActionText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActionText` | `string?` | Caption of the optional action. |
| `Lifetime` | `TimeSpan` | How long the host keeps this toast up. Zero means until dismissed. |
| `Severity` | `AlertSeverity` | Which color marks the toast. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ActionInvoked` | `EventHandler?` | Raised when the action button is pressed. |
| `CloseRequested` | `EventHandler?` | Raised when the close button is pressed. |


## Used by

- [`ToastEventArgs.Toast`](/csharp/toast-event-args)
- [`ToastHost.CanShowToast`](/csharp/toast-host)
- [`ToastHost.Show`](/csharp/toast-host)
