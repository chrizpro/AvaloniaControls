# IconPlacement Enum

Which side of a button's text its icon sits on.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [IconPlacement](/csharp/icon-placement)

```csharp
public enum IconPlacement
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Button { IconPlacement = IconPlacement.Left };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Left` | 0 | Before the text. |
| `Right` | 1 | After the text. |

## Used by

- [`Button.IconPlacement`](/csharp/button)
