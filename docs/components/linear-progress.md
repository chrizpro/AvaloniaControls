# Linear progress

## Presentation and behavior options

Related design reference: [MUI LinearProgress API](https://mui.com/material-ui/api/linear-progress/). These options use Avalonia properties and templates rather than React slots.

<Example example="linear-progress-options" poster="/snapshots/fig-linear-progress-options-light.png" posterDark="/snapshots/fig-linear-progress-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:LinearProgress Value="{Binding UploadPercent}" ShowValue="True"
                    ValueFormat="{}{0:0.0}% complete" IsAnimationEnabled="False" />
```

`TrackBrush` customizes the unfilled track while inherited `Foreground` controls the fill. `IsAnimationEnabled=false` leaves an indeterminate segment static; it does not switch to determinate mode. `ValueFormat` is a C# composite format receiving the normalized percentage (0–100), using current culture. Invalid composite formats fall back to the default percentage text.

<Api :rows="[
  { name: 'IsAnimationEnabled', type: 'bool', default: 'true', summary: 'Allows indeterminate sweep animation.' },
  { name: 'TrackBrush', type: 'IBrush?', default: 'null', summary: 'Brush for the unfilled track.' },
  { name: 'ValueFormat', type: 'string', default: '{0:0}%', summary: 'Composite format for the normalized percentage.' },
]" />

A horizontal bar showing how much of a known amount of work is done, or that work is under way when
the amount is not known.

```xml
<kit:LinearProgress Value="{Binding UploadedBytes}" Maximum="{Binding TotalBytes}" />
<kit:LinearProgress Label="Uploading photos" ShowValue="True" Value="{Binding Percent}" />
<kit:LinearProgress IsIndeterminate="True" />
```

<Figure src="/snapshots/fig-linear-progress-light.png" dark="/snapshots/fig-linear-progress-dark.png" alt="Determinate bars at several values, bars with a label and percentage, a success-coloured bar and a thicker bar" />

## Determinate and indeterminate

Use a value whenever the work can be counted: bytes, files, steps. `IsIndeterminate` is for work
that cannot — waiting on a server — and shows a segment sweeping the track instead. Setting a value
with `SetProgress()` switches an indeterminate bar back to determinate.

## Label and value

`Label` puts a caption above the bar and `ShowValue` the percentage opposite it, so the bar and what
it measures read as one control.

## Colour and thickness

`Foreground` is the fill; bind it to a status token when finishing is itself the message. `MinHeight`
is the thickness of the track.

```xml
<kit:LinearProgress Value="100" Foreground="{DynamicResource KitBrushSuccess}" />
<kit:LinearProgress Value="60" MinHeight="10" />
```

## API

<Api :rows="[
  { name: 'Value', type: 'double', default: '0', summary: 'Progress between Minimum and Maximum.' },
  { name: 'Minimum / Maximum', type: 'double', default: '0 / 100', summary: 'The range.' },
  { name: 'IsIndeterminate', type: 'bool', default: 'false', summary: 'Shows activity rather than a value.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption above the bar.' },
  { name: 'ShowValue', type: 'bool', default: 'false', summary: 'Shows the percentage above the bar.' },
  { name: 'Fraction', type: 'double', summary: 'Progress as a proportion of the range, from 0 to 1.' },
  { name: 'ValueText', type: 'string', summary: 'Progress as a whole percentage.' },
  { name: 'SetProgress(value) / Increment(amount)', type: 'bool', summary: 'Moves the value from code without replacing a binding.' },
  { name: 'Completed', type: 'event', summary: 'Raised when a determinate value reaches the maximum.' },
]" />
