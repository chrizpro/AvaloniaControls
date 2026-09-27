# Checkbox

A binary setting, with an optional third **mixed** state for a parent whose children do not agree.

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

## Checked, mixed and disabled

Use the mixed state only to report a partial selection, usually on a parent setting. It does not mean
"not decided yet" — use unchecked until a user has made a choice.

<Example
  example="checkbox-states"
  poster="/snapshots/toggles-states-light.png"
  posterDark="/snapshots/toggles-states-dark.png"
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

## Size and touch

`Size` changes the visible indicator and type size together. It shares the `Small`, `Medium` and
`Large` ramp with the other interactive Kit controls. On touch, every size is raised to the 44px
minimum target; density is a pointer concern, not something a phone user should have to pay for.

<Example
  example="checkbox-sizing"
  poster="/snapshots/toggles-sizing-light.png"
  posterDark="/snapshots/toggles-sizing-dark.png"
  :height="420" />

## API

<Api :rows="[
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large. Changes the indicator, label and row height together.' },
  { name: 'IsChecked', type: 'bool?', default: 'false', summary: 'Inherited nullable toggle state. Null is rendered as the mixed mark.' },
  { name: 'IsThreeState', type: 'bool', default: 'false', summary: 'Inherited. Enables the mixed (null) state in the interaction cycle.' },
  { name: 'Content', type: 'object?', default: 'null', summary: 'Inherited label or custom content beside the indicator.' },
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Inherited command, with CommandParameter and normal toggle behavior.' },
]" />

## Styling

| Token | Where it lands |
| --- | --- |
| `KitBrushPrimary` / `PrimaryHover` / `PrimaryPressed` | Checked and mixed indicator fill. |
| `KitBrushSurfaceRaised` / `OutlineStrong` | Unchecked indicator fill and outline. |
| `KitBrushFocusRing` | Ring around the indicator for keyboard focus. |
| `KitBrushDisabledBackground` / `DisabledForeground` | Disabled indicator and label. |
| `KitControlHeightSm` / `Md` / `Lg` | Pointer row-height ramp. |
| `KitTouchTargetMin` | Minimum row height after touch input. |

