# Asynchronous and server rules

Some checks cannot be answered on the spot: is this username taken, does this ZIP code exist, is
this discount code valid. An asynchronous rule asks, and the field waits.

```csharp
Validation.AddRules(UsernameField,
    new RequiredRule(),
    new MinLengthRule { Length = 3 },
    new CustomAsyncRule(
        async (value, cancellation) => !await accounts.IsTakenAsync((string?)value, cancellation),
        "{0} is taken."));
```

<Figure src="/snapshots/fig-validation-async-light.png" dark="/snapshots/fig-validation-async-dark.png" alt="Two username fields, one reporting the name is taken and one with no message" caption="The result of a check: a name the server says is taken, and one it says is free." />

## What the library does for you

- **It runs last, and only if the others passed.** There is no reason to ask a server whether a
  three-letter minimum is met by `"ab"`.
- **It waits for typing to stop.** `Debounce`, 400 ms by default, is how long the value must be
  still before the check runs, so typing a name sends one request, not one per letter. Set it to
  `TimeSpan.Zero` to run at once.
- **It cancels what is stale.** A newer value cancels the check still waiting on an older one, and
  the token you are given is canceled — pass it to your request.
- **It reports that it is waiting.** `kit:Validation.IsValidating` is true while a check is out.
- **A submit waits for it.** `SubmitCommand` does not run your command until every asynchronous rule
  has answered.

A check that is canceled, or that throws `OperationCanceledException`, writes nothing. A check that
is overtaken by a newer value never writes its answer, so a slow response to an old value cannot
overwrite the message for the current one.

## Showing that it is waiting

`IsValidating` is an attached property, so any control can bind to it:

```xml
<kit:TextField x:Name="Username" Label="Username" kit:Validation.Rule="required|min:3" />
<StackPanel Orientation="Horizontal" Spacing="6" IsVisible="{Binding #Username.(kit:Validation.IsValidating)}">
    <kit:Progress Variant="Circular" IsIndeterminate="True" Diameter="14" />
    <TextBlock Text="Checking whether it is free…" />
</StackPanel>
```

## Checking now

`Validate` starts asynchronous rules but does not wait for them, and runs them without the debounce
— you asked for the answer now. To wait:

```csharp
bool free = await Validation.ValidateAsync(UsernameField);   // one field
bool all = await form.ValidateAsync();                       // the whole form
```

## When the server says no

A rule can only judge what the form can ask *before* submitting. Often the server has the last word:
the account is created, and the email turns out to be registered. That is not a validation rule; it is
a result. Put it back on the field as an `ErrorText`:

```csharp
private async Task CreateAccountAsync()
{
    var result = await _accounts.CreateAsync(Email, Password);

    if (result.EmailAlreadyRegistered)
        EmailError = "That address is already registered.";
}
```

```xml
<kit:TextField Label="Email"
               Text="{Binding Email}"
               ErrorText="{Binding EmailError}"
               kit:Validation.Rule="required|email" />
```

An `ErrorText` you set — here through a binding — **wins** over the rules' messages for as long as it
holds text, and gives way to them when it is cleared. Clear it when the person edits the field, or
the message outlives the problem:

```csharp
partial void OnEmailChanged(string value) => EmailError = null;
```

Binding `ErrorText` to a property that is usually null is safe: while it is empty the rules' own
messages show through.

### Or let the form put it back

If the form has the fields, the server's answer can go on them by name, without an `ErrorText` property
per field:

```csharp
form.SetErrors(result.FieldErrors);      // { "Email": "That address is already registered." }
```

It behaves as described above: it shows where the field's own messages show, counts against `IsValid`, and goes
when the person edits the field, with no handler to write. See [Forms](/validation/forms#server-errors).

## Choosing between a rule and a result

| It is… | Use |
| --- | --- |
| Quick, local, a property of the value — a format, a length | A synchronous rule |
| Something only a server knows, and cheap to ask repeatedly — is the name taken | An asynchronous rule |
| Something only the act of submitting can find out | A result: `Form.SetErrors`, or set `ErrorText`, afterwards |
| Rate-limited, billable or slow | A result, not a rule: do not ask on every pause in typing |

## See also

- [Writing your own rules](/validation/custom-rules) — a reusable asynchronous rule class.
- [Interaction modes](/validation/modes) — when the debounced check starts.
