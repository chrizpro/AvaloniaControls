# Compose behavior or create a subclass

**Goal:** a dialog must remain open while its save operation is running. The same rule can be a
one-off event handler or a reusable specialized control. Neither route requires exposing internal
gesture helpers or replacing the dialog template.

## Route one: compose an event handler

```csharp
using AvaloniaControls.Kit.Controls;

private void OnEditorClosing(object? sender, DialogClosingEventArgs e)
{
    if (DataContext is ProfileViewModel { IsSaving: true })
        e.Cancel = true;
}
```

Wire `Closing="OnEditorClosing"` in XAML. The handler reads application state but leaves saving,
validation, and persistence in the view model. This is usually sufficient for one editor.

`ProfileViewModel` is the notifying view model from the [MVVM dialog recipe](/recipes/mvvm-dialog).
Its save command clears `IsSaving` before requesting a successful close.

## Route two: specialize the dialog

```csharp
using Avalonia;
using AvaloniaControls.Kit.Controls;

public class SavingDialog : Dialog
{
    public static readonly StyledProperty<bool> IsSavingProperty =
        AvaloniaProperty.Register<SavingDialog, bool>(nameof(IsSaving));

    public bool IsSaving
    {
        get => GetValue(IsSavingProperty);
        set => SetValue(IsSavingProperty, value);
    }

    protected override void OnClosing(DialogClosingEventArgs e)
    {
        base.OnClosing(e);
        if (IsSaving) e.Cancel = true;
    }
}
```

Use your application namespace for the specialized control:

```xml
<local:SavingDialog Title="Edit profile"
                     IsOpen="{Binding IsEditorOpen, Mode=TwoWay}"
                     IsSaving="{Binding IsSaving}">
  <kit:TextField Label="Name" Text="{Binding Name, Mode=TwoWay}" />
</local:SavingDialog>
```

`Dialog` already supplies its style key, so this subclass retains the Kit dialog theme. The new
styled property makes the reusable policy bindable in XAML. Calling `base.OnClosing(e)` preserves
event subscribers; the saving rule then adds a restriction without clearing another handler's
cancellation.

## Choose a lifecycle hook that covers your routes

`CanClose(reason)` is useful for method-driven dismissal policy, but a direct or bound `IsOpen=false`
change is not a call to `Close()`. The `OnClosing` hook covers committed-state requests from both
routes, which is why this recipe uses it.

Do not add the event rule and the subclass rule to the same dialog unless you deliberately want both.
Also do not launch an asynchronous confirmation inside `OnClosing` and expect the synchronous event
to await it. Cancel first, complete the confirmation in application code, then request a new close
using a guard that prevents a confirmation loop.

## Test the contract

```csharp
var dialog = new SavingDialog { IsSaving = true };
dialog.Open();

bool closedWhileSaving = dialog.Close(); // false
dialog.IsOpen = false;                  // canceled; remains true

dialog.IsSaving = false;
bool closedAfterSaving = dialog.Close(); // true
```

Use inheritance for a reusable kind of dialog, not merely to change its padding or footer content.
Use those existing properties and templates directly. Some controls, including the concrete chart
types, are sealed; a recipe using inheritance is not a promise that every control is subclassable.

Related: [Dialog](/components/dialog), [API design](/guide/api-design).
