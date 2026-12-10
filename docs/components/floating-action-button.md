# Floating Action Button

## Overview

`FloatingActionButton` keeps the screen's primary creation action within thumb reach. Set
`IsExtended="False"` to collapse its label while retaining the icon and 56px touch target.

## Examples

<Example example="floating-action-button" poster="/snapshots/fig-floating-action-button-light.png" posterDark="/snapshots/fig-floating-action-button-dark.png" :height="560" phoneOnly />

```xml
<kit:FloatingActionButton Icon="+" Content="Compose" IsExtended="True" />
```

`IsExtended="False"` is for a screen that has scrolled: the label collapses and the icon stays, so
the action is still there without covering content. Bind it to the scroll direction to collapse on
the way down and extend on the way back up.

```xml
<kit:FloatingActionButton Icon="+" Content="Compose"
                          IsExtended="{Binding IsAtTop}"
                          Command="{Binding ComposeCommand}"
                          HorizontalAlignment="Right" VerticalAlignment="Bottom" Margin="20" />
```

Use one per screen, for the one thing the screen is for. A second floating button is a sign the
first is not the primary action.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanInvoke` | `bool` | `—` | Whether Invoke can activate the button right now. |
| `Command` | `ICommand?` | `null` | Inherited from Button. |
| `CommandParameter` | `object?` | `null` | Inherited from Button. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Elevation` | `int` | `0` | Shadow depth from zero (flat) to four. Defaults to zero. |
| `Icon` | `object?` | `null` | Content shown beside the label. Any object; a string renders as text, a Control renders as-is, anything else goes through IconTemplate or the app's data templates. |
| `IconPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the icon sits on. Defaults to Left. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template used to render Icon. |
| `IsAnimationEnabled` | `bool` | `true` | Enables surface transitions and activation ripples. Disable for reduced motion; focus feedback remains visible. |
| `IsExtended` | `bool` | `true` | Shows the label alongside the icon when true; false uses the compact icon form. |
| `IsFullWidth` | `bool` | `false` | Stretches the button across the width offered by its parent. |
| `IsLoading` | `bool` | `false` | Shows a spinner in place of the icon and dims the label. While set, the button will not raise Click or execute its command, so callers do not have to guard against double submission. |
| `IsRippleEnabled` | `bool` | `false` | Plays an activation ripple for pointer, keyboard, and Invoke activation. Defaults to false. |
| `LoadingContent` | `object?` | `null` | Optional replacement for the loading spinner, without changing activation protection. |
| `LoadingContentTemplate` | `IDataTemplate?` | `null` | Template for the optional loading content. |
| `RippleBrush` | `IBrush?` | `null` | Overrides the ripple color. The default template uses the foreground when null. |
| `Shape` | [`ButtonShape`](/csharp/button-shape) | `Pill` | Corner treatment. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Large` | Height, padding and type size of the button. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | `Filled` | How much visual weight the button carries. Defaults to Filled. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the button through the same click and command path as pointer or keyboard input. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Inherited from Button. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|FloatingActionButton`. Entries written as `FloatingActionButton:state` are selector forms: append the pseudo-class to the type selector, such as `kit|FloatingActionButton:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `FloatingActionButton` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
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
| `FloatingActionButton:custom-loading` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:danger` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:danger-outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:elev-0` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:elev-1` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:elev-2` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:elev-3` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:elev-4` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:extended` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:filled` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:icon-only` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:icon-right` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:large` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:loading` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:no-animation` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:pill` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:small` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:square` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:text` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:tonal` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `FloatingActionButton:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
