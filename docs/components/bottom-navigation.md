# Bottom navigation

Use `BottomNavigation` for three to five peer destinations. Items accept an icon, label, and
optional badge while selection follows Avalonia's standard `ListBox` model.

<Example example="bottom-navigation" poster="/snapshots/bottom-navigation-light.png" posterDark="/snapshots/bottom-navigation-dark.png" :height="560" phoneOnly />

```xml
<kit:BottomNavigation SelectedIndex="0">
  <kit:BottomNavigationItem Icon="⌂" Label="Home" />
  <kit:BottomNavigationItem Icon="✉" Label="Inbox" Badge="3" />
</kit:BottomNavigation>
```
