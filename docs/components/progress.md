# Progress

## Overview

`Progress` shows how far something has got, or that it is busy. It is one control with four looks: a
**bar**, a **ring**, a **gauge** and a row of **segments**. They share the same `Value`, `Minimum`,
`Maximum` and `IsIndeterminate`, so you can change the look without changing anything else, and the same
control works on a page, inside a button, in a table cell and over a card.

## Examples

```xml
<kit:Progress Value="{Binding UploadedBytes}" Maximum="{Binding TotalBytes}" />
<kit:Progress Label="Uploading photos" ShowValue="True" Value="{Binding Percent}" />
<kit:Progress IsIndeterminate="True" />
```

<Figure src="/snapshots/fig-progress-light.png" dark="/snapshots/fig-progress-dark.png" alt="Bars at several values, bars with a label and percentage, a success-colored bar and a thicker bar" />

`Value` is kept between `Minimum` and `Maximum`, which are 0 and 100 unless you change them. Give it the
raw numbers, such as bytes sent and bytes in total, and the control works out the proportion. For a
different color, set `Foreground`; for the unfilled part, set `TrackBrush`.

### Variants

<Example
  example="progress"
  poster="/snapshots/fig-progress-variants-light.png"
  posterDark="/snapshots/fig-progress-variants-dark.png"
  :height="700"
  caption="Switch Variant to see the same value drawn four ways." />

```xml
<kit:Progress Variant="Circular" Value="65" ShowValue="True" Diameter="48" />
<kit:Progress Variant="Gauge" Value="72" ShowValue="True" Diameter="96" />
<kit:Progress Variant="Segmented" Value="60" SegmentCount="5" />
```

| Variant | Use it for |
| --- | --- |
| `Linear` | The default bar. Has a label, a percentage above it, and a buffer. Best for uploads and downloads. |
| `Circular` | A ring that fills clockwise from the top. Compact, so it fits inside a button, a table cell or an avatar. |
| `Gauge` | A three-quarter dial open at the bottom, with the value in the middle. For a score, a quota or a level. |
| `Segmented` | A bar split into equal pieces, filled a whole piece at a time. For steps completed, password strength or a rating. |

`ShowValue` writes the percentage above a bar, opposite the `Label`, or in the middle of a ring or gauge.
`ValueFormat` is a C# composite format that receives the percentage from 0 to 100, such as
`"{0:0.0}% complete"`. An invalid format falls back to the plain percentage. `Diameter` sizes a ring or
gauge, and `StrokeThickness` sets its stroke; leave the stroke alone and it grows with the size. The
bar and the segments take their height from `MinHeight`. `ShowTrack="False"` drops the faint unfilled
ring, which helps on a busy background.

`SegmentCount` takes 2 to 24. A segment counts as filled once the value has reached it, rounding to the
nearest, so a value of 60 with five segments fills three.

### Busy and indeterminate

```xml
<kit:Progress IsIndeterminate="True" />
<kit:Progress Variant="Circular" IsIndeterminate="True" Diameter="20" />
```

When the amount of work is not known, set `IsIndeterminate`. A bar sweeps, a ring or gauge spins, and
segments breathe. `IsAnimationEnabled="False"` leaves it still, and so does `KitPreferences.ReduceMotion`.
A gauge that is busy has no value to point at, so it spins as a ring.

### Buffering

On a linear bar, `BufferValue` draws a fainter fill ahead of `Value`, for media that has downloaded further
than it has played. `BufferBrush` changes its color. `BufferFraction` is never less than the value.

### Using it inside other controls

`Progress` sizes itself to its content, so it can go wherever a control can.

<Figure src="/snapshots/fig-progress-in-controls-light.png" dark="/snapshots/fig-progress-in-controls-dark.png" alt="Buttons showing a spinner and a ring filling to 40 and 85 percent, and a data grid with a progress bar column and a segmented column" />

**In a button.** `IsLoading` already puts a spinner in the button. Add `LoadingProgress` with a number from 0 to
100 and the spinner becomes a ring that fills. For any other look, such as a bar under the label, put a
`Progress` in `LoadingContent`.

```xml
<kit:Button Content="Uploading" IsLoading="True" LoadingProgress="{Binding Percent}" />

<kit:Button Content="Importing" IsLoading="True">
    <kit:Button.LoadingContent>
        <kit:Progress Variant="Segmented" Value="{Binding Step}" Maximum="4" SegmentCount="4" Width="60" MinHeight="6" />
    </kit:Button.LoadingContent>
</kit:Button>
```

**In a data grid.** `DataGridProgressColumn` draws each row's number as a bar, ring, gauge or segments. It is a
normal column, so sorting, resizing, hiding and pinning all work, and sorting and searching use the
number from `Binding`.

```xml
<kit:DataGrid ItemsSource="{Binding Tasks}">
    <kit:DataGridColumn Header="Task" Binding="{Binding Name}" Flex="2" />
    <kit:DataGridProgressColumn Header="Done" Binding="{Binding Percent}" Flex="2" />
    <kit:DataGridProgressColumn Header="Level" Binding="{Binding Level}" Variant="Segmented"
                                Maximum="4" SegmentCount="4" ShowValue="False" Width="120" />
</kit:DataGrid>
```

