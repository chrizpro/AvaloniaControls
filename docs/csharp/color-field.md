# ColorField Class

A field that shows a color and its hex value, and opens a ColorPicker to change it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field) → [ColorField](/csharp/color-field)

```csharp
public class ColorField : PickerField
```

## Remarks

The picker opens in a popup under the field, or in a sheet when the window is compact — the same switch Dropdown makes, for the same reason.

## Constructors

| Name | Description |
| --- | --- |
| `ColorField()` | Initializes a new instance of the `ColorField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ColorProperty` | `StyledProperty<Color>` | Identifies the `Color` property. |
| `IsAlphaEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAlphaEnabled` property. |
| `PaletteProperty` | `StyledProperty<IEnumerable<Color>>` | Identifies the `Palette` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `PreviewBrushProperty` | `DirectProperty<ColorField, IBrush>` | Identifies the `PreviewBrush` property. |
| `HexTextProperty` | `DirectProperty<ColorField, string>` | Identifies the `HexText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Color` | `Color` | Gets or sets the chosen color. |
| `HexText` | `string` | Gets the current color as the field writes it. |
| `IsAlphaEnabled` | `bool` | Offers an opacity strip, and keeps the alpha channel of the color. |
| `IsOpen` | `bool` | Gets or sets whether the picker is showing. |
| `Palette` | `IEnumerable<Color>` | Gets or sets the swatches offered in the picker. |
| `PreviewBrush` | `IBrush` | Gets a brush of the current color, for the swatch in the field. |
| `UsesSheet` | `bool` | Gets whether the picker would open in a sheet rather than a popup right now. |

## Methods

| Name | Description |
| --- | --- |
| `ClearColor()` | Clears the selected color to transparent. |
| `Close()` | Closes the picker presentation. |
| `protected virtual OnClosed()` | Raises Closed. |
| `protected virtual OnOpened()` | Raises Opened. |
| `Open()` | Opens the adaptive picker presentation. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Occurs after the picker closes. |
| `Opened` | `EventArgs` | Occurs after the picker opens. |

## Inherited members

From [PickerField](/csharp/picker-field): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
