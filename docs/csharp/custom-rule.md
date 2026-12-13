# CustomRule Class

A rule written as a function, for the check nothing else covers.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [CustomRule](/csharp/custom-rule)

```csharp
public sealed class CustomRule : ValidationRule
```

## Constructors

| Name | Description |
| --- | --- |
| `CustomRule()` | Initializes a new instance of the `CustomRule` class. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ContextPredicate` | `Func<ValidationContext, bool>?` | Returns true when the value passes, given the whole context, so it can read other fields. |
| `Predicate` | `Func<object?, bool>?` | Returns true when the value passes. |

## Methods

| Name | Description |
| --- | --- |
| `WithContext(Func<ValidationContext, bool>, string)` | Creates a rule that can look at other fields. |


## Inherited members

From [ValidationRule](/csharp/validation-rule): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
