# NumericValueChangingEventArgs Class

Cancelable arguments for a requested numeric value.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs?view=net-9.0) → [NumericValueChangingEventArgs](/csharp/numeric-value-changing-event-args)

```csharp
public sealed class NumericValueChangingEventArgs : CancelEventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new NumericField();
control.ValueChanging += (sender, e) =>
{
    // e is a NumericValueChangingEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `NewValue` | `double` | The requested value, already clamped to the range. |
| `OldValue` | `double` | The value before the request. |


## Used by

- [`NumericField.ValueChanging`](/csharp/numeric-field)
