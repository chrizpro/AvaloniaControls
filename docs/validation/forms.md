# Forms

A `Form` gathers the validated fields inside it, so they can be checked, submitted and reset
together, and keeps the list of what is wrong. It adds no visual structure: put it around the part
of the page that is the form.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="12">
        <kit:ValidationSummary />
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:TextField IsPassword="True" Label="Password" kit:Validation.Rule="required|min:12" />
        <kit:Button Content="Create account" Command="{Binding $parent[kit:Form].SubmitCommand}" />
    </StackPanel>
</kit:Form>
```

## Which fields belong to it

A field joins the form it sits inside as soon as it has rules and is in the tree; there is nothing to
register, and a field that is removed leaves. Fields are kept in the order they appear on the page,
whatever order they attached in, so "the first problem" is the one nearest the top.

`Form.Fields` is the current list. A control with no rules is not a field and is not counted.

## Submit

`SubmitCommand` — or `SubmitAsync()` from code — does this, in order:

1. Marks the form as submitted (`HasSubmitted`), which makes every field more eager to correct
   itself. [Interaction modes](/validation/modes#after-a-submit).
2. Checks every field, **waiting for asynchronous rules**.
3. If anything failed: raises `SubmitFailed` with the list, and — when `FocusFirstInvalid` is true,
   the default — scrolls to the first failing field and focuses it. Your command does not run.
4. If everything passed: raises `Submitted`, then runs `Command` with `CommandParameter`.

`IsSubmitting` is true for the duration, which is the moment you want a button to show it is busy.
A second press while one is under way does nothing.

```xml
<kit:Button Content="Create account"
            Command="{Binding $parent[kit:Form].SubmitCommand}"
            IsLoading="{Binding $parent[kit:Form].IsSubmitting}" />
```

Your command runs *after* validation, so it can assume the form is valid. It is not a validation
step: anything it discovers — "that email is already registered" — goes back to the field as an
`ErrorText`, as [Asynchronous and server rules](/validation/async#when-the-server-says-no) shows.

## Reset and restore

A form has a **starting point**: what each field held when it joined the form. `IsDirty`, `DirtyFields` and
the restore methods all measure against it.

| Call | What it does |
| --- | --- |
| `Reset()` | Clears every message and flag, **keeps the values**, and makes them the new starting point. Call it after a successful save. |
| `Reset(values)` | Sets the named fields to the values in a dictionary, then does the same. The way to fill a form from a loaded record. |
| `Restore()` | Puts every field back to its starting value, and clears messages and flags: a Cancel button. |
| `Restore("Email", "Phone")` | The same, for the named fields only. |
| `RestoreDirty()` | The same, for the fields that changed. |

`ResetCommand` runs `Reset()`. A field that holds a list edited in place (a file upload, a pick list)
cannot be put back by `Restore`; it keeps its contents, and only its messages and flags clear.

```csharp
form.Reset(new Dictionary<string, object?>
{
    ["DisplayName"] = user.DisplayName,
    ["ContactEmail"] = user.Email,
});                                   // loaded: nothing is dirty yet
```

## The summary

`ValidationSummary` lists what is wrong: a heading with the count, then one line per problem —
the field's name and its message — each a link that focuses the field.

<Figure src="/snapshots/fig-validation-form-light.png" dark="/snapshots/fig-validation-form-dark.png" alt="A form after a failed submit with a summary of four problems above the fields" caption="A summary of four problems above the fields it links to." />

It finds the form it sits in; set `Form` to point at another. It appears only after the first
submit, so a form does not open with an empty red box; set `ShowBeforeSubmit` to list problems as
they appear.

For a summary of your own, bind to `Form.Errors` — each `ValidationError` carries the `Field` name,
the `Message` and the `Control`:

```xml
<ItemsControl ItemsSource="{Binding #SignUp.Errors}">
    <ItemsControl.ItemTemplate>
        <DataTemplate x:DataType="kit:ValidationError">
            <TextBlock><Run Text="{Binding Field}" FontWeight="SemiBold" /> — <Run Text="{Binding Message}" /></TextBlock>
        </DataTemplate>
    </ItemsControl.ItemTemplate>
