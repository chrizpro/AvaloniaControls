# Divider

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
