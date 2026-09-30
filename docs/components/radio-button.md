# Radio button

One choice from a small, visible set. For a long list or a choice that needs filtering, use
[Dropdown](/components/dropdown) instead.

```xml
<StackPanel>
    <kit:RadioButton GroupName="delivery" Content="Standard delivery" IsChecked="True" />
    <kit:RadioButton GroupName="delivery" Content="Express delivery" />
</StackPanel>
```

`RadioButton` derives from Avalonia's built-in radio button, so controls with the same `GroupName`
keep the framework's exclusive-selection, keyboard and accessibility behavior.

::: tip Every example is the real control
The posters are rendered by the test suite. Press **Try it** to make a selection in the WebAssembly
playground, or switch to **Phone** to see the touch-sized row.
:::

## Exclusive selection

Give every option in one logical choice the same non-empty `GroupName`. Keep the label specific: a
radio button answers a question, so "Express delivery" is better than "Option 2".

<Example
  example="radio-button-states"
  poster="/snapshots/fig-radio-button-states-light.png"
  posterDark="/snapshots/fig-radio-button-states-dark.png"
  :height="480"
  caption="Choose an option, then turn Enabled off to inspect the disabled treatment." />

A group should normally have one checked option when it becomes usable. If no selection is valid,
make the field required and explain what must be selected instead of disguising a missing value.

## A group

<Figure src="/snapshots/fig-radio-button-group-light.png" dark="/snapshots/fig-radio-button-group-dark.png" alt="Three radio buttons under a caption, the middle one selected" />

```xml
<kit:RadioButton Content="Monthly" GroupName="Billing" IsChecked="{Binding IsMonthly}" />
<kit:RadioButton Content="Yearly — two months free" GroupName="Billing" IsChecked="{Binding IsYearly}" />
<kit:RadioButton Content="Lifetime" GroupName="Billing" IsChecked="{Binding IsLifetime}" />
```

For two to five short options shown side by side, a
[segmented control](/components/segmented-control) takes less room and says the same thing.

## Size and touch

`Size` uses the shared interactive-control ramp. The dot and label grow together for pointer density,
then the entire row is raised to the 44px target when the last input was a finger.

<Example
  example="radio-button-sizing"
  poster="/snapshots/fig-radio-button-sizing-light.png"
  posterDark="/snapshots/fig-radio-button-sizing-dark.png"
  :height="420" />

## API

<Api :rows="[
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large. Changes the indicator, label and row height together.' },
  { name: 'GroupName', type: 'string?', default: 'null', summary: 'Inherited group identifier. Buttons with the same name select exclusively.' },
  { name: 'IsChecked', type: 'bool?', default: 'false', summary: 'Inherited selected state. Set one option in a group to true initially.' },
  { name: 'Content', type: 'object?', default: 'null', summary: 'Inherited label or custom content beside the indicator.' },
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Inherited command, with CommandParameter and normal selection behavior.' },
]" />

## Styling

| Token | Where it lands |
| --- | --- |
| `KitBrushPrimary` / `PrimaryHover` / `PrimaryPressed` | Selected indicator fill. |
| `KitBrushSurfaceRaised` / `OutlineStrong` | Unselected indicator fill and outline. |
| `KitBrushFocusRing` | Ring around the indicator for keyboard focus. |
| `KitBrushDisabledBackground` / `DisabledForeground` | Disabled indicator and label. |
| `KitControlHeightSm` / `Md` / `Lg` | Pointer row-height ramp. |
| `KitTouchTargetMin` | Minimum row height after touch input. |

