# Floating action button

`FloatingActionButton` keeps the screen's primary creation action within thumb reach. Set
`IsExtended="False"` to collapse its label while retaining the icon and 56px touch target.

<Example example="floating-action-button" poster="/snapshots/fig-floating-action-button-light.png" posterDark="/snapshots/fig-floating-action-button-dark.png" :height="560" phoneOnly />

```xml
<kit:FloatingActionButton Icon="+" Content="Compose" IsExtended="True" />
```

`IsExtended="False"` is for a screen that has scrolled: the label collapses and the icon stays, so
the action is still there without covering content. Bind it to the scroll direction to collapse on
the way down and extend on the way back up.

```xml
<kit:FloatingActionButton Icon="+" Content="Compose"
                          IsExtended="{Binding IsAtTop}"
                          Command="{Binding ComposeCommand}"
                          HorizontalAlignment="Right" VerticalAlignment="Bottom" Margin="20" />
```

Use one per screen, for the one thing the screen is for. A second floating button is a sign the
first is not the primary action.
