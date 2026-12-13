# Numeric Field

## Overview

A field for a bounded editable number.

## Examples

```xml
<kit:NumericField Label="Quantity" Value="{Binding Quantity}" Minimum="1" Maximum="10" />
```

<Example example="numeric-field" poster="/snapshots/fig-numeric-field-light.png" posterDark="/snapshots/fig-numeric-field-dark.png" :height="620" />

`Value` is two-way and constrained to `Minimum` through `Maximum`; `FormatString` controls how a committed value is rendered. It inherits the field family’s labels, support/error text, variants, and sizes.

`Step` drives `Increase()` and `Decrease()`. `SetNumericValue()` clamps and commits from code, while
`CommitText()` parses the current text using the current culture. `ValueCommitted` observes a
successful intent and `ParseFailed` separates invalid input from an unchanged value; derived fields
can override the corresponding protected hooks.

```xml
<kit:NumericField Label="Budget" Maximum="100000" FormatString="N0" Value="{Binding Budget}" />
<kit:NumericField Label="Tax rate" FormatString="0.0" Variant="Filled" Value="{Binding TaxRate}" />
```

Set `Maximum` before `Value` in XAML when the value is above the default maximum of 100: the value
is clamped as it is set.

### Step buttons and counters

<Example example="numeric-field-stepper" poster="/snapshots/fig-numeric-field-stepper-light.png" posterDark="/snapshots/fig-numeric-field-stepper-dark.png" :height="600" caption="A counter with typing turned off, and a field that can be typed or stepped." />

```xml
<!-- A counter: only the buttons and arrow keys change it -->
<kit:NumericField ShowStepButtons="True" IsTextEditable="False"
                  Minimum="1" Maximum="8" Value="{Binding Guests}" />

<!-- Step buttons on a field you can still type into -->
<kit:NumericField Label="Quantity" ShowStepButtons="True" Step="0.5" FormatString="0.0"
                  Value="{Binding Quantity}" />
```

`ShowStepButtons` adds a minus button before the number and a plus button after it, each moving the
value by `Step` and disabling itself at its end of the range. With `IsTextEditable="False"` as well,
you get the compact counter for quantities, guests and copies, where two taps beat typing. The
buttons are 44px wide on touch and use the field's leading and trailing slots, so they replace any
`LeadingContent` or `TrailingContent` you set.

`CanChangeValue` is a policy evaluated before an imperative change commits, and `ValueChanging`
raises a cancelable `NumericValueChangingEventArgs` first. Both apply to `Increase`, `Decrease`,
`SetNumericValue` and the buttons. Override `OnValueChanging` for a reusable specialization.

### Commit timing, culture, precision, and keyboard

```xml
<kit:NumericField Label="Amount" Minimum="-1000" Maximum="1000"
                  UpdateTrigger="LostFocus" DecimalPlaces="2"
                  Step="0.25" LargeStep="10" FormatString="N2" />
```

`UpdateTrigger` is `PropertyChanged` (default), `LostFocus`, or `Explicit`. Live edits preserve
intermediate text such as `12.`. Enter and `CommitText()` always attempt a commit and format
the result. Escape restores text from the current value; live mode has already updated that value.
Invalid text remains editable and raises `ParseFailed` when a commit is attempted.

Set `Culture = CultureInfo.GetCultureInfo("de-DE")` from C# to parse commas as decimal separators;
null uses the current culture. Culture-specific thousands separators and scientific notation are
accepted. NaN and infinity are rejected. Use a standard numeric format that can be parsed back;
currency symbols and percent suffixes require an application-specific editor.

`DecimalPlaces` rounds the value away from zero at midpoints before clamping; -1 disables rounding.
`FormatString` controls display precision separately. Changes to bounds or precision re-coerce the
current value. Bounds must be finite; steps must be finite and positive.

Up/Down adds/subtracts `Step`, and Shift+Up/Down uses `LargeStep`. Set `IsSpinEnabled="False"`
to disable keyboard spinning. Read-only and disabled fields reject commit and step intents.
`ValueCommitted` fires when an intent changes the numeric value; a valid unchanged commit succeeds
without that event. `Submitted` fires only after successful parsing through `Submit()`.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AllowMouseWheel` | `bool` | `false` | Allows wheel stepping while focused, enabled, editable, and spin-enabled. False leaves wheel events to scrolling. |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Composable policy evaluated before an imperative change commits. |
| `Culture` | `CultureInfo?` | `null` | Parsing/formatting override; null uses CurrentCulture. |
| `DecimalPlaces` | `int` | `-1` | Rounding precision clamped to -1–15; -1 disables rounding. |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. |
| `FormatString` | `string` | `0.##` | Standard numeric format used when synchronizing Value into text. |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. |
| `IsClearable` | `bool` | `false` | Shows a clear action while text is present. |
| `IsEnabled` | `bool` | `true` | Enables interaction and numeric intents. |
| `IsReadOnly` | `bool` | `false` | Prevents editing and numeric intents. |
| `IsSpinEnabled` | `bool` | `true` | Enables keyboard arrow stepping. |
| `IsTextEditable` | `bool` | `true` | Whether the number can be typed. Turn it off with `ShowStepButtons` for a counter. |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. |
| `LargeStep` | `double` | `10` | Shift+Up/Down step, finite and positive. |
| `Maximum` | `double` | `100` | Largest accepted value. |
| `Minimum` | `double` | `0` | Smallest accepted value. |
| `ShowStepButtons` | `bool` | `false` | Shows a minus button before the number and a plus button after it. They replace any leading and trailing content. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. |
| `Step` | `double` | `1` | Amount added or subtracted by the intent methods. |
| `SubmitOnEnter` | `bool` | `false` | Whether Enter also invokes Submit and its Submitted event; Enter always attempts a numeric commit. |
| `Text` | `string?` | `0` | Inherited from TextBox. |
| `UpdateTrigger` | [`NumericUpdateTrigger`](/csharp/numeric-update-trigger) | `PropertyChanged` | PropertyChanged, LostFocus, or Explicit text commits. |
| `Value` | `double` | `0` | Two-way numeric value, constrained to Minimum through Maximum. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined or filled treatment. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. |
| `CommitText()` | `bool` | Parses and commits the current text. |
| `Decrease()` | `bool` | Subtracts Step. |
| `Increase()` | `bool` | Adds Step. |
| `SetNumericValue(double value)` | `bool` | Requests a bounded value while preserving the binding. |
| `SetText(string? text)` | `void` | Replaces the text without replacing an existing binding. |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueChanging` | [`NumericValueChangingEventArgs`](/csharp/numeric-value-changing-event-args) | Raised before an imperative change. Set Cancel to reject it. |
| `ParseFailed` | `EventArgs` | Raised when submitted text cannot be parsed in the current culture. |
| `ValueCommitted` | `EventArgs` | Raised after a numeric intent commits. |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through ClearText. |
| `Submitted` | `EventArgs` | Raised when Submit is invoked. |
| `TextChanged` | `TextChangedEventArgs` | Inherited from TextBox. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|NumericField`. Entries written as `NumericField:state` are selector forms: append the pseudo-class to the type selector, such as `kit|NumericField:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `NumericField` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `NumericField:clearable` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:error` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:field-filled` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:field-outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:has-helper` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:has-text` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:large` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `NumericField:small` | State selector maintained by the control; use it in styles to customize that state. |
