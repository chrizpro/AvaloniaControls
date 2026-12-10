# DropdownPresentation Enum

How a `Dropdown` presents its list.

**Namespace:** `AvaloniaControls.Kit.Adaptive`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [DropdownPresentation](/csharp/dropdown-presentation)

```csharp
public enum DropdownPresentation
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dropdown { Presentation = DropdownPresentation.Auto };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Auto` | 0 | A sheet when the window is `Compact`, otherwise a popup. |
| `Popup` | 1 | Always the anchored popup, whatever the window size. |
| `Sheet` | 2 | Always the bottom sheet, whatever the window size. |

## Used by

- [`Dropdown.Presentation`](/csharp/dropdown)
