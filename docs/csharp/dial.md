# Dial Class

An instrument dial: a bounded value read against a scale and needle.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase) → [Dial](/csharp/dial)
**Derived:** `Knob`

```csharp
public class Dial : RangeBase
```

## Remarks

Derives from RangeBase, so Minimum, Maximum, Value, SmallChange and LargeChange are the framework's. The value follows the angle of the pointer from the center rather than its distance traveled.

## Constructors

| Name | Description |
| --- | --- |
| `Dial()` | Initializes a new instance of the `Dial` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `FormatStringProperty` | `StyledProperty<string>` | Identifies the `FormatString` property. |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. |
| `SweepAngleProperty` | `StyledProperty<double>` | Identifies the `SweepAngle` property. |
| `TickFrequencyProperty` | `StyledProperty<double>` | Identifies the `TickFrequency` property. |
| `IsSnapToTickEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsSnapToTickEnabled` property. |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. |
| `TrackThicknessProperty` | `StyledProperty<double>` | Identifies the `TrackThickness` property. |
| `FractionProperty` | `DirectProperty<Dial, double>` | Identifies the `Fraction` property. |
| `TickCountProperty` | `DirectProperty<Dial, int>` | Identifies the `TickCount` property. |
| `ValueTextProperty` | `DirectProperty<Dial, string>` | Identifies the `ValueText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | Gets or sets the composable policy for pointer, keyboard, wheel, and imperative value requests. |
| `Diameter` | `double` | Gets or sets the width and height of the dial face. The default is `80`. |
| `FormatString` | `string` | Gets or sets the numeric format for the value in the middle. The default is `"0.##"`. |
| `Fraction` | `double` | Gets how far along the arc the value is, from 0 to 1. |
| `IsSnapToTickEnabled` | `bool` | Makes the value land on tick marks only. |
| `Label` | `string?` | Gets or sets the caption under the dial. |
| `ShowValue` | `bool` | Gets or sets whether the value is written in the middle of the dial. The default is `true`. |
| `Size` | `ControlSize` | Gets or sets the diameter, stroke and type scale. The default is `ControlSize.Medium`. |
| `StartAngle` | `double` | Gets or sets where the arc begins, in degrees clockwise from twelve o'clock. The default is `-135`. |
| `SweepAngle` | `double` | Gets or sets how far round the arc runs, from 30 to 360 degrees. The default is `270`. |
| `TickCount` | `int` | Gets how many tick marks TickFrequency produces. |
| `TickFrequency` | `double` | Gets or sets the distance between tick marks, in value units. |
| `TrackThickness` | `double` | Gets or sets the stroke width of the arc. The default is `6`. |
| `ValueText` | `string` | Gets the value as the dial shows it. |

## Methods

| Name | Description |
| --- | --- |
| `Decrease()` | Moves one effective step counter-clockwise. |
| `Increase()` | Moves one effective step clockwise. |
| `protected virtual OnValueCommitted(RangeValueCommittedEventArgs)` | Raises ValueCommitted. |
| `SetDialValue(double)` | Requests a value through snapping, clamping, and the configured policy. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ValueCommitted` | `RangeValueCommittedEventArgs` | Occurs after a dial value request commits. |

## Inherited members

From [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase): see the documentation for the members it declares.

## See also

- [Dial component](/components/dial)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