For a cell that needs more than a progress indicator, write a `CellTemplate` and put a `Progress` in it.
The grid's own `IsLoading` state, and the busy states of `Card`, `Dropdown` and `FileUpload`, are built from
the same control.

### Presentation and behavior options

<Example example="progress-options" poster="/snapshots/fig-progress-options-light.png" posterDark="/snapshots/fig-progress-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

### Stripes and shape

<Figure src="/snapshots/fig-progress-shapes-light.png" dark="/snapshots/fig-progress-shapes-dark.png" alt="Progress bars with rounded, slightly rounded and square ends, and striped bars" />

```xml
<kit:Progress Value="65" IsStriped="True" Shape="Square" />
```

`IsStriped` draws diagonal stripes over the filled part, for an upload or a job in progress. The stripes are static. `Shape` is `Full`, the default, with pill ends, `Rounded`, with a small radius, or `Square`.

## Usage notes

Use a determinate bar when you know how much there is, and an indeterminate one when you do not. Do
not leave a bar at an invented percentage. Keep the label short, and put the number where people will read
it. For work that finishes in under a second, no indicator at all is usually better than one that flashes.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BufferBrush` | `IBrush?` | `null` | Brush for the buffered part. |
| `BufferValue` | `double?` | `null` | Amount prepared ahead of Value on a bar. Null hides it. |
| `Button.LoadingProgress` | `double?` | `null` | Turns a button's loading spinner into a ring that fills. |
| `DataGridProgressColumn.Diameter` | `double` | `28` | Size of a ring or gauge cell. |
| `DataGridProgressColumn.Minimum` / `Maximum` | `double` | `0` / `100` | The range of the column's numbers. |
| `DataGridProgressColumn.SegmentCount` | `int` | `5` | Segments in a segmented cell. |
| `DataGridProgressColumn.ShowValue` | `bool` | `true` | Whether each cell also shows its percentage. |
| `DataGridProgressColumn.Variant` | [`ProgressVariant`](/csharp/progress-variant) | `Linear` | The look drawn in each cell. |
| `Diameter` | `double` | `40` | Outer size of a ring or gauge. |
| `Fraction` | `double` | `—` | The proportion done, from 0 to 1. Read-only. |
| `IsAnimationEnabled` | `bool` | `true` | Allows the sweep, spin and pulse. Also off under reduced motion. |
| `IsIndeterminate` | `bool` | `false` | Shows activity without a value. |
| `IsStriped` | `bool` | `false` | Draws diagonal stripes over the filled part. |
| `Label` | `string?` | `null` | Caption above a bar or segments. |
| `Maximum` | `double` | `100` | The value at which progress is full. |
| `Minimum` | `double` | `0` | The value at which progress is empty. |
| `SegmentCount` | `int` | `5` | Number of segments, from 2 to 24. |
| `Shape` | [`ProgressShape`](/csharp/progress-shape) | `Full` | Full, Rounded or Square ends. |
| `ShowTrack` | `bool` | `true` | Draws the faint unfilled part of a ring or gauge. |
| `ShowValue` | `bool` | `false` | Shows the percentage above a bar, or in the middle of a ring or gauge. |
| `StrokeThickness` | `double` | `NaN` | Stroke width of a ring or gauge. NaN scales it with Diameter. |
| `TrackBrush` | `IBrush?` | `null` | Brush for the unfilled part. |
| `Value` | `double` | `0` | How far along it is, kept between Minimum and Maximum. |
| `ValueFormat` | `string` | `{0:0}%` | Composite format for the percentage. |
| `ValueText` | `string` | `—` | The percentage as text. Read-only. |
| `Variant` | [`ProgressVariant`](/csharp/progress-variant) | `Linear` | `Linear`, `Circular`, `Gauge` or `Segmented`. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Increment(double amount = 1)` | `bool` | Adds to the current value. |
| `SetProgress(double value)` | `bool` | Clamps the value, switches to determinate and preserves bindings. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | Raised when a determinate value reaches Maximum. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Progress`. Entries written as `Progress:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Progress:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `:striped` | Pseudo-class set from `IsStriped`. |
| `Progress` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushPrimary` | The fill. |
| `KitBrushSurfaceVariant` | The unfilled bar and segments. |
| `KitBrushForegroundMuted` | The label and the percentage above a bar. |
| `Progress:linear` | State selector maintained by the control; use it in styles to customize that variant. |
| `Progress:circular` | State selector maintained by the control; use it in styles to customize that variant. |
| `Progress:gauge` | State selector maintained by the control; use it in styles to customize that variant. |
| `Progress:segmented` | State selector maintained by the control; use it in styles to customize that variant. |
| `Progress:indeterminate` | State selector maintained by the control; use it in styles to customize that state. |
| `Progress:spinning` | State selector maintained by the control; use it in styles to customize that state. |
