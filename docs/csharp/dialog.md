# Dialog class

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Base class:** `Avalonia.Controls.ContentControl`  
**Declaration:** `public class Dialog : ContentControl`

A themed, in-tree dialog with cancellable opening/closing and explicit close reasons. It is not a
native window and does not return a task containing a result.

## Construct and host it in C#

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using KitButton = AvaloniaControls.Kit.Controls.Button;

var opener = new KitButton { Content = "Open editor" };
var cancel = new KitButton { Content = "Cancel", Variant = ButtonVariant.Outlined };
var dialog = new Dialog
{
    Title = "Edit profile",
    CloseOnScrim = false,
    IsFullWidth = true,
    SurfaceMaxWidth = 560,
    Content = new TextField { Label = "Display name", Text = "Alex Morgan" },
    Footer = cancel,
};
opener.Click += (_, _) => dialog.Open();
cancel.Click += (_, _) => dialog.Close();

// Put this root in your window or view. The dialog is last, above the page.
var root = new Panel { Children = { opener, dialog } };
```

Give the root enough room to host the scrim and surface. Coordinate background interaction and
focus in the containing view; do not disable the shared root, which would disable the dialog too.

## Methods and state

| Member | Contract |
| --- | --- |
| `bool Open()` | Requests opening; true if open afterward (including already open), false if opening is cancelled. |
| `bool Close(DialogCloseReason reason = Programmatic)` | Requests closing through dismissal policy and lifecycle; returns whether it closed. |
| `IsOpen` | Two-way styled state; can be bound from C#. |
| `CloseCommand` | Existing close action for custom affordances. |

Methods preserve bindings through the property system. A return value reports the requested state,
not an application save result. Use your view model's state for the result of an editor workflow.

## Presentation properties

Use `Title`, `Header` / `HeaderTemplate`, inherited `Content` / `ContentTemplate`, and `Footer` /
`FooterTemplate` for the four content regions. Common layout properties are:

| Property | Purpose |
| --- | --- |
| `IsFullWidth` / `IsFullScreen` | Stretch the surface, or fill its host. Both default to false. |
| `SurfaceMaxWidth` / `SurfaceMaxHeight` | Surface limits; width defaults to 480, height to infinity. |
| `SurfacePadding` | Interior spacing; default 24. |
| `ScrimBrush` | Brush for the surrounding backdrop. |

The default template scrolls the body while keeping the header and footer visible; there is no
separate body-scroll switch.

`IsDismissible` is the master user-dismissal switch. `CloseOnEscape`, `CloseOnScrim`, and
`ShowCloseButton` configure individual affordances. These default to true. Hiding the close button
does not prevent application code from closing the dialog.

## Events, reasons, and overrides

```csharp
dialog.Closing += (_, e) =>
{
    if (e.Reason == DialogCloseReason.ScrimPressed)
        e.Cancel = true;
};
dialog.Closed += (_, e) =>
    System.Diagnostics.Debug.WriteLine($"Closed: {e.Reason}");
```

`Opening` receives `DialogOpeningEventArgs`; `Closing` receives `DialogClosingEventArgs`. Both
derive from `CancelEventArgs`. `Opened` and `Closed` observe committed transitions; `Closed` receives
`DialogClosedEventArgs`. `Dismissed` is the routed user-dismissal notification.

`DialogCloseReason` values are `Programmatic`, `EscapeKey`, `ScrimPressed`, and `CloseButton`.
Virtual hooks include `CanClose(reason)`, `OnOpening`, `OnOpened`, `OnClosing`, and `OnClosed`.
`CanClose` governs calls to `Close`; `OnClosing` also covers a direct or bound state change.
Call base lifecycle hooks when you want existing event subscribers to remain active.

See [Behavior overrides](/recipes/behavior-overrides) for a tested subclass, [MVVM dialog](/recipes/mvvm-dialog)
for save/error ownership, and [Dialog component](/components/dialog) for visual examples.
