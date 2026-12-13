# ValidationRuleCollection Class

The rules on one field, in the order they are checked. The first to fail supplies the message.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → … → [AvaloniaList](https://api-docs.avaloniaui.net/docs/T_Avalonia_Collections_AvaloniaList_1) → [ValidationRuleCollection](/csharp/validation-rule-collection)

```csharp
public sealed class ValidationRuleCollection : AvaloniaList<ValidationRule>
```

## Constructors

| Name | Description |
| --- | --- |
| `ValidationRuleCollection()` | Initializes a new instance of the `ValidationRuleCollection` class. |

## Methods

| Name | Description |
| --- | --- |
| `Parse(string?)` | Reads the short form used by Validation.Rule: rules separated by \|, arguments after a colon. |

## Inherited members

From [AvaloniaList](https://api-docs.avaloniaui.net/docs/T_Avalonia_Collections_AvaloniaList_1): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
