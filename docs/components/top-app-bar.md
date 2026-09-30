# Top app bar

`TopAppBar` anchors back navigation, a concise screen title, and screen-level actions. Enable
`IsElevated` when content scrolls beneath it.

<Example example="top-app-bar" poster="/snapshots/fig-top-app-bar-light.png" posterDark="/snapshots/fig-top-app-bar-dark.png" :height="560" phoneOnly />

```xml
<kit:TopAppBar IsElevated="True" NavigationContent="←" Actions="⋮">Inbox</kit:TopAppBar>
```

The figure shows the three arrangements screens use: a title alone, a title between back navigation
and actions, and an elevated bar over content that has scrolled beneath it.

```xml
<kit:TopAppBar Content="Design review">
    <kit:TopAppBar.NavigationContent>
        <kit:Button Icon="‹" Variant="Text" Shape="Pill" Command="{Binding Stack.BackCommand}" />
    </kit:TopAppBar.NavigationContent>
    <kit:TopAppBar.Actions>
        <StackPanel Orientation="Horizontal">
            <kit:Button Icon="☆" Variant="Text" Shape="Pill" />
            <kit:Button Icon="⋮" Variant="Text" Shape="Pill" />
        </StackPanel>
    </kit:TopAppBar.Actions>
</kit:TopAppBar>
```

Without `NavigationContent` the title moves to the leading edge rather than leaving a gap where the
back button would be. Bind the back button to a [navigation stack](/components/navigation-stack)'s
`BackCommand` and it disables itself on the root page.
