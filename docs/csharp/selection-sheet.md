# SelectionSheet Class

A Sheet holding a single-select list, used by Dropdown in place of its popup when the window is too narrow for one.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Sheet](/csharp/sheet) → [SelectionSheet](/csharp/selection-sheet)

```csharp
public class SelectionSheet : Sheet
```

## Remarks

A popup anchored under a 38px field is a fine way to choose from a list with a mouse and a hostile one with a thumb: the rows are small, they land under the hand, and a long list runs off the bottom of a phone. The sheet answers all three — full-width rows sized for a finger, near the bottom of the screen where the thumb already is, and scrolling in its own right. Unlike a Sheet declared in a page, this one is put into the window's OverlayLayer by Show. It can be: it is created in code and owns no bindings to a DataContext it would lose on the way.

## Constructors

| Name | Description |
| --- | --- |
| `SelectionSheet()` | Initializes a new instance of the `SelectionSheet` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. |
| `SelectedItemProperty` | `StyledProperty<object?>` | Identifies the `SelectedItem` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | Gets or sets the items to choose from. |
| `ItemTemplate` | `IDataTemplate?` | Gets or sets the template used to render each item. |
| `SelectedItem` | `object?` | Gets or sets the chosen item. |

## Methods

| Name | Description |
| --- | --- |
| `Show(Visual)` | Shows the sheet in the window containing anchor. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | `EventArgs` | Occurs when an item is chosen, before the sheet closes. |

## Inherited members

From [Sheet](/csharp/sheet): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
