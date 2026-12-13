# RangeRule Class

A number must lie between Minimum and Maximum, inclusive.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [RangeRule](/csharp/range-rule)

```csharp
public sealed class RangeRule : ValidationRule
```

## Constructors

| Name | Description |
| --- | --- |
| `RangeRule()` | Initializes a new instance of the `RangeRule` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Maximum` | `double` | Gets or sets the largest value allowed. The default is `double.PositiveInfinity`. |
| `Minimum` | `double` | Gets or sets the smallest value allowed. The default is `double.NegativeInfinity`. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [ValidationRule](/csharp/validation-rule): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
