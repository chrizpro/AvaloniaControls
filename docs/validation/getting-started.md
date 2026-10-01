# Getting started

Four steps, each of which leaves you with something that works: one validated field, a field that
depends on another, a form, and a form that tells the user what to fix.

You need the library registered as described in [Getting started](/guide/getting-started), and the
single XAML namespace:

```xml
xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
```

Validation lives in the same namespace as the controls. In C#, add
`using AvaloniaControls.Kit.Validation;`.

## 1. One field

Put rules on a control with the `Rule` attached property. Rules are separated by `|`, and arguments
follow a colon.

```xml
<kit:TextField Label="Email" kit:Validation.Rule="required|email" />
```

That is the whole of it. Type `ada@`, press Tab, and the field shows *Enter a complete email
address.* in the same place it shows any error, with the same red outline. Fix it and the message
goes at once.

<Figure src="/snapshots/fig-validation-eager-light.png" dark="/snapshots/fig-validation-eager-dark.png" alt="One email field in four moments: typing, left with a mistake, being fixed, and fixed" caption="The four moments. Nothing is said while the address is still being typed." />

Two things happened without being asked for. The field's name came from its `Label`, so the message
says what it is about. And the field stayed quiet while you typed, because the default interaction
mode, `Eager`, waits until you leave the field. [Why that is the default](/validation/modes#why-eager-is-the-default).

## 2. A field that depends on another

A confirmation compares itself against another control by its `Name`.

```xml
<StackPanel Spacing="12">
    <kit:PasswordField x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
    <kit:PasswordField Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
</StackPanel>
```

Change the password after the confirmation was filled in and the confirmation re-checks itself,
even though the password field has no rule that mentions it. See
[Fields that depend on each other](/validation/cross-field).

## 3. A form

Wrap the fields in a `Form`. It finds them by themselves — there is nothing to register — and gives
you a `SubmitCommand` that only runs your command when every field passes.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="12">
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:PasswordField x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
        <kit:PasswordField Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
        <kit:Button Content="Create account" Command="{Binding $parent[kit:Form].SubmitCommand}" />
    </StackPanel>
</kit:Form>
```

Press the button with a field empty and nothing is submitted: every field checks itself, the first
one with a problem takes focus, and from then on fields re-check as they change.

`CreateAccountCommand` is your own command on your view model. It runs only when the form is valid,
so it never has to ask.

## 4. Tell the user what to fix

Add a `ValidationSummary` inside the form to list what is wrong, each entry a link to its field.
Add a `ValidationMessage` beside any control that has nowhere of its own to show a message — a
check box, say.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="12">
        <kit:ValidationSummary />

        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />

        <StackPanel Spacing="4">
            <kit:CheckBox x:Name="Terms" Content="I agree to the terms"
                          kit:Validation.Name="The terms" kit:Validation.Rule="required" />
            <kit:ValidationMessage For="{Binding #Terms}" />
        </StackPanel>

        <kit:Button Content="Create account" Command="{Binding $parent[kit:Form].SubmitCommand}" />
    </StackPanel>
</kit:Form>
```

<Figure src="/snapshots/fig-validation-form-light.png" dark="/snapshots/fig-validation-form-dark.png" alt="A form after a failed submit, with a summary of four problems above fields that each show their message" />

The summary appears after the first submit, not before: it should not greet someone who has not done
anything yet. `kit:Validation.Name` is there because a check box has no `Label` to name it by.

## What next

- Choose [when fields check themselves](/validation/modes) for your form.
- Read the [catalogue of rules](/validation/rules), or [write your own](/validation/custom-rules).
- See the whole thing as [a complete sign-up form](/validation/sign-up-form).
- Coming from the web? [Here are the names you know](/validation/veevalidate).
