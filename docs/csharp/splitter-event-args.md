# SplitterEventArgs Class

Carries where the divider of a `Splitter` came to rest.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [SplitterEventArgs](/csharp/splitter-event-args)

```csharp
public sealed class SplitterEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Splitter();
control.ResizeCompleted += (sender, e) =>
{
    // e is a SplitterEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FirstSize` | `double` | The size of the first pane, in pixels. Zero when collapsed. |
| `IsFirstCollapsed` | `bool` | Whether the first pane is collapsed. |


## Used by

- [`Splitter.ResizeCompleted`](/csharp/splitter)
