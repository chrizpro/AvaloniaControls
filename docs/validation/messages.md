# Messages and styling

A failed rule produces a message. This page is about the three questions that follow: what it says,
where it appears, and how to style the control around it.

## What it says

Each rule has default wording, shown in [the catalogue](/validation/rules#the-built-ins). To use
your own, set `Message` on the rule. `{0}` in a message is the field's name.

```xml
<kit:TextField Label="Email">
    <kit:Validation.Rules>
        <kit:RequiredRule Message="Tell us where to send the receipt." />
        <kit:EmailRule Message="{Binding Strings.NotAnEmail}" />
    </kit:Validation.Rules>
</kit:TextField>
```

`Message` is bindable, so a translated string reaches a rule through a binding like any other.

### How a field is named

`{0}` is filled from the first of these that is set:

1. `kit:Validation.Name` on the field.
2. The control's `Label`.
3. The control's `Name`.
4. The words "This field".

So most fields need nothing — a `TextField` labelled Email says *Email is required.* — and the
exceptions are the controls that have no label of their own. A check box needs one:

```xml
<kit:CheckBox Content="I agree to the terms" kit:Validation.Name="The terms" kit:Validation.Rule="required" />
```

Without it that would read "This field must be checked."

<Figure src="/snapshots/fig-validation-messages-light.png" dark="/snapshots/fig-validation-messages-dark.png" alt="Four fields showing the rule's wording, a custom message, a name from Validation.Name, and an application error that sits above the rules" caption="The rule's wording; your own; a name when there is no Label; and an application's own ErrorText, which wins." />

## Where it appears

The message goes where the control already shows errors, so a validated control looks like every
other control in the library.

| Control | Where the message goes |
| --- | --- |
| `TextField`, `TextArea`, `PasswordField`, `SearchBar`, `NumericField` | `ErrorText`, beneath the field. |
| `Dropdown`, `Slider`, `RichTextEditor` | `ErrorText`. |
| `DateField`, `TimeField`, `ColorField` | `ErrorText`. |
| Anything else | The `invalid` class, and `Validation.Error`. Pair it with a `ValidationMessage`. |

Beyond the text, every field exposes the message as `kit:Validation.Error`, and a form lists them in
`Form.Errors`.

### A message you set yourself wins

If you set `ErrorText` yourself — a server's "that address is already registered" — it is shown
**instead of** the rules' message for as long as it is not empty. Clear it, and the rules' message
returns if it is still true.

```csharp
EmailField.ErrorText = "That address is already registered.";   // shown, whatever the rules say
EmailField.ClearValue(TextField.ErrorTextProperty);              // the rules speak again
```

This also holds when `ErrorText` is **bound** to a view-model property. While that property is
null or empty the rules' message shows through; when it holds text, that text shows; when it is
cleared, the rules' message returns:

```xml
<kit:TextField Label="Email"
               Text="{Binding Email}"
               ErrorText="{Binding EmailServerError}"
               kit:Validation.Rule="required|email" />
```

### With `INotifyDataErrorInfo`

Avalonia's own binding validation is separate and untouched. If your view model implements
`INotifyDataErrorInfo`, the errors it reports reach the control through the binding as they always
did, and show in the same places. Rules and model errors can both be in play on one field; the model's
`ErrorText`-style message wins when it has one, by the same rule as above.

Use rules for what belongs to the form — *the box was ticked, the confirmation matches* — and the
model for what belongs to the data — *this email is already registered*. [A validated settings form](/recipes/settings-form)
takes the model route.

## `ValidationMessage`

A control with no `ErrorText` still needs somewhere to show its words. `ValidationMessage` shows one
field's message, and takes no space when there is none:

```xml
<StackPanel Spacing="4">
    <kit:CheckBox x:Name="Terms" Content="I agree to the terms" kit:Validation.Rule="required" />
    <kit:ValidationMessage For="{Binding #Terms}" />
</StackPanel>
```

`For` is the control to watch. Its `Text` and visibility follow `Validation.Error`.

## Styling an invalid control

Every field with a message has the `invalid` class. The library uses it to outline the controls
that have no error slot of their own:

| Control | What `invalid` does |
| --- | --- |
| `CheckBox` | Outlines the box in the danger colour while it is unchecked. |
| `Switch` | Outlines the track while it is off. |
| `Stepper` | Outlines the whole control. |
| `PinField` | Outlines each box. |
| `FileUpload` | Turns the dashed outline of the drop zone red. |

For anything else, or to change the look, select on it:

```xml
<Style Selector="kit|Chip.invalid">
    <Setter Property="BorderBrush" Value="{DynamicResource KitBrushDanger}" />
</Style>

<Style Selector="kit|DataGrid.invalid">
    <Setter Property="BorderBrush" Value="{DynamicResource KitBrushDanger}" />
</Style>
```

Use the danger tokens rather than a colour, as the library does, so the style follows both theme
variants.

<Figure src="/snapshots/fig-validation-controls-light.png" dark="/snapshots/fig-validation-controls-dark.png" alt="A dropdown, numeric field, date field, check box, PIN field and stepper, each showing a validation error in its own way" caption="Six controls, six places for a message. The check box uses a ValidationMessage." />

## The messages of a whole form

`Form.Errors` is the list of every message with the field it belongs to, and `ValidationSummary`
renders it. [Forms](/validation/forms#the-summary) covers both.
