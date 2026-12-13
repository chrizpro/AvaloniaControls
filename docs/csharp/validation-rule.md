# ValidationRule Class

One check on one field. A rule passes values it has nothing to say about — MinLengthRule passes an empty field — so that whether a field may be empty is RequiredRule's decision alone.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule)
**Derived:** `AsyncValidationRule`, `RequiredRule`, `MinLengthRule`, `MaxLengthRule`, `PatternRule`, `EmailRule`, `UrlRule`, `RangeRule`, `MatchesRule`, `CustomRule`

```csharp
public abstract class ValidationRule : AvaloniaObject
```

## Remarks

Rules are AvaloniaObjects so that Message and their settings can be bound, for a translated message or a limit that comes from the view model.

## Constructors

| Name | Description |
| --- | --- |
| `ValidationRule()` | Initializes a new instance of the `ValidationRule` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Message` | `string?` | Gets or sets the message shown when the rule fails. |

## Methods

| Name | Description |
| --- | --- |
| `Check(ValidationContext)` | Checks a value. |
| `protected abstract DefaultMessage(ValidationContext)` | The wording used when Message is not set. |
| `GetDependencies(Control)` | The other fields this rule's answer depends on. When one changes, the field is checked again. |
| `IsEmpty(object?)` | Whether a value counts as not filled in: null, blank text, unchecked, NaN or an empty collection. |
| `protected abstract IsValid(ValidationContext)` | Whether the value passes. |
| `protected static Text(object?)` | The value as text, for rules about text. |

## Inherited members

From [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
