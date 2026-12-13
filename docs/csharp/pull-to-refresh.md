# PullToRefresh Class

A touch surface that converts a downward pull into a refresh command.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [PullToRefresh](/csharp/pull-to-refresh)

```csharp
public class PullToRefresh : ContentControl
```

## Constructors

| Name | Description |
| --- | --- |
| `PullToRefresh()` | Initializes a new instance of the `PullToRefresh` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsRefreshingProperty` | `StyledProperty<bool>` | Identifies the `IsRefreshing` property. |
| `ThresholdProperty` | `StyledProperty<double>` | Identifies the `Threshold` property. |
| `PullProgressProperty` | `StyledProperty<double>` | Identifies the `PullProgress` property. |
| `RefreshCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `RefreshCommand` property. |
| `RefreshCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `RefreshCommandParameter` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsRefreshing` | `bool` | Gets the  |
| `PullProgress` | `double` | Gets the  |
| `RefreshCommand` | `ICommand?` | Gets or sets the  |
| `RefreshCommandParameter` | `object?` | Gets or sets the  |
| `Threshold` | `double` | Gets the  The default is `72`. |

## Methods

| Name | Description |
| --- | --- |
| `CompleteRefresh()` | Ends the refreshing state. |
| `protected virtual OnRefreshCompleted()` | Raises the RefreshCompleted event. |
| `protected virtual OnRefreshRequested()` | Raises the RefreshRequested event. |
| `RequestRefresh()` | Starts a refresh as though the user had pulled. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RefreshCompleted` | `EventArgs` | Occurs when RefreshCompleted. |
| `RefreshRequested` | `EventArgs` | Occurs when RefreshRequested. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [PullToRefresh component](/components/pull-to-refresh)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
