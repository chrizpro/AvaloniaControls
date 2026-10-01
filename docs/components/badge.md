# Badge

## Presentation and behavior options

Related design reference: [MUI Badge API](https://mui.com/material-ui/api/badge/). These options use Avalonia properties and templates rather than React slots.

<Example example="badge-options" poster="/snapshots/fig-badge-options-light.png" posterDark="/snapshots/fig-badge-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Badge Count="{Binding UnreadCount}" IsInvisible="{Binding HideBadge}" />
```

`IsInvisible` hides the badge without losing its count; clearing it restores the normal zero-count rules. `CountFormatter` is a C# delegate called with the uncapped count; returning null falls back to normal `MaxCount` formatting. The formatter must be fast and side-effect free. Use inherited alignment and margin when overlaying a badge on another control.

<Api :rows="[
  { name: 'IsInvisible', type: 'bool', default: 'false', summary: 'Hides the badge without changing its count.' },
  { name: 'CountFormatter', type: 'Func<int, string>?', default: 'null', summary: 'Optional formatter for counts, including values above MaxCount.' },
]" />

A compact count or status adornment for a tab, a menu entry or an avatar.

```xml
<kit:Badge Count="{Binding UnreadCount}" />
<kit:Badge Content="New" Variant="Primary" />
<kit:Badge IsDot="True" Variant="Success" />
```

<Figure src="/snapshots/fig-badge-light.png" dark="/snapshots/fig-badge-dark.png" alt="Badges showing counts, colour variants, dots, and badges beside labels" />

## Counts

`Count` is the property for a number. Past `MaxCount` it reads as `99+`, and at zero the badge hides
itself, because a badge reading 0 is noise. Set `ShowZero` when zero means something.

```xml
<kit:Badge Count="{Binding Notifications}" MaxCount="9" />
```

`Count` takes precedence over `Content`. Use `Content` for short words — `New`, `Beta` — and `IsDot`
for an indicator with no text at all.

## Variants

`Danger` is the default because an unread count is the common case. `Primary` marks something new,
`Neutral` a count that informs rather than demands, and `Success` and `Warning` a status.

## API

<Api :rows="[
  { name: 'Count', type: 'int?', default: 'null', summary: 'A number to show, capped at MaxCount and hidden at zero.' },
  { name: 'MaxCount', type: 'int', default: '99', summary: 'The largest count shown exactly; above it the badge reads 99+.' },
  { name: 'ShowZero', type: 'bool', default: 'false', summary: 'Shows a count of zero rather than hiding.' },
  { name: 'Variant', type: 'BadgeVariant', default: 'Danger', summary: 'Danger, Primary, Neutral, Success or Warning.' },
  { name: 'IsDot', type: 'bool', default: 'false', summary: 'A small dot with no text.' },
  { name: 'Content', type: 'object?', default: 'null', summary: 'Inherited. Short text when Count is not set.' },
]" />
