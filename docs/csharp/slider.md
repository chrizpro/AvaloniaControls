# Slider Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase) → [Slider](/csharp/slider) → [Slider](/csharp/slider)

```csharp
public class Slider : Avalonia.Controls.Slider
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var volume = new Slider
{
    Minimum = 0,
    Maximum = 100,
    Value = 40,
    Label = "Volume",
    ShowValue = true,
    ValueSuffix = "%",
};

volume.ValueCommitted += (_, e) => System.Diagnostics.Debug.WriteLine(e.Value);
```

## Constructors

| Name | Description |
| --- | --- |
| `Slider()` | Initializes a new instance of the `Slider` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `ValueFormatProperty` | `StyledProperty<string?>` | Identifies the `ValueFormat` property. |
| `ValueSuffixProperty` | `StyledProperty<string?>` | Identifies the `ValueSuffix` property. |
| `ShowTicksProperty` | `StyledProperty<bool>` | Identifies the `ShowTicks` property. |
| `ShowValueTooltipProperty` | `StyledProperty<bool>` | Identifies the `ShowValueTooltip` property. |
| `DisplayValueProperty` | `DirectProperty<Slider, string>` | Identifies the `DisplayValue` property. |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | Gets or sets the composable policy for imperative value changes. |
| `DisplayValue` | `string` | Gets the value formatted for display, with ValueSuffix appended. The default is `slider => slider.DisplayValue`. |
| `ErrorText` | `string?` | Gets or sets the validation message. |
| `HelperText` | `string?` | Gets or sets the guidance rendered below the track. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | Gets or sets the caption rendered above the track. |
| `ShowTicks` | `bool` | Gets or sets whether tick marks are drawn along the track, from TickFrequency or Ticks. |
| `ShowValue` | `bool` | Gets or sets whether the current value is shown at the trailing end of the label row. |
| `ShowValueTooltip` | `bool` | Gets or sets whether the value is shown in a bubble above the thumb while it is dragged. The default is `true`. |
| `Size` | `ControlSize` | Gets or sets the height of the track, padding and type size. The default is `ControlSize.Medium`. |
| `ValueFormat` | `string?` | Gets or sets the standard .NET numeric format string for the readout and the drag bubble. |
| `ValueSuffix` | `string?` | Gets or sets the text appended to the formatted value, for a unit that should not go through the format string, such as " GB", "°" or " ms". |

## Methods

| Name | Description |
| --- | --- |
| `Decrease()` | Subtracts SmallChange. |
| `Increase()` | Adds SmallChange. |
| `protected virtual OnValueCommitted(RangeValueCommittedEventArgs)` | Raises ValueCommitted. |
| `SetSliderValue(double)` | Requests a value, clamped and optionally snapped by the control's range model. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ValueCommitted` | `RangeValueCommittedEventArgs` | Occurs after an imperative value change commits. |

## Inherited members

From [Avalonia.Controls.Slider](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Slider): see the documentation for the members it declares.

## See also

- [Slider component](/components/slider)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
