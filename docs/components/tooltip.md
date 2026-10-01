# Tooltip

## Presentation and behavior options

Related design reference: [MUI Tooltip API](https://mui.com/material-ui/api/tooltip/). These options use Avalonia properties and templates rather than React slots.

<Example example="tooltip-options" poster="/snapshots/fig-tooltip-options-light.png" posterDark="/snapshots/fig-tooltip-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<Button Content="Details" ToolTip.Placement="Top" ToolTip.ShowDelay="400">
  <ToolTip.Tip>
    <kit:Tooltip Content="Learn more about this setting." ShowArrow="True" />
  </ToolTip.Tip>
</Button>
```

`Tooltip` is a surface, not a competing hover service. Avalonia owns placement, show delay, popup lifecycle, and target tracking. `ShowArrow` adds a downward arrow centered on the surface: use it above a target; other placements do not automatically rotate the arrow. Inherited `MaxWidth`, padding, foreground, background, and corner radius control the wrapping surface.

In C#, `AttachTo(target, showDelay: 400, placement: PlacementMode.Top)` installs this surface on Avalonia’s native tooltip service. `ShowFor(target)` opens it only for an attached target that still owns this tooltip; `HideFor(target)` closes it without touching a replacement tooltip. Use a distinct tooltip instance per target.

### Popup methods

<Api kind="methods" :rows="[
  { name: 'AttachTo(target, showDelay, placement)', type: 'void', summary: 'Installs this surface with the native hover service. Default delay: 400ms; placement: Top.' },
  { name: 'ShowFor(target)', type: 'bool', summary: 'Requests opening for an attached target that owns this surface.' },
  { name: 'HideFor(target)', type: 'bool', summary: 'Closes this surface without affecting a replacement tooltip.' },
]" />

Placement and timing use the [Avalonia ToolTip service](https://docs.avaloniaui.net/api/avalonia/controls/tooltip).

<Api :rows="[
  { name: 'ShowArrow', type: 'bool', default: 'false', summary: 'Shows a downward-pointing arrow on the tooltip surface.' },
]" />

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
