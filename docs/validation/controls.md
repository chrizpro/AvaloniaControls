# Supported controls

A rule judges **a value**, and which value depends on the control. The library knows the property
each of its controls is for; for anything else you name it.

<Figure src="/snapshots/fig-validation-controls-light.png" dark="/snapshots/fig-validation-controls-dark.png" alt="A dropdown, numeric field, date field, check box, OTP field and numeric field with step buttons, each showing a validation error" caption="Six controls, each showing its error in its own way." />

## What each control is judged on

| Control | Value judged | Counts as empty |
| --- | --- | --- |
| `TextField`, `TextArea`, `SearchBar`, `OtpField`, `RichTextEditor` | `Text` | blank or whitespace |
| `NumericField` | `Value` | never — a number is always something; use `range` |
| `Dropdown`, `SegmentedControl`, `BottomNavigation`, `Tabs`, any `ListBox`/`ComboBox` | `SelectedItem` | nothing selected |
| `CheckBox`, `Switch`, `Chip`, any toggle | `IsChecked` | unchecked |
| `Slider`, `Dial`, any `RangeBase` | `Value` | never |
| `Rating` | `Value` | never — use `range:1,5` to require a rating |
| `DateTimeField`, `TimeField` | `SelectedDate` (with its time when `IncludeTime` is on), `SelectedTime` | none chosen |
| `Autocomplete`, `TagsInput` | single selected item or multiple selected items | no selection |
| `TreeSelect` | single selected key or included keys | no selection |
| `Slider` with `IsRange` | endpoint pair | never; use a custom bound rule |
| `DateRangeField`, `TimeRangeField`, `DateTimeRangeField` | accepted endpoint pair | both endpoints absent |
| `ColorField` | `Color` | never |
| `FileUpload` | the list of files | no files |
| `PickList` | the chosen items | none chosen |

"Never empty" means `required` has nothing to catch. Use `range` for a number, or
a [custom rule](/validation/custom-rules) for a meaning of your own — "a rating of at least 3".

## When each one is checked

Text controls are checked on leaving the field; every other control is checked as the choice is made.
Two of them edit a collection in place rather than replacing a property, and are checked as it
changes:

- `FileUpload` is rechecked when a file is added or removed.
- `PickList` is rechecked as items move across, and as they are reordered.
- Multiple `Autocomplete` and `TreeSelect` values are rechecked as selection collections change.

[The exact rules](/validation/modes#exactly-when-each-one-runs) are on the modes page.

## Any other control

Point `kit:Validation.ValueProperty` at the property to judge:

```xml
<kit:DataGrid ItemsSource="{Binding Orders}"
              SelectionMode="Multiple"
              kit:Validation.ValueProperty="{x:Static kit:DataGrid.SelectedItemProperty}"
              kit:Validation.Rule="required"
              kit:Validation.Name="An order" />
```

Any Avalonia property works, on any control. The value is read when a rule runs, and a change to
that property is what triggers a check, exactly as it is for the built-in controls.

A control with no `ErrorText` shows its problem through the `invalid` class and `Validation.Error`
— [Messages and styling](/validation/messages#styling-an-invalid-control) shows how to put it on
screen.

## Rules and meaning

A few combinations are worth knowing, because they are what people reach for:

| You want | Control | Rule |
| --- | --- | --- |
| "Accept the terms" | `CheckBox` | `required` |
| "Choose a country" | `Dropdown` | `required` |
| "Pick at least two" | `PickList` | `min:2` |
| "Attach a CV" | `FileUpload` | `required` |
| "At most three attachments" | `FileUpload` | `max:3` |
| "A rating between 1 and 5" | `Rating` | `range:1,5` |
| "Enter the six-digit code" | `OtpField` | `min:6` — or `pattern:\d{6}` |
| "Pick a due date" | `DateTimeField` | `required` |
| "A quantity of at least one" | `NumericField` with step buttons | `range:1,` |

## Not supported

A control that computes its value from several properties, or whose value is not a single property,
cannot be judged without a [custom rule](/validation/custom-rules) that reads it. A `ColorPicker`
(unlike a `ColorField`) is not mapped by default; point `ValueProperty` at `ColorPicker.ColorProperty`
if you want it checked.
