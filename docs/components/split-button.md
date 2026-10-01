# Split button

A primary action with a chevron that opens related alternatives. Use it when one choice is the
usual path—Save, for example—but nearby choices such as Save as still matter.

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

## API

<Api :rows="[
  { name: 'Variant', type: 'ButtonVariant', default: 'Filled', summary: 'Filled, Tonal or Outlined visual emphasis.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, medium or large density.' },
  { name: 'Icon', type: 'object?', default: 'null', summary: 'Content before the primary label.' },
  { name: 'Flyout', type: 'FlyoutBase?', default: 'null', summary: 'Inherited popup opened by the secondary segment.' },
  { name: 'Command / CommandParameter', type: 'ICommand? / object?', default: 'null', summary: 'Inherited primary action.' },
]" />

The control derives from Avalonia `SplitButton`, so subclasses can use the framework's protected
input and template hooks. Templates can target `:filled`, `:tonal`, `:outlined`, `:small`,
`:large` and `:has-icon`.
