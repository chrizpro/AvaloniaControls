# NavigationStackEventArgs Class

Arguments for navigation policy and lifecycle events.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs?view=net-9.0) → [NavigationStackEventArgs](/csharp/navigation-stack-event-args)

```csharp
public sealed class NavigationStackEventArgs : CancelEventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new NavigationStack();
control.Navigating += (sender, e) =>
{
    // e is a NavigationStackEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Depth` | `int` | The depth before the mutation. |
| `FromPage` | `object?` | The page being left. |
| `Operation` | `NavigationOperation` | The kind of stack mutation. |
| `ToPage` | `object?` | The page that would become current. |


## Used by

- [`NavigationStack.Navigating`](/csharp/navigation-stack)
- [`NavigationStack.NavigationCompleted`](/csharp/navigation-stack)
- [`NavigationStack.NavigationGuard`](/csharp/navigation-stack)
