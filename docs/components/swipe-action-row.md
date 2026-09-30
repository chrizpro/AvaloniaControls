# Swipe action row

`SwipeActionRow` reveals contextual actions with a horizontal drag. `RevealSide` is two-way, so a
view model can open or close either edge as well.

<Example example="swipe-action-row" poster="/snapshots/fig-swipe-action-row-light.png" posterDark="/snapshots/fig-swipe-action-row-dark.png" :height="560" phoneOnly />

```xml
<kit:SwipeActionRow RevealSide="Trailing" TrailingActions="Delete">Message preview</kit:SwipeActionRow>
```

Use `RevealLeading()`, `RevealTrailing()`, or `CloseActions()` from code. `CanRevealSide` can reject
an edge—for example, suppressing Delete for a protected row—and `RevealChanged` plus
`OnRevealChanged` expose the committed state.

The figure shows a row at rest and with each edge revealed. Leading actions are for the gentle
action (mark as read, pin); trailing actions for the destructive one, so that the direction that is
easiest to swipe by accident is the one that asks before it deletes.

```xml
<kit:SwipeActionRow RevealSide="{Binding RevealSide}">
    <kit:SwipeActionRow.LeadingActions>
        <kit:Button Content="Read" Variant="Text" Command="{Binding MarkReadCommand}" />
    </kit:SwipeActionRow.LeadingActions>
    <kit:SwipeActionRow.TrailingActions>
        <kit:Button Content="Delete" Variant="Danger" Command="{Binding DeleteCommand}" />
    </kit:SwipeActionRow.TrailingActions>
    <views:MessagePreview />
</kit:SwipeActionRow>
```
