# Testing validation

Rules are plain objects, so most of the testing needs no window at all. The parts that do — when a
field decides to speak — are testable headlessly, and this repository's own tests are written that
way.

## Testing a rule

A rule is checked with a `ValidationContext`. For a rule that does not look at the control, any
control will do:

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Validation;
using Xunit;

public class PostcodeRuleTests
{
    private static string? Check(ValidationRule rule, object? value) =>
        rule.Check(new ValidationContext(value, new TextBox(), "Postcode"));

    [Fact]
    public void An_empty_postcode_passes_and_is_left_to_required() =>
        Assert.Null(Check(new PostcodeRule(), ""));

    [Theory]
    [InlineData("SW1A 1AA", true)]
    [InlineData("not a postcode", false)]
    public void A_postcode_is_checked_for_shape(string value, bool valid) =>
        Assert.Equal(valid, Check(new PostcodeRule(), value) is null);

    [Fact]
    public void The_message_names_the_field() =>
        Assert.Equal("Postcode is not a valid GB postcode.", Check(new PostcodeRule(), "x"));
}
```

`Check` returns `null` when the value passes and the message when it does not, with `{0}` already
filled in. That one method is the whole contract.

The same works for the built-ins, which is how this library tests them:

```csharp
Assert.Null(new EmailRule().Check(new ValidationContext("", new TextBox(), "Email")));            // empty passes
Assert.Equal("Email is required.", new RequiredRule().Check(new ValidationContext("", new TextBox(), "Email")));
```

## Testing the short form

```csharp
var rules = ValidationRuleCollection.Parse("required|min:8|range:16,130");
Assert.IsType<RequiredRule>(rules[0]);
Assert.Equal(8, ((MinLengthRule)rules[1]).Length);
Assert.Throws<FormatException>(() => ValidationRuleCollection.Parse("required|sometimes"));
```

## Testing a field

Whether a field speaks at the right moment needs a real control in a shown window. This repository
uses [Avalonia.Headless.XUnit](https://docs.avaloniaui.net/docs/concepts/headless/headless-xunit),
with a few lines of setup:

```csharp
[AvaloniaFact]
public void Eager_waits_for_the_field_to_be_left_then_follows_every_change()
{
    var email = new TextField { Label = "Email" };
    Validation.AddRules(email, new EmailRule());
    var other = new TextField();
    var window = new Window { Content = new StackPanel { Children = { email, other } } };
    window.Show();

    email.Text = "ada@";
    Assert.Null(Validation.GetError(email));            // typing: nothing yet

    email.Focus();
    other.Focus();                                       // leaving commits a text field
    Assert.NotNull(Validation.GetError(email));

    email.Text = "ada@example.com";
    Assert.Null(Validation.GetError(email));            // fixed: the message goes at once
}
```

Moving focus is how a text field commits, so `Focus()` on the field and then on something else is the
test's "tab away". A **choice** needs no such step — set `SelectedItem` or `IsChecked` and it has
been committed.

## Testing a form

```csharp
var form = new Form { Content = new StackPanel { Children = { name, email } } };
window.Content = form;
window.Show();

Assert.False(await form.SubmitAsync());
Assert.Equal(["Name", "Email"], form.Errors.Select(e => e.Field));
Assert.True(name.IsFocused);                 // the first problem takes focus

name.Text = "Ada";
Assert.Single(form.Errors);                  // after a submit, fixes show at once
```

`SubmitAsync()` returns whether the form was submitted, so a test does not have to go through a
button.

## Testing your XAML

The documentation's own examples are compiled into this repository's test project and exercised:
`AvaloniaControls.Kit.Tests/RecipeSamples/ValidationSampleView.axaml` is the sign-up form shown on
[A sign-up form](/validation/sign-up-form), and `ValidationTests` loads it, types into it and
presses Submit. If the sample stopped building, or stopped behaving as the page says, the suite
would fail.

That is worth copying: put your form's XAML in a view, instantiate the view in a headless test, and
drive it by its `Name`s.

## Things worth testing

| Behaviour | Why |
| --- | --- |
| An empty value passes every rule except `required` | The convention your own rules should keep. |
| The first failing rule's message is the one shown | Rule order is part of the form's behaviour. |
| A confirmation re-checks when the field it matches changes | The case most hand-written versions miss. |
| A bound `ErrorText` that is empty does not hide the rules | The mistake that is invisible until a server error is cleared. |
| An asynchronous rule is asked once and its answer is not applied to a newer value | Stale results overwriting current ones. |
