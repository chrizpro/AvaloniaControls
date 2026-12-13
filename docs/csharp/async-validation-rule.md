# AsyncValidationRule Class

A rule that may need to wait: a server to say whether a name is taken, say.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [AsyncValidationRule](/csharp/async-validation-rule)
**Derived:** `CustomAsyncRule`

```csharp
public abstract class AsyncValidationRule : ValidationRule
```

## Remarks

Runs only once the field's other rules pass, and a newer value cancels a check still waiting on an older one.

## Constructors

| Name | Description |
| --- | --- |
| `AsyncValidationRule()` | Initializes a new instance of the `AsyncValidationRule` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DebounceProperty` | `StyledProperty<TimeSpan>` | Identifies the `Debounce` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Debounce` | `TimeSpan` | Gets or sets how long the value has to stop changing before the check runs, so typing a name does not send a request per letter. The default is `TimeSpan.FromMilliseconds(400`. |

## Methods

| Name | Description |
| --- | --- |
| `CheckAsync(ValidationContext, CancellationToken)` | Checks a value. |
| `protected abstract IsValidAsync(ValidationContext, CancellationToken)` | Whether the value passes. |

## Inherited members

From [ValidationRule](/csharp/validation-rule): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
