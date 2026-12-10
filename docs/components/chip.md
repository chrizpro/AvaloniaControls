# Chip

## Overview

A compact pill for a filter, a choice or an entered value. Toggles like a filter chip by default; turn IsSelectable off and IsRemovable on for an input chip.

## Examples

### Surface and interaction options

Chips separate appearance, activation, and removal.

```xml
<kit:Chip Content="Recipient" Variant="Filled" Size="Small"
          IsSelectable="False" IsRemovable="True" RemoveIcon="−" />
```

Call `Invoke()` to activate programmatically; it checks enabled state, clickability, and command availability. A focused removable chip supports Delete and Backspace through `RequestRemove()`. Removal never toggles `IsChecked`; the application still owns removal from the collection.

A `Chip` is a compact pill for a filter, a choice, or an entered value.

<Example
  example="chip"
  poster="/snapshots/fig-chip-light.png"
  posterDark="/snapshots/fig-chip-dark.png"
  :height="600"
  caption="Filter chips toggle. Input chips do not, and carry a remove button." />

```xml
<!-- A filter: toggles, and binds like a checkbox. -->
<kit:Chip Content="Unread" IsChecked="{Binding ShowUnread}" />

<!-- An entered value: does not toggle, can be removed. -->
<kit:Chip Content="mara@example.com" IsSelectable="False" IsRemovable="True"
          RemoveCommand="{Binding RemoveRecipientCommand}" RemoveCommandParameter="{Binding}" />
```

`Chip` derives from `ToggleButton`, so `IsChecked`, `Command` and `Click` are the framework's. Lay a
set of them out in a `WrapPanel`.

The remove button raises `Removed` and runs `RemoveCommand`. The chip does not remove itself: it does
not own the collection it is in. A press on the remove button is not a press on the chip, so removing
never toggles.

`RequestRemove()` checks removability, enabled state, and command executability before running the
same command/event path as the template button. Override `OnRemoved` for a reusable chip family.

### Tonal and solid

`ChipVariant` gained two stronger surfaces. `Tonal` is a soft primary tint with the text in the primary color. `Solid` is a primary fill, the strongest chip, and it darkens when checked. See the figure on the [`Badge`](/components/badge) page for both next to the other appearances.

```xml
<kit:Chip Content="Design" Variant="Tonal" />
<kit:Chip Content="Design" Variant="Solid" IsChecked="True" />
```

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Command` | `ICommand?` | `null` | Inherited from Button. |
| `CommandParameter` | `object?` | `null` | Inherited from Button. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Icon` | `object?` | `null` | Content shown before the label. |
| `IconTemplate` | `IDataTemplate?` | `null` | Custom rendering for Icon. |
| `IsChecked` | `bool?` | `false` | Inherited from ToggleButton, along with Command and Click. |
| `IsClickable` | `bool` | `true` | Allows body activation; removal remains independently available. |
| `IsRemovable` | `bool` | `false` | Shows a remove button after the label. |
| `IsSelectable` | `bool` | `true` | Whether a press toggles IsChecked. |
| `RemoveCommand` | `ICommand?` | `null` | Run when the remove button is pressed. |
| `RemoveCommandParameter` | `object?` | `null` | Passed to RemoveCommand. |
| `RemoveIcon` | `object?` | `×` | Customize the removal affordance; default icon is ×. |
| `RemoveIconTemplate` | `IDataTemplate?` | `null` | Customize the removal affordance; default icon is ×. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium, or Large. Touch mode preserves a 44px minimum hit target. |
| `Variant` | [`ChipVariant`](/csharp/chip-variant) | `Outlined` | Outlined or Filled surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the chip through its normal click/command path. |
| `RequestRemove()` | `bool` | Invokes the remove command and event without removing the control from its parent. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Removed` | `RoutedEventArgs` | The remove button was pressed. |
| `Checked` | `RoutedEventArgs` | Inherited from ToggleButton. |
| `Unchecked` | `RoutedEventArgs` | Inherited from ToggleButton. |
| `Click` | `RoutedEventArgs` | Inherited from Button. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Chip`. Entries written as `:state` or `Chip:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Chip:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:tonal`, `:solid` | Pseudo-classes set from `Variant`. |
| `Chip` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerHover` | Danger Hover brush from the active theme. |
| `KitBrushDangerPressed` | Danger Pressed brush from the active theme. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushDisabledBackground` | Disabled Background brush from the active theme. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushDisabledOutline` | Disabled Outline brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushHover` | Hover brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPressed` | Pressed brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimaryHover` | Primary Hover brush from the active theme. |
| `KitBrushPrimaryPressed` | Primary Pressed brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimarySubtleHover` | Primary Subtle Hover brush from the active theme. |
| `KitBrushPrimarySubtlePressed` | Primary Subtle Pressed brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitControlHeightLg` | Control Height Lg theme metric. |
| `KitControlHeightMd` | Control Height Md theme metric. |
| `KitControlHeightSm` | Control Height Sm theme metric. |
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
| `KitTouchTargetMin` | Touch Target Min theme metric. |
| `Chip:clickable` | State selector maintained by the control; use it in styles to customize that state. |
| `Chip:filled` | State selector maintained by the control; use it in styles to customize that state. |
| `Chip:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `Chip:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Chip:removable` | State selector maintained by the control; use it in styles to customize that state. |
| `Chip:small` | State selector maintained by the control; use it in styles to customize that state. |
| `Chip:touch` | State selector maintained by the control; use it in styles to customize that state. |
