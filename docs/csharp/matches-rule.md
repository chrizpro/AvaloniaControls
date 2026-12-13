# MatchesRule Class

The value must equal another field's: a password and its confirmation.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [MatchesRule](/csharp/matches-rule)

```csharp
public sealed class MatchesRule : ValidationRule
```

## Constructors

| Name | Description |
| --- | --- |
| `MatchesRule()` | Initializes a new instance of the `MatchesRule` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `OtherProperty` | `StyledProperty<string?>` | Identifies the `Other` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Other` | `string?` | Gets or sets the name of the other field: its Name, Validation.Name or label, found in the same form or XAML name scope. |

## Methods

| Name | Description |
| --- | --- |
| `FindOther(Control)` | Finds the control this rule compares against, from the one being validated. |
| `GetDependencies(Control)` | Returns the other field, so this field is checked again when it changes. |

## Inherited members

From [ValidationRule](/csharp/validation-rule): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
