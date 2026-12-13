# SplitButton Class

Represents a button with a primary action and a menu of related actions behind a chevron, such as
Save with Save as and Save a copy beside it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.SplitButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_SplitButton) → [SplitButton](/csharp/split-button)

```csharp
public class SplitButton : Avalonia.Controls.SplitButton
```

## Remarks

`Command`, `Click`, `Flyout` and keyboard handling are Avalonia's. Give the `Flyout` a Kit `MenuFlyout`
for a menu drawn in this library's style. Kit and Avalonia both define `SplitButton`; alias one when
both namespaces are imported.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var save = new SplitButton
{
    Content = "Save",
    Variant = ButtonVariant.Tonal,
    Flyout = new MenuFlyout
    {
        Items =
        {
            new MenuItem { Header = "Save as..." },
            new MenuItem { Header = "Save a copy" },
        },
    },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `SplitButton()` | Initializes a new instance of the `SplitButton` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<ButtonVariant>` | Identifies the `Variant` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Icon` | `object?` | Gets or sets the content shown before the label of the primary action. The default is `null`. |
| `Size` | `ControlSize` | Gets or sets the height, padding and type size. The default is `Medium`. |
| `Variant` | `ButtonVariant` | Gets or sets the emphasis: `Filled`, `Tonal` or `Outlined`. Other variants draw as `Outlined`. The default is `Filled`. |

## Methods

| Name | Description |
| --- | --- |
| `protected override OnPropertyChanged(AvaloniaPropertyChangedEventArgs)` | Updates the control's pseudo-classes when `Variant`, `Size` or `Icon` changes. |

## Events

`SplitButton` declares no events of its own. Use the inherited `Click` for the primary action.

## Inherited members

From Avalonia: `Content`, `Command`, `CommandParameter`, `Flyout`, `Click`, `IsEnabled`, `Padding`
and `Margin`.

## See also

- [SplitButton component](/components/split-button)
- [Button](/csharp/button)
- [Class index](/csharp/classes)
