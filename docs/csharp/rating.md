# Rating Class

An accessible, keyboard-operable rating selector rendered as a row of stars.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Rating](/csharp/rating)

```csharp
public class Rating : TemplatedControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var rating = new Rating
{
    Maximum = 5,
    Value = 3,
    AllowClear = true,
};

rating.RatingCommitted += (_, _) => System.Diagnostics.Debug.WriteLine(rating.Value);
```

## Constructors

| Name | Description |
| --- | --- |
| `Rating()` | Initializes a new instance of the `Rating` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowClearProperty` | `StyledProperty<bool>` | Identifies the `AllowClear` property. |
| `ToggleOnClickProperty` | `StyledProperty<bool>` | Identifies the `ToggleOnClick` property. |
| `ActiveBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ActiveBrush` property. |
| `InactiveBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `InactiveBrush` property. |
| `SymbolGeometryProperty` | `StyledProperty<Geometry?>` | Identifies the `SymbolGeometry` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `MaximumProperty` | `StyledProperty<int>` | Identifies the `Maximum` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `CanRateProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanRate` property. |
| `AllowHalfProperty` | `StyledProperty<bool>` | Identifies the `AllowHalf` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActiveBrush` | `IBrush?` | Gets or sets the custom brush for selected symbols. The default is `null`. |
| `AllowClear` | `bool` | Gets or sets whether the user can clear the rating back to zero. The default is `true`. |
| `AllowHalf` | `bool` | Gets or sets whether half-star values can be selected. |
| `CanRate` | `Func<double, bool>?` | Gets or sets the composable policy for user and imperative rating requests. |
| `InactiveBrush` | `IBrush?` | Gets or sets the custom brush for unselected symbols. The default is `null`. |
| `IsReadOnly` | `bool` | Gets or sets whether the control is display-only. |
| `Maximum` | `int` | Gets or sets the number of available rating steps. The default is `5`. |
| `Size` | `ControlSize` | Gets or sets the visual size of the stars. The default is `ControlSize.Medium`. |
| `SymbolGeometry` | `Geometry?` | Gets or sets the custom vector geometry replacing the star. The default is `null`. |
| `ToggleOnClick` | `bool` | Gets or sets whether clicking the selected rating clears it. It has an effect only when AllowClear is enabled. The default is `false`. |
| `Value` | `double` | Gets or sets the selected value, constrained from zero through Maximum. |

## Methods

| Name | Description |
| --- | --- |
| `ClearRating()` | Clears the rating to zero. |
| `protected virtual OnRatingCommitted()` | Raises RatingCommitted. |
| `SetRating(double)` | Requests a rating between zero and Maximum. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RatingCommitted` | `EventArgs` | Occurs after a rating request commits. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [Rating component](/components/rating)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
