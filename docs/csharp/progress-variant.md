# ProgressVariant Enum

How a `Progress` is drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ProgressVariant](/csharp/progress-variant)

```csharp
public enum ProgressVariant
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridProgressColumn { Variant = ProgressVariant.Linear };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Linear` | 0 | A horizontal bar. The default, and the one with a label, a value readout and a buffer. |
| `Circular` | 1 | A ring that fills clockwise from the top. The compact one: it fits inside a button or a table cell. |
| `Gauge` | 2 | A three-quarter dial open at the bottom, for a score or a gauge, with the value in the middle. |
| `Segmented` | 3 | A bar split into equal segments, filled whole segments at a time: steps completed, strength, level. |

## Used by

- [`DataGridProgressColumn.Variant`](/csharp/data-grid-progress-column)
- [`Progress.Variant`](/csharp/progress)
