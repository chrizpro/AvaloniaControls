# DialGauge Class

Shared drawing properties for rotary range faces. The original ring face remains available to custom themes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [DialGauge](/csharp/dial-gauge)
**Derived:** `DialFace`, `KnobFace`

```csharp
public class DialGauge : Control
```

## Constructors

| Name | Description |
| --- | --- |
| `DialGauge()` | Initializes a new instance of the `DialGauge` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FractionProperty` | `StyledProperty<double>` | Identifies the `Fraction` property. |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. |
| `SweepAngleProperty` | `StyledProperty<double>` | Identifies the `SweepAngle` property. |
| `ThicknessProperty` | `StyledProperty<double>` | Identifies the `Thickness` property. |
| `TickCountProperty` | `StyledProperty<int>` | Identifies the `TickCount` property. |
| `TrackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `TrackBrush` property. |
| `ValueBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ValueBrush` property. |
| `ThumbBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ThumbBrush` property. |
| `FocusBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `FocusBrush` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FocusBrush` | `IBrush?` | Gets or sets when set, a ring in this brush is drawn round the thumb. |
| `Fraction` | `double` | Gets or sets how much of the arc is filled, from 0 to 1. |
| `StartAngle` | `double` | Gets or sets where the arc begins, in degrees clockwise from twelve o'clock. The default is `-135`. |
| `SweepAngle` | `double` | Gets or sets how far round the arc runs, in degrees. The default is `270`. |
| `Thickness` | `double` | Gets or sets the stroke width of the arc. The default is `6`. |
| `ThumbBrush` | `IBrush?` | Gets or sets the fill of the thumb. |
| `TickCount` | `int` | Gets or sets how many tick marks are spread along the arc. |
| `TrackBrush` | `IBrush?` | Gets or sets the brush of the unfilled arc and the tick marks. |
| `ValueBrush` | `IBrush?` | Gets or sets the brush of the filled arc and the rim of the thumb. |

## Inherited members

From [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
