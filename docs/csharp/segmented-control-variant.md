# SegmentedControlVariant Enum

How a `SegmentedControl` is drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [SegmentedControlVariant](/csharp/segmented-control-variant)

```csharp
public enum SegmentedControlVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new SegmentedControl { Variant = SegmentedControlVariant.Track };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Track` | 0 | One shared track, with the selected segment raised inside it. |
| `Outlined` | 1 | Separate outlined segments, the selected ones tinted. Suits toolbars and multi-select. |

## Used by

- [`SegmentedControl.Variant`](/csharp/segmented-control)
