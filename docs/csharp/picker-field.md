# PickerField Class

Shared surface of DateTimeField and TimeField: the field furniture around a picker.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field)
**Derived:** `ColorField`, `DateTimeField`, `TimeField`

```csharp
public abstract class PickerField : TemplatedControl
```

## Constructors

| Name | Description |
| --- | --- |
| `PickerField()` | Initializes a new instance of the `PickerField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `SupportingTextProperty` | `DirectProperty<PickerField, string?>` | Identifies the `SupportingText` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ErrorText` | `string?` | Gets or sets the validation message. |
| `HelperText` | `string?` | Gets or sets the guidance below the picker. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | Gets or sets the caption above the picker. |
| `SupportingText` | `string?` | Gets the line under the picker: the error if there is one, the helper text otherwise. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
