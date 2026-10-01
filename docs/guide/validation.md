# Validation

Rules you attach to any form control, a choice of when they run, and a `Form` that checks them all
before it submits. It is deliberately small — no schema language, no plugin system — but it covers
what most forms need: required fields, lengths, formats, ranges, a password and its confirmation, a
check that has to ask a server, and a summary of what is wrong.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="14">
        <kit:ValidationSummary />
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:PasswordField x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
        <kit:PasswordField Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
        <kit:CheckBox x:Name="Terms" Content="I agree to the terms" kit:Validation.Rule="required" />
        <kit:ValidationMessage For="{Binding #Terms}" />
        <kit:Button Content="Create account" Command="{Binding $parent[kit:Form].SubmitCommand}" />
    </StackPanel>
</kit:Form>
```

<Example
  example="validation-form"
  poster="/snapshots/fig-validation-form-light.png"
  posterDark="/snapshots/fig-validation-form-dark.png"
  :height="760"
  caption="The form after pressing Create account half-filled. Try ada as a username: the check waits on a pretend server." />

Nothing here replaces Avalonia's own validation. Errors from a view model that implements
`INotifyDataErrorInfo`, or a binding that throws, still reach the control the usual way. This is for
the rules that belong to the form rather than the model: that a field was left empty, that a
confirmation does not match, that an email is not shaped like one.

## Rules

A rule is attached to the control and judges the value that control is for:

| Control | Value judged |
| --- | --- |
| `TextField`, `TextArea`, `PasswordField`, `SearchBar`, `PinField` | `Text` |
| `NumericField` | `Value` |
| `Dropdown`, `SegmentedControl`, any `ListBox` or `ComboBox` | `SelectedItem` |
| `CheckBox`, `Switch`, `Chip`, any toggle | `IsChecked` |
| `Slider`, `Stepper`, `Dial`, any `RangeBase` | `Value` |
| `Rating` | `Value` |
| `DateField`, `TimeField`, `ColorField` | `SelectedDate`, `SelectedTime`, `Color` |
| `FileUpload` | the list of files |
| `PickList` | the chosen items |

For anything else, name the property with `kit:Validation.ValueProperty`.

| Rule | Short form | Passes when |
| --- | --- | --- |
| `RequiredRule` | `required` | Text is not blank, something is selected, the box is checked, a list is not empty. |
| `MinLengthRule` | `min:8` | Text has at least that many characters, or a list that many items. |
| `MaxLengthRule` | `max:40` | Text has at most that many characters, or a list that many items. |
| `PatternRule` | `pattern:\d{5}` | Text matches the expression in full. |
| `EmailRule` | `email` | Text is shaped like an address: something, `@`, a domain with a dot. |
| `UrlRule` | `url` | Text is an absolute `http` or `https` address. |
| `RangeRule` | `range:16,130` | A number lies within the bounds. Either bound can be left out: `range:16,`. |
| `MatchesRule` | `matches:Password` | The value equals the value of the control with that `Name`. |
| `CustomRule` | — | A function you supply returns true. |
| `CustomAsyncRule` | — | An asynchronous function you supply completes with true. |

Every rule except `RequiredRule` **passes an empty value**. A postcode field with only a pattern on
it may be left blank; add `required` when it may not. That keeps "must be filled in" one decision in
one place instead of a side effect of every other rule.

Rules run in order and the first to fail supplies the message, so put `required` first.

### Two ways to write them

The short form is quick for the common rules:

```xml
<kit:TextField Label="Postcode" kit:Validation.Rule="required|pattern:\d{5}" />
```

Elements are for anything with a binding or a message of your own — including a translated one:

```xml
<kit:TextField Label="Email">
    <kit:Validation.Rules>
        <kit:RequiredRule Message="{Binding Strings.EmailRequired}" />
        <kit:EmailRule Message="That is not an email address." />
    </kit:Validation.Rules>
