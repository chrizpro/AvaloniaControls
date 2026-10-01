# Button

For construction, bindings, methods, and subclassing without XAML, see the [Button C# API](/csharp/button).

The control that runs a command. Six emphasis variants, three sizes, an icon slot on either side,
and a loading state that refuses to fire twice.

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

## Emphasis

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
| `Tonal` | Secondary actions that still need to read as primary-coloured. |
| `Outlined` | Neutral secondary actions. |
| `Text` | Tertiary or inline actions. |
| `Danger` | Destructive confirmation. |
| `DangerOutlined` | Destructive actions that are not the focus of the screen. |

Two danger variants exist because "delete" is not always the loudest thing on screen. A filled
`Danger` button in a confirmation dialog is right; the same button in a settings list shouts.

## Size and shape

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

## Icons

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
<kit:Button Icon="★" AutomationProperties.Name="Add to favourites" />
```

## Loading and disabled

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

## Raised surfaces and click feedback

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

These options adapt MUI's [elevation, ripple, and loading-indicator choices](https://mui.com/material-ui/api/button/)
to Avalonia properties and content templates.

## API

<Api :rows="[
  { name: 'Variant', type: 'ButtonVariant', default: 'Filled', summary: 'Filled, Tonal, Outlined, Text, Danger or DangerOutlined.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small (30px), Medium (38px) or Large (46px). Raised to the 44px floor on touch.' },
  { name: 'Shape', type: 'ButtonShape', default: 'Rounded', summary: 'Rounded, Pill or Square corners.' },
  { name: 'Icon', type: 'object?', default: 'null', summary: 'Content shown beside the label. A string, a control, or anything your templates handle.' },
  { name: 'IconTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template used to render Icon.' },
  { name: 'IconPlacement', type: 'IconPlacement', default: 'Left', summary: 'Which side of the label the icon sits on.' },
  { name: 'IsLoading', type: 'bool', default: 'false', summary: 'Shows a progress ring and suppresses both Click and Command. Does not touch IsEnabled.' },
  { name: 'IsFullWidth', type: 'bool', default: 'false', summary: 'Stretches the button across its parent.' },
  { name: 'Elevation', type: 'int', default: '0', summary: 'Shadow depth, clamped from 0 (flat) to 4.' },
  { name: 'IsRippleEnabled', type: 'bool', default: 'false', summary: 'Plays activation feedback for pointer, keyboard, and Invoke().' },
  { name: 'IsAnimationEnabled', type: 'bool', default: 'true', summary: 'Enables ripple and surface transitions. Focus feedback remains visible when false.' },
  { name: 'RippleBrush', type: 'IBrush?', default: 'null', summary: 'Ripple color; defaults to Foreground.' },
  { name: 'LoadingContent / LoadingContentTemplate', type: 'object? / IDataTemplate?', default: 'null', summary: 'Replaces the spinner while retaining loading activation protection.' },
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Inherited from Avalonia\'s Button, along with CommandParameter, Click, ClickMode, IsDefault and IsCancel.' },
]" />

### Methods

`CanInvoke` reports the combined enabled, loading, and command state. `Invoke()` enters the same
`Click` and command path as pointer or keyboard activation and returns whether it ran.

## Styling

Every colour the button draws resolves through a token. To restyle every button in your app,
override the tokens rather than the template — see [Theming](/guide/theming).

| Token | Where it lands |
| --- | --- |
| `KitBrushPrimary` / `Hover` / `Pressed` | The filled variant's fill. |
| `KitBrushPrimarySubtle` / `SubtleHover` | The tonal and text variants. |
| `KitBrushOutlineStrong` | The outlined variant's border. |
| `KitBrushDanger` / `DangerText` | Both danger variants. |
| `KitControlHeightSm` / `Md` / `Lg` | The size ramp. |
| `KitTouchTargetMin` | The floor applied on touch. |
| `KitRadiusSm` / `Md` / `Lg` / `Pill` | Corner treatment per size and shape. |

## Platform notes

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
