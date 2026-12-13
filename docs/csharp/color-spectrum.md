# ColorSpectrum Class

The saturation and brightness square of a ColorPicker, for one hue.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ColorSpectrum](/csharp/color-spectrum)

```csharp
public class ColorSpectrum : Control
```

## Constructors

| Name | Description |
| --- | --- |
| `ColorSpectrum()` | Initializes a new instance of the `ColorSpectrum` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HueProperty` | `StyledProperty<double>` | Identifies the `Hue` property. |
| `SaturationProperty` | `StyledProperty<double>` | Identifies the `Saturation` property. |
| `BrightnessProperty` | `StyledProperty<double>` | Identifies the `Brightness` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brightness` | `double` | Gets or sets the vertical position of the thumb, 1 at the top. The default is `1`. |
| `Hue` | `double` | Gets or sets the hue the square is drawn for, in degrees. |
| `Saturation` | `double` | Gets or sets the horizontal position of the thumb, from 0 to 1. |

## Inherited members

From [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
