# Split Button

## Overview

A primary action with a chevron that opens related alternatives. Use it when one choice is the
usual path—Save, for example—but nearby choices such as Save as still matter.

## Examples

```xml
<kit:SplitButton Content="Save" Command="{Binding SaveCommand}" Variant="Tonal">
  <kit:SplitButton.Flyout>
    <kit:MenuFlyout Placement="BottomEdgeAlignedLeft">
      <kit:MenuItem Header="Save as…" Command="{Binding SaveAsCommand}" />
      <kit:MenuItem Header="Save a copy" Command="{Binding SaveCopyCommand}" />
    </kit:MenuFlyout>
  </kit:SplitButton.Flyout>
</kit:SplitButton>
```

<Example example="split-button" poster="/snapshots/fig-split-button-light.png" posterDark="/snapshots/fig-split-button-dark.png" :height="360" caption="Filled, tonal and outlined split buttons in three sizes." />

The main segment uses Avalonia's inherited `Command`, `CommandParameter` and `Click`. The chevron
opens the inherited `Flyout`; it does not also execute the primary action. `MenuFlyout` and
`MenuItem` keep popup styling consistent with the kit.

<Figure src="/snapshots/fig-split-button-menu-light.png" dark="/snapshots/fig-split-button-menu-dark.png" alt="A split button with its menu laid out beneath it" />

The control derives from Avalonia `SplitButton`, so subclasses can use the framework's protected
input and template hooks. Templates can target `:filled`, `:tonal`, `:outlined`, `:small`,
`:large` and `:has-icon`.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Command` | `ICommand?` | `null` | Inherited primary action. |
| `CommandParameter` | `object?` | `null` | Inherited primary action. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Flyout` | `FlyoutBase?` | `null` | Inherited popup opened by the secondary segment. |
| `Icon` | `object?` | `null` | Content before the primary label. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, medium or large density. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | `Filled` | Filled, Tonal or Outlined visual emphasis. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Raised when the button is activated by pointer, keyboard, or its invocation method. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|SplitButton`. Entries written as `SplitButton:state` are selector forms: append the pseudo-class to the type selector, such as `kit|SplitButton:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `SplitButton` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimaryHover` | Primary Hover brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimarySubtlePressed` | Primary Subtle Pressed brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitControlHeightLg` | Control Height Lg theme metric. |
| `KitControlHeightMd` | Control Height Md theme metric. |
| `KitControlHeightSm` | Control Height Sm theme metric. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitSplitButtonPart` | Split Button Part theme metric. |
| `SplitButton:filled` | State selector maintained by the control; use it in styles to customize that state. |
| `SplitButton:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `SplitButton:large` | State selector maintained by the control; use it in styles to customize that state. |
| `SplitButton:outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `SplitButton:small` | State selector maintained by the control; use it in styles to customize that state. |
| `SplitButton:tonal` | State selector maintained by the control; use it in styles to customize that state. |
