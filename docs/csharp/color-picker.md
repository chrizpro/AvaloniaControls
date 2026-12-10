# ColorPicker Class

Chooses a color three ways at once: a saturation and brightness square with a hue strip, a hex field, and a palette of swatches. All of them edit the one Color.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ColorPicker](/csharp/color-picker)

```csharp
public class ColorPicker : TemplatedControl
```

## Remarks

Avalonia's own color picker ships in a separate package. This library references only the core one, so this is built from the core's HsvColor and nothing else.

## Constructors

| Name | Description |
| --- | --- |
| `ColorPicker()` | Initializes a new instance of the `ColorPicker` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ColorProperty` | `StyledProperty<Color>` | Identifies the `Color` property. |
| `HueProperty` | `StyledProperty<double>` | Identifies the `Hue` property. |
| `SaturationProperty` | `StyledProperty<double>` | Identifies the `Saturation` property. |
| `BrightnessProperty` | `StyledProperty<double>` | Identifies the `Brightness` property. |
| `AlphaProperty` | `StyledProperty<double>` | Identifies the `Alpha` property. |
| `HexTextProperty` | `StyledProperty<string?>` | Identifies the `HexText` property. |
| `IsAlphaEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAlphaEnabled` property. |
| `ShowSpectrumProperty` | `StyledProperty<bool>` | Identifies the `ShowSpectrum` property. |
| `ShowHexProperty` | `StyledProperty<bool>` | Identifies the `ShowHex` property. |
| `ShowPaletteProperty` | `StyledProperty<bool>` | Identifies the `ShowPalette` property. |
| `PaletteProperty` | `StyledProperty<IEnumerable<Color>>` | Identifies the `Palette` property. |
| `PreviewBrushProperty` | `DirectProperty<ColorPicker, IBrush>` | Identifies the `PreviewBrush` property. |
| `OpaqueColorProperty` | `DirectProperty<ColorPicker, Color>` | Identifies the `OpaqueColor` property. |
| `CanSelectColorProperty` | `StyledProperty<Func<Color, bool>?>` | Identifies the `CanSelectColor` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Alpha` | `double` | Gets or sets the opacity of the color, from 0 to 1. The default is `1`. |
| `Brightness` | `double` | Brightness of the color (the V of HSV), from 0 to 1. |
| `CanSelectColor` | `Func<Color, bool>?` | Gets or sets the composable policy for imperative color requests. |
| `Color` | `Color` | Gets or sets the chosen color. The default is `Color.FromRgb(0x5B`. |
| `HexText` | `string?` | Gets or sets the color as #RRGGBB, or #AARRGGBB when alpha is enabled. |
| `Hue` | `double` | Gets or sets the hue of the color, in degrees from 0 to 360. |
| `IsAlphaEnabled` | `bool` | Adds an opacity strip, and keeps the alpha channel of the color. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `OpaqueColor` | `Color` | Gets the current color at full opacity: what the opacity strip fades from. |
| `Palette` | `IEnumerable<Color>` | Gets or sets the swatches offered. The default is `ColorPalette.DefaultColors`. |
| `PreviewBrush` | `IBrush` | Gets a brush of the current color, for the preview. |
| `Saturation` | `double` | Gets or sets the saturation of the color, from 0 to 1. |
| `ShowHex` | `bool` | Gets or sets whether the hex field is shown. The default is `true`. |
| `ShowPalette` | `bool` | Gets or sets whether the swatches are shown. The default is `true`. |
| `ShowSpectrum` | `bool` | Gets or sets whether the saturation and brightness square, and the strips beside it, are shown. The default is `true`. |

## Methods

| Name | Description |
| --- | --- |
| `CommitHex(string?)` | Parses and commits a hex color. |
| `protected virtual OnColorCommitted()` | Raises ColorCommitted. |
| `SetColor(Color)` | Requests a color while preserving the binding. |
| `ToHex(Color, bool)` | Formats a color the way HexText does. |
| `TryParseHex(string?, out Color)` | Reads RGB, RRGGBB or AARRGGBB, with or without the leading hash. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ColorChanged` | `EventArgs` | Occurs when Color changes, whichever part of the picker changed it. |
| `ColorCommitted` | `EventArgs` | Occurs after an imperative color request commits. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [ColorPicker component](/components/color-picker)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
