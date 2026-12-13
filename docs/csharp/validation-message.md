# ValidationMessage Class

Shows one field's message, for a control with nowhere of its own to show it: a check box, a switch, a chip group.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ValidationMessage](/csharp/validation-message)

```csharp
public class ValidationMessage : TemplatedControl
```

## Constructors

| Name | Description |
| --- | --- |
| `ValidationMessage()` | Initializes a new instance of the `ValidationMessage` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ForProperty` | `StyledProperty<Control?>` | Identifies the `For` property. |
| `TextProperty` | `DirectProperty<ValidationMessage, string?>` | Identifies the `Text` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `For` | `Control?` | Gets or sets the field whose message this shows. |
| `Text` | `string?` | Gets the message shown. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
