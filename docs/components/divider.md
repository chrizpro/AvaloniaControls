# Divider

## Presentation and behavior options

Related design reference: [MUI Divider API](https://mui.com/material-ui/api/divider/). These options use Avalonia properties and templates rather than React slots.

<Example example="divider-options" poster="/snapshots/fig-divider-options-light.png" posterDark="/snapshots/fig-divider-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Divider Label="OR" LineThickness="2" LabelAlignment="Left" />
```

`LineThickness` applies to horizontal and vertical separators, including lines beside a label. `LabelAlignment` supports Left, Center, and Right on horizontal labeled dividers; Stretch uses the centered layout. Inherited `Background` is the line brush. Negative or non-finite thickness becomes zero.

<Api :rows="[
  { name: 'LineThickness', type: 'double', default: '1d', summary: 'Thickness of the separator in device-independent pixels.' },
  { name: 'LabelAlignment', type: 'HorizontalAlignment', default: 'HorizontalAlignment.Center', summary: 'Positions the label at the left, center, or right of the line.' },
]" />

A horizontal or vertical rule between groups of related content.

```xml
<kit:Divider />
<kit:Divider Label="OR" />
<kit:Divider Orientation="Vertical" Height="20" />
```

<Figure src="/snapshots/fig-divider-light.png" dark="/snapshots/fig-divider-dark.png" alt="Dividers between groups, with a label, vertical between actions, and as a date in a thread" />

Use a divider between logical groups, not as a replacement for spacing: two groups that are simply
far apart need margin, not a line.

## With a label

`Label` breaks a horizontal divider in the middle for a short piece of text: `OR` between two ways to
sign in, or a day between two days of messages. It has no effect on a vertical divider.

## API

<Api :rows="[
  { name: 'Orientation', type: 'Orientation', default: 'Horizontal', summary: 'Horizontal stretches across its container; Vertical down it.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Text in a break in the middle of a horizontal divider.' },
]" />
