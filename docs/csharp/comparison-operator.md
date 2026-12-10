# ComparisonOperator Enum

How a `CompareRule` compares a field with another.

**Namespace:** `AvaloniaControls.Kit.Validation`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [ComparisonOperator](/csharp/comparison-operator)

```csharp
public enum ComparisonOperator
```

## Examples

```csharp
using AvaloniaControls.Kit.Validation;

var rule = new CompareRule { Other = "Min", Operator = ComparisonOperator.GreaterOrEqual };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Equal` | 0 | Equal to the other field. |
| `NotEqual` | 1 | Different from the other field. |
| `Greater` | 2 | Greater than, or after, the other field. |
| `GreaterOrEqual` | 3 | Greater than or equal to, or not before, the other field. |
| `Less` | 4 | Less than, or before, the other field. |
| `LessOrEqual` | 5 | Less than or equal to, or not after, the other field. |

## Used by

- [`CompareRule.Operator`](/csharp/compare-rule)
