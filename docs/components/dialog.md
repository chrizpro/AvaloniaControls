# Dialog

An in-tree modal surface with an explicit lifecycle, cancellable transitions, custom header and
footer regions, and dismiss reasons. Put it last in a root `Panel` so it renders above the page.

```xml
<kit:Dialog x:Name="EditorDialog"
            Title="Edit profile"
            IsOpen="{Binding IsEditorOpen, Mode=TwoWay}"
            Closing="OnEditorClosing">
    <views:ProfileEditor />

    <kit:Dialog.Footer>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Cancel" Command="{Binding CancelCommand}" />
            <kit:Button Content="Save" Command="{Binding SaveCommand}" />
        </StackPanel>
    </kit:Dialog.Footer>
</kit:Dialog>
```

<Figure src="/snapshots/fig-dialog-light.png" dark="/snapshots/fig-dialog-dark.png" alt="A rename dialog and a destructive AlertDialog, each over a page behind a scrim" />

## State and intent

Bind `IsOpen` when dialog visibility is application state. Call `Open()` or `Close()` when handling
an immediate UI intent. Both routes use the same lifecycle and preserve an existing binding:

```csharp
if (!EditorDialog.Open())
{
    // An Opening handler or override canceled the transition.
}

EditorDialog.Close();
```

`Opening` and `Closing` happen before state commits and can cancel it. `Opened` and `Closed` happen
afterward. `Closed` includes a `DialogCloseReason`, so cleanup can distinguish an explicit action
from Escape, the close button, or the scrim.

```csharp
private void OnEditorClosing(object? sender, DialogClosingEventArgs e)
{
    if (ViewModel.HasUnsavedChanges && e.Reason != DialogCloseReason.Programmatic)
        e.Cancel = true;
}
```

`IsDismissible="False"` disables the built-in close button, Escape key, and scrim press. It does
not prevent application code from calling `Close()`.

## Content regions

The inherited `Content` is the body. `Title` is the concise text heading; `Header` and `Footer` are
arbitrary objects with matching templates. This makes a small confirmation dialog terse while
still allowing a product-specific toolbar, validation summary, or button row without replacing the
whole control template.

## Two extension routes

For local composition, supply content/templates, observe lifecycle events, and bind
`CloseCommand` from a custom template. For a reusable dialog family, derive from `Dialog` and
override `OnOpening`, `OnOpened`, `OnClosing`, or `OnClosed`:

```csharp
public class GuardedDialog : Dialog
{
    protected override void OnClosing(DialogClosingEventArgs e)
    {
        if (DataContext is EditorViewModel { HasUnsavedChanges: true })
            e.Cancel = true;

        base.OnClosing(e);
    }
}
```

Call the base implementation when consumers should still receive the corresponding event.
`AlertDialog` derives from `Dialog`, so it receives the same lifecycle and extension points.

## API

### Properties

<Api :rows="[
  { name: 'IsOpen', type: 'bool', default: 'false', summary: 'Whether the dialog is visible. Binds two-way.' },
  { name: 'Title', type: 'string?', default: 'null', summary: 'Optional text heading.' },
  { name: 'Header / HeaderTemplate', type: 'object? / IDataTemplate?', default: 'null', summary: 'Arbitrary content beside the title.' },
  { name: 'Content / ContentTemplate', type: 'object? / IDataTemplate?', default: 'null', summary: 'The dialog body, inherited from ContentControl.' },
  { name: 'Footer / FooterTemplate', type: 'object? / IDataTemplate?', default: 'null', summary: 'Arbitrary content below the body, commonly an action row.' },
  { name: 'IsDismissible', type: 'bool', default: 'true', summary: 'Enables the built-in close button, Escape key, and scrim dismissal.' },
  { name: 'CloseCommand', type: 'ICommand', summary: 'Close action for affordances in a custom control template.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Open()', type: 'bool', summary: 'Requests opening. Returns false when Opening cancels it.' },
  { name: 'Close(reason)', type: 'bool', summary: 'Requests closing with an optional reason. Returns false when already closed or Closing cancels it.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Opening / Opened', type: 'event', summary: 'Before and after opening. Opening is cancellable.' },
  { name: 'Closing / Closed', type: 'event', summary: 'Before and after closing. Closing is cancellable; both closing arguments expose the reason.' },
  { name: 'Dismissed', type: 'routed event', summary: 'Compatibility event raised after a built-in dismiss affordance closes the dialog.' },
]" />

## Template contract

Custom control templates may provide `PART_Scrim` and `PART_CloseButton`. Use the public
`CloseCommand` when a close affordance lives outside those conventional parts. The control exposes
`:open`, `:has-title`, `:has-header`, `:has-footer`, and `:dismissible` pseudo-classes for selectors.

