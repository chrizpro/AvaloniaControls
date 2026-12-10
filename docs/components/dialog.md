# Dialog

## Overview

For code-created dialogs and lifecycle contracts, see the [Dialog C# API](/csharp/dialog).

An in-tree modal surface with an explicit lifecycle, cancelable transitions, custom header and
footer regions, and dismiss reasons. Put it last in a root `Panel` so it renders above the page.

## Examples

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

### State and intent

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

### Sizing and scrolling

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
Sizes are plain numeric dimensions, so a dialog can be exactly as wide as you need.

### Content regions

The inherited `Content` is the body. `Title` is the concise text heading; `Header` and `Footer` are
arbitrary objects with matching templates. This makes a small confirmation dialog terse while
still allowing a product-specific toolbar, validation summary, or button row without replacing the
whole control template.

### Two extension routes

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

### Size and placement

`Size` picks a width for the dialog surface from a short ramp, and `Placement` picks where it sits in the window.

```xml
<kit:Dialog IsOpen="{Binding ShowTerms}" Size="Large" Placement="Top" Title="Terms">...</kit:Dialog>
```

| `Size` | Meaning |
| --- | --- |
| `Small` | 360 pixels. A short question. |
| `Medium` | 480 pixels. The default. |
| `Large` | 680 pixels. A form. |
| `ExtraLarge` | 880 pixels. A table or a preview. |
| `Full` | The whole screen, with square corners. |

`Placement` is `Center`, the default, `Top`, against the top edge as a command palette or a search sits, or `Bottom`. A `SurfaceMaxWidth` you set explicitly wins over `Size`.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AlertDialog.FinalFocusControl` | `Control?` | `null` | Focus target after closing. |
| `AlertDialog.InitialFocusControl` | `Control?` | `null` | First focus target inside the open surface. |
| `AlertDialog.RestoreFocus` | `bool` | `true` | Restores focus after closing. |
| `AlertDialog.TrapFocus` | `bool` | `true` | Cycles keyboard focus within the open surface. |
| `CloseCommand` | `ICommand` | `—` | Close action for affordances in a custom control template. |
| `CloseOnEscape` | `bool` | `true` | Independent dismissal affordances, gated by IsDismissible. |
| `CloseOnScrim` | `bool` | `true` | Independent dismissal affordances, gated by IsDismissible. |
| `Content` | `object?` | `null` | The dialog body, inherited from ContentControl. |
| `FinalFocusControl` | `Control?` | `null` | Optional focus target when the surface closes. |
| `Footer` | `object?` | `null` | Arbitrary content below the body, commonly an action row. |
| `FooterTemplate` | `IDataTemplate?` | `null` | Arbitrary content below the body, commonly an action row. |
| `Header` | `object?` | `null` | Arbitrary content beside the title. |
| `HeaderTemplate` | `IDataTemplate?` | `null` | Arbitrary content beside the title. |
| `InitialFocusControl` | `Control?` | `null` | Optional first focus target inside the open surface. |
| `IsDismissible` | `bool` | `true` | Enables the built-in close button, Escape key, and scrim dismissal. |
| `IsFullScreen` | `bool` | `false` | Stretch to the width cap or fill the entire host. |
| `IsFullWidth` | `bool` | `false` | Stretch to the width cap or fill the entire host. |
| `IsOpen` | `bool` | `false` | Whether the dialog is visible. Binds two-way. |
| `Placement` | [`DialogPlacement`](/csharp/dialog-placement) | `Center` | Where the surface sits in the window. |
| `RestoreFocus` | `bool` | `true` | Returns focus to the trigger or FinalFocusControl when closed. |
| `ScrimBrush` | `IBrush?` | `theme token` | Overlay background brush. |
| `ShowCloseButton` | `bool` | `true` | Independent dismissal affordances, gated by IsDismissible. |
| `Size` | [`DialogSize`](/csharp/dialog-size) | `Medium` | The width of the surface. |
| `SurfaceMaxHeight` | `double` | `∞` | Size limits for the inner surface. Full screen ignores these limits. |
| `SurfaceMaxWidth` | `double` | `480` | Size limits for the inner surface. Full screen ignores these limits. |
| `SurfacePadding` | `Thickness` | `24` | Inner surface padding. |
| `Title` | `string?` | `null` | Optional text heading. |
| `TrapFocus` | `bool` | `true` | Cycles Tab and Shift+Tab within the open surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close(DialogCloseReason reason = Programmatic)` | `bool` | Requests closing with an optional reason. Returns false when closed, disallowed by policy, or canceled. |
| `Open()` | `bool` | Requests opening. Returns false when Opening cancels it. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opening` | [`DialogOpeningEventArgs`](/csharp/dialog-opening-event-args) | Before and after opening. Opening is cancelable. |
| `Opened` | `EventArgs` | Before and after opening. Opening is cancelable. |
| `Closing` | [`DialogClosingEventArgs`](/csharp/dialog-closing-event-args) | Before and after closing. Closing is cancelable; both closing arguments expose the reason. |
| `Closed` | [`DialogClosedEventArgs`](/csharp/dialog-closed-event-args) | Before and after closing. Closing is cancelable; both closing arguments expose the reason. |
| `Dismissed` | `RoutedEventArgs` | Compatibility event raised after a built-in dismiss affordance closes the dialog. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Dialog`. Entries written as `Dialog:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Dialog:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


Override `CanClose(reason)` for a reusable dismissal policy, alongside the lifecycle hooks above.

Custom control templates may provide `PART_Scrim` and `PART_CloseButton`. The default theme also uses
`PART_Surface` and `PART_BodyScroll` for sizing and scrolling. Use the public
`CloseCommand` when a close affordance lives outside those conventional parts. The control exposes
`:open`, `:has-title`, `:has-header`, `:has-footer`, `:dismissible`, `:full-width`, and `:full-screen` pseudo-classes for selectors.

| Token or style target | Purpose |
| --- | --- |
| `Dialog` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushScrim` | Scrim brush from the active theme. |
| `KitBrushSurface` | Surface brush from the active theme. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `Dialog:dismissible` | State selector maintained by the control; use it in styles to customize that state. |
| `Dialog:full-screen` | State selector maintained by the control; use it in styles to customize that state. |
| `Dialog:full-width` | State selector maintained by the control; use it in styles to customize that state. |
| `Dialog:has-footer` | State selector maintained by the control; use it in styles to customize that state. |
| `Dialog:has-header` | State selector maintained by the control; use it in styles to customize that state. |
| `Dialog:has-title` | State selector maintained by the control; use it in styles to customize that state. |
| `Dialog:open` | State selector maintained by the control; use it in styles to customize that state. |
