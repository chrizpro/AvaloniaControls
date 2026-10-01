# Writing your own rules

The built-ins cover the common cases. For the rest there are two routes: a function, for a one-off,
and a class, for a rule you will use in several places or want to bind.

## A function

`CustomRule` takes a predicate and a message. The predicate gets the field's value and returns true
when it passes.

```csharp
Validation.AddRules(CouponField,
    new CustomRule(value => value is not string code || code.StartsWith("SAVE"), "{0} must start with SAVE."));
```

The same for an asynchronous check, which also gets a cancellation token:

```csharp
Validation.AddRules(CouponField,
    new CustomAsyncRule(async (value, token) => await coupons.ExistsAsync((string)value!, token), "{0} is not a valid code."));
```

Remember the convention the built-ins follow: **pass an empty value**, and leave "must be filled in"
to `required`. `ValidationRule.IsEmpty(value)` is public so that you agree with them:

```csharp
new CustomRule(value => ValidationRule.IsEmpty(value) || Luhn.IsValid((string)value!), "{0} is not a valid card number.")
```

## A class

Derive from `ValidationRule`, implement two members, and add properties for anything you want to
configure.

```csharp
using Avalonia;
using AvaloniaControls.Kit.Validation;

public sealed class PostcodeRule : ValidationRule
{
    public static readonly StyledProperty<string> CountryProperty =
        AvaloniaProperty.Register<PostcodeRule, string>(nameof(Country), "GB");

    public string Country
    {
        get => GetValue(CountryProperty);
        set => SetValue(CountryProperty, value);
    }

    protected override bool IsValid(ValidationContext context) =>
        IsEmpty(context.Value) || Postcodes.IsValid(Country, (string)context.Value!);

    protected override string DefaultMessage(ValidationContext context) =>
        $"{{0}} is not a valid {Country} postcode.";
}
```

`DefaultMessage` is what is shown when the rule's `Message` is not set. Keep `{0}` in it for the
field's name. Messages are passed through `string.Format`, so in an interpolated string write `{{0}}`
to produce it, as above, and double any other literal brace.

Use it like any other:

```xml
<kit:TextField Label="Postcode">
    <kit:Validation.Rules>
        <kit:RequiredRule />
        <local:PostcodeRule Country="{Binding Country}" />
    </kit:Validation.Rules>
</kit:TextField>
```

with `xmlns:local="clr-namespace:MyApp.Validation"` declared on the view.

A rule's properties are Avalonia properties, so they bind. They do not re-run the check when they
change — a rule is not a control. When `Country` changes, call `Validation.Validate(PostcodeField)`.

## A class for an asynchronous check

Derive from `AsyncValidationRule` instead, and implement `IsValidAsync`:

```csharp
public sealed class UsernameFreeRule(IAccounts accounts) : AsyncValidationRule
{
    protected override async Task<bool> IsValidAsync(ValidationContext context, CancellationToken cancellation) =>
        IsEmpty(context.Value) || !await accounts.IsTakenAsync((string)context.Value!, cancellation);

    protected override string DefaultMessage(ValidationContext context) => "{0} is taken.";
}
```

`Debounce` is inherited. A rule that needs a service is easiest to add from code, where the service
is at hand; one that takes only properties can be written in XAML.

## What a rule is given

`ValidationContext` has three members:

| Member | Is |
| --- | --- |
| `Value` | The field's current value — text, a selection, a number, a collection, whatever [that control is judged on](/validation/controls). |
| `Control` | The control being validated, for a rule that has to look at its surroundings. |
| `FieldName` | The name messages use. |

Convert `Value` defensively: it is whatever the property holds, and the same rule attached to a
different control may be handed something else. `ValidationRule` has a protected `Text(value)` helper
that turns anything into the string a person would see.

## Rules that look at other fields

A rule gets only its own field's value. To compare with another control, hold a reference to it in a
closure, or look it up from `context.Control` as `MatchesRule` does — and see
[Fields that depend on each other](/validation/cross-field) for telling the rule when the other one
changes.

## Sealed and extending

All of the built-in rules are sealed. To change one, derive from `ValidationRule` and copy what it does
— each is a few lines — or compose two with a `CustomRule`. They are small on purpose.

## Registering short names

The short form (`kit:Validation.Rule="required|email"`) knows only the built-ins. For your own rule,
use the element form, or add it in code. A rule you will use on many fields can be wrapped:

```csharp
public static class MyRules
{
    public static T Postcode<T>(this T field, string country = "GB") where T : Control
        => Validation.AddRules(field, new RequiredRule(), new PostcodeRule { Country = country });
}

// new TextField { Label = "Postcode" }.Postcode("IE")
```
