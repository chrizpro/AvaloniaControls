# Timeline

## Presentation and behavior options

Related design reference: [MUI Timeline API](https://mui.com/material-ui/api/timeline/). These options use Avalonia properties and templates rather than React slots.

<Example example="timeline-options" poster="/snapshots/fig-timeline-options-light.png" posterDark="/snapshots/fig-timeline-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Timeline ItemSpacing="8" ShowConnectors="False">
  <kit:TimelineItem Header="Build completed" Time="09:41" Content="All checks passed." />
  <kit:TimelineItem Header="Published" Time="09:45" />
</kit:Timeline>
```

`ItemSpacing` and `ShowConnectors` inherit into each `TimelineItem`; a local item setting overrides the group value. Spacing does not add a gap after the final entry, and the final connector stays hidden. `TimelineItem.HeaderTemplate` and `MarkerTemplate` provide data-driven title and marker slots. Existing body templates and time-column sizing remain available.

<Api :rows="[
  { name: 'ItemSpacing', type: 'double', default: '26d', summary: 'Space below each entry except the final entry.' },
  { name: 'ShowConnectors', type: 'bool', default: 'true', summary: 'Whether lines connect timeline entries.' },
  { name: 'TimelineItem.HeaderTemplate / MarkerTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Render custom title and marker data.' },
]" />

Displays an ordered history with time, marker, heading and arbitrary detail content.

```xml
<kit:Timeline TimeWidth="88">
  <kit:TimelineItem Header="Ordered" Time="Mon 09:41" Variant="Success">
    Two items, paid by card.
  </kit:TimelineItem>
  <kit:TimelineItem Header="Out for delivery" Time="Today" />
  <kit:TimelineItem Header="Delivered" Variant="Neutral">Not yet.</kit:TimelineItem>
</kit:Timeline>
```

<Example example="timeline" poster="/snapshots/fig-timeline-light.png" posterDark="/snapshots/fig-timeline-dark.png" :height="520" caption="Status variants and custom markers communicate state without constraining the event body." />

Use `ItemsSource` and an `ItemTemplate` for data-driven histories. `TimeWidth` aligns timestamps
across the collection; each item inherits it unless explicitly overridden.

## API

<Api :rows="[
  { name: 'Timeline.TimeWidth', type: 'double', default: '80', summary: 'Shared width of the time column.' },
  { name: 'TimelineItem.Header', type: 'object?', default: 'null', summary: 'Event heading.' },
  { name: 'TimelineItem.Time', type: 'string?', default: 'null', summary: 'Timestamp or short date label.' },
  { name: 'TimelineItem.Marker', type: 'object?', default: 'null', summary: 'Custom content inside the marker.' },
  { name: 'TimelineItem.Variant', type: 'TimelineVariant', default: 'Default', summary: 'Default, Neutral, Success, Warning or Danger.' },
  { name: 'TimelineItem.Content', type: 'object?', default: 'null', summary: 'Arbitrary event details.' },
]" />
