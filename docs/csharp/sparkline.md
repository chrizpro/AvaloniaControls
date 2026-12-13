# Sparkline Class

A small chart without axes, for showing a trend alongside a number or label.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Sparkline](/csharp/sparkline)

```csharp
public class Sparkline : Avalonia.Controls.Primitives.TemplatedControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var trend = new Sparkline
{
    Values = new double[] { 3, 5, 4, 8, 6 },
    Kind = SparklineKind.Line,
    ShowLastPoint = true,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Sparkline()` | Initializes a new instance of the `Sparkline` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ValuesProperty` | `StyledProperty<IReadOnlyList<double>?>` | Identifies the `Values` property. |
| `KindProperty` | `StyledProperty<SparklineKind>` | Identifies the `Kind` property. |
| `StrokeProperty` | `StyledProperty<IBrush?>` | Identifies the `Stroke` property. |
| `FillProperty` | `StyledProperty<IBrush?>` | Identifies the `Fill` property. |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `ShowLastPointProperty` | `StyledProperty<bool>` | Identifies the `ShowLastPoint` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Fill` | `IBrush?` | Gets or sets the area fill, used only for Area. |
| `Kind` | `SparklineKind` | Gets or sets the line, Area, or Bar treatment. |
| `ShowLastPoint` | `bool` | Gets or sets whether a dot marks the newest value in line and area treatments. The default is `true`. |
| `Stroke` | `IBrush?` | Gets or sets the line or column color. |
| `StrokeThickness` | `double` | Gets or sets the width of the line in pixels. The default is `2.5`. |
| `Values` | `IReadOnlyList<double>?` | Gets or sets the ordered values to plot. |

## Methods

| Name | Description |
| --- | --- |
| `Refresh()` | Redraws after values in a non-notifying collection are edited in place. |

## Inherited members

From [Avalonia.Controls.Primitives.TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [Sparkline component](/components/sparkline)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
