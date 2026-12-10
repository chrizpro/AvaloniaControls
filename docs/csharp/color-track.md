# ColorTrack Class

A strip with a thumb: the hue and opacity sliders of a ColorPicker.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ColorTrack](/csharp/color-track)

```csharp
public class ColorTrack : Control
```

## Constructors

| Name | Description |
| --- | --- |
| `ColorTrack()` | Initializes a new instance of the `ColorTrack` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `KindProperty` | `StyledProperty<ColorTrackKind>` | Identifies the `Kind` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `ColorProperty` | `StyledProperty<Color>` | Identifies the `Color` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Color` | `Color` | Gets or sets the color an opacity strip fades in. The default is `Colors.Black`. |
| `Kind` | `ColorTrackKind` | Gets or sets whether this is a hue strip or an opacity strip. |
| `Maximum` | `double` | Gets or sets the value at the far end: 360 for a hue in degrees, 1 for an opacity. The default is `1`. |
| `Value` | `double` | Gets or sets the position of the thumb, from 0 to Maximum. |

## Inherited members

From [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
