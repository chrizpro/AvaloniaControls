# Segmented button

A compact selection segment. Place several in a row for a small mutually exclusive or multi-select choice.

```xml
<StackPanel Orientation="Horizontal">
    <kit:SegmentedButton Content="Grid" IsChecked="{Binding IsGrid}" />
    <kit:SegmentedButton Content="List" IsChecked="{Binding IsList}" />
</StackPanel>
```

<Example example="segmented-button" poster="/snapshots/fig-segmented-button-light.png" posterDark="/snapshots/fig-segmented-button-dark.png" :height="360" />

`SegmentedButton` derives from Avalonia's `ToggleButton`; use your view model to enforce exclusivity when the group represents one choice.

## Sizes

<Figure src="/snapshots/fig-segmented-button-sizes-light.png" dark="/snapshots/fig-segmented-button-sizes-dark.png" alt="Pairs of segments at small, medium and large sizes" />

## One of a set

A row of segmented buttons leaves exclusivity to you, which is right when several can be on at once —
bold, italic and underline. When exactly one must be chosen, use a
[segmented control](/components/segmented-control): it derives from `ListBox`, so the exclusivity,
`SelectedItem` and keyboard navigation come with it.
