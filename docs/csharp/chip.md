# Chip Class

A compact pill for a filter, a choice or an entered value. Toggles like a filter chip by default; turn IsSelectable off and IsRemovable on for an input chip.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Button](/csharp/button) → [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton) → [Chip](/csharp/chip)

```csharp
public class Chip : ToggleButton
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var chip = new Chip
{
    Content = "Design",
    Variant = ChipVariant.Outlined,
    IsRemovable = true,
};

chip.Removed += (_, _) => System.Diagnostics.Debug.WriteLine("Removed");
```

## Constructors

| Name | Description |
| --- | --- |
| `Chip()` | Initializes a new instance of the `Chip` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `VariantProperty` | `StyledProperty<ChipVariant>` | Identifies the `Variant` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `IsClickableProperty` | `StyledProperty<bool>` | Identifies the `IsClickable` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `RemoveIconProperty` | `StyledProperty<object?>` | Identifies the `RemoveIcon` property. |
| `RemoveIconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `RemoveIconTemplate` property. |
| `IsSelectableProperty` | `StyledProperty<bool>` | Identifies the `IsSelectable` property. |
| `IsRemovableProperty` | `StyledProperty<bool>` | Identifies the `IsRemovable` property. |
| `RemoveCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `RemoveCommand` property. |
| `RemoveCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `RemoveCommandParameter` property. |
| `RemovedEvent` | `RoutedEvent<RoutedEventArgs>` | Identifies the `Removed` routed event. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Icon` | `object?` | Gets or sets the content shown before the label. |
| `IconTemplate` | `IDataTemplate?` | Gets or sets the template for the leading icon or avatar content. |
| `IsClickable` | `bool` | Gets or sets whether the chip body can be activated and selected. The default is `true`. |
| `IsRemovable` | `bool` | Gets or sets whether a remove button is shown after the label. |
| `IsSelectable` | `bool` | Gets or sets whether a press toggles IsChecked. The default is `true`. |
| `RemoveCommand` | `ICommand?` | Gets or sets the run when the remove button is pressed. |
| `RemoveCommandParameter` | `object?` | Gets or sets the parameter passed to RemoveCommand. |
| `RemoveIcon` | `object?` | Gets or sets the content of the remove affordance, default ×. The default is `"×"`. |
| `RemoveIconTemplate` | `IDataTemplate?` | Gets or sets the template for the remove affordance. |
| `Size` | `ControlSize` | Gets or sets the small, medium, or large sizing. The default is `ControlSize.Medium`. |
| `Variant` | `ChipVariant` | Gets or sets the outlined or filled treatment. |

## Methods

| Name | Description |
| --- | --- |
| `Invoke()` | Activates the chip through its normal click/command path. |
| `protected virtual OnRemoved()` | Raises Removed. |
| `RequestRemove()` | Invokes the remove command and event without removing the control from its parent. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Removed` | `RoutedEventArgs` | Occurs when the remove button is pressed. |

## Inherited members

From [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton): see the documentation for the members it declares.

## See also

- [Chip component](/components/chip)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
