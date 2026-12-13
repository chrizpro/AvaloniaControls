# Supporting types

**Namespace:** `AvaloniaControls.Kit.Validation`

The small types the rest of the API passes around.

## ValidationContext

**Declaration:** `public sealed record ValidationContext(object? Value, Control Control, string FieldName)`

What a rule is given to judge.

<Api :rows="[
  { name: 'Value', type: 'object?', summary: 'The field current value: whatever the property it is judged on holds.' },
  { name: 'Control', type: 'Control', summary: 'The control being validated, for a rule that has to look at its surroundings.' },
  { name: 'FieldName', type: 'string', summary: 'The name messages use for the field.' },
]" />

<Api kind="methods" :rows="[
  { name: 'GetValue(string name)', type: 'object?', summary: 'The value of another field, found by Name, Validation.Name or label. Null when there is none.' },
  { name: 'IsFilled(string name)', type: 'bool', summary: 'Whether another field has been filled in.' },
  { name: 'FindField(string name)', type: 'Control?', summary: 'The other control.' },
]" />

Construct one yourself to test a rule: [Testing validation](/validation/testing).

## ValidationError

**Declaration:** `public sealed record ValidationError(string Field, string Message, Control Control)`

One problem, as `Form.Errors` lists it.

<Api :rows="[
  { name: 'Field', type: 'string', summary: 'The field name.' },
  { name: 'Message', type: 'string', summary: 'What is wrong.' },
  { name: 'Control', type: 'Control', summary: 'The control, to focus or scroll to.' },
]" />

## ValidationMode

**Declaration:** `public enum ValidationMode`

When a field checks itself. [Interaction modes](/validation/modes) explains the behavior of each.

| Value | Meaning |
| --- | --- |
| `Eager` | Quiet until the first value is committed; then on every change until valid. The default. |
| `Aggressive` | On every change, from the first. |
| `Lazy` | Only when a value is committed. |
| `Passive` | Only when asked: on submit, or by `Validate`. |

## ComparisonOperator

**Declaration:** `public enum ComparisonOperator`

How a `CompareRule` relates a field to another. It describes *this* field.

| Value | This field must be |
| --- | --- |
| `Equal` | equal to the other |
| `NotEqual` | different from the other |
| `Greater` | greater than, or after, the other |
| `GreaterOrEqual` | at least, or not before, the other |
| `Less` | less than, or before, the other |
| `LessOrEqual` | at most, or not after, the other |

## ValidationRuleCollection

See [Rule classes](/validation/api/rules#validationrulecollection).

## Events and commands used by the API

| Type | Used for |
| --- | --- |
| `EventHandler` | `Form.Submitted`. |
| `EventHandler<IReadOnlyList<ValidationError>>` | `Form.SubmitFailed`. |
| `ICommand` | `Form.SubmitCommand`, `Form.ResetCommand`, `Form.Command`. |
| `CancellationToken` | Passed to every asynchronous rule. |

## Style classes and pseudo-classes

| Name | On | Meaning |
| --- | --- | --- |
| `invalid` (class) | any field | The field is showing a message. |
| `:has-errors` | `Form` | Any field is showing a message. |
| `:submitted` | `Form` | A submit has been attempted since the last reset. |
| `:validating` | `Form` | A submit is waiting on asynchronous rules. |
| `:shown` | `ValidationSummary`, `ValidationMessage` | There is something to show. |

`invalid` is a class rather than a pseudo-class because it is set by the validation system on
controls that have no knowledge of it, and is selected like any other class:

```xml
<Style Selector="kit|Chip.invalid">…</Style>
```

## Not public

The per-field object that watches focus, value changes and the rules is internal. It is why
`IsTouched`, `IsDirty` and `IsValidating` stay accurate, but nothing about it is part of the API.
