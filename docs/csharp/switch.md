# Switch Class

A themed switch for immediately applied binary settings.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Button](/csharp/button) → [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton) → [ToggleSwitch](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ToggleSwitch) → [Switch](/csharp/switch)

```csharp
public class Switch : ToggleSwitch
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var notifications = new Switch
{
    Content = "Notifications",
    IsChecked = true,
    Size = ControlSize.Small,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Switch()` | Initializes a new instance of the `Switch` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | `ControlSize` | Gets or sets the visible track and thumb size. The default is `ControlSize.Medium`. |

## Inherited members

From [ToggleSwitch](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ToggleSwitch): see the documentation for the members it declares.

## See also

- [Switch component](/components/switch)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
