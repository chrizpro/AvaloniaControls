# Button

Six emphasis variants, three sizes, an icon slot on either side, and a loading state that refuses
to fire twice.

`Button` derives from Avalonia's own `Button`, so `Command`, `CommandParameter`, `Click`,
`ClickMode`, `IsDefault` and `IsCancel` all behave exactly as you already expect. Only the template
and the property surface on top are new.

```xml
<kit:Button Content="Save changes" Variant="Filled" />
```

<Playground control="button" poster="/snapshots/buttons-light.png" posterDark="/snapshots/buttons-dark.png" />

## Variants

Emphasis is a hierarchy, not a palette. One filled button per screen area; everything else steps
down from there.

<Figure
  src="/snapshots/buttons-light.png"
  dark="/snapshots/buttons-dark.png"
  alt="Button variants, sizes, icon placements, loading and disabled states"
  caption="Rendered from the controls themselves by the test suite — not a mockup." />

| Variant | Use it for |
| --- | --- |
| `Filled` | The single highest-emphasis action on a screen. |
| `Tonal` | Secondary actions that still need to read as primary-coloured. |
| `Outlined` | Neutral secondary actions. |
| `Text` | Tertiary or inline actions. |
| `Danger` | Destructive confirmation. |
| `DangerOutlined` | Destructive actions that are not the focus of the screen. |

## Loading

`IsLoading` swaps the icon for a progress ring and — the part that matters — swallows the
activation entirely. Neither `Click` nor `Command` fires while it is set, so callers do not have to
guard against double submission themselves.

```xml
<kit:Button Content="Save changes"
            Command="{Binding SaveCommand}"
            IsLoading="{Binding IsSaving}" />
```

## Icons

`Icon` takes any object. A string renders as text, a `Control` renders as-is, and anything else
goes through `IconTemplate` or your application's data templates.

```xml
<kit:Button Content="Continue" Icon="→" IconPlacement="Right" Variant="Outlined" />
```

With an `Icon` and no `Content`, the button becomes square and sizes itself to its height.

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Hover and pressed states transition over <code>KitDurationFast</code>. The focus ring is drawn outside the fill so it stays legible on the filled variant.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>Use <code>Size="Large"</code> for primary actions: it is the only size that clears the 44px touch-target floor. Hover is never the sole affordance, so nothing is lost on touch.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Web</span>
    <span>Nothing platform-specific. The button in the playground above is the same control and the same renderer you get on desktop.</span>
  </div>
</div>

## API

<Api :rows="[
  { name: 'Variant', type: 'ButtonVariant', default: 'Filled', summary: 'Filled, Tonal, Outlined, Text, Danger or DangerOutlined.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large. Large clears the 44px touch-target floor.' },
  { name: 'Shape', type: 'ButtonShape', default: 'Rounded', summary: 'Rounded, Pill or Square corners.' },
  { name: 'Icon', type: 'object?', default: 'null', summary: 'Content shown beside the label. A string, a control, or anything your templates handle.' },
  { name: 'IconTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template used to render Icon.' },
  { name: 'IconPlacement', type: 'IconPlacement', default: 'Left', summary: 'Which side of the label the icon sits on.' },
  { name: 'IsLoading', type: 'bool', default: 'false', summary: 'Shows a progress ring and suppresses both Click and Command.' },
  { name: 'IsFullWidth', type: 'bool', default: 'false', summary: 'Stretches the button across its parent.' },
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Inherited from Avalonia\'s Button, along with Click, ClickMode, IsDefault and IsCancel.' },
]" />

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
| `KitRadiusSm` / `Md` / `Lg` / `Pill` | Corner treatment per size and shape. |
