# TextField Class

A themed single-line text field with label, supporting text, validation and a clear affordance.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [TextField](/csharp/text-field)
**Derived:** `NumericField`, `SearchBar`, `TextArea`

```csharp
public class TextField : TextBox
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var email = new TextField
{
    Label = "Email",
    HelperText = "We never share it.",
    Variant = FieldVariant.Outlined,
    IsClearable = true,
};

email.Submitted += (_, _) => System.Diagnostics.Debug.WriteLine(email.Text);
```

## Constructors

| Name | Description |
| --- | --- |
| `TextField()` | Initializes a new instance of the `TextField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. |
| `SubmitOnEnterProperty` | `StyledProperty<bool>` | Identifies the `SubmitOnEnter` property. |
| `IsPasswordProperty` | `StyledProperty<bool>` | Identifies the `IsPassword` property. |
| `IsPasswordRevealedProperty` | `StyledProperty<bool>` | Identifies the `IsPasswordRevealed` property. |
| `ShowRevealButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowRevealButton` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ErrorText` | `string?` | Gets or sets the validation text which replaces HelperText. |
| `HelperText` | `string?` | Gets or sets the supporting text displayed below the surface unless an error is present. |
| `IsClearable` | `bool` | Gets or sets whether a clear action is shown while text is present. |
| `Label` | `string?` | Gets or sets the caption displayed above the entry surface. |
| `Size` | `ControlSize` | Gets or sets the shared control size ramp. The default is `ControlSize.Medium`. |
| `SubmitOnEnter` | `bool` | Gets or sets whether Enter invokes Submit instead of being ignored. |
| `Variant` | `FieldVariant` | Gets or sets the outlined or filled treatment. |

## Methods

| Name | Description |
| --- | --- |
| `ClearText()` | Clears the current text. |
| `protected virtual OnSubmitted()` | Raises Submitted. |
| `protected virtual OnTextCleared()` | Raises TextCleared. |
| `SetText(string?)` | Replaces the text without replacing an existing binding. |
| `Submit()` | Commits the current text as an intent. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Submitted` | `EventArgs` | Occurs when Submit is invoked. |
| `TextCleared` | `EventArgs` | Occurs after non-empty text is cleared through ClearText. |

## Inherited members

From [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox): see the documentation for the members it declares.

## See also

- [TextField component](/components/text-field)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
