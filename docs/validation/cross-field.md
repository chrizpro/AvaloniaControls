# Fields that depend on each other

Most rules judge a field alone. Some don't: a field that must equal another (a password and its
confirmation), a field required only in some situation (a company name when the account is a
business), or one that must be ordered against another (an end date after a start date). All three
are built in, and any other can be written as a function that reads the other fields.

| You want | Write |
| --- | --- |
| Equal to another field | `matches:Password` |
| Required when another field has a value | `requiredif:Phone` |
| Required when another field is a certain value | `requiredif:AccountType,Business` |
| After, before, at least or at most another field | `after:Start`, `before:End`, `gte:Min`, `lte:Max` |
| Anything else | `CustomRule.WithContext(...)` and `Validation.DependsOn` |

Every one of them **watches the fields it reads**, so a message that stops being true goes away, and
one that becomes true appears.

## A password and its confirmation

`matches` compares a field with another control, found by its `Name`:

```xml
<StackPanel Spacing="12">
    <kit:TextField IsPassword="True" x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
    <kit:TextField IsPassword="True" Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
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

A rule that names another field finds it, in this order, by `Name`, `Validation.Name` or label, without
regard to case: among the fields of the same `Form`, then any control in that form with that `Name`, then
the XAML name scope of the field, walking up through parent scopes. The control read does not need rules of its
own. If nothing is found, the rule passes rather than failing against nothing.

## Required only sometimes

`RequiredIfRule` makes a field required when another says so:

```xml
<kit:Dropdown x:Name="AccountType" Label="Account type" />
<kit:TextField Label="Company name"
               kit:Validation.Rule="requiredif:AccountType,Business" />
```

or as an element, which also accepts bound values:

```xml
<kit:TextField Label="Company name">
    <kit:Validation.Rules>
        <kit:RequiredIfRule Other="AccountType" OtherValue="Business" Message="Tell us the company name." />
    </kit:Validation.Rules>
</kit:TextField>
```

`OtherValue` is compared with the other field's value as text, without regard to case, so `Business`
matches an enum member of that name and `true` matches a ticked box. Leave it out and the field is
required whenever the other has any value. For a situation no value describes, set `Condition`:

```csharp
new RequiredIfRule { Condition = c => c.GetValue("Country")?.ToString() == "US" && !c.IsFilled("Province") }
```

When the other field changes, the dependent field is checked again. It shows a message only if it
already shows one or the form has been submitted; otherwise `IsValid` and `Validation.GetIsValid` just
stay correct, quietly.

## Ordered against another field

`CompareRule` compares a field with another. `Operator` is one of `Equal`, `NotEqual`, `Greater`,
`GreaterOrEqual`, `Less` and `LessOrEqual`, and describes *this* field: `Greater` means this field is greater
than the other.

```xml
<kit:DateTimeField x:Name="StartDate" Label="Start" />
<kit:DateTimeField Label="End" kit:Validation.Rule="required|after:StartDate" />
```

```csharp
Validation.AddRules(MaxPrice, new CompareRule { Other = "MinPrice", Operator = ComparisonOperator.GreaterOrEqual });
```

The message says what is wrong in the field's own words: *End must be after Start.* for dates and times,
*Max must be at least Min.* for numbers. It works with numbers, dates, times and text, and passes when
either field is empty, so whether they may be is the job of `required`. Two values that cannot be ordered, such as a date and
a number, pass instead of failing.

## A rule that reads other fields

For anything else, write the rule as a function of the whole context. `ValidationContext` can find and read
other fields by name:

```csharp
Validation.AddRules(Parts,
    CustomRule.WithContext(
        c => decimal.TryParse(c.Value?.ToString(), out var parts)
             && decimal.TryParse(c.GetValue("Total")?.ToString(), out var total)
             && parts == total,
        "{0} must add up to the total."));

Validation.SetDependsOn(Parts, "Total");   // check Parts again when Total changes
```

| Member | Use |
| --- | --- |
| `context.GetValue("Name")` | The other field's value, or null. |
| `context.IsFilled("Name")` | Whether it has been filled in. |
| `context.FindField("Name")` | The other control. |

`Validation.DependsOn` names the fields a function reads, separated by commas. The built-in rules need no
such help, since they already know which field they name.

### A group where at least one must be filled

```csharp
Validation.AddRules(Phone,
    CustomRule.WithContext(
        c => !ValidationRule.IsEmpty(c.Value) || c.IsFilled("Email"),
        "Give a phone number or an email."));
Validation.SetDependsOn(Phone, "Email");
```

`ValidationRule.IsEmpty` is public so your rule agrees with the built-in ones about what "filled in" means.

## Where the logic belongs

If you find yourself writing a rule that knows about three other fields, the rule probably belongs to
your model rather than the form. A view model that implements `INotifyDataErrorInfo` can check
everything together, and the controls show what it reports — see
[Messages and styling](/validation/messages#with-inotifydataerrorinfo).
