# SparklineKind Enum

How a compact trend is drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [SparklineKind](/csharp/sparkline-kind)

```csharp
public enum SparklineKind
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sparkline { Kind = SparklineKind.Line };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Line` | 0 | A connected trend line. |
| `Area` | 1 | A trend line with the area beneath it filled. |
| `Bar` | 2 | One narrow column for each value. |

## Used by

- [`Sparkline.Kind`](/csharp/sparkline)
