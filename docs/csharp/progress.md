# Progress Class

Shows how far something has got, or that it is busy: a bar, a ring, a gauge or a row of segments.

**Namespace:** `AvaloniaControls.Kit.Controls`
**Assembly:** `AvaloniaControls.Kit`
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Progress](/csharp/progress)

```csharp
public class Progress : TemplatedControl
```

## Remarks

One control with several looks, so the same `Value`, `Minimum`, `Maximum` and `IsIndeterminate` work wherever it is placed. It sizes itself to its content, which lets it sit inside a `Button` as its loading indicator, in a `DataGrid` cell through `DataGridProgressColumn`, over a card, or on a page by itself.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var bar = new Progress { Label = "Uploading", ShowValue = true, Value = 42 };
var ring = new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true, Diameter = 24 };
var steps = new Progress { Variant = ProgressVariant.Segmented, SegmentCount = 4, Value = 50 };
```

## Constructors

| Name | Description |
| --- | --- |
| `Progress()` | Initializes a new instance of the `Progress` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<ProgressVariant>` | Identifies the `Variant` property. |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `IsIndeterminateProperty` | `StyledProperty<bool>` | Identifies the `IsIndeterminate` property. |
| `IsAnimationEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAnimationEnabled` property. |
| `TrackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `TrackBrush` property. |
| `ShowTrackProperty` | `StyledProperty<bool>` | Identifies the `ShowTrack` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `ValueFormatProperty` | `StyledProperty<string>` | Identifies the `ValueFormat` property. |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `SegmentCountProperty` | `StyledProperty<int>` | Identifies the `SegmentCount` property. |
| `BufferValueProperty` | `StyledProperty<double?>` | Identifies the `BufferValue` property. |
| `BufferBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `BufferBrush` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BufferBrush` | `IBrush?` | Brush for the buffered part. |
| `BufferValue` | `double?` | Amount prepared ahead of Value on a linear bar. |
| `Diameter` | `double` | Outer size of a ring or gauge. |
| `Fraction` | `double` | The proportion done, from 0 to 1. |
| `IsAnimationEnabled` | `bool` | Allows the indeterminate sweep, spin and pulse. |
| `IsIndeterminate` | `bool` | Shows that something is happening without saying how much is done. |
| `Label` | `string?` | A caption above a linear or segmented bar. |
| `Maximum` | `double` | The value at which progress is full. |
| `Minimum` | `double` | The value at which progress is empty. |
| `SegmentCount` | `int` | How many segments a segmented variant has. |
| `ShowTrack` | `bool` | Whether the faint unfilled part of a ring or gauge is drawn. |
| `ShowValue` | `bool` | Shows the value as text. |
| `StrokeThickness` | `double` | Width of the ring or gauge stroke. NaN scales it with Diameter. |
| `TrackBrush` | `IBrush?` | Brush for the unfilled part. |
| `Value` | `double` | How far along it is, kept between Minimum and Maximum. |
| `ValueFormat` | `string` | Composite format for the percentage. |
| `ValueText` | `string` | The percentage as text. |
| `Variant` | `ProgressVariant` | Which look to draw. Linear by default. |

## Methods

| Name | Description |
| --- | --- |
| `Increment(double)` | Adds an amount to determinate progress. |
| `protected virtual OnCompleted()` | Raises Completed. |
| `SetProgress(double)` | Sets determinate progress, clamps it to the range, and preserves bindings. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | Occurs when a determinate value reaches Maximum. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [Progress component](/components/progress)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
