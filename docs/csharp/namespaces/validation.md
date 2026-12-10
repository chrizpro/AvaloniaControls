# AvaloniaControls.Kit.Validation Namespace

Contains the validation rules, the interaction modes, and the attached properties that apply them to controls.

## Classes

| Class | Description |
| --- | --- |
| [AsyncValidationRule](/csharp/async-validation-rule) |A rule that may need to wait: a server to say whether a name is taken, say. |
| [CompareRule](/csharp/compare-rule) |The value must stand in a relation to another field's: an end date after the start, a maximum no less than the minimum. |
| [CustomAsyncRule](/csharp/custom-async-rule) |An asynchronous rule written as a function: the "is this name taken" check. |
| [CustomRule](/csharp/custom-rule) |A rule written as a function, for the check nothing else covers. |
| [EmailRule](/csharp/email-rule) |Text must look like an email address: something, an @, a domain with a dot. |
| [MatchesRule](/csharp/matches-rule) |The value must equal another field's: a password and its confirmation. |
| [MaxLengthRule](/csharp/max-length-rule) |Text may be at most Length characters, or a collection hold at most that many items. |
| [MinLengthRule](/csharp/min-length-rule) |Text must be at least Length characters, or a collection hold at least that many items. |
| [PatternRule](/csharp/pattern-rule) |Text must match a regular expression, in full. |
| [RangeRule](/csharp/range-rule) |A number must lie between Minimum and Maximum, inclusive. |
| [RequiredIfRule](/csharp/required-if-rule) |The field must be filled in, but only when another field says so. |
| [RequiredRule](/csharp/required-rule) |The field must be filled in: text that is not blank, a selection, a checked box, at least one file. |
| [UrlRule](/csharp/url-rule) |Text must be an absolute http or https address. |
| [Validation](/csharp/validation) |Validation for any form control, as attached properties: rules, when they run, and where the message goes. |
| ValidationContext |What a rule is given to judge: the value, the control it came from, and the field's name for messages. |
| ValidationError |A message about one field, as a Form lists it. |
| [ValidationRule](/csharp/validation-rule) |One check on one field. |
| [ValidationRuleCollection](/csharp/validation-rule-collection) |The rules on one field, in the order they are checked. |

## Enums

| Enum | Description |
| --- | --- |
| [ComparisonOperator](/csharp/comparison-operator) |How a CompareRule compares a field with another. |
| ValidationMode |When a field checks itself. |
