# Dialog Class

Represents a themed, in-tree dialog with cancelable opening and closing and explicit close reasons.
It is not a native window and does not return a task containing a result.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Dialog](/csharp/dialog)
**Derived:** `AlertDialog`

```csharp
public class Dialog : ContentControl
```

## Remarks

The dialog is a control you place in the visual tree, above the page it covers. Give its root enough
room to host the scrim and surface. Coordinate background interaction and focus in the containing view;
do not disable the shared root, which would disable the dialog too.

`Open` and `Close` report the requested state, not an application save result. Use your view model's
state for the result of an editor workflow. Hiding the close button does not prevent application code
from closing the dialog.

## Examples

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

Cancel a close by reason:

```csharp
dialog.Closing += (_, e) =>
{
    if (e.Reason == DialogCloseReason.ScrimPressed)
        e.Cancel = true;
};
dialog.Closed += (_, e) =>
    System.Diagnostics.Debug.WriteLine($"Closed: {e.Reason}");
```

## Constructors

| Name | Description |
| --- | --- |
| `Dialog()` | Initializes a new instance of the `Dialog` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. It binds two-way by default. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `FooterProperty` | `StyledProperty<object?>` | Identifies the `Footer` property. |
| `FooterTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FooterTemplate` property. |
| `IsDismissibleProperty` | `StyledProperty<bool>` | Identifies the `IsDismissible` property. |
| `CloseOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `CloseOnEscape` property. |
| `CloseOnScrimProperty` | `StyledProperty<bool>` | Identifies the `CloseOnScrim` property. |
| `ShowCloseButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowCloseButton` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. |
| `IsFullScreenProperty` | `StyledProperty<bool>` | Identifies the `IsFullScreen` property. |
| `SurfaceMaxWidthProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxWidth` property. |
| `SurfaceMaxHeightProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxHeight` property. |
| `SurfacePaddingProperty` | `StyledProperty<Thickness>` | Identifies the `SurfacePadding` property. |
| `ScrimBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ScrimBrush` property. |
| `DismissedEvent` | `RoutedEvent<RoutedEventArgs>` | Identifies the `Dismissed` routed event. |
| `PartScrim` | `string` | The name of the scrim template part, `PART_Scrim`. A constant. |
| `PartCloseButton` | `string` | The name of the close button template part, `PART_CloseButton`. A constant. |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the TrapFocus property. |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the RestoreFocus property. |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the InitialFocusControl property. |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the FinalFocusControl property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseCommand` | `ICommand` | Gets a command that closes the dialog, for custom close affordances. |
| `CloseOnEscape` | `bool` | Gets or sets whether the Escape key dismisses the dialog. The default is `true`. |
| `CloseOnScrim` | `bool` | Gets or sets whether pressing the scrim dismisses the dialog. The default is `true`. |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. |
| `Footer` | `object?` | Gets or sets the footer content. The default is `null`. |
| `FooterTemplate` | `IDataTemplate?` | Gets or sets the template that renders `Footer`. The default is `null`. |
| `Header` | `object?` | Gets or sets the header content. The default is `null`. |
| `HeaderTemplate` | `IDataTemplate?` | Gets or sets the template that renders `Header`. The default is `null`. |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. |
| `IsDismissible` | `bool` | Gets or sets the master switch for user dismissal. The default is `true`. |
| `IsFullScreen` | `bool` | Gets or sets whether the surface fills its host. The default is `false`. |
| `IsFullWidth` | `bool` | Gets or sets whether the surface stretches to its available width. The default is `false`. |
| `IsOpen` | `bool` | Gets or sets whether the dialog is open. Can be bound from C#. The default is `false`. |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. |
| `ScrimBrush` | `IBrush?` | Gets or sets the brush of the backdrop around the surface. The default is `null`. |
| `ShowCloseButton` | `bool` | Gets or sets whether the close button is shown. The default is `true`. |
| `SurfaceMaxHeight` | `double` | Gets or sets the maximum height of the surface. The default is `double.PositiveInfinity`. |
| `SurfaceMaxWidth` | `double` | Gets or sets the maximum width of the surface. The default is 480. |
| `SurfacePadding` | `Thickness` | Gets or sets the interior spacing of the surface. The default is 24. |
| `Title` | `string?` | Gets or sets the title text. The default is `null`. |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. |

The default template scrolls the body while keeping the header and footer visible; there is no separate
body-scroll switch.

## Methods

| Name | Description |
| --- | --- |
| `protected virtual CanClose(DialogCloseReason)` | Decides whether a close for the given reason is allowed. It governs calls to `Close`. |
| `Close(DialogCloseReason)` | Requests closing through the dismissal policy and lifecycle, with `Programmatic` as the default reason. Returns whether the dialog closed. |
| `protected virtual OnClosed(DialogClosedEventArgs)` | Raises `Closed`. |
| `protected virtual OnClosing(DialogClosingEventArgs)` | Raises `Closing`. Unlike `CanClose`, it also covers a direct or bound change of `IsOpen`. |
| `protected virtual OnOpened()` | Raises `Opened`. |
| `protected virtual OnOpening(DialogOpeningEventArgs)` | Raises `Opening`. |
| `Open()` | Requests opening. Returns `true` if the dialog is open afterward, including when it was already open, and `false` if opening is canceled. |

Call the base implementation of a lifecycle hook to keep existing event subscribers active.

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Opening` | `DialogOpeningEventArgs` | Occurs before the dialog opens. Set `Cancel` to stop it. |
| `Opened` | `EventArgs` | Occurs after the dialog has opened. |
| `Closing` | `DialogClosingEventArgs` | Occurs before the dialog closes. `Reason` says why; set `Cancel` to stop it. |
| `Closed` | `DialogClosedEventArgs` | Occurs after the dialog has closed. `Reason` says why. |
| `Dismissed` | `RoutedEventArgs` | A routed event raised when the user dismisses the dialog. |

`DialogOpeningEventArgs` and `DialogClosingEventArgs` derive from `CancelEventArgs`.
`DialogCloseReason` has the values `Programmatic`, `EscapeKey`, `ScrimPressed` and `CloseButton`.

## Template parts

| Name | Description |
| --- | --- |
| `PART_Scrim` | The backdrop that receives scrim presses. |
| `PART_CloseButton` | The close button. |

## Inherited members

From Avalonia: `Content` and `ContentTemplate`, along with the usual layout and visibility properties.

## See also

- [Dialog component](/components/dialog)
- [Behavior overrides](/recipes/behavior-overrides)
- [MVVM dialog](/recipes/mvvm-dialog)
- [Class index](/csharp/classes)
