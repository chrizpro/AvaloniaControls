# Button

## Overview

For construction, bindings, methods, and subclassing without XAML, see the [Button C# API](/csharp/button).

The control that runs a command. Six emphasis variants, three sizes, an icon slot on either side,
and a loading state that refuses to fire twice.

## Examples

```xml
<kit:Button Content="Save changes" Command="{Binding SaveCommand}" />
```

`Button` derives from Avalonia's own `Button`, so `Command`, `CommandParameter`, `Click`,
`ClickMode`, `IsDefault` and `IsCancel` behave exactly as you already expect — this is a template
and a property surface on top of the framework's control, not a reimplementation of it.

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same controls start running in place, compiled to WebAssembly — and the
**Desktop / Tablet / Phone** switch runs that same example at real device dimensions with the
touch code path forced. One example runs at a time, so the page stays light.
:::

### Emphasis

Emphasis is a hierarchy, not a palette. Work down it: **one** filled button per screen area, and
everything else steps below.

<Example
  example="button-emphasis"
  poster="/snapshots/button-emphasis-light.png"
  posterDark="/snapshots/button-emphasis-dark.png"
  :height="420"
  caption="Try it, then change Variant — the markup underneath updates with it." />

| Variant | Use it for |
| --- | --- |
| `Filled` | The single highest-emphasis action on a screen. |
| `Tonal` | Secondary actions that still need to read as primary-colored. |
| `Outlined` | Neutral secondary actions. |
| `Text` | Tertiary or inline actions. |
| `Danger` | Destructive confirmation. |
| `DangerOutlined` | Destructive actions that are not the focus of the screen. |

Two danger variants exist because "delete" is not always the loudest thing on screen. A filled
`Danger` button in a confirmation dialog is right; the same button in a settings list shouts.

### Size and shape

`Size` moves height, padding and type size together — 30, 38 and 46 device-independent pixels.
`Shape` changes only the corners.

<Example
  example="button-sizing"
  poster="/snapshots/button-sizing-light.png"
  posterDark="/snapshots/button-sizing-dark.png"
  :height="530" />

`IsFullWidth` stretches the button across whatever it is placed in, which is the usual shape for a
primary action in a narrow column or a form.

::: warning Size is not how you meet the touch target
`Large` is the only size that clears 44px on its own, but you do not have to reach for it: when the
last input was a finger, **every** size is raised to the floor automatically. Choose `Size` for
density and let [the adaptive axis](/guide/adaptive) handle the target.

Run the example above, switch it to **Phone**, then set `Size` to `Small` — the button does not
shrink to 30px, because a thumb is not a mouse.
:::

### Icons

`Icon` takes any object. A string renders as text, a `Control` renders as-is, and anything else goes
through `IconTemplate` or your application's data templates.

<Example
  example="button-icons"
  poster="/snapshots/button-icons-light.png"
  posterDark="/snapshots/button-icons-dark.png"
  :height="570"
  caption="Clear the Content field with an icon set to get the square icon-only form." />

```xml
<kit:Button Content="Continue" Icon="→" IconPlacement="Right" Variant="Outlined" />
```

With an `Icon` and no `Content`, the button becomes square and sizes itself to its own height, so an
icon-only button lines up with the text buttons beside it without you setting a width.

An icon-only button has no accessible name of its own. Give it one:

```xml
<kit:Button Icon="★" AutomationProperties.Name="Add to favorites" />
```

### Loading and disabled

`IsLoading` swaps the icon for a progress ring and — the part that matters — **swallows the
activation entirely**. Neither `Click` nor `Command` fires while it is set, so callers do not have to
guard against double submission themselves.

<Example
  example="button-states"
  poster="/snapshots/button-states-light.png"
  posterDark="/snapshots/button-states-dark.png"
  :height="540"
  caption="Run it, press the button, then turn Loading on and press again — the counter stops moving." />

```xml
<kit:Button Content="Save changes"
            Command="{Binding SaveCommand}"
            IsLoading="{Binding IsSaving}" />
```

`IsLoading` deliberately leaves `IsEnabled` alone. A loading button keeps its focus and its
appearance; a disabled one drops to a single flat treatment shared by every variant, because a
control that cannot be used should stop advertising the emphasis it would have had.

### Raised surfaces and click feedback

`Elevation` adds a theme-aware shadow from 0 (flat) to 4. Enable `IsRippleEnabled` to play a
clipped ripple at the pointer position; keyboard activation and `Invoke()` start it at the center.
`RippleBrush` overrides its color. Loading and disabled buttons do not play activation feedback.

<Example example="button-feedback" poster="/snapshots/button-feedback-light.png" posterDark="/snapshots/button-feedback-dark.png" :height="560" caption="Try it, change the elevation, and press the button to see the ripple." />

```xml
<kit:Button Content="Save" Elevation="2" IsRippleEnabled="True" />
```

Set `IsAnimationEnabled="False"` to suppress the ripple and surface color transitions while keeping
the pressed state and keyboard focus ring. This switch controls button feedback; it does not stop
animations inside content supplied by the application or the loading spinner.

`LoadingContent` and `LoadingContentTemplate` replace the spinner without changing loading protection:

```xml
<kit:Button Content="Save" IsLoading="{Binding IsSaving}" LoadingContent="…" />
```

These options are Avalonia properties and content templates, so they work with bindings and styles.

`CanInvoke` reports the combined enabled, loading, and command state. `Invoke()` enters the same
`Click` and command path as pointer or keyboard activation and returns whether it ran.

### Loading text and spinner placement

<Figure src="/snapshots/fig-button-loading-light.png" dark="/snapshots/fig-button-loading-dark.png" alt="Buttons that show Saving while loading, with the spinner before the text and after it" />

```xml
<kit:Button Content="Save" LoadingText="Saving…" IsLoading="{Binding IsSaving}" />
<kit:Button Content="Save" LoadingText="Saving…" LoadingPlacement="Right" IsLoading="{Binding IsSaving}" />
```

`LoadingText` replaces the label while `IsLoading` is on and keeps the spinner next to it, so the user sees what is happening. Unset, the label stays. `LoadingPlacement` puts the spinner before the text, the default, or after it with `Right`.

## Usage notes

### Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Hover and pressed states transition over <code>KitDurationFast</code>. The focus ring is drawn outside the fill so it stays legible on the filled variant.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>Every size is raised to the 44px touch floor once the last input was a finger, and hover styles switch off rather than firing on a tap. See <a href="/guide/adaptive">the adaptive axis</a>.</span>
  </div>
</div>

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanInvoke` | `bool` | `—` | Whether Invoke can activate the button right now. |
| `Command` | `ICommand?` | `null` | Inherited from Avalonia's Button, along with CommandParameter, Click, ClickMode, IsDefault and IsCancel. |
| `CommandParameter` | `object?` | `null` | Value passed to Command when the action runs. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Elevation` | `int` | `0` | Shadow depth, clamped from 0 (flat) to 4. |
| `Icon` | `object?` | `null` | Content shown beside the label. A string, a control, or anything your templates handle. |
| `IconPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the icon sits on. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template used to render Icon. |
| `IsAnimationEnabled` | `bool` | `true` | Enables ripple and surface transitions. Focus feedback remains visible when false. |
| `IsFullWidth` | `bool` | `false` | Stretches the button across its parent. |
| `IsLoading` | `bool` | `false` | Shows a progress ring and suppresses both Click and Command. Does not touch IsEnabled. |
| `IsRippleEnabled` | `bool` | `false` | Plays activation feedback for pointer, keyboard, and Invoke(). |
| `LoadingContent` | `object?` | `null` | Replaces the spinner while retaining loading activation protection. |
| `LoadingContentTemplate` | `IDataTemplate?` | `null` | Replaces the spinner while retaining loading activation protection. |
| `LoadingPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the spinner is on. |
| `LoadingText` | `string?` | `null` | Replaces the label while loading. |
| `RippleBrush` | `IBrush?` | `null` | Ripple color; defaults to Foreground. |
| `Shape` | [`ButtonShape`](/csharp/button-shape) | `Rounded` | Rounded, Pill or Square corners. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small (30px), Medium (38px) or Large (46px). Raised to the 44px floor on touch. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | `Filled` | Filled, Tonal, Outlined, Text, Danger or DangerOutlined. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the button through the same click and command path as pointer or keyboard input. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Raised when the button is activated by pointer, keyboard, or its invocation method. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Button`. Entries written as `Button:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Button:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Every color the button draws resolves through a token. To restyle every button in your app,
override the tokens rather than the template — see [Theming](/guide/theming).

| Token or style target | Purpose |
| --- | --- |
| `:loading-text`, `:loading-right` | Pseudo-classes set from `LoadingText` and `LoadingPlacement`. |
| `KitBrushPrimary` / `Hover` / `Pressed` | The filled variant's fill. |
| `KitBrushPrimarySubtle` / `SubtleHover` | The tonal and text variants. |
| `KitBrushOutlineStrong` | The outlined variant's border. |
| `KitBrushDanger` / `DangerText` | Both danger variants. |
| `KitControlHeightSm` / `Md` / `Lg` | The size ramp. |
| `KitTouchTargetMin` | The floor applied on touch. |
| `KitRadiusSm` / `Md` / `Lg` / `Pill` | Corner treatment per size and shape. |
| `Button` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDangerHover` | Danger Hover brush from the active theme. |
| `KitBrushDangerPressed` | Danger Pressed brush from the active theme. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushDisabledBackground` | Disabled Background brush from the active theme. |
| `KitBrushDisabledForeground` | Disabled Foreground brush from the active theme. |
| `KitBrushDisabledOutline` | Disabled Outline brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushPrimaryHover` | Primary Hover brush from the active theme. |
| `KitBrushPrimaryPressed` | Primary Pressed brush from the active theme. |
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
| `KitShadow0` | Shadow0 theme metric. |
| `KitShadow1` | Shadow1 theme metric. |
| `KitShadow2` | Shadow2 theme metric. |
| `KitShadow3` | Shadow3 theme metric. |
| `KitShadow4` | Shadow4 theme metric. |
| `Button:custom-loading` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:danger` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:danger-outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:elev-0` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:elev-1` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:elev-2` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:elev-3` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:elev-4` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:filled` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:icon-only` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:icon-right` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:large` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:loading` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:medium` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:no-animation` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:pill` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:small` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:square` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:text` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:tonal` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `Button:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
