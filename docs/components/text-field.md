# Text Field

## Overview

A single-line field with label, helper/error text, filled and outlined treatments, and the `ControlSize` ramp.

## Examples

```xml
<kit:TextField Label="Name" Text="{Binding Name}" HelperText="Shown to your team" IsClearable="True" />
```

<Example example="text-field" poster="/snapshots/fig-text-field-variants-light.png" posterDark="/snapshots/fig-text-field-variants-dark.png" :height="360" caption="The same native editing, selection, IME and keyboard behavior is retained from Avalonia TextBox." />

### Validation and disabled

`ErrorText` is the switch: a non-empty value turns the outline to the danger color and takes the
place of `HelperText`, so there is nothing to clear to show one or the other.

<Figure src="/snapshots/fig-text-field-validation-light.png" dark="/snapshots/fig-text-field-validation-dark.png" alt="A field in its error state beside a disabled field" />

```xml
<kit:TextField Label="Email"
               Text="{Binding Email}"
               HelperText="We never share it"
               ErrorText="{Binding EmailError}" />
```

To have rules fill `ErrorText` for you — required, email, a minimum length, a match with another
field — see [Validation](/validation/):

```xml
<kit:TextField Label="Email" kit:Validation.Rule="required|email" />
```

### Flushed

<Figure src="/snapshots/fig-text-field-flushed-light.png" dark="/snapshots/fig-text-field-flushed-dark.png" alt="Flushed text fields: empty, with a value, with helper text, with an error, a password field and a dropdown, each with only a line under the text" />

```xml
<kit:TextField Label="Name" Variant="Flushed" Text="{Binding Name}" />
```

`Variant="Flushed"` is for fields that sit directly on the page or inside a card or a table cell, where a box would be too much. It draws only a line under the text, flush with the surface: no fill, no outline on the other sides, no rounded corners and no side padding, so the text lines up with the label and with the content around it. The line thickens and takes the focus color when the field is focused, and turns red for an error. It never removes the focus indicator.

Flushed works with the whole family: `TextArea`, `SearchBar`, `NumericField` and a password field, and with [`Dropdown`](/components/dropdown).

### Sizes

<Figure src="/snapshots/fig-text-field-sizes-light.png" dark="/snapshots/fig-text-field-sizes-dark.png" alt="Small, medium and large text fields" />

`Size` sets the height and type together. On touch, every size is raised to the 44px target floor.

`TextField` exposes `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, and inherited `Text`, `Watermark`, `IsReadOnly`, and `IsEnabled` properties. Use `IsClearable` when clearing is a useful recovery action.

`SetText()` and `ClearText()` preserve a two-way `Text` binding. `Submit()` raises `Submitted`; set
`SubmitOnEnter` when Enter should use that path. `TextCleared`, `Submitted`, `OnTextCleared`, and
`OnSubmitted` provide event and inheritance routes for specialized fields. Multiline `TextArea`
leaves `SubmitOnEnter` off so Enter remains a newline.

### Password field

<Example example="password-field" poster="/snapshots/fig-password-field-light.png" posterDark="/snapshots/fig-password-field-dark.png" :height="360" caption="Hidden, revealed, rejected and the filled treatment. Press Show to reveal the text." />

```xml
<kit:TextField Label="Password" IsPassword="True" Text="{Binding Password}" />
```

Set `IsPassword` and the field masks what is typed, as a password box does: the text shows as dots and cannot be copied out. A **Show** and **Hide** button at the end of the field reveals the text on demand, so people can check what they typed. It has its own accessible name, "Show password" and "Hide password". Everything else is the text field you already know: label, helper and error text, filled or outlined, sizes, and validation.

`IsPasswordRevealed` is the reveal state and binds two-way. To reveal from a control of your own, turn the built-in button off with `ShowRevealButton="False"` and bind the state:

```xml
<kit:TextField Label="Password" IsPassword="True" ShowRevealButton="False"
               Text="{Binding Password}" IsPasswordRevealed="{Binding ShowPassword}" />
