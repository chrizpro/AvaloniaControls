# BreadcrumbEventArgs Class

Carries the breadcrumb that was pressed.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [BreadcrumbEventArgs](/csharp/breadcrumb-event-args)

```csharp
public sealed class BreadcrumbEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Breadcrumb();
control.ItemInvoked += (sender, e) =>
{
    // e is a BreadcrumbEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Index` | `int` | Its position, from the root. |
| `Item` | `object?` | The item behind the crumb. |


## Used by

- [`Breadcrumb.ItemInvoked`](/csharp/breadcrumb)
