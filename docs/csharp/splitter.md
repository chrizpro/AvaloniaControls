# Splitter Class

Two panes with a divider the person drags to give more room to one.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Splitter](/csharp/splitter)

```csharp
public class Splitter : TemplatedControl
```

## Remarks

`SplitterEventArgs` carries `FirstSize` and `IsFirstCollapsed`. Put a splitter in a pane of another for three or more panes.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var splitter = new Splitter
{
    First = sidebar,
    Second = content,
    FirstSize = 220,
    IsCollapsible = true,
};
splitter.ResizeCompleted += (_, e) => settings.SidebarWidth = e.FirstSize;
```

## Constructors

| Name | Description |
| --- | --- |
| `Splitter()` | Initializes a new instance of the `Splitter` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FirstProperty` | `StyledProperty<object?>` | Identifies the `First` property. |
| `SecondProperty` | `StyledProperty<object?>` | Identifies the `Second` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `FirstSizeProperty` | `StyledProperty<double>` | Identifies the `FirstSize` property. |
| `FirstMinSizeProperty` | `StyledProperty<double>` | Identifies the `FirstMinSize` property. |
| `SecondMinSizeProperty` | `StyledProperty<double>` | Identifies the `SecondMinSize` property. |
| `IsCollapsibleProperty` | `StyledProperty<bool>` | Identifies the `IsCollapsible` property. |
| `IsFirstCollapsedProperty` | `StyledProperty<bool>` | Identifies the `IsFirstCollapsed` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `KeyboardStepProperty` | `StyledProperty<double>` | Identifies the `KeyboardStep` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActualFirstSize` | `double` | Gets the size the first pane has now. Zero while collapsed. |
| `First` | `object?` | Gets or sets the pane on the left, or on the top when vertical. |
| `FirstMinSize` | `double` | Gets or sets the smallest the first pane can be dragged to. The default is `48`. |
| `FirstSize` | `double` | Gets or sets the size of the first pane in pixels. `NaN` shares the space evenly. |
| `IsCollapsible` | `bool` | Gets or sets whether a button and a double press collapse the first pane. |
| `IsFirstCollapsed` | `bool` | Gets or sets whether the first pane is hidden. |
| `IsReadOnly` | `bool` | Gets or sets whether the divider is fixed. |
| `KeyboardStep` | `double` | Gets or sets how far an arrow key moves the divider. The default is `16`. |
| `Orientation` | `Orientation` | Gets or sets whether the panes sit side by side or stacked. |
| `Second` | `object?` | Gets or sets the pane on the right, or on the bottom. |
| `SecondMinSize` | `double` | Gets or sets the smallest the second pane can be dragged to. The default is `48`. |

## Methods

| Name | Description |
| --- | --- |
| — | No component-specific public methods. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ResizeCompleted` | `SplitterEventArgs` | Occurs when a drag, key press or collapse finishes. |

