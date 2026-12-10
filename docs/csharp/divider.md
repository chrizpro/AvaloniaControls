# Divider Class

A visual separator for groups of related content.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Divider](/csharp/divider)

```csharp
public class Divider : TemplatedControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var divider = new Divider { Label = "OR", LabelAlignment = Avalonia.Layout.HorizontalAlignment.Center };
```

## Constructors

| Name | Description |
| --- | --- |
| `Divider()` | Initializes a new instance of the `Divider` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LineThicknessProperty` | `StyledProperty<double>` | Identifies the `LineThickness` property. |
| `LabelAlignmentProperty` | `StyledProperty<HorizontalAlignment>` | Identifies the `LabelAlignment` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Gets or sets text shown in a break in the middle of a horizontal divider, such as OR between two sign-in methods or a date between two days of messages. |
| `LabelAlignment` | `HorizontalAlignment` | Gets or sets whether the label sits at the left, center, or right of the line. The default is `HorizontalAlignment.Center`. |
| `LineThickness` | `double` | Thickness of the separator in device-independent pixels. The default is `1`. |
| `Orientation` | `Orientation` | Gets or sets whether the divider runs horizontally or vertically. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [Divider component](/components/divider)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
