# StepItem Class

One step of a Steps: a numbered marker, a title and a line of description.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [HeaderedContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_HeaderedContentControl) → [TabItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabItem) → [StepItem](/csharp/step-item)

```csharp
public class StepItem : TabItem
```

## Constructors

| Name | Description |
| --- | --- |
| `StepItem()` | Initializes a new instance of the `StepItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DescriptionProperty` | `StyledProperty<string?>` | Identifies the `Description` property. |
| `HasErrorProperty` | `StyledProperty<bool>` | Identifies the `HasError` property. |
| `NumberProperty` | `DirectProperty<StepItem, string>` | Identifies the `Number` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Description` | `string?` | Gets or sets a line under the title: what the step asks for. |
| `HasError` | `bool` | Marks a step whose input was rejected, so it can be found and fixed. |
| `Number` | `string` | Gets the step's position, from one, as the marker shows it. |

## Inherited members

From [TabItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabItem): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
