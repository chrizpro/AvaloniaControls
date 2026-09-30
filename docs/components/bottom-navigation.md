# Bottom navigation

Use `BottomNavigation` for three to five peer destinations. Items accept an icon, label, and
optional badge while selection follows Avalonia's standard `ListBox` model.

<Example example="bottom-navigation" poster="/snapshots/fig-bottom-navigation-light.png" posterDark="/snapshots/fig-bottom-navigation-dark.png" :height="560" phoneOnly />

```xml
<kit:BottomNavigation SelectedIndex="0">
  <kit:BottomNavigationItem Icon="⌂" Label="Home" />
  <kit:BottomNavigationItem Icon="✉" Label="Inbox" Badge="3" />
</kit:BottomNavigation>
```

`SelectIndex()` provides an intent path that preserves `SelectedIndex` bindings and runs the
optional `CanSelectIndex` policy. `SelectionCommitted` reports previous/current indexes for both
method and ordinary selection changes.

The figure shows four destinations with an unread badge, and three with the middle one selected.
Keep to three to five: two is a segmented control, and six will not fit a phone's width with legible
labels.
