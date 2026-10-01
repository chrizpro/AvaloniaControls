# Dialog

For code-created dialogs and lifecycle contracts, see the [Dialog C# API](/csharp/dialog).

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

You can control those affordances independently. For an editor that permits Escape and an explicit
close action but should survive accidental outside clicks, set `CloseOnScrim="False"`.
`CloseOnEscape` and `ShowCloseButton` control the other two routes. `IsDismissible` remains the master
switch. Hiding the built-in close button leaves `CloseCommand` available to custom affordances.
`Close(reason)` applies the same dismissal policy, and `Closing` can still cancel an allowed request.

## Sizing and scrolling

<Example example="dialog" poster="/snapshots/fig-dialog-layouts-light.png" posterDark="/snapshots/fig-dialog-layouts-dark.png" :height="720" />

`IsFullWidth` stretches the surface within its host, up to `SurfaceMaxWidth` (480 by default).
`SurfaceMaxHeight` limits height while the body scrolls and the header/footer remain visible.
`IsFullScreen` fills the dialog's host and removes outer margins, rounded corners, and size caps.
Place the dialog at the root to fill the window; inside a preview or panel, it fills that region.

```xml
<kit:Dialog Title="Edit profile" IsOpen="{Binding IsEditorOpen}"
            IsFullWidth="True" SurfaceMaxWidth="720" SurfaceMaxHeight="560"
            CloseOnScrim="False">
    <views:ProfileEditor />
</kit:Dialog>
```

Use `SurfacePadding` to tune the inner spacing and `ScrimBrush` to override the theme backdrop.
These options follow MUI's [dialog sizing and dismissal controls](https://mui.com/material-ui/api/dialog/),
using numeric Avalonia dimensions instead of web breakpoints.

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
  { name: 'CloseOnEscape / CloseOnScrim / ShowCloseButton', type: 'bool', default: 'true', summary: 'Independent dismissal affordances, gated by IsDismissible.' },
  { name: 'IsFullWidth / IsFullScreen', type: 'bool', default: 'false', summary: 'Stretch to the width cap or fill the entire host.' },
  { name: 'SurfaceMaxWidth / SurfaceMaxHeight', type: 'double', default: '480 / Infinity', summary: 'Size limits for the inner surface. Full screen ignores these limits.' },
  { name: 'SurfacePadding', type: 'Thickness', default: '24', summary: 'Inner surface padding.' },
  { name: 'ScrimBrush', type: 'IBrush?', default: 'theme token', summary: 'Overlay background brush.' },
  { name: 'CloseCommand', type: 'ICommand', summary: 'Close action for affordances in a custom control template.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Open()', type: 'bool', summary: 'Requests opening. Returns false when Opening cancels it.' },
  { name: 'Close(reason)', type: 'bool', summary: 'Requests closing with an optional reason. Returns false when closed, disallowed by policy, or canceled.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Opening / Opened', type: 'event', summary: 'Before and after opening. Opening is cancellable.' },
  { name: 'Closing / Closed', type: 'event', summary: 'Before and after closing. Closing is cancellable; both closing arguments expose the reason.' },
  { name: 'Dismissed', type: 'routed event', summary: 'Compatibility event raised after a built-in dismiss affordance closes the dialog.' },
]" />

## Template contract

Override `CanClose(reason)` for a reusable dismissal policy, alongside the lifecycle hooks above.

Custom control templates may provide `PART_Scrim` and `PART_CloseButton`. The default theme also uses
`PART_Surface` and `PART_BodyScroll` for sizing and scrolling. Use the public
`CloseCommand` when a close affordance lives outside those conventional parts. The control exposes
`:open`, `:has-title`, `:has-header`, `:has-footer`, `:dismissible`, `:full-width`, and `:full-screen` pseudo-classes for selectors.
