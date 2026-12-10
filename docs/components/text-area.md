# Text Area

## Overview

A multiline field for notes, descriptions, and longer-form input.

## Examples

```xml
<kit:TextArea Label="Release notes" Text="{Binding Notes}" HelperText="Visible to your team" />
```

<Example example="text-area" poster="/snapshots/fig-text-area-light.png" posterDark="/snapshots/fig-text-area-dark.png" :height="360" caption="TextArea keeps Avalonia's native multiline editing, selection, and input-method behavior." />

`TextArea` inherits field labels, supporting/error text, filled/outlined variants, and sizing from `TextField`, while enabling multiline input.

```xml
<!-- Filled, with a watermark and no label text above it. -->
<kit:TextArea Variant="Filled" Watermark="What could be better?" Text="{Binding Feedback}" />

<!-- Validation works exactly as it does on TextField. -->
<kit:TextArea Label="Description" Text="{Binding Description}" ErrorText="{Binding DescriptionError}" />
```

Enter inserts a newline. Unlike `TextField`, a text area never submits on Enter.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. |
| `IsClearable` | `bool` | `false` | Shows a clear action while text is present. |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. |
| `SubmitOnEnter` | `bool` | `false` | Whether Enter invokes Submit instead of being ignored. |
| `Text` | `string?` | `null` | Inherited from TextBox. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined or filled treatment. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. |
| `SetText(string? text)` | `void` | Replaces the text without replacing an existing binding. |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through ClearText. |
| `Submitted` | `EventArgs` | Raised when Submit is invoked. |
| `TextChanged` | `TextChangedEventArgs` | Inherited from TextBox. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|TextArea`. Entries written as `TextArea:state` are selector forms: append the pseudo-class to the type selector, such as `kit|TextArea:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `TextArea` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `TextArea:clearable` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:error` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:field-filled` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:field-outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:has-helper` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:has-text` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:large` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:multiline` | State selector maintained by the control; use it in styles to customize that state. |
| `TextArea:small` | State selector maintained by the control; use it in styles to customize that state. |