</kit:TextField>
```

A pattern containing `|` cannot be written in the short form, because `|` separates rules. Use a
`PatternRule` element for it.

## Messages

`{0}` in a message is the field's name. The name is `kit:Validation.Name` if it is set, otherwise
the control's `Label`, otherwise its `Name`, otherwise "This field". So most fields need nothing:
a `TextField` labelled Email says "Email is required."

A failed rule's message goes where the control already shows errors:

- **Controls with `ErrorText`** — the text field family, `Dropdown`, `Slider`, `DateField`,
  `TimeField`, `ColorField` — show it there, in their usual error appearance. It is set *beneath*
  any value you set yourself, so a message you assign — "that address is already registered", from
  the server — wins until you clear it.
- **Everything else** gets the `invalid` class, and `CheckBox`, `Switch`, `Stepper`, `PinField` and
  `FileUpload` draw an error outline from it. Pair one with a `ValidationMessage` to put the words
  under it.
- **Every field** exposes `kit:Validation.Error`, `IsTouched`, `IsDirty` and `IsValidating` as
  attached properties, for styles and bindings of your own.

<Figure src="/snapshots/fig-validation-controls-light.png" dark="/snapshots/fig-validation-controls-dark.png" alt="A dropdown, numeric field, date field, check box, PIN field and stepper, each showing a validation error in its own way" />

```xml
<Style Selector="kit|Chip.invalid">
    <Setter Property="BorderBrush" Value="{DynamicResource KitBrushDanger}" />
</Style>
```

## When fields check themselves

`kit:Validation.Mode` is inherited, so set it once on the form. The four modes are VeeValidate's,
which most people who have built a web form will recognise.

| Mode | Behaviour |
| --- | --- |
| `Eager` | Quiet while the first value is typed. Checked when it is committed — the field is left, or a choice is made. From then on, re-checked on every change until it is right. **The default.** |
| `Aggressive` | Checked on every change, from the first keystroke. |
| `Lazy` | Checked only when a value is committed. |
| `Passive` | Checked only when the form is submitted, or `Validate` is called. |

<Example
  example="validation-modes"
  poster="/snapshots/fig-validation-eager-light.png"
  posterDark="/snapshots/fig-validation-eager-dark.png"
  :height="560"
  caption="The figure is one email field through Eager's life. In the live example, switch modes and type." />

Eager is the default because the alternatives each fail someone. Aggressive tells a person their
email is wrong while they are still typing it. Lazy leaves an error on screen after it has been
fixed, until the field is left again. Eager stays quiet until there is something to say, and then
stops saying it the moment it stops being true.

Two details make it feel right rather than merely correct:

- **Tabbing through an empty field is not an error.** A field that was never changed is not checked
  when it loses focus; it waits for the submit. Otherwise every field you pass on the way to the one
  you meant shouts "required".
- **A choice is committed as it is made.** Picking from a dropdown or ticking a box is the
  equivalent of leaving a text field, so those are checked straight away.

After a submit has been attempted, every field re-checks as it changes, whatever its mode — the
form has already said what is wrong, and should say when it is fixed.

## Forms

A field joins the `Form` it sits inside by having rules; there is nothing to register.

- `SubmitCommand` checks every field, waits for asynchronous rules, and then either raises
  `Submitted` and runs `Command`, or raises `SubmitFailed` and moves focus to the first field with
  a problem. Bind your submit button to it.
- `Errors` lists what is wrong, in the order the fields appear. `HasErrors`, `ErrorCount`,
  `HasSubmitted`, `IsDirty` and `IsSubmitting` are there to bind to — `IsSubmitting` to a button's
  `IsLoading`, `IsDirty` to a "discard changes?" prompt.
- `ResetCommand` and `Reset()` clear every message and forget what was touched.

`ValidationSummary` lists the errors at the top of the form, each one a link to its field. It
appears after the first submit, so it does not greet someone who has not done anything yet; set
`ShowBeforeSubmit` to show it live.

## A password and its confirmation

`MatchesRule` compares against another control by its `Name`. The confirmation is re-checked when
the password changes — otherwise fixing the password would leave "does not match" on the
confirmation — even though the password field never refers to it.

## Rules that ask a server

```csharp
Validation.AddRules(UsernameField,
    new CustomAsyncRule(async (value, cancellation) =>
        !await accounts.IsTakenAsync((string?)value, cancellation),
        "{0} is taken."));
```

An asynchronous rule runs only after the field's other rules pass, waits for the value to stop
changing (`Debounce`, 400 ms by default) so typing a name does not send a request per letter, and is
cancelled when a newer value arrives. While it waits, `kit:Validation.IsValidating` is true — bind a
helper text or a progress ring to it. `SubmitCommand` waits for it to finish.

## Rules of your own

For a one-off check, `CustomRule` takes a function:

```csharp
Validation.AddRules(EndDate,
    new CustomRule(value => value is DateTimeOffset end && end > StartDate.SelectedDate, "{0} must be after the start date."));
