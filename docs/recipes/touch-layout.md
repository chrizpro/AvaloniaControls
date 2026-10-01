# A touch-friendly settings layout

**Goal:** make the same settings content usable in a desktop window and a narrow phone-sized view.
Layout width and input modality are separate: a narrow desktop window may still use a mouse, and a
wide tablet may still use touch.

## Let the view constrain the layout

```xml
<ScrollViewer HorizontalScrollBarVisibility="Disabled">
  <StackPanel Margin="16" Spacing="20" MaxWidth="640"
               HorizontalAlignment="Stretch">
    <TextBlock Text="Preferences" FontSize="24" TextWrapping="Wrap" />

    <kit:TextField Label="Display name" Text="{Binding DisplayName, Mode=TwoWay}" />

    <kit:SettingsRow Content="Notifications"
                     SupportingText="Updates about the projects you follow.">
      <kit:SettingsRow.ValueContent>
        <kit:Switch IsChecked="{Binding NotificationsEnabled, Mode=TwoWay}" />
      </kit:SettingsRow.ValueContent>
    </kit:SettingsRow>

    <WrapPanel>
      <kit:Button Content="Cancel" Variant="Outlined" Margin="0,0,8,8" />
      <kit:Button Content="Save changes" Command="{Binding SaveCommand}" Margin="0,0,8,8" />
    </WrapPanel>
  </StackPanel>
</ScrollViewer>
```

`MaxWidth` limits very wide layouts without forcing a width that overflows a phone. The scroll viewer
allows the form to grow vertically, and the action panel can wrap instead of squeezing its buttons.
The Cancel action is intentionally unwired here; connect it to your application's navigation or
reset command before shipping the screen.

The Kit's adaptive controls follow window width and pointer modality, but they do not automatically
rearrange an arbitrary application view. Wrapping, scrolling, content constraints, and any alternate
page structure remain application layout decisions.

## Force touch mode when testing

For a deterministic preview, wrap the content in:

```xml
<Border kit:KitAdaptive.FormFactor="Compact"
         kit:KitAdaptive.InputMode="Touch">
  <!-- The settings content goes here. -->
</Border>
```

These inherited attached properties override adaptive decisions for participating Kit controls.
They do not resize the window, make a mouse event into a native touch event, or retrofit arbitrary
third-party controls. Also test actual narrow bounds, such as a 390px-wide host.

Remove forced values in the production layout when you want automatic detection. Avoid selecting a
phone layout solely because the app runs on Android or iOS: a window's available room is a more
useful constraint.

## Check the whole journey

Try keyboard navigation, long translated labels, large text, and the on-screen keyboard. Verify that
the focused field and primary action remain reachable by scrolling. Leave explanatory text visible
instead of putting essential instructions in a hover tooltip.

Related: [Adaptive axis](/guide/adaptive), [Settings form](/recipes/settings-form),
[Settings row](/components/settings-row).
