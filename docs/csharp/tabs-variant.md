# TabsVariant Enum

How the strip of a `Tabs` and its selected tab are drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [TabsVariant](/csharp/tabs-variant)

```csharp
public enum TabsVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Tabs { Variant = TabsVariant.Pills };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Line` | 0 | A rule along the strip, with a bar under the selected tab. The default. |
| `Pills` | 1 | No rule. The selected tab is a tinted pill. |
| `Enclosed` | 2 | The strip is a shallow track, and the selected tab is raised out of it. |

## Used by

- [`Tabs.Variant`](/csharp/tabs)
- [`Tab.Variant`](/csharp/tab)
