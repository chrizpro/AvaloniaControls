# SheetDetent Enum

How tall a `Sheet` rests when it is open.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [SheetDetent](/csharp/sheet-detent)

```csharp
public enum SheetDetent
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sheet { Detent = SheetDetent.Content };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Content` | 0 | As tall as its content, up to most of the screen. The default. |
| `Half` | 1 | Half the available height. |
| `Large` | 2 | Most of the available height, leaving the page visible behind the top edge. |

## Used by

- [`Sheet.Detent`](/csharp/sheet)
