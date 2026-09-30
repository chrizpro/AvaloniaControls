# Tooltip

A compact dark surface for a word or a sentence of context: the label of an icon-only button, a
keyboard shortcut, or why something is unavailable.

```xml
<kit:Button Icon="⧉" Variant="Text">
    <ToolTip.Tip>
        <kit:Tooltip Content="Copy link" />
    </ToolTip.Tip>
</kit:Button>
```

<Figure src="/snapshots/fig-tooltip-light.png" dark="/snapshots/fig-tooltip-dark.png" alt="Tooltips holding a single label, a sentence, and a shortcut with its description" />

`Tooltip` is the surface, not the behaviour: put it in `ToolTip.Tip` on any control and Avalonia
decides when to show it, or in a flyout of your own. In `ToolTip.Tip` the application theme still
draws its own tooltip frame around it; restyle `ToolTip` in your app if you want the kit surface
alone. `Content` can be any content, so a shortcut and
its description can sit on two lines.

Keep it short. A tooltip that needs a paragraph is help text, and belongs on the page where it can
be read without holding a pointer still.

## API

<Api :rows="[
  { name: 'Content', type: 'object?', default: 'null', summary: 'The text, or any content.' },
]" />
