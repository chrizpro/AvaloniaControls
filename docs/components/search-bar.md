# Search Bar

## Overview

A clearable search-entry surface for filtering collections and finding content.

## Examples

```xml
<kit:SearchBar Watermark="Search projects" Text="{Binding Query}" />
```

<Example example="search-bar" poster="/snapshots/fig-search-bar-light.png" posterDark="/snapshots/fig-search-bar-dark.png" :height="360" caption="SearchBar is independently demoable and retains native text editing behavior." />

Use `Text` for the query and inherited field settings for labels, supporting text, sizing, disabled state, and visual treatment.

`SearchBar` enables `SubmitOnEnter` by default. Observe the inherited `Submitted` event for an
explicit search while continuing to use `Text` for live filtering. `ClearText()` and `TextCleared`
handle query reset without replacing bindings.

```xml
<!-- Live filtering: the query is the text. -->
<kit:SearchBar Watermark="Filter" Size="Small" Text="{Binding Filter}" />

<!-- An explicit search on Enter. -->
<kit:SearchBar Watermark="Search messages" Size="Large" Submitted="OnSearchSubmitted" />
```

Use `Small` in a desktop toolbar and `Large` at the top of a phone screen, where it is the first
thing a thumb reaches for.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. |
| `IsClearable` | `bool` | `true` | Shows a clear action while text is present. |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. |
| `SubmitOnEnter` | `bool` | `true` | Whether Enter invokes Submit instead of being ignored. |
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

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|SearchBar`. Entries written as `SearchBar:state` are selector forms: append the pseudo-class to the type selector, such as `kit|SearchBar:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `SearchBar` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `SearchBar:clearable` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:error` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:field-filled` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:field-outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:has-helper` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:has-text` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:large` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:search` | State selector maintained by the control; use it in styles to customize that state. |
| `SearchBar:small` | State selector maintained by the control; use it in styles to customize that state. |
