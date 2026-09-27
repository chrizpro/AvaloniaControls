# Swipe action row

`SwipeActionRow` reveals contextual actions with a horizontal drag. `RevealSide` is two-way, so a
view model can open or close either edge as well.

<Example example="swipe-action-row" poster="/snapshots/swipe-action-row-light.png" posterDark="/snapshots/swipe-action-row-dark.png" :height="560" phoneOnly />

```xml
<kit:SwipeActionRow RevealSide="Trailing" TrailingActions="Delete">Message preview</kit:SwipeActionRow>
```
