# Forms

A `Form` gathers the validated fields inside it, so they can be checked, submitted and reset
together, and keeps the list of what is wrong. It adds no visual structure: put it around the part
of the page that is the form.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="12">
        <kit:ValidationSummary />
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:PasswordField Label="Password" kit:Validation.Rule="required|min:12" />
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

## Reset

`ResetCommand` or `Reset()` clears every field's message, forgets that it was touched or changed,
and clears `HasSubmitted` and `IsDirty`. It does not change any values; clear those in your view
model.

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
| `IsDirty` | Any field's value has changed since the last reset. |

`HasErrors` reflects what is *shown*. A form that has never been checked has no errors, and is not
therefore valid: call `Validate()` or submit to find out.

## Checking without submitting

```csharp
bool valid = form.Validate();            // every field's synchronous rules, now
bool all = await form.ValidateAsync();   // and the asynchronous ones
```

Both show the results. To validate one field, use `Validation.Validate(control)`.

## Nesting

Fields belong to their *nearest* enclosing form. A dialog inside a page with its own `Form` is its
own scope: pressing Submit in the dialog does not check the page behind it.

## See also

- [Unsaved changes](/validation/unsaved-changes) — what `IsDirty` is for.
- [A sign-up form](/validation/sign-up-form) — all of this together.
- [Form and its companions](/validation/api/form) — every member.
