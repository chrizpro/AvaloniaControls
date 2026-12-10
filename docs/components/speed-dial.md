# Speed Dial

## Overview

A floating trigger that reveals a small group of closely related actions. It works best for two to
five creation actions in a canvas or mobile page. It is grouped under **Mobile** because it suits
floating touch actions, while remaining available on desktop and browser targets. For conventional
desktop forms and toolbars, consider a [Split Button](/components/split-button) or
[Context menu](/components/context-menu) when those fit the interaction.

## Examples

```xml
<kit:SpeedDial IsOpen="{Binding IsCreateOpen, Mode=TwoWay}" Direction="Up">
  <kit:SpeedDialAction Icon="▣" Content="Photo" Command="{Binding AddPhotoCommand}" />
  <kit:SpeedDialAction Icon="▤" Content="Document" Command="{Binding AddDocumentCommand}" />
</kit:SpeedDial>
```

<Example example="speed-dial" poster="/snapshots/fig-speed-dial-light.png" posterDark="/snapshots/fig-speed-dial-dark.png" :height="520" caption="Open upward with labels, left without labels, or keep the dial closed." />

Vertical dials show `Content` as a visible label; horizontal dials retain it as action content
without forcing labels into a crowded row. Escape closes an open dial and restores trigger focus.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CloseOnAction` | `bool` | `true` | Closes after a SpeedDialAction is invoked. |
| `Direction` | [`SpeedDialDirection`](/csharp/speed-dial-direction) | `Up` | Up, Down, Left or Right. |
| `Icon` | `object?` | `+` | Trigger content. |
| `IsOpen` | `bool` | `false` | Whether actions are revealed; binds two-way. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `SpeedDialAction.Command` | `ICommand?` | `null` | Inherited from Button. |
| `SpeedDialAction.CommandParameter` | `object?` | `null` | Inherited from Button. |
| `SpeedDialAction.Content` | `object?` | `null` | Inherited from ContentControl. |
| `SpeedDialAction.Icon` | `object?` | `null` | The glyph in the round button. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close()` | `void` | Hides the actions without replacing an IsOpen binding. |
| `Open()` | `void` | Reveals the actions without replacing an IsOpen binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SpeedDialAction.Click` | `RoutedEventArgs` | Inherited from Button. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|SpeedDial`. Entries written as `SpeedDial:state` are selector forms: append the pseudo-class to the type selector, such as `kit|SpeedDial:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `SpeedDial`, `SpeedDialAction` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `KitSpeedDialTrigger` | Speed Dial Trigger theme metric. |
| `KitTouchTargetMin` | Touch Target Min theme metric. |
| `SpeedDial:down` | State selector maintained by the control; use it in styles to customize that state. |
| `SpeedDial:horizontal` | State selector maintained by the control; use it in styles to customize that state. |
| `SpeedDial:left` | State selector maintained by the control; use it in styles to customize that state. |
| `SpeedDial:open` | State selector maintained by the control; use it in styles to customize that state. |
| `SpeedDial:right` | State selector maintained by the control; use it in styles to customize that state. |
| `SpeedDial:up` | State selector maintained by the control; use it in styles to customize that state. |
| `SpeedDialAction:labeled` | State selector maintained by the control; use it in styles to customize that state. |
