# CompareRule Class

The value must stand in a relation to another field's: an end date after the start, a maximum no less than the minimum.

**Namespace:** `AvaloniaControls.Kit.Validation`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [CompareRule](/csharp/compare-rule)

```csharp
public sealed class CompareRule : ValidationRule
```

## Remarks

Passes when either field is empty, so whether they may be is for RequiredRule to say. Works with numbers, dates, times and text. Two values that cannot be ordered pass.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;

var end = Validation.AddRules(
    new DateTimeField { Label = "End" },
    new CompareRule { Other = "Start", Operator = ComparisonOperator.Greater });
```

## Constructors

| Name | Description |
| --- | --- |
| `CompareRule()` | Initializes a new instance of the `CompareRule` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `OtherProperty` | `StyledProperty<string?>` | Identifies the `Other` property. |
| `OperatorProperty` | `StyledProperty<ComparisonOperator>` | Identifies the `Operator` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Operator` | `ComparisonOperator` | Gets or sets the relation this field must have to the other. `Greater` means this field is greater than the other. The default is `Greater`. |
| `Other` | `string?` | Gets or sets the name of the field to compare against. |

## Methods

| Name | Description |
| --- | --- |
| `GetDependencies(Control)` | Returns the other field this rule reads, so the field is checked again when it changes. |

## Inherited members

From [ValidationRule](/csharp/validation-rule): see the documentation for the members it declares.

## See also

- [Fields that depend on each other](/validation/cross-field)
-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
