# Segmented button

A compact selection segment. Place several in a row for a small mutually exclusive or multi-select choice.

```xml
<StackPanel Orientation="Horizontal">
    <kit:SegmentedButton Content="Grid" IsChecked="{Binding IsGrid}" />
    <kit:SegmentedButton Content="List" IsChecked="{Binding IsList}" />
</StackPanel>
```

<Example example="forms" poster="/snapshots/form-controls-light.png" posterDark="/snapshots/form-controls-dark.png" :height="720" />

`SegmentedButton` derives from Avalonia's `ToggleButton`; use your view model to enforce exclusivity when the group represents one choice.


