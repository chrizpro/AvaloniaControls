# Radio Button

## Overview

One choice from a small, visible set. For a long list or a choice that needs filtering, use
[Dropdown](/components/dropdown) instead.

## Examples

```xml
<StackPanel>
    <kit:RadioButton GroupName="delivery" Content="Standard delivery" IsChecked="True" />
    <kit:RadioButton GroupName="delivery" Content="Express delivery" />
</StackPanel>
```

`RadioButton` derives from Avalonia's built-in radio button, so controls with the same `GroupName`
keep the framework's exclusive-selection, keyboard and accessibility behavior.

::: tip Every example is the real control
The posters are rendered by the test suite. Press **Try it** to make a selection in the WebAssembly
playground, or switch to **Phone** to see the touch-sized row.
:::

### Exclusive selection

Give every option in one logical choice the same non-empty `GroupName`. Keep the label specific: a
radio button answers a question, so "Express delivery" is better than "Option 2".

<Example
  example="radio-button-states"
  poster="/snapshots/fig-radio-button-states-light.png"
  posterDark="/snapshots/fig-radio-button-states-dark.png"
  :height="480"
  caption="Choose an option, then turn Enabled off to inspect the disabled treatment." />

A group should normally have one checked option when it becomes usable. If no selection is valid,
make the field required and explain what must be selected instead of disguising a missing value.

### A group

<Figure src="/snapshots/fig-radio-button-group-light.png" dark="/snapshots/fig-radio-button-group-dark.png" alt="Three radio buttons under a caption, the middle one selected" />

```xml
<kit:RadioButton Content="Monthly" GroupName="Billing" IsChecked="{Binding IsMonthly}" />
<kit:RadioButton Content="Yearly — two months free" GroupName="Billing" IsChecked="{Binding IsYearly}" />
<kit:RadioButton Content="Lifetime" GroupName="Billing" IsChecked="{Binding IsLifetime}" />
```

For two to five short options shown side by side, a
[Segmented Control](/components/segmented-control) takes less room and says the same thing.

### Size and touch

`Size` uses the shared interactive-control ramp. The dot and label grow together for pointer density,
then the entire row is raised to the 44px target when the last input was a finger.

<Example
  example="radio-button-sizing"
  poster="/snapshots/fig-radio-button-sizing-light.png"
  posterDark="/snapshots/fig-radio-button-sizing-dark.png"
  :height="420" />

### Appearance

`Appearance` works the same way as it does on [`CheckBox`](/components/checkbox): `Solid` fills the dot's circle, `Subtle` tints it and draws the dot in the primary color, and `Outline` draws only a primary ring and dot. See the figure there for all three side by side.

```xml
<kit:RadioButton Content="Monthly" GroupName="plan" Appearance="Subtle" />
```

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Solid` | How the selected state is drawn: a solid fill, a subtle tint, or an outline. |
| `Command` | `ICommand?` | `null` | Inherited command, with CommandParameter and normal selection behavior. |
| `CommandParameter` | `object?` | `null` | Inherited from Button. |
| `Content` | `object?` | `null` | Inherited label or custom content beside the indicator. |
| `GroupName` | `string?` | `null` | Inherited group identifier. Buttons with the same name select exclusively. |
| `IsChecked` | `bool?` | `false` | Inherited selected state. Set one option in a group to true initially. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large. Changes the indicator, label and row height together. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Checked` | `RoutedEventArgs` | Inherited from ToggleButton. |
| `Unchecked` | `RoutedEventArgs` | Inherited from ToggleButton. |
| `Click` | `RoutedEventArgs` | Inherited from Button. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|RadioButton`. Entries written as `RadioButton:state` are selector forms: append the pseudo-class to the type selector, such as `kit|RadioButton:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:subtle`, `:outline` | Pseudo-classes set from `Appearance`. |
| `KitBrushPrimary` / `PrimaryHover` / `PrimaryPressed` | Selected indicator fill. |
| `KitBrushSurfaceRaised` / `OutlineStrong` | Unselected indicator fill and outline. |
| `KitBrushFocusRing` | Ring around the indicator for keyboard focus. |
| `KitBrushDisabledBackground` / `DisabledForeground` | Disabled indicator and label. |
| `KitControlHeightSm` / `Md` / `Lg` | Pointer row-height ramp. |
| `KitTouchTargetMin` | Minimum row height after touch input. |
| `RadioButton` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerHover` | Danger Hover brush from the active theme. |
| `KitBrushDangerPressed` | Danger Pressed brush from the active theme. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushDisabledOutline` | Disabled Outline brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushHover` | Hover brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPressed` | Pressed brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimarySubtleHover` | Primary Subtle Hover brush from the active theme. |
| `KitBrushPrimarySubtlePressed` | Primary Subtle Pressed brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitControlHeightLg` | Control Height Lg theme metric. |
| `KitControlHeightMd` | Control Height Md theme metric. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitIconSizeLg` | Icon Size Lg theme metric. |
| `KitIconSizeMd` | Icon Size Md theme metric. |
| `KitIconSizeSm` | Icon Size Sm theme metric. |
| `KitPaddingComfortable` | Padding Comfortable theme metric. |
| `KitPaddingCompact` | Padding Compact theme metric. |
| `KitPaddingDefault` | Padding Default theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitRadiusNone` | Radius None theme metric. |
| `KitRadiusPill` | Radius Pill theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `KitShadow0` | Shadow0 theme metric. |
| `KitShadow1` | Shadow1 theme metric. |
| `KitShadow2` | Shadow2 theme metric. |
| `KitShadow3` | Shadow3 theme metric. |
| `KitShadow4` | Shadow4 theme metric. |
| `RadioButton:large` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:small` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `RadioButton:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
