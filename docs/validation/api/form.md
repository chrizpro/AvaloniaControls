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
  { name: 'IsDirty', type: 'bool', summary: 'Whether any field value differs from its starting value. Direct property.' },
  { name: 'IsValid', type: 'bool', summary: 'Whether every field passes its synchronous rules right now, shown or not. A message from SetError counts. Direct property.' },
  { name: 'Problems', type: 'IReadOnlyList<ValidationError>', summary: 'Everything wrong right now, including what no field is showing yet, in the order the fields appear. Errors is only what is shown. Direct property.' },
  { name: 'DirtyFields', type: 'IReadOnlyList<Control>', summary: 'The fields whose value differs from the starting value. A snapshot.' },
  { name: 'TouchedFields', type: 'IReadOnlyList<Control>', summary: 'The fields that have had focus and lost it. A snapshot.' },
  { name: 'IsSubmitting', type: 'bool', summary: 'Whether a submit is waiting on asynchronous rules. Direct property.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'SubmitAsync()', type: 'Task<bool>', summary: 'Marks the form submitted, checks every field and waits for asynchronous rules. On success raises Submitted, runs Command, and returns true. On failure raises SubmitFailed, focuses the first problem, and returns false. Returns false at once if a submit is already under way.' },
  { name: 'Validate()', type: 'bool', summary: 'Checks every field synchronous rules and shows the results. Does not mark the form submitted.' },
  { name: 'ValidateAsync()', type: 'Task<bool>', summary: 'Checks every field, waiting for asynchronous rules.' },
  { name: 'Reset()', type: 'void', summary: 'Clears every message, flag, HasSubmitted and IsDirty. Keeps the values, and makes them the new starting point.' },
  { name: 'Reset(IReadOnlyDictionary<string, object?>)', type: 'void', summary: 'Sets the named fields to the values, then Reset(). Names that match no field are skipped.' },
  { name: 'Restore()', type: 'void', summary: 'Puts every field back to its starting value and clears messages and flags. A list edited in place keeps its contents.' },
  { name: 'Restore(params string[] names)', type: 'void', summary: 'The same for the named fields.' },
  { name: 'RestoreDirty()', type: 'void', summary: 'The same for the fields that changed.' },
  { name: 'GetField(string)', type: 'Control?', summary: 'Finds a field by Name, Validation.Name or label, without regard to case.' },
  { name: 'GetValue(string)', type: 'object?', summary: 'The named field value, or null.' },
  { name: 'SetValue(string, object?)', type: 'bool', summary: 'Sets the named field to a value. Returns whether a field was found.' },
  { name: 'GetValues(bool dirtyOnly = false)', type: 'IReadOnlyDictionary<string, object?>', summary: 'Every field value, keyed by Name (or Validation.Name, or label). With dirtyOnly, only the fields that changed.' },
  { name: 'Validate(string) / ValidateAsync(string)', type: 'bool / Task<bool>', summary: 'Checks one field by name and shows the result. True when there is no such field.' },
  { name: 'SetError(string name, string message)', type: 'bool', summary: 'Puts a message on the named field, as a server answer. It counts against IsValid and submit, and goes when the field value changes. Returns whether a field was found.' },
  { name: 'SetErrors(IEnumerable<KeyValuePair<string, string>>)', type: 'int', summary: 'SetError for each pair, then focuses the first when FocusFirstInvalid is on. Returns how many were applied.' },
  { name: 'ClearError(string) / ClearErrors()', type: 'void', summary: 'Takes away messages put on with SetError.' },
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
  { name: 'Form', type: 'Form?', default: 'the enclosing form', summary: 'The form to summarize.' },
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
