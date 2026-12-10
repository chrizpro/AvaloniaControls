# Rule classes

**Namespace:** `AvaloniaControls.Kit.Validation`

The base classes, every built-in rule, and the collection that parses the short form.

## ValidationRule

**Declaration:** `public abstract class ValidationRule : AvaloniaObject`

The base of every rule. A rule is an Avalonia object, so its properties bind and can be set from
XAML.

<Api :rows="[
  { name: 'Message', type: 'string?', default: 'null', summary: 'Shown when the rule fails. {0} is the field name. When null, the rule uses its own wording. Bindable.' },
]" />

<Api kind="methods" :rows="[
  { name: 'Check(ValidationContext)', type: 'string?', summary: 'Null when the value passes; otherwise the message, with {0} already replaced by the field name.' },
  { name: 'GetDependencies(Control) (virtual)', type: 'IEnumerable<Control>', summary: 'The other fields the rule reads. When one changes, the field is checked again. Override it in a rule that names another field.' },
  { name: 'IsEmpty(object?) (static)', type: 'bool', summary: 'Whether a value counts as not filled in: null, blank text, false, NaN, or an empty collection.' },
  { name: 'IsValid(ValidationContext) (protected abstract)', type: 'bool', summary: 'The check itself. Implement this. Pass an empty value unless you are RequiredRule.' },
  { name: 'DefaultMessage(ValidationContext) (protected abstract)', type: 'string', summary: 'The wording used when Message is not set. Keep {0} for the field name.' },
  { name: 'Text(object?) (protected static)', type: 'string', summary: 'The value as the text a person would see; empty for null.' },
]" />

## AsyncValidationRule

**Declaration:** `public abstract class AsyncValidationRule : ValidationRule`

A rule that may need to wait. It runs only once every other rule on the field has passed, and a newer
value cancels a check still waiting on an older one.

<Api :rows="[
  { name: 'Debounce', type: 'TimeSpan', default: '400 ms', summary: 'How long the value must be still before the check runs. TimeSpan.Zero runs at once. Not applied when Validate or ValidateAsync is called.' },
]" />

<Api kind="methods" :rows="[
  { name: 'CheckAsync(ValidationContext, CancellationToken)', type: 'Task<string?>', summary: 'Null when the value passes; otherwise the message.' },
  { name: 'IsValidAsync(ValidationContext, CancellationToken) (protected abstract)', type: 'Task<bool>', summary: 'The check. Implement this and pass the token to whatever you await.' },
]" />

`IsValid` is sealed to return true on an asynchronous rule: its work is in `IsValidAsync`.

## The built-in rules

All are `sealed`, derive from `ValidationRule`, and pass an empty value except `RequiredRule`.

<Api :rows="[
  { name: 'RequiredRule', type: '—', summary: 'No properties. Fails on an empty value. Default message: {0} is required. (or {0} must be checked. for a boolean).' },
  { name: 'MinLengthRule.Length', type: 'int', default: '0', summary: 'The fewest characters in text, or items in a collection. Short form min:N.' },
  { name: 'MaxLengthRule.Length', type: 'int', default: '0', summary: 'The most characters in text, or items in a collection. Short form max:N.' },
  { name: 'PatternRule.Pattern', type: 'string?', default: 'null', summary: 'A regular expression the whole text must match. Anchored for you. Evaluated with a one-second timeout. Short form pattern:EXPR.' },
  { name: 'EmailRule', type: '—', summary: 'No properties. Text shaped like something@domain.tld, after trimming. Deliberately loose.' },
  { name: 'UrlRule', type: '—', summary: 'No properties. An absolute http or https address, after trimming.' },
  { name: 'RangeRule.Minimum', type: 'double', default: '-Infinity', summary: 'The smallest value allowed, inclusive. Numbers, and text that parses as one, are accepted. Short form range:MIN,MAX; either may be left out.' },
  { name: 'RangeRule.Maximum', type: 'double', default: '+Infinity', summary: 'The largest value allowed, inclusive.' },
  { name: 'MatchesRule.Other', type: 'string?', default: 'null', summary: 'The Name of the control to compare against, looked up in the XAML name scope and its parents. Passes when the other control is not found. Short form matches:NAME.' },
  { name: 'MatchesRule.FindOther(Control)', type: 'Control?', summary: 'Resolves Other from the given control. What the rule and the field use to watch the other side.' },
  { name: 'RequiredIfRule.Other', type: 'string?', default: 'null', summary: 'The name of the field this one depends on. Short form requiredif:NAME,VALUE.' },
  { name: 'RequiredIfRule.OtherValue', type: 'object?', default: 'null', summary: 'The value of Other that makes this field required, compared as text without regard to case. Unset: any value in Other does.' },
  { name: 'RequiredIfRule.Condition', type: 'Func<ValidationContext, bool>?', default: 'null', summary: 'Decides whether the field is required, instead of Other and OtherValue.' },
  { name: 'CompareRule.Other', type: 'string?', default: 'null', summary: 'The name of the field to compare against. Short forms after:, before:, gt:, gte:, lt:, lte:.' },
  { name: 'CompareRule.Operator', type: 'ComparisonOperator', default: 'Greater', summary: 'The relation this field must have to the other. Passes when either is empty or the two cannot be ordered.' },
  { name: 'CustomRule.Predicate', type: 'Func<object?, bool>?', default: 'null', summary: 'Returns true when the value passes. A null predicate passes. The constructor CustomRule(predicate, message) sets this and Message.' },
  { name: 'CustomRule.ContextPredicate', type: 'Func<ValidationContext, bool>?', default: 'null', summary: 'Returns true when the value passes, given the whole context, so it can read other fields. Used instead of Predicate when set. CustomRule.WithContext(predicate, message) creates one.' },
  { name: 'CustomAsyncRule.Predicate', type: 'Func<object?, CancellationToken, Task<bool>>?', default: 'null', summary: 'As CustomRule, asynchronously. The constructor sets this and Message. Derives from AsyncValidationRule.' },
]" />

## ValidationRuleCollection

**Declaration:** `public sealed class ValidationRuleCollection : AvaloniaList<ValidationRule>`

The rules on one field. Because it is an `AvaloniaList`, it works as XAML content:
`<kit:Validation.Rules><kit:RequiredRule /></kit:Validation.Rules>`.

<Api kind="methods" :rows="[
  { name: 'Parse(string?) (static)', type: 'IReadOnlyList<ValidationRule>', summary: 'Reads the short form into rules. Rules are separated by |, arguments follow a colon. Throws FormatException for an unknown rule name, naming the rule and the whole text.' },
]" />

### Short-form names

| Rule | Names |
| --- | --- |
| `RequiredRule` | `required` |
| `EmailRule` | `email` |
| `UrlRule` | `url` |
| `MinLengthRule` | `min`, `minlength` |
| `MaxLengthRule` | `max`, `maxlength` |
| `PatternRule` | `pattern`, `regex` |
| `MatchesRule` | `matches`, `confirmed` |
| `RangeRule` | `range`, `between` |
| `RequiredIfRule` | `requiredif`, `required_if` (argument: `Other,Value`) |
| `CompareRule` | `gt`/`after`, `gte`, `lt`/`before`, `lte` (argument: `Other`) |

Names are case-insensitive. `CustomRule` and `CustomAsyncRule` have no short form: they need a function.

## Writing your own

[Writing your own rules](/validation/custom-rules) shows a reusable rule class and an asynchronous
one.

## See also

- [Rules](/validation/rules) — the catalog, with each rule failing.
- [Testing validation](/validation/testing) — checking rules without a window.
