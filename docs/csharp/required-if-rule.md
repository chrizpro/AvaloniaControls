# RequiredIfRule Class

The field must be filled in, but only when another field says so: a company name when the account is a business, a reason when "Other" is chosen.

**Namespace:** `AvaloniaControls.Kit.Validation`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [RequiredIfRule](/csharp/required-if-rule)

```csharp
public sealed class RequiredIfRule : ValidationRule
```

## Remarks

Set Other and OtherValue for the common case, or Condition for any other. With only Other, the field is required once that field has a value.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;

var company = Validation.AddRules(
    new TextField { Label = "Company name" },
    new RequiredIfRule { Other = "AccountType", OtherValue = "Business" });
```

## Constructors

| Name | Description |
| --- | --- |
| `RequiredIfRule()` | Initializes a new instance of the `RequiredIfRule` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `OtherProperty` | `StyledProperty<string?>` | Identifies the `Other` property. |
| `OtherValueProperty` | `StyledProperty<object?>` | Identifies the `OtherValue` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Condition` | `Func<ValidationContext, bool>?` | Gets or sets a function that decides whether the field is required, instead of Other and OtherValue. |
| `Other` | `string?` | Gets or sets the name of the field this one depends on. |
| `OtherValue` | `object?` | Gets or sets the value of Other that makes this field required. Text is compared without regard to case. Unset, any value in Other does. |

## Methods

| Name | Description |
| --- | --- |
| `GetDependencies(Control)` | Returns the other field this rule reads, so the field is checked again when it changes. |

## Inherited members

From [ValidationRule](/csharp/validation-rule): see the documentation for the members it declares.

## See also

- [Fields that depend on each other](/validation/cross-field)
-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
