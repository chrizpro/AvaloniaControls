# Settings with unsaved changes

A form that has been edited and not saved should not be left without asking. `Form.IsDirty` is true
while any field's value differs from where it started, and `Form.Reset()` makes the current values the new
starting point, which is all this needs.

```xml
<kit:Form x:Name="Settings" Command="{Binding SaveCommand}">
    <StackPanel Spacing="14">
        <kit:TextField Label="Display name" Text="{Binding DisplayName}"
                       kit:Validation.Rule="required|max:40" />
        <kit:TextField Label="Contact email" Text="{Binding ContactEmail}"
                       kit:Validation.Rule="required|email" />
        <kit:Switch Content="Email me about new activity" IsChecked="{Binding Notify}" />

        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Save" Command="{Binding #Settings.SubmitCommand}" IsEnabled="{Binding #Settings.IsDirty}" />
            <kit:Button Content="Back" Variant="Text" Click="OnBackClicked" />
        </StackPanel>
    </StackPanel>
</kit:Form>

<kit:AlertDialog x:Name="Discard" Title="Discard changes?" IsDismissible="False">
    Your changes have not been saved.
    <kit:AlertDialog.Footer>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Keep editing" Variant="Text" Click="OnKeepEditing" />
            <kit:Button Content="Discard" Variant="Danger" Click="OnDiscard" />
        </StackPanel>
    </kit:AlertDialog.Footer>
</kit:AlertDialog>
```

```csharp
private void OnBackClicked(object? sender, RoutedEventArgs e)
{
    if (Settings.IsDirty)
        Discard.Open();          // ask first
    else
        Stack.Pop();
}

private void OnKeepEditing(object? sender, RoutedEventArgs e) => Discard.Close();

private void OnDiscard(object? sender, RoutedEventArgs e)
{
    Discard.Close();
    Settings.Restore();          // the edits are abandoned; the messages go with them
    Stack.Pop();
}
```

## What `IsDirty` means

It is true while any field's value **differs from its starting value**: the value it had when it joined the
form, or when the form was last reset. Typing a letter and deleting it leaves the form clean again.

The starting value is whatever the field held when it joined, so a form filled from a bound view model
after it appears would count that fill as an edit. After loading data, call `Reset()` (or
`Reset(values)`), which makes what is on screen the starting point.

Only controls with rules are fields. The `Switch` above has none, so it would not count; give it an empty rule
list with `kit:Validation.Rule=""` to track it.

## Discarding and listing the changes

```csharp
Settings.Restore();                  // every field back to its starting value: Cancel
Settings.RestoreDirty();             // only the fields that changed
var changes = Settings.GetValues(dirtyOnly: true);   // send only what is different
```

`Settings.DirtyFields` lists the controls that changed, if you want to say which in the confirmation.

## After saving

A successful save is a reset:

```csharp
[RelayCommand]
private async Task SaveAsync()
{
    await _settings.SaveAsync(DisplayName, ContactEmail, Notify);
    _saved = (DisplayName, ContactEmail, Notify);
    SettingsForm.Reset();      // dirty again only if they keep editing
}
```

`Reset` does not change any value — they stay as saved — it clears the messages, the touched and
dirty state, and the submitted flag.

## Disabling Save until there is something to save

`IsEnabled="{Binding #Settings.IsDirty}"`, as above, keeps Save disabled until a field changes. Two
cautions:

- A disabled button cannot be pressed to find out what is wrong. For a form with required fields
  the person has not touched, leave Save enabled so a press reveals the problems.
- For a settings page where everything already has a valid value, disabling it is right: there is
  nothing to reveal.

## Closing the window

The same check works for a window or a dialog:

```csharp
window.Closing += (_, e) =>
{
    if (Settings.IsDirty)
    {
        e.Cancel = true;
        Discard.Open();
    }
};
```

See [Open and save an MVVM dialog](/recipes/mvvm-dialog) for keeping a dialog open while a save runs.
