# MeterGroup Class

A single bar divided into labeled segments, each a share of a whole, with a legend that names them.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [MeterGroup](/csharp/meter-group)

```csharp
public class MeterGroup : TemplatedControl
```

## Remarks

`MeterItem` has `Label`, `Value` and `Brush` properties and a constructor taking a label, a value and an optional brush. `MeterLegendPlacement` is `Bottom`, `Top`, `Start`, `End` or `None`.

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var meter = new MeterGroup { Maximum = 128, ValueSuffix = " GB" };
meter.Items.Add(new MeterItem("Apps", 34));
meter.Items.Add(new MeterItem("Photos", 28));
```

## Constructors

| Name | Description |
| --- | --- |
| `MeterGroup()` | Initializes a new instance of the `MeterGroup` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `LegendPlacementProperty` | `StyledProperty<MeterLegendPlacement>` | Identifies the `LegendPlacement` property. |
| `ShowValuesProperty` | `StyledProperty<bool>` | Identifies the `ShowValues` property. |
| `ValueFormatProperty` | `StyledProperty<string>` | Identifies the `ValueFormat` property. |
| `ValueSuffixProperty` | `StyledProperty<string?>` | Identifies the `ValueSuffix` property. |
| `ThicknessProperty` | `StyledProperty<double>` | Identifies the `Thickness` property. |
| `SegmentGapProperty` | `StyledProperty<double>` | Identifies the `SegmentGap` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Items` | `AvaloniaList<MeterItem>` | Gets the segments, in the order they run along the bar. |
| `LegendPlacement` | `MeterLegendPlacement` | Gets or sets where the legend sits, or `None` to hide it. |
| `Maximum` | `double` | Gets or sets the whole the segments are shares of. Zero uses their total. The default is `100`. |
| `Orientation` | `Orientation` | Gets or sets whether the bar runs across or down. |
| `SegmentGap` | `double` | Gets or sets the space between segments. The default is `2`. |
| `ShowValues` | `bool` | Gets or sets whether the legend shows each value. |
| `Thickness` | `double` | Gets or sets how thick the bar is. The default is `10`. |
| `Total` | `double` | Gets the total of all item values. |
| `ValueFormat` | `string` | Gets or sets the numeric format for legend values. The default is `0.##`. |
| `ValueSuffix` | `string?` | Gets or sets the text after each legend value. |

## Methods

| Name | Description |
| --- | --- |
| — | No component-specific public methods. |

## Events

| Name | Event data | Description |
| --- | --- | --- |

