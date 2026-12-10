# A sign-up form

The whole thing: every kind of rule, the summary, a check box with its message, a field that checks
live, and a server rejection coming back after submit. The form's structure — its rules, modes,
summary, check box message and the binding to `IsValidating` — is compiled into this repository's
test project as `ValidationSampleView` and driven by the test suite; the bindings to a view model
are added here.

<Example
  example="validation-form"
  poster="/snapshots/fig-validation-form-light.png"
  posterDark="/snapshots/fig-validation-form-dark.png"
  :height="760"
  caption="Press Create account with nothing filled in, then fix fields one by one. The live form has a username too: try ada, and wait." />

## The view

```xml
<kit:Form x:Name="SignUp" Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="12">
        <kit:ValidationSummary />

        <kit:TextField x:Name="Email" Label="Email"
                       Text="{Binding Email}"
                       ErrorText="{Binding EmailError}">
            <kit:Validation.Rules>
                <kit:RequiredRule />
                <kit:EmailRule Message="That is not an email address." />
            </kit:Validation.Rules>
        </kit:TextField>
        <TextBlock Text="Checking…" IsVisible="{Binding #Email.(kit:Validation.IsValidating)}" />

        <kit:TextField IsPassword="True" x:Name="Password" Label="Password" Text="{Binding Password}"
                           kit:Validation.Rule="required|min:12" />
        <kit:TextField IsPassword="True" Label="Confirm password" Text="{Binding PasswordAgain}"
                           kit:Validation.Rule="required|matches:Password" />

        <kit:TextField Label="ZIP code" Text="{Binding ZipCode}"
                       kit:Validation.Rule="pattern:\d{5}"
                       kit:Validation.Mode="Aggressive" />

        <StackPanel Spacing="4">
            <kit:CheckBox x:Name="Terms" Content="I agree to the terms" IsChecked="{Binding AcceptedTerms}"
                          kit:Validation.Rule="required" kit:Validation.Name="The terms" />
            <kit:ValidationMessage For="{Binding #Terms}" />
        </StackPanel>

        <kit:Button Content="Create account"
                    Command="{Binding #SignUp.SubmitCommand}"
                    IsLoading="{Binding #SignUp.IsSubmitting}" />
    </StackPanel>
</kit:Form>
```

Read it field by field:

- **Email** has its rules as elements because one has a message of its own. `ErrorText` is bound too,
  for the server's answer; while it is empty, the rules show through.
- **The "Checking…" line** shows only while an asynchronous rule on Email is waiting — a binding to
  an attached property, as any other.
- **Password** and its confirmation use the short form. The confirmation names the password's `Name`,
  and re-checks when the password changes.
- **ZIP code** is optional (no `required`), but when something is typed it must be five digits, and
  it is checked on every keystroke because a format is being typed live.
- **The check box** has no `Label`, so it names itself with `Validation.Name`, and its message goes
  in a `ValidationMessage` beneath it.
- **The button** runs `SubmitCommand`, shows busy while a submit waits on asynchronous rules, and
  never reaches your command unless the form is valid.

## The view model

```csharp
public sealed partial class SignUpViewModel : ObservableObject
{
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string? _emailError;
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _passwordAgain = "";
    [ObservableProperty] private string _zipCode = "";
    [ObservableProperty] private bool _acceptedTerms;

    // The server's answer is not a rule; it goes back onto the field.
    [RelayCommand]
    private async Task CreateAccountAsync()
    {
        var result = await accounts.CreateAsync(Email, Password, ZipCode);

        if (result.EmailAlreadyRegistered)
            EmailError = "That address is already registered.";
    }

    // Edit the field and the server's message is no longer about what is there.
    partial void OnEmailChanged(string value) => EmailError = null;
}
```

`CreateAccountCommand` is only ever executed with a valid form, so it does not check anything.

## The asynchronous rule

Rules that need a service are added from code, where the service is:

```csharp
public SignUpView(IAccounts accounts)
{
    InitializeComponent();

    Validation.AddRules(Email,
        new CustomAsyncRule(
            async (value, cancellation) => !await accounts.IsTakenAsync((string?)value, cancellation),
            "That address is already registered."));
}
```

It runs after the other Email rules pass, waits for the typing to stop, and is canceled by a newer
value. [Asynchronous and server rules](/validation/async) has the details.

## What to try in the live example

1. Press **Create account** with nothing filled in. Four problems appear, the first field takes
   focus, and the summary links to each.
2. Type a mistake into **Email** and tab away: the message appears. Fix it: the message goes.
3. Type a password, then a different confirmation, then fix the *password*. The confirmation
   re-checks by itself.
4. In the live example, type `ada` as the **Username** and wait: after a moment the pretend server
   reports it taken. Press Create account while it is still waiting and the submit waits too.
5. Switch the form's mode in the *Interaction modes* example and try again.

## Where next

- Make the form [warn before leaving with unsaved changes](/validation/unsaved-changes).
- [Test it](/validation/testing).
