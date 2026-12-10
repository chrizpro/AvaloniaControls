# TabActivationMode Enum

When keyboard focus activates a tab.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [TabActivationMode](/csharp/tab-activation-mode)

```csharp
public enum TabActivationMode
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Tabs { ActivationMode = TabActivationMode.Automatic };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Automatic` | 0 | Moving keyboard focus also selects the tab. |
| `Manual` | 1 | Focus moves independently; Enter or Space selects. |

## Used by

- [`Tabs.ActivationMode`](/csharp/tabs)
