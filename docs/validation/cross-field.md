# Fields that depend on each other

Most rules judge a field alone. Two kinds don't: a field that must equal another — a password and
its confirmation — and a field whose rule reads another, like an end date that has to follow a
start date. The first is built in; the second takes a few lines.

## A password and its confirmation

`matches` compares a field with another control, found by its `Name`:

```xml
<StackPanel Spacing="12">
    <kit:PasswordField x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
    <kit:PasswordField Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
</StackPanel>
```

<Figure src="/snapshots/fig-validation-rules-light.png" dark="/snapshots/fig-validation-rules-dark.png" alt="The built-in rules failing, the last being a confirmation that does not match its password" caption="The last example: a confirmation that does not match." />

The message says what the field was compared with: *Confirm password does not match Password.* Set
`Message` on the rule to say it your way.

### It re-checks itself

Here is the part that is easy to get wrong in a hand-rolled version. The user types a password, types
a confirmation, then goes back and fixes a typo in the password. The confirmation was right a moment
ago and is wrong now — and the password field has no rule that mentions it, so it would never think
to say so.

A `matches` field therefore **watches the field it compares against**. When that field's value
changes, the confirmation re-checks — but only if it is already showing an error, or the form has
been submitted. A confirmation nobody has touched yet is left alone, for the same reason an empty
field you tab past isn't flagged.

### Finding the other control

`Other` is a `Name` looked up in the XAML name scope of the control being validated, walking up
through parent scopes — so it finds a control in the same user control or the same template. Both
fields have to be in the same scope; a name in a different window or template is not found, and then
the rule passes rather than failing against nothing.

## A field whose rule reads another

A date that has to follow another is not a "matches": it needs a comparison of your own. Use a
`CustomRule`, with the other control in the closure:

```csharp
Validation.AddRules(EndDate,
    new RequiredRule(),
    new CustomRule(
        value => value is DateTimeOffset end && StartDate.SelectedDate is { } start && end >= start,
        "{0} must be on or after the start date."));
```

A custom rule only knows about its own field, so tell it when the other one changes:

```csharp
StartDate.SelectedDateChanged += (_, _) =>
{
    if (EndDate.SelectedDate is not null)
        Validation.Validate(EndDate);
};
```

The guard matters: without it, choosing a start date would put "End date is required" under a field
the person has not reached yet.

## A group where at least one must be filled

Require "a phone number or an email" with a rule on one field that reads the other:

```csharp
Validation.AddRules(Phone,
    new CustomRule(
        value => !ValidationRule.IsEmpty(value) || !ValidationRule.IsEmpty(Email.Text),
        "Give a phone number or an email."));
```

and re-check the phone field when the email changes, as above. `ValidationRule.IsEmpty` is public so
your rule agrees with the built-in ones about what "filled in" means.

## Fields that switch each other on

When a field is only required in some situation — a company name when "I am buying for a company" is
ticked — put the situation in the rule instead of adding and removing rules:

```csharp
Validation.AddRules(CompanyName,
    new CustomRule(
        value => IsCompany.IsChecked != true || !ValidationRule.IsEmpty(value),
        "Tell us the company name."));
```

Rules stay put; their answer depends on the state. And untick the box, and call
`Validation.Reset(CompanyName)`, so a message about a field that no longer applies goes away.

## Where the logic belongs

If you find yourself writing a rule that knows about three other fields, the rule probably belongs to
your model rather than the form. A view model that implements `INotifyDataErrorInfo` can check
everything together, and the controls show what it reports — see
[Messages and styling](/validation/messages#with-inotifydataerrorinfo).
