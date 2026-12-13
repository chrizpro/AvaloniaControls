# Validation Class

Validation for any form control, as attached properties: rules, when they run, and where the message goes.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [Validation](/csharp/validation)

```csharp
public static class Validation
```

## Remarks

A field is anything with rules attached. Its value is read from the property that control is for — Text on a text field, SelectedItem on a dropdown, IsChecked on a check box, Value on a slider — or from ValuePropertyProperty when that is set. A failed rule's message goes where the control already shows errors: ErrorText on the controls that have one, set beneath any value you set yourself, so a server error you assign still wins. Every field also gets the invalid class and a readable Validation.Error, for a control that has nowhere of its own to show a message — pair it with a ValidationMessage.

## Constructors

| Name | Description |
| --- | --- |
| `Validation()` | Initializes a new instance of the `Validation` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `RulesProperty` | `AttachedProperty<ValidationRuleCollection?>` | Identifies the `Rules` property. |
| `RuleProperty` | `AttachedProperty<string?>` | Identifies the `Rule` property. |
| `ModeProperty` | `AttachedProperty<ValidationMode>` | Identifies the `Mode` property. |
| `NameProperty` | `AttachedProperty<string?>` | Identifies the `Name` property. |
| `ValuePropertyProperty` | `AttachedProperty<AvaloniaProperty?>` | Identifies the `ValueProperty` property. |
| `ErrorProperty` | `AttachedProperty<string?>` | Identifies the `Error` property. |
| `IsValidatingProperty` | `AttachedProperty<bool>` | Identifies the `IsValidating` property. |
| `IsTouchedProperty` | `AttachedProperty<bool>` | Identifies the `IsTouched` property. |
| `IsDirtyProperty` | `AttachedProperty<bool>` | Identifies the `IsDirty` property. |
| `IsValidProperty` | `AttachedProperty<bool>` | Identifies the `IsValid` property. |
| `DependsOnProperty` | `AttachedProperty<string?>` | Identifies the `DependsOn` property. |

## Methods

| Name | Description |
| --- | --- |
| `DisplayName(Control)` | The name a field goes by in messages: its Validation.Name, its label, or its Name. |
| `FindField(Control, string)` | Finds another field by name: in the same Form, or in the same XAML name scope. |
| `GetDependsOn(Control)` | Gets the other fields this field's rules read. |
| `GetError(Control)` | The field's current message, or null when it is valid or has not been checked. |
| `GetIsDirty(Control)` | Whether the field's value differs from the one it started with. |
| `GetIsTouched(Control)` | Whether the field has had focus and lost it. |
| `GetIsValid(Control)` | Whether the field passes its synchronous rules right now, shown or not. |
| `GetIsValidating(Control)` | Whether an asynchronous rule on the field is still waiting. |
| `GetMode(Control)` | Gets when the field checks itself. |
| `GetName(Control)` | Gets the field's name in messages. |
| `GetRule(Control)` | Gets rules in short form. |
| `GetRules(Control)` | The field's rules, created on first use. |
| `GetValueProperty(Control)` | Gets the property validated. |
| `ReadValue(Control)` | The value a field is judged on. |
| `Reset(Control)` | Clears a field's message and forgets that it was touched or changed. Its current value becomes the one it is compared with from now on. |
| `ResolveValueProperty(Control)` | Which property holds a control's value: the override if set, otherwise the one its type is for. |
| `SetDependsOn(Control, string?)` | Names the other fields a rule written as a function reads, so this field is checked again when one changes. |
| `SetMode(Control, ValidationMode)` | Sets when the field, or every field inside this control, checks itself. |
| `SetName(Control, string?)` | Sets the field's name in messages. |
| `SetRule(Control, string?)` | Sets rules in short form: required\|email\|min:8. |
| `SetRules(Control, ValidationRuleCollection?)` | Replaces the field's rules. |
| `SetValueProperty(Control, AvaloniaProperty?)` | Sets the property validated, for a control the default guess does not know. |
| `Validate(Control)` | Checks a field's rules now, whatever its mode, and shows the result. |
| `ValidateAsync(Control)` | Checks a field's rules now, waiting for any asynchronous ones, and shows the result. |

## See also

-[AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