```

For a rule you will reuse, derive from `ValidationRule`:

```csharp
public sealed class IbanRule : ValidationRule
{
    protected override bool IsValid(ValidationContext context) =>
        IsEmpty(context.Value) || Iban.IsValid((string)context.Value!);

    protected override string DefaultMessage(ValidationContext context) => "{0} is not a valid IBAN.";
}
```

Rules are `AvaloniaObject`s, so properties you register on them can be bound in XAML like the
built-in ones'.

## From code

```csharp
var email = Validation.AddRules(new TextField { Label = "Email" }, new RequiredRule(), new EmailRule());
Validation.SetMode(form, ValidationMode.Lazy);

bool ok = Validation.Validate(email);           // one field, now
bool all = await form.ValidateAsync();          // every field, waiting for async rules
```

## Not in this version

Validating a whole object model in one place — a schema you write once and apply to a form. Rules
live on controls. When the rules belong to the model, implement `INotifyDataErrorInfo` on it and
let Avalonia's binding validation carry them; bind the field's `ErrorText` to the result if you want
it in the kit's error slot.

## API

### Validation (attached properties and methods)

<Api :rows="[
  { name: 'Rules', type: 'ValidationRuleCollection', summary: 'The field rules, in order. Created on first use.' },
  { name: 'Rule', type: 'string?', default: 'null', summary: 'The same rules in short form: required|email|min:8.' },
  { name: 'Mode', type: 'ValidationMode', default: 'Eager', summary: 'When fields check themselves. Inherited, so set it on the form.' },
  { name: 'Name', type: 'string?', default: 'null', summary: 'The field name in messages. Falls back to Label, then Name.' },
  { name: 'ValueProperty', type: 'AvaloniaProperty?', default: 'null', summary: 'Which property to judge, for a control the default does not know.' },
  { name: 'Error', type: 'string?', summary: 'The current message, or null. Read-only in practice.' },
  { name: 'IsTouched / IsDirty / IsValidating', type: 'bool', summary: 'Left after focus; value changed; an async rule is waiting.' },
  { name: 'AddRules(control, rules)', type: 'T', summary: 'Adds rules from code and returns the control.' },
  { name: 'Validate(control) / ValidateAsync(control)', type: 'bool / Task<bool>', summary: 'Checks one field now, whatever its mode.' },
  { name: 'Reset(control)', type: 'void', summary: 'Clears its message and touched and dirty state.' },
]" />

### Form

<Api :rows="[
  { name: 'SubmitCommand', type: 'ICommand', summary: 'Checks everything; runs Command only when every field passes.' },
  { name: 'ResetCommand', type: 'ICommand', summary: 'Clears every message and forgets what was touched.' },
  { name: 'Command / CommandParameter', type: 'ICommand? / object?', default: 'null', summary: 'Run when a submit passes.' },
  { name: 'FocusFirstInvalid', type: 'bool', default: 'true', summary: 'Moves focus to the first problem when a submit fails.' },
  { name: 'Errors', type: 'ObservableCollection<ValidationError>', summary: 'Field, Message and Control for each problem, in field order.' },
  { name: 'HasErrors / ErrorCount', type: 'bool / int', summary: 'Whether, and how many, fields show a message.' },
  { name: 'HasSubmitted / IsSubmitting / IsDirty', type: 'bool', summary: 'A submit was attempted; one is waiting on async rules; a value changed.' },
  { name: 'Fields', type: 'IReadOnlyList<Control>', summary: 'The fields in this form, in order.' },
  { name: 'SubmitAsync() / ValidateAsync() / Validate() / Reset()', type: '—', summary: 'The same operations from code.' },
  { name: 'Submitted / SubmitFailed', type: 'event', summary: 'After a submit that passed, or that found problems.' },
]" />

### ValidationSummary and ValidationMessage

<Api :rows="[
  { name: 'ValidationSummary.Form', type: 'Form?', default: 'the enclosing form', summary: 'The form to summarise.' },
  { name: 'ValidationSummary.ShowBeforeSubmit', type: 'bool', default: 'false', summary: 'Shows problems live rather than after the first submit.' },
  { name: 'ValidationMessage.For', type: 'Control?', default: 'null', summary: 'The field whose message to show. In XAML, {Binding #Terms}.' },
]" />
