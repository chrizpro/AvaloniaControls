# ColorPalette Class

A wrapping grid of color swatches, one of which can be selected.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [ColorPalette](/csharp/color-palette)

```csharp
public class ColorPalette : ListBox
```

## Remarks

Derives from ListBox; the items are Color values.

## Constructors

| Name | Description |
| --- | --- |
| `ColorPalette()` | Initializes a new instance of the `ColorPalette` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SelectedColorProperty` | `StyledProperty<Color?>` | Identifies the `SelectedColor` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `SelectedColor` | `Color?` | Gets or sets the selected swatch, or null when the current color is not one of them. |

## Methods

| Name | Description |
| --- | --- |


## Inherited members

From [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
