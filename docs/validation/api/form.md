# Form and its companions

**Namespace:** `AvaloniaControls.Kit.Controls`

## Form

**Base class:** `Avalonia.Controls.ContentControl`  
**Declaration:** `public class Form : ContentControl`

Gathers the validated fields inside it. It draws nothing of its own: its template is a bare content
presenter. Pseudo-classes: `:has-errors`, `:submitted`, `:validating`.

### Properties

<Api :rows="[
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Run, with CommandParameter, when a submit finds every field valid.' },
  { name: 'CommandParameter', type: 'object?', default: 'null', summary: 'Passed to Command.' },
  { name: 'FocusFirstInvalid', type: 'bool', default: 'true', summary: 'Whether a failed submit scrolls to and focuses the first field with a problem.' },
  { name: 'SubmitCommand', type: 'ICommand', summary: 'Runs SubmitAsync. Always executable; the form decides what to do. Bind the submit button to it.' },
  { name: 'ResetCommand', type: 'ICommand', summary: 'Runs Reset.' },
  { name: 'Errors', type: 'ObservableCollection<ValidationError>', summary: 'Each field showing a message, in the order the fields appear.' },
  { name: 'Fields', type: 'IReadOnlyList<Control>', summary: 'The fields in this form, in the order they appear. A snapshot.' },
  { name: 'HasErrors', type: 'bool', summary: 'Whether any field shows a message. Direct property.' },
  { name: 'ErrorCount', type: 'int', summary: 'How many fields show a message. Direct property.' },
  { name: 'HasSubmitted', type: 'bool', summary: 'Whether a submit has been attempted since the last reset. Direct property.' },
  { name: 'IsDirty', type: 'bool', summary: 'Whether any field value has changed since the last reset. Direct property.' },
  { name: 'IsSubmitting', type: 'bool', summary: 'Whether a submit is waiting on asynchronous rules. Direct property.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'SubmitAsync()', type: 'Task<bool>', summary: 'Marks the form submitted, checks every field and waits for asynchronous rules. On success raises Submitted, runs Command, and returns true. On failure raises SubmitFailed, focuses the first problem, and returns false. Returns false at once if a submit is already under way.' },
  { name: 'Validate()', type: 'bool', summary: 'Checks every field synchronous rules and shows the results. Does not mark the form submitted.' },
  { name: 'ValidateAsync()', type: 'Task<bool>', summary: 'Checks every field, waiting for asynchronous rules.' },
  { name: 'Reset()', type: 'void', summary: 'Clears every message and every field touched and dirty state, and clears HasSubmitted and IsDirty. Does not change any value.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Submitted', type: 'EventHandler', summary: 'A submit found every field valid. Raised before Command runs.' },
  { name: 'SubmitFailed', type: 'EventHandler<IReadOnlyList<ValidationError>>', summary: 'A submit found problems. Carries the list.' },
]" />

### Membership

A field belongs to the nearest enclosing `Form`. It registers when it is attached to the logical
tree with rules and leaves when it is detached, so fields added later (a templated row, a revealed
panel) join automatically.

## ValidationSummary

**Base class:** `Avalonia.Controls.Primitives.TemplatedControl`  
**Declaration:** `public class ValidationSummary : TemplatedControl`

A list of a form's problems, each one a link that focuses its field. Pseudo-class: `:shown`. Hidden
while there is nothing to show.

<Api :rows="[
  { name: 'Form', type: 'Form?', default: 'the enclosing form', summary: 'The form to summarise.' },
  { name: 'ShowBeforeSubmit', type: 'bool', default: 'false', summary: 'Show problems as they appear rather than only after a submit.' },
  { name: 'Title', type: 'string', summary: 'The heading: 1 thing needs fixing, or N things need fixing. Direct property.' },
  { name: 'Errors', type: 'IReadOnlyList<ValidationError>', summary: 'The problems listed. Direct property.' },
]" />

Retemplate it to change the look: the template binds `Title` and `Errors`, and each link is a
`Button` whose `DataContext` is a `ValidationError`.

## ValidationMessage

**Base class:** `Avalonia.Controls.Primitives.TemplatedControl`  
**Declaration:** `public class ValidationMessage : TemplatedControl`

Shows one field message, for a control with no `ErrorText` of its own. Takes no space while the field
is valid. Pseudo-class: `:shown`.

<Api :rows="[
  { name: 'For', type: 'Control?', default: 'null', summary: 'The field to watch. In XAML, {Binding #Terms}.' },
  { name: 'Text', type: 'string?', summary: 'The message shown; null when there is none. Direct property.' },
]" />

## Example

```xml
<kit:Form x:Name="Checkout" Command="{Binding PayCommand}" FocusFirstInvalid="True">
    <StackPanel Spacing="12">
        <kit:ValidationSummary ShowBeforeSubmit="False" />
        <kit:TextField Label="Card holder" kit:Validation.Rule="required" />
        <StackPanel Spacing="4">
            <kit:CheckBox x:Name="Terms" Content="I agree" kit:Validation.Rule="required" kit:Validation.Name="The terms" />
            <kit:ValidationMessage For="{Binding #Terms}" />
        </StackPanel>
        <kit:Button Content="Pay"
                    Command="{Binding #Checkout.SubmitCommand}"
                    IsLoading="{Binding #Checkout.IsSubmitting}" />
    </StackPanel>
</kit:Form>
```

```csharp
Checkout.Submitted += (_, _) => Analytics.Track("checkout-submitted");
Checkout.SubmitFailed += (_, errors) => Analytics.Track("checkout-invalid", errors.Count);
```

## See also

- [Forms](/validation/forms) for how these fit together.
- [Unsaved changes](/validation/unsaved-changes) for `IsDirty` in use.
