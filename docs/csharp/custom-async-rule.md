# CustomAsyncRule Class

An asynchronous rule written as a function: the "is this name taken" check.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [AsyncValidationRule](/csharp/async-validation-rule) → [CustomAsyncRule](/csharp/custom-async-rule)

```csharp
public sealed class CustomAsyncRule : AsyncValidationRule
```

## Constructors

| Name | Description |
| --- | --- |
| `CustomAsyncRule()` | Initializes a new instance of the `CustomAsyncRule` class. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Predicate` | `Func<object?, CancellationToken, Task<bool>>?` | Completes with true when the value passes. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [AsyncValidationRule](/csharp/async-validation-rule): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
