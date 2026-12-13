# NumericField Class

A TextField that maintains a bounded numeric value alongside its editable text.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [TextField](/csharp/text-field) → [NumericField](/csharp/numeric-field)

```csharp
public class NumericField : TextField
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var quantity = new NumericField
{
    Label = "Quantity",
    Minimum = 1,
    Maximum = 10,
    Step = 1,
    Value = 2,
};

quantity.Increase();
```

## Constructors

| Name | Description |
| --- | --- |
| `NumericField()` | Initializes a new instance of the `NumericField` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `FormatStringProperty` | `StyledProperty<string>` | Identifies the `FormatString` property. |
| `StepProperty` | `StyledProperty<double>` | Identifies the `Step` property. |
| `UpdateTriggerProperty` | `StyledProperty<NumericUpdateTrigger>` | Identifies the `UpdateTrigger` property. |
| `CultureProperty` | `StyledProperty<CultureInfo?>` | Identifies the `Culture` property. |
| `DecimalPlacesProperty` | `StyledProperty<int>` | Identifies the `DecimalPlaces` property. |
| `IsSpinEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsSpinEnabled` property. |
| `LargeStepProperty` | `StyledProperty<double>` | Identifies the `LargeStep` property. |
| `ShowStepButtonsProperty` | `StyledProperty<bool>` | Identifies the `ShowStepButtons` property. |
| `IsTextEditableProperty` | `StyledProperty<bool>` | Identifies the `IsTextEditable` property. |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. |
| `AllowMouseWheelProperty` | `StyledProperty<bool>` | Identifies the AllowMouseWheel property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowMouseWheel` | `bool` | Allows wheel stepping while focused, enabled, editable, and spin-enabled. False leaves wheel events to scrolling. |
| `Culture` | `CultureInfo?` | Gets or sets the parsing and formatting culture; null uses CurrentCulture. |
| `DecimalPlaces` | `int` | Gets or sets the value rounding precision, or -1 for no rounding. The default is `-1`. |
| `FormatString` | `string` | Gets or sets the standard numeric format used when synchronizing Value into text. The default is `"0.##"`. |
| `IsSpinEnabled` | `bool` | Enables Up/Down and Shift+Up/Down keyboard stepping. The default is `true`. |
| `LargeStep` | `double` | Gets or sets the step used with Shift+Up/Down. The default is `10`. |
| `Maximum` | `double` | Gets or sets the largest accepted value. The default is `100`. |
| `Minimum` | `double` | Gets or sets the smallest accepted value. |
| `Step` | `double` | Gets or sets the amount added or subtracted by the intent methods. The default is `1`. |
| `UpdateTrigger` | `NumericUpdateTrigger` | Gets or sets when text updates Value; Enter and CommitText always attempt a commit. |
| `Value` | `double` | Gets or sets the two-way numeric value, constrained to Minimum through Maximum. |

## Methods

| Name | Description |
| --- | --- |
| `CommitText()` | Parses and commits the current text. |
| `Decrease()` | Subtracts Step. |
| `Increase()` | Adds Step. |
| `protected virtual OnParseFailed()` | Raises ParseFailed. |
| `protected virtual OnValueCommitted()` | Raises ValueCommitted. |
| `SetNumericValue(double)` | Requests a bounded value while preserving the binding. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ParseFailed` | `EventArgs` | Occurs when submitted text cannot be parsed in the current culture. |
| `ValueCommitted` | `EventArgs` | Occurs after a numeric intent commits. |

## Inherited members

From [TextField](/csharp/text-field): see the documentation for the members it declares.

## See also

- [NumericField component](/components/numeric-field)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
