# Progress ring

## Presentation and behavior options

Related design reference: [MUI CircularProgress API](https://mui.com/material-ui/api/circular-progress/). These options use Avalonia properties and templates rather than React slots.

<Example example="progress-ring-options" poster="/snapshots/fig-progress-ring-options-light.png" posterDark="/snapshots/fig-progress-ring-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:ProgressRing IsIndeterminate="False" Value="{Binding UploadPercent}"
                   Diameter="48" StrokeThickness="4" TrackBrush="LightSlateGray" />
```

`Value` is a percentage clamped to 0–100, not a pixel count. `IsIndeterminate` defaults to true to preserve the existing spinner. `IsAnimationEnabled=false` stops rotation without hiding the arc. `SweepAngle` is read-only and reflects the current mode. `TrackBrush`, inherited `Foreground`, `Diameter`, `StrokeThickness`, and `ShowTrack` independently control appearance.

<Api :rows="[
  { name: 'IsIndeterminate', type: 'bool', default: 'true', summary: 'Whether the arc spins rather than displays Value.' },
  { name: 'Value', type: 'double', default: '0d', summary: 'Determinate percentage, clamped to zero through one hundred.' },
  { name: 'IsAnimationEnabled', type: 'bool', default: 'true', summary: 'Allows rotation of an indeterminate arc.' },
  { name: 'TrackBrush', type: 'IBrush?', default: 'null', summary: 'Brush for the background track.' },
]" />

A circular indicator for work in progress. It defaults to indeterminate activity and is also used
inside busy Button, Dropdown, and Card states. Set `IsIndeterminate="False"` and bind `Value` for
known progress, or use [Linear progress](/components/linear-progress) for a horizontal presentation.

```xml
<kit:ProgressRing Diameter="40" StrokeThickness="4" />
```

<Example example="progress-ring" poster="/snapshots/fig-progress-ring-light.png" posterDark="/snapshots/fig-progress-ring-dark.png" :height="280" caption="Three sizes, including a ring without its faint background track." />

Pair the ring with nearby text naming the task when the loading state needs an accessible explanation.

## API

<Api :rows="[
  { name: 'Diameter', type: 'double', default: '16', summary: 'Outer size in device-independent pixels.' },
  { name: 'StrokeThickness', type: 'double', default: '2', summary: 'Width of the spinning arc.' },
  { name: 'ShowTrack', type: 'bool', default: 'true', summary: 'Shows the faint full circle behind the arc.' },
  { name: 'Foreground', type: 'IBrush?', summary: 'Inherited brush used for the arc and track.' },
]" />
