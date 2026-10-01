# Speed dial

A floating trigger that reveals a small group of closely related actions. It works best for two to
five creation actions in a canvas or mobile page—not as a replacement for general navigation.

```xml
<kit:SpeedDial IsOpen="{Binding IsCreateOpen, Mode=TwoWay}" Direction="Up">
  <kit:SpeedDialAction Icon="▣" Content="Photo" Command="{Binding AddPhotoCommand}" />
  <kit:SpeedDialAction Icon="▤" Content="Document" Command="{Binding AddDocumentCommand}" />
</kit:SpeedDial>
```

<Example example="speed-dial" poster="/snapshots/fig-speed-dial-light.png" posterDark="/snapshots/fig-speed-dial-dark.png" :height="520" caption="Open upward with labels, left without labels, or keep the dial closed." />

Vertical dials show `Content` as a visible label; horizontal dials retain it as action content
without forcing labels into a crowded row. Escape closes an open dial and restores trigger focus.

## API

<Api :rows="[
  { name: 'IsOpen', type: 'bool', default: 'false', summary: 'Whether actions are revealed; binds two-way.' },
  { name: 'Icon', type: 'object?', default: '+', summary: 'Trigger content.' },
  { name: 'Direction', type: 'SpeedDialDirection', default: 'Up', summary: 'Up, Down, Left or Right.' },
  { name: 'CloseOnAction', type: 'bool', default: 'true', summary: 'Closes after a SpeedDialAction is invoked.' },
  { name: 'SpeedDialAction.Icon', type: 'object?', default: 'null', summary: 'Glyph inside an action button.' },
]" />

<Api kind="methods" :rows="[
  { name: 'Open()', type: 'void', summary: 'Reveals the actions without replacing an IsOpen binding.' },
  { name: 'Close()', type: 'void', summary: 'Hides the actions without replacing an IsOpen binding.' },
]" />
