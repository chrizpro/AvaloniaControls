# Switch

## Overview

Use a switch for a setting that applies immediately; use a checkbox when a form requires explicit submission.

## Examples

```xml
<kit:Switch IsChecked="{Binding Notifications}" />
```

<Example example="switch" poster="/snapshots/fig-switch-states-light.png" posterDark="/snapshots/fig-switch-states-dark.png" :height="360" />

`Switch` derives from Avalonia's `ToggleSwitch`, retaining its nullable checked state, commands, automation, keyboard behavior, and two-way `IsChecked` binding. `Size` uses the shared `ControlSize` ramp.

### With a label

Set `Content` and the switch becomes the whole row: the name of the setting on the left, the track
on the right. Stretch it across a settings screen and every track lines up at the same edge.

<Figure src="/snapshots/fig-switch-labeled-light.png" dark="/snapshots/fig-switch-labeled-dark.png" alt="Three labeled switches stacked, their tracks aligned on the right" />

```xml
<kit:Switch Content="Notifications" IsChecked="{Binding Notifications}" HorizontalAlignment="Stretch" />
<kit:Switch Content="Sync over mobile data" IsChecked="{Binding SyncOnCellular}" HorizontalAlignment="Stretch" />
```

The track keeps its size whether or not there is a label, so a bare switch and a labeled one sit at
the same height in a form.

### Sizes

<Figure src="/snapshots/fig-switch-sizes-light.png" dark="/snapshots/fig-switch-sizes-dark.png" alt="Small, medium and large switches, all on" />

### Raised

<Figure src="/snapshots/fig-switch-raised-light.png" dark="/snapshots/fig-switch-raised-dark.png" alt="A switch with a flat thumb next to a switch with a raised thumb that casts a soft shadow, on and off" />

```xml
<kit:Switch IsRaised="True" Content="Notifications" />
```

`IsRaised` gives the thumb a soft drop shadow, so it reads as a physical knob sitting on the track. Leave it off for a flat, minimal switch.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Command` | `ICommand?` | `null` | Inherited. Runs when the switch is toggled. |
| `CommandParameter` | `object?` | `null` | Inherited from Button. |
| `Content` | `object?` | `null` | The name of the setting, shown to the left of the track. |
| `IsChecked` | `bool?` | `false` | Inherited from ToggleSwitch. Binds two-way. |
| `IsRaised` | `bool` | `false` | Draws a soft shadow under the thumb. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large track. |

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

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Switch`. Entries written as `Switch:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Switch:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:raised` | Pseudo-class set from `IsRaised`. |
| `Switch` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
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
| `Switch:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Switch:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Switch:small` | State selector maintained by the control; use it in styles to customize that state. |
