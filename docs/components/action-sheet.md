# Action sheet

`ActionSheet` is a `Sheet` of actions that closes itself when one is chosen: the thumb-reachable
answer to a context menu.

<Example
  example="action-sheet"
  poster="/snapshots/fig-action-sheet-light.png"
  posterDark="/snapshots/fig-action-sheet-dark.png"
  :height="600"
  caption="Press Show actions, then choose one."
  phoneOnly />

```xml
<kit:ActionSheet Title="Design review.pdf" IsOpen="{Binding IsActionsOpen}">
    <StackPanel>
        <kit:ActionSheetItem Icon="↗" Content="Share" Command="{Binding ShareCommand}" />
        <kit:ActionSheetItem Icon="✎" Content="Rename" Command="{Binding RenameCommand}" />
        <kit:ActionSheetItem Icon="✕" Content="Delete" IsDestructive="True"
                             Command="{Binding DeleteCommand}" />
    </StackPanel>
</kit:ActionSheet>
```

It is a sheet in every other respect, so the scrim, the drag to dismiss, Escape and the detents are
inherited rather than redone. See [Sheet](/components/sheet) for those.

`ActionSheetItem` derives from `Button`, so `Command`, `CommandParameter` and `Click` behave as
expected. The command runs first and the sheet closes after it. Set `StaysOpen` on an item that
toggles something the user may want to press twice.

## Not in this version

Opening from a long press. The sheet is opened by setting `IsOpen`; wiring that to a press-and-hold on
a row is left to the screen.

## API

<Api :rows="[
  { name: 'IsOpen / Title / Detent', type: '—', summary: 'Inherited from Sheet.' },
  { name: 'ActionSheetItem.Icon', type: 'object?', default: 'null', summary: 'Content shown before the label.' },
  { name: 'ActionSheetItem.IsDestructive', type: 'bool', default: 'false', summary: 'Marks an action that deletes or cannot be undone.' },
  { name: 'ActionSheetItem.StaysOpen', type: 'bool', default: 'false', summary: 'Keeps the sheet open after the action runs.' },
]" />

`ActionInvoked` reports the exact `ActionSheetItem` after its native button action runs. Override
`OnActionInvoked` when a specialized action sheet needs shared behavior; opening, closing,
cancellation, and close reasons are inherited from `Sheet`.
