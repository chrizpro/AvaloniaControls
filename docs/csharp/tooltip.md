# Tooltip Class

A descriptive tooltip surface, optionally installed through Avalonia's native tooltip service.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Tooltip](/csharp/tooltip)

```csharp
public class Tooltip : ContentControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var tip = new Tooltip
{
    Content = "Saved to your library",
    ShowArrow = true,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Tooltip()` | Initializes a new instance of the `Tooltip` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ShowArrowProperty` | `StyledProperty<bool>` | Identifies the `ShowArrow` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ShowArrow` | `bool` | Gets or sets whether a downward-pointing arrow is shown on the tooltip surface. The default is `false`. |

## Methods

| Name | Description |
| --- | --- |
| `AttachTo(Control, int, PlacementMode)` | Installs this surface using Avalonia's native hover service. |
| `HideFor(Control)` | Hides this tooltip without interfering with a replacement tooltip. |
| `ShowFor(Control)` | Shows this tooltip for an attached target through Avalonia's popup service. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Tooltip component](/components/tooltip)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