</ItemsControl>
```

## State you can bind to

| Property | True / meaning |
| --- | --- |
| `HasErrors` | Any field shows a message. |
| `ErrorCount` | How many fields do. |
| `HasSubmitted` | A submit has been attempted since the last reset. |
| `IsSubmitting` | A submit is waiting on asynchronous rules. |
| `IsDirty` | Any field's value differs from its starting value. |
| `IsValid` | Every field passes its synchronous rules right now, shown or not. |
| `Problems` | Everything wrong right now, including what no field is showing yet. |

`HasErrors` and `Errors` reflect what is *shown*. A form that has never been checked has no errors, and
is not therefore valid. `IsValid` and `Problems` answer the other question, described next.

## Checking without submitting

```csharp
bool valid = form.Validate();            // every field's synchronous rules, now
bool all = await form.ValidateAsync();   // and the asynchronous ones
```

Both show the results. To validate one field, use `Validation.Validate(control)`.

## Is it valid yet?

`IsValid` checks every field's rules quietly and shows nothing. A required field that is still empty
makes it false even though no message is on screen, which is what a Submit button wants:

```xml
<kit:Button Content="Create account"
            Command="{Binding #SignUp.SubmitCommand}"
            IsEnabled="{Binding #SignUp.IsValid}" />
```

`Problems` is the same check as a list of `ValidationError`, in the order the fields appear: the
silent errors. `Errors` is what is on screen; `Problems` is what would be, if every field were checked
now. Each field has the same answer as `Validation.GetIsValid(control)`.

`IsValid` counts the synchronous rules and any message set with `SetError`. Asynchronous rules wait for
`SubmitAsync` or `ValidateAsync`.

Disabling Submit until the form is valid trades away the submit-time summary, since there is nothing to
press. Many forms leave the button on and let a failed submit say what is wrong; use `IsValid` where a
disabled button is the clearer cue.

## Which fields changed

A field is **dirty** when its value differs from its starting value. Typing a letter and deleting it
leaves it clean again. A field is **touched** once it has had focus and lost it.

```csharp
foreach (var field in form.DirtyFields) { /* Controls that changed */ }
var changed = form.GetValues(dirtyOnly: true);    // name → value, for sending only what is different
var everything = form.GetValues();
```

`DirtyFields` and `TouchedFields` are snapshots of controls. `GetValues` keys each field by its `Name`,
or failing that its `Validation.Name` or label; a field with none of them is left out.

A control only counts once it has rules. A switch or a check box that you want tracked but that has
nothing to check can be given an empty rule list: `kit:Validation.Rule=""`.

## Working by name

Code that works from a view model rarely holds the controls. Fields can be found by `Name`,
`Validation.Name` or label, without regard to case:

```csharp
form.GetField("Email");              // the control, or null
form.GetValue("Email");              // its value
form.SetValue("Email", "ada@example.com");
form.Validate("Email");              // check one field now and show the result
await form.ValidateAsync("Username");
```

## Server errors

Some problems only the server can find. `SetError` puts a message on a field as if a rule had failed:

```csharp
var result = await _accounts.CreateAsync(form.GetValues());

if (!result.Succeeded)
    form.SetErrors(result.FieldErrors);       // { "Email": "That address is already registered." }
```

The message shows where the field's own messages show, makes `IsValid` false, keeps a later `Validate()` or
submit from passing, and **goes away when the person changes the field's value**, since it was about the
old value. `SetErrors` also moves focus to the first field it marked when `FocusFirstInvalid` is on, and
skips names that match no field. `ClearError("Email")` and `ClearErrors()` take them away yourself.

## Nesting

Fields belong to their *nearest* enclosing form. A dialog inside a page with its own `Form` is its
own scope: pressing Submit in the dialog does not check the page behind it.

## See also

- [Unsaved changes](/validation/unsaved-changes) — what `IsDirty` is for.
- [A sign-up form](/validation/sign-up-form) — all of this together.
- [Form and its companions](/validation/api/form) — every member.
