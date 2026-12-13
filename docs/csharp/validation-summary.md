# ValidationSummary Class

The list of a form's problems, each one a link to the field it is about.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ValidationSummary](/csharp/validation-summary)

```csharp
public class ValidationSummary : TemplatedControl
```

## Remarks

Shown once the form has been submitted, so it does not appear while the first field is still being typed.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var summary = new ValidationSummary
{
    Form = form,
    ShowBeforeSubmit = false,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `ValidationSummary()` | Initializes a new instance of the `ValidationSummary` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FormProperty` | `StyledProperty<Form?>` | Identifies the `Form` property. |
| `ShowBeforeSubmitProperty` | `StyledProperty<bool>` | Identifies the `ShowBeforeSubmit` property. |
| `TitleProperty` | `DirectProperty<ValidationSummary, string>` | Identifies the `Title` property. |
| `ErrorsProperty` | `DirectProperty<ValidationSummary, IReadOnlyList<ValidationError>>` | Identifies the `Errors` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Errors` | `IReadOnlyList<ValidationError>` | Gets the problems listed. |
| `Form` | `Form?` | Gets or sets the form to summarize. |
| `ShowBeforeSubmit` | `bool` | Gets or sets whether problems are shown as they appear rather than only after a submit. |
| `Title` | `string` | Gets the heading: how many things need fixing. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [Validation](/validation/)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
