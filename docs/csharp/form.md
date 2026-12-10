# Form Class

Groups the fields inside it so they can be checked, submitted and reset together, and keeps the list of what is wrong.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Form](/csharp/form)

```csharp
public class Form : ContentControl
```

## Remarks

A field joins the form it sits in by having Validation.Rules; there is nothing to register. SubmitCommand checks every field, waits for asynchronous rules, and then either runs Command or moves focus to the first field with a problem.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var form = new Form
{
    FocusFirstInvalid = true,
    Content = new TextField { Label = "Name" },
};

form.SubmitCommand.Execute(null);
bool anyErrors = form.HasErrors;
```

## Constructors

| Name | Description |
| --- | --- |
| `Form()` | Initializes a new instance of the `Form` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `CommandParameterProperty` | `StyledProperty<object?>` | Identifies the `CommandParameter` property. |
| `FocusFirstInvalidProperty` | `StyledProperty<bool>` | Identifies the `FocusFirstInvalid` property. |
| `HasErrorsProperty` | `DirectProperty<Form, bool>` | Identifies the `HasErrors` property. |
| `ErrorCountProperty` | `DirectProperty<Form, int>` | Identifies the `ErrorCount` property. |
| `HasSubmittedProperty` | `DirectProperty<Form, bool>` | Identifies the `HasSubmitted` property. |
| `IsDirtyProperty` | `DirectProperty<Form, bool>` | Identifies the `IsDirty` property. |
| `IsSubmittingProperty` | `DirectProperty<Form, bool>` | Identifies the `IsSubmitting` property. |
| `IsValidProperty` | `DirectProperty<Form, bool>` | Identifies the `IsValid` property. |
| `ProblemsProperty` | `DirectProperty<Form, IReadOnlyList<ValidationError>>` | Identifies the `Problems` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Command` | `ICommand?` | Gets or sets the command run, with CommandParameter, when a submit finds every field valid. |
| `CommandParameter` | `object?` | Gets or sets the parameter passed to Command. |
| `DirtyFields` | `IReadOnlyList<Control>` | Gets the fields whose value differs from what it was when the form was loaded, or last reset. |
| `ErrorCount` | `int` | Gets how many fields show a message. |
| `Errors` | `ObservableCollection<ValidationError>` | Gets what is wrong, in the order the fields appear. |
| `Fields` | `IReadOnlyList<Control>` | Gets the fields in this form, in the order they appear. |
| `FocusFirstInvalid` | `bool` | Gets or sets whether a failed submit moves focus to the first field with a problem. The default is `true`. |
| `HasErrors` | `bool` | Gets whether any field shows a message. |
| `HasSubmitted` | `bool` | Gets whether a submit has been attempted. |
| `IsDirty` | `bool` | Gets whether any field's value differs from its starting value: the cue to ask before leaving. |
| `IsSubmitting` | `bool` | Gets whether a submit is waiting on asynchronous rules. |
| `IsValid` | `bool` | Gets whether every field passes its synchronous rules right now, whether or not any message is showing. |
| `Problems` | `IReadOnlyList<ValidationError>` | Gets everything wrong right now, including the problems no field is showing yet. |
| `ResetCommand` | `ICommand` | Gets a command that clears every message and forgets which fields were touched. |
| `SubmitCommand` | `ICommand` | Gets a command that checks every field and, if all pass, runs Command. |
| `TouchedFields` | `IReadOnlyList<Control>` | Gets the fields that have had focus and lost it. |

## Methods

| Name | Description |
| --- | --- |
| `ClearError(string)` | Takes away a message put on the field with SetError. |
| `ClearErrors()` | Takes away every message put on a field with SetError. |
| `GetField(string)` | Finds a field by its Name, its Validation.Name or its label, without regard to case. |
| `GetValue(string)` | Gets the value of the named field. |
| `GetValues(bool)` | Gets every field's value by name, or only the fields that changed. |
| `Reset()` | Clears every message and flag. The values stay, and become the new starting point. |
| `Reset(IReadOnlyDictionary<string, object?>)` | Sets the named fields to these values and takes them as the new starting point. |
| `Restore()` | Puts every field back to its starting value and clears every message and flag. |
| `Restore(params string[])` | Puts the named fields back to their starting values. |
| `RestoreDirty()` | Puts only the fields that changed back to their starting values. |
| `SetError(string, string)` | Puts a message on the named field, such as an answer from a server. |
| `SetErrors(IEnumerable<KeyValuePair<string, string>>)` | Puts a message on each named field, and focuses the first. |
| `SetValue(string, object?)` | Sets the named field to a value, as if the user had. |
| `SubmitAsync()` | Checks every field and, if all pass, raises Submitted and runs Command. |
| `Validate()` | Checks every field's synchronous rules now and shows the results. |
| `Validate(string)` | Checks one field now, whatever its mode, and shows the result. |
| `ValidateAsync()` | Checks every field, waiting for asynchronous rules, and shows the results. |
| `ValidateAsync(string)` | Checks one field now, waiting for asynchronous rules, and shows the result. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CanExecuteChanged` | `EventArgs` | Occurs when CanExecuteChanged. |
| `SubmitFailed` | `IReadOnlyList<ValidationError>` | Occurs when a submit finds problems. |
| `Submitted` | `EventArgs` | Occurs when a submit finds every field valid, before Command runs. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Forms](/validation/forms)
- [Form API](/validation/api/form)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
