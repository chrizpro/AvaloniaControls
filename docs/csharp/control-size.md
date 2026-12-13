# ControlSize Enum

Size ramp shared by the interactive controls.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ControlSize](/csharp/control-size)

```csharp
public enum ControlSize
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Avatar { Size = ControlSize.Small };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Small` | 0 | Compact. Dense toolbars and tables. |
| `Medium` | 1 | The default. |
| `Large` | 2 | Roomy, and tall enough to clear the 44px touch-target floor on mobile. |

## Used by

- [`Avatar.Size`](/csharp/avatar)
- [`Button.Size`](/csharp/button)
- [`Calendar.Size`](/csharp/calendar)
- [`CheckBox.Size`](/csharp/check-box)
- `ButtonGroup.Size`
- [`DataGrid.Size`](/csharp/data-grid)
- [`Dial.Size`](/csharp/dial)
- [`Dropdown.Size`](/csharp/dropdown)
- [`SplitButton.Size`](/csharp/split-button)
- [`Chip.Size`](/csharp/chip)
- [`RadioButton.Size`](/csharp/radio-button)
- [`SegmentedControl.Size`](/csharp/segmented-control)
- [`Slider.Size`](/csharp/slider)
- [`SlideToConfirm.Size`](/csharp/slide-to-confirm)
- [`Switch.Size`](/csharp/switch)
