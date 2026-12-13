# Checkbox

## Overview

A binary setting, with an optional third **mixed** state for a parent whose children do not agree.

## Examples

```xml
<kit:CheckBox Content="Receive product updates"
              IsChecked="{Binding ReceivesUpdates}" />
```

`CheckBox` derives from Avalonia's built-in control. `IsChecked` remains nullable, and its command,
keyboard, access-key and automation behavior are all inherited rather than recreated.

::: tip Every example is the real control
The posters are rendered by the test suite. Press **Try it** to run the same control in the browser,
or switch to **Phone** to see its touch target grow to the 44px floor.
:::

### Checked, mixed and disabled

Use the mixed state only to report a partial selection, usually on a parent setting. It does not mean
"not decided yet" — use unchecked until a user has made a choice.

<Example
  example="checkbox-states"
  poster="/snapshots/fig-checkbox-states-light.png"
  posterDark="/snapshots/fig-checkbox-states-dark.png"
  :height="480"
  caption="Enable three-state, then clear IsChecked to display the mixed mark." />

```xml
<!-- A parent checkbox derived from several child selections -->
<kit:CheckBox Content="Select all notifications"
              IsThreeState="True"
              IsChecked="{Binding NotificationSelection}" />
```

Set `IsThreeState="True"` before allowing `IsChecked` to be `null`. The underlying Avalonia control
continues to cycle and announce the state correctly.

### A group

A set of independent options is a column of checkboxes under one caption. Each binds to its own
property; nothing links them.

<Figure src="/snapshots/fig-checkbox-group-light.png" dark="/snapshots/fig-checkbox-group-dark.png" alt="A caption above four checkboxes, two of them checked" />

```xml
<StackPanel Spacing="10">
    <TextBlock Text="Notify me about" />
    <kit:CheckBox Content="Mentions" IsChecked="{Binding NotifyMentions}" />
    <kit:CheckBox Content="Replies to my comments" IsChecked="{Binding NotifyReplies}" />
    <kit:CheckBox Content="New followers" IsChecked="{Binding NotifyFollowers}" />
</StackPanel>
```

### Size and touch

`Size` changes the visible indicator and type size together. It shares the `Small`, `Medium` and
`Large` ramp with the other interactive Kit controls. On touch, every size is raised to the 44px
minimum target; density is a pointer concern, not something a phone user should have to pay for.

<Example
  example="checkbox-sizing"
  poster="/snapshots/fig-checkbox-sizing-light.png"
  posterDark="/snapshots/fig-checkbox-sizing-dark.png"
  :height="420" />

### Appearance

<Figure src="/snapshots/fig-checkbox-appearance-light.png" dark="/snapshots/fig-checkbox-appearance-dark.png" alt="Checkboxes and radio buttons in the solid, subtle and outline appearances, checked and unchecked" />

```xml
<kit:CheckBox Content="Subscribe" Appearance="Subtle" IsChecked="True" />
<kit:CheckBox Content="Subscribe" Appearance="Outline" IsChecked="True" />
```

`Appearance` decides how the checked state is drawn. `Solid`, the default, fills the box with the primary color. `Subtle` tints the box and draws the mark in the primary color, which is quieter in a long list of options. `Outline` keeps the box empty and draws only a primary border and mark. Unchecked boxes look the same in all three.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Solid` | How the checked state is drawn: a solid fill, a subtle tint, or an outline. |
| `Command` | `ICommand?` | `null` | Inherited command, with CommandParameter and normal toggle behavior. |
| `CommandParameter` | `object?` | `null` | Inherited from Button. |
| `Content` | `object?` | `null` | Inherited label or custom content beside the indicator. |
| `IsChecked` | `bool?` | `false` | Inherited nullable toggle state. Null is rendered as the mixed mark. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `IsThreeState` | `bool` | `false` | Inherited. Enables the mixed (null) state in the interaction cycle. |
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

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Checkbox`. Entries written as `Checkbox:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Checkbox:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:subtle`, `:outline` | Pseudo-classes set from `Appearance`. Target them to restyle one appearance. |
| `KitBrushPrimary` / `PrimaryHover` / `PrimaryPressed` | Checked and mixed indicator fill. |
| `KitBrushSurfaceRaised` / `OutlineStrong` | Unchecked indicator fill and outline. |
| `KitBrushFocusRing` | Ring around the indicator for keyboard focus. |
| `KitBrushDisabledBackground` / `DisabledForeground` | Disabled indicator and label. |
| `KitControlHeightSm` / `Md` / `Lg` | Pointer row-height ramp. |
| `KitTouchTargetMin` | Minimum row height after touch input. |
| `CheckBox` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `CheckBox:large` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:small` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `CheckBox:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
