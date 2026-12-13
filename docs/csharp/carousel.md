# Carousel Class

Full-width pages shown one at a time, moved between by swiping, with dots, optional arrows and optional automatic movement.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [Avalonia.Controls.Carousel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Carousel) → [Carousel](/csharp/carousel)

```csharp
public class Carousel : Avalonia.Controls.Carousel
```

## Remarks

Derives from Avalonia's Carousel, so items, selection and the transition are the framework's.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var carousel = new Carousel
{
    IsLooping = true,
    ShowIndicator = true,
    Items = { new TextBlock { Text = "One" }, new TextBlock { Text = "Two" } },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Carousel()` | Initializes a new instance of the `Carousel` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ShowIndicatorProperty` | `StyledProperty<bool>` | Identifies the `ShowIndicator` property. |
| `IsLoopingProperty` | `StyledProperty<bool>` | Identifies the `IsLooping` property. |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `ShowArrowsProperty` | `StyledProperty<bool>` | Identifies the `ShowArrows` property. |
| `AutoPlayProperty` | `StyledProperty<bool>` | Identifies the `AutoPlay` property. |
| `AutoPlayIntervalProperty` | `StyledProperty<TimeSpan>` | Identifies the `AutoPlayInterval` property. |
| `IsPausedProperty` | `StyledProperty<bool>` | Identifies the `IsPaused` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Gets or sets the optional composable policy for imperative and swipe page selection. |
| `IsLooping` | `bool` | Gets or sets whether next/previous navigation wraps at either end. |
| `ShowIndicator` | `bool` | Gets or sets whether the row of dots is shown. The default is `true`. |

## Methods

| Name | Description |
| --- | --- |
| `MoveNext()` | Moves forward, wrapping when IsLooping is true. |
| `MovePrevious()` | Moves backward, wrapping when IsLooping is true. |
| `MoveTo(int)` | Moves to a page by index. |
| `protected virtual OnPageChanged(IndexSelectionChangedEventArgs)` | Raises PageChanged. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `PageChanged` | `IndexSelectionChangedEventArgs` | Occurs after the current page changes. |

## Inherited members

From [Carousel](/csharp/carousel): see the documentation for the members it declares.

## See also

- [Carousel component](/components/carousel)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
