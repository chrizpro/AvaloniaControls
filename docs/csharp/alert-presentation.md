# AlertPresentation Enum

How an `Alert` is presented.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [AlertPresentation](/csharp/alert-presentation)

```csharp
public enum AlertPresentation
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Alert { Presentation = AlertPresentation.Inline };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Inline` | 0 | A message in the flow of the page, tinted by its severity. The default. |
| `Snackbar` | 1 | A short-lived bar floating at the bottom of the screen, like the snackbars of a phone app. |

## Used by

- [`Alert.Presentation`](/csharp/alert)
