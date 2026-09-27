# Segmented button

A compact selection segment. Place several in a row for a small mutually exclusive or multi-select choice.

```xml
<StackPanel Orientation="Horizontal">
    <kit:SegmentedButton Content="Grid" IsChecked="{Binding IsGrid}" />
    <kit:SegmentedButton Content="List" IsChecked="{Binding IsList}" />
</StackPanel>
```

<Example example="segmented-button" poster="/snapshots/segmented-button-light.png" posterDark="/snapshots/segmented-button-dark.png" :height="360" />

`SegmentedButton` derives from Avalonia's `ToggleButton`; use your view model to enforce exclusivity when the group represents one choice.

