# Validation (attached properties)

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Declaration:** `public static class Validation`

The static class that attaches rules to a control and reads the result. Every property here is an
attached Avalonia property, so each can be set in XAML as `kit:Validation.Name="…"`, bound, styled,
and read with the usual `Get…`/`Set…` pair.

## Attached properties

<Api :rows="[
  { name: 'Rules', type: 'ValidationRuleCollection?', default: 'null', summary: 'The rules on a field, in the order they are checked. Created on first use by GetRules. Setting it makes the control a field.' },
  { name: 'Rule', type: 'string?', default: 'null', summary: 'The same rules in short form: required|email|min:8. Setting it replaces the contents of Rules.' },
  { name: 'Mode', type: 'ValidationMode', default: 'Eager', summary: 'When the field checks itself. Inherited: set it on a form or any parent to cover everything inside.' },
  { name: 'Name', type: 'string?', default: 'null', summary: 'The field name used in messages. Falls back to the control Label, then its Name, then the words This field.' },
  { name: 'ValueProperty', type: 'AvaloniaProperty?', default: 'null', summary: 'The property whose value the rules judge. Defaults to the one the control type is for.' },
  { name: 'Error', type: 'string?', default: 'null', summary: 'The current message, or null when the field is valid or has not been checked. Maintained by the library.' },
  { name: 'IsValidating', type: 'bool', default: 'false', summary: 'True while an asynchronous rule on the field is waiting. Maintained by the library.' },
  { name: 'IsTouched', type: 'bool', default: 'false', summary: 'True once the field has had focus and lost it. Maintained by the library.' },
  { name: 'IsDirty', type: 'bool', default: 'false', summary: 'True while the value differs from the one the field started with. Maintained by the library.' },
  { name: 'IsValid', type: 'bool', default: 'true', summary: 'Whether the field passes its synchronous rules right now, shown or not. Maintained by the library.' },
  { name: 'DependsOn', type: 'string?', default: 'null', summary: 'Names, separated by commas, of other fields a function rule reads, so this field is checked again when one changes.' },
]" />

Error, IsValidating, IsTouched, IsDirty and IsValid are written by the library. Read and bind to them; do not set them.

The `invalid` style class is also maintained: it is present on a field exactly while `Error` is not
null.

## Methods

<Api kind="methods" :rows="[
  { name: 'GetRules(control)', type: 'ValidationRuleCollection', summary: 'The control rules, creating an empty collection and making the control a field if it had none.' },
  { name: 'SetRules(control, rules)', type: 'void', summary: 'Replaces the control rules.' },
  { name: 'AddRules<T>(control, params ValidationRule[] rules)', type: 'T', summary: 'Adds rules to the end and returns the control, so it can wrap a constructor.' },
  { name: 'GetRule(control) / SetRule(control, text)', type: 'string? / void', summary: 'Reads or sets the short form. Setting parses the text and replaces the rules; an unknown rule throws FormatException.' },
  { name: 'GetMode(control) / SetMode(control, mode)', type: 'ValidationMode / void', summary: 'Reads or sets the interaction mode, inherited by descendants.' },
  { name: 'GetName(control) / SetName(control, name)', type: 'string? / void', summary: 'Reads or sets the field name used in messages.' },
  { name: 'GetValueProperty(control) / SetValueProperty(control, property)', type: 'AvaloniaProperty? / void', summary: 'Reads or sets the property judged.' },
  { name: 'GetError(control)', type: 'string?', summary: 'The current message.' },
  { name: 'GetIsValidating(control)', type: 'bool', summary: 'Whether an asynchronous rule is waiting.' },
  { name: 'GetIsTouched(control)', type: 'bool', summary: 'Whether the field has been left.' },
  { name: 'GetIsDirty(control)', type: 'bool', summary: 'Whether the value differs from its starting value.' },
  { name: 'GetIsValid(control)', type: 'bool', summary: 'Whether the synchronous rules pass right now, without anything having been shown.' },
  { name: 'GetDependsOn(control) / SetDependsOn(control, names)', type: 'string? / void', summary: 'Reads or sets the other fields a function rule reads.' },
  { name: 'FindField(control, name)', type: 'Control?', summary: 'Finds another field by Name, Validation.Name or label in the same Form, then by Name in the form, then in the XAML name scope.' },
  { name: 'DisplayName(control)', type: 'string', summary: 'The name messages use for the control.' },
  { name: 'Validate(control)', type: 'bool', summary: 'Checks the synchronous rules now, whatever the mode, and shows the result. Asynchronous rules are started, without the debounce, and not awaited. Returns whether the synchronous rules pass; true for a control with no rules.' },
  { name: 'ValidateAsync(control)', type: 'Task<bool>', summary: 'As Validate, but waits for the asynchronous rules and returns whether all of them pass.' },
  { name: 'Reset(control)', type: 'void', summary: 'Clears the message and forgets that the field was touched or changed, and takes its current value as the starting value. Cancels a check that is waiting.' },
  { name: 'ReadValue(control)', type: 'object?', summary: 'The value the rules would be given: the resolved property, or null if the control type is not mapped.' },
  { name: 'ResolveValueProperty(control)', type: 'AvaloniaProperty?', summary: 'The property that holds the value: ValueProperty if set, otherwise the one the control type is for.' },
]" />

## Which property a control is judged on

`ResolveValueProperty` returns, in order: the `ValueProperty` you set; then by control type:

| Type | Property |
| --- | --- |
| `NumericField` | `Value` |
| `RichTextEditor` | `Text` |
| `TextBox` and everything derived (`TextField`, `TextArea`, `SearchBar`, `OtpField`) | `Text` |
| `FileUpload` | none: the list of files is read directly |
| `PickList` | `TargetItems` |
| `DateTimeField` / `TimeField` / `ColorField` | `SelectedDate` / `SelectedTime` / `Color` |
| `Rating` | `Value` |
| `ToggleButton` and everything derived (`CheckBox`, `Switch`, `Chip`) | `IsChecked` |
| `RangeBase` and everything derived (`Slider`, `Dial`) | `Value` |
| `SelectingItemsControl` and everything derived (`Dropdown`, `SegmentedControl`, `Tabs`) | `SelectedItem` |
| anything else | none: set `ValueProperty` |

The table is checked top to bottom, so `NumericField` (a `TextBox`) is judged on `Value`, not `Text`.

## Behaviors worth knowing

- **Setting `Rules` or `Rule` makes the control a field.** A control with neither is invisible to
  validation and to any `Form`.
- **`Rule` replaces; `AddRules` appends.** Do not call `SetRule` after `AddRules` on the same control
  unless replacing is what you mean.
- **`Validate` on a field with no rules returns true** and shows nothing.
- **`Mode` is inherited**, so `SetMode(form, …)` covers every field inside the form. A field's own
  value wins over an inherited one.
- **The message is written to the control `ErrorText`** when it has one (the text field family,
  `Dropdown`, `Slider`, `RichTextEditor`, the date, time and color fields), at a lower priority than
  a value you set; otherwise to `DataValidationErrors`. See [Messages and styling](/validation/messages).

## Example

```csharp
var email = Validation.AddRules(new TextField { Label = "Email" }, new RequiredRule(), new EmailRule());
Validation.SetMode(email, ValidationMode.Aggressive);

if (!Validation.Validate(email))
    email.Focus();

var message = Validation.GetError(email);            // "Email is required."
```

## See also

- [Rule classes](/validation/api/rules) · [Form and its companions](/validation/api/form) · [Supporting types](/validation/api/types)
- [Messages and styling](/validation/messages) · [Supported controls](/validation/controls)