<kit:CheckBox Content="Show password" IsChecked="{Binding ShowPassword}" />
```

`Reveal()`, `Conceal()` and `ToggleReveal()` change the state without replacing a binding, and return whether it changed. They do nothing, and return false, when the field is not a password field. `RevealChanged` reports the change. For a confirmation field, use the `matches` validation rule: `kit:Validation.Rule="required|matches:Password"`.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

### Character count

<Figure src="/snapshots/fig-text-field-extras-light.png" dark="/snapshots/fig-text-field-extras-dark.png" alt="Text fields with a character counter, one over its limit in red, and masked phone and card number fields" />

```xml
<kit:TextField Label="Bio" MaxLength="80" ShowCharacterCount="True" />
```

`ShowCharacterCount` shows "17 / 80" under the field when `MaxLength` is set. The count turns red when the text reaches the limit.

### Mask

```xml
<kit:TextField Label="Phone" Mask="(000) 000-0000" />
```

`Mask` formats the text as the user types. A `0` is a digit, `A` is a letter, `*` is a letter or digit, and every other character is a literal that is filled in for the user. `Text` holds the formatted value, such as "(555) 123-4567", and `UnmaskedText` holds only what the user typed, "5551234567".

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ShowCharacterCount` | `bool` | `false` | Shows the length against `MaxLength` under the field. |
| `CharacterCountText` | `string` | — | The counter text, such as "17 / 80". |
| `Mask` | `string?` | `null` | Input pattern: `0` digit, `A` letter, `*` letter or digit, anything else literal. |
| `UnmaskedText` | `string` | — | The text without the mask's literal characters. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined, filled, or flushed: a line under the text and nothing else. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. |
| `IsClearable` | `bool` | `false` | Shows a clear action while text is present. |
| `SubmitOnEnter` | `bool` | `false` | Whether Enter invokes Submit instead of being ignored. |
| `Text` | `string?` | `null` | Inherited from TextBox. |
| `IsPassword` | `bool` | `false` | Masks the text as dots and adds a Show and Hide button. The text cannot be copied out. |
| `IsPasswordRevealed` | `bool` | `false` | Whether a password field shows its text instead of masking it. Binds two-way. |
| `ShowRevealButton` | `bool` | `true` | Shows the Show and Hide button in a password field. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. |
| `Conceal()` | `bool` | Masks the password text. |
| `Reveal()` | `bool` | Shows the password text. |
| `SetText(string? text)` | `void` | Replaces the text without replacing an existing binding. |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. |
| `ToggleReveal()` | `bool` | Toggles a password field between masked and revealed. False when it is not a password field. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through ClearText. |
| `Submitted` | `EventArgs` | Raised when Submit is invoked. |
| `TextChanged` | `TextChangedEventArgs` | Inherited from TextBox. |
| `RevealChanged` | `EventArgs` | Raised after a password field's reveal state changes. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|TextField`. Entries written as `TextField:state` are selector forms: append the pseudo-class to the type selector, such as `kit|TextField:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:show-count`, `:over-limit` | Pseudo-classes for the character counter. |
| `KitBrushPrimaryText` | The Show and Hide button of a password field. |
| `TextField:password`, `TextField:revealed`, `TextField:reveal-button` | State selectors maintained by the control; use them in styles to customize a password field. |
| `TextField:field-outlined`, `:field-filled`, `:field-flushed` | State selectors maintained by the control; use them in styles to customize a variant. |
| `TextField` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitControlHeightLg` | Control Height Lg theme metric. |
| `KitControlHeightMd` | Control Height Md theme metric. |
| `KitControlHeightSm` | Control Height Sm theme metric. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `TextField:clearable` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:error` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:field-filled` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:field-outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:has-helper` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:has-text` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:large` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `TextField:small` | State selector maintained by the control; use it in styles to customize that state. |
