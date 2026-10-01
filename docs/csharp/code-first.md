# Code-first setup

Your views can be ordinary C# classes. The library still uses its own compiled themes internally;
you do not need application XAML to instantiate the controls or register those themes.

## Register the theme in C#

`KitTheme` is a public `Styles` class in `AvaloniaControls.Kit.Themes`. Its constructor loads the
design-token resources and control themes.

```csharp
using Avalonia;
using Avalonia.Themes.Fluent;
using AvaloniaControls.Kit.Themes;

public sealed class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new KitTheme());
    }
}
```

Keep your existing Avalonia application builder and platform/lifetime setup. This excerpt replaces
theme registration, not the entire startup process. Use your existing base theme instead of adding
a second `FluentTheme` if the application already has one. Kit themes its own controls; built-in
Avalonia controls still need their base theme.

## Construct a view

```csharp
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using KitButton = AvaloniaControls.Kit.Controls.Button;

public sealed class WelcomeView : UserControl
{
    public WelcomeView()
    {
        var status = new TextBlock { Text = "Ready" };
        var button = new KitButton
        {
            Content = "Continue",
            Variant = ButtonVariant.Filled,
            Size = ControlSize.Large,
            IsRippleEnabled = true,
        };
        button.Click += (_, _) => status.Text = "Continue requested";

        Content = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 12,
            Children = { status, button },
        };
    }
}
```

Place `new WelcomeView()` in your application's window or other root host. The Kit button inherits
native Avalonia button interaction; constructing it in code does not remove keyboard handling,
commands, adaptive sizing, or its theme.

## Bind properties instead of copying values

An object initializer assigns the current value. A binding follows future notifications:

```csharp
using Avalonia.Data;
using KitButton = AvaloniaControls.Kit.Controls.Button;

// viewModel exposes a notifying IsSaving property and an ICommand SaveCommand.
var saveButton = new KitButton { Content = "Save", Command = viewModel.SaveCommand };
var loadingBinding = saveButton.Bind(
    KitButton.IsLoadingProperty,
    new Binding("IsSaving") { Source = viewModel, Mode = BindingMode.OneWay });
```

Retain and dispose the returned binding subscription when your view owns its lifetime and no longer
needs it. Do not immediately dispose it while the view is still expected to react to the model.
Use `BindingMode.TwoWay` for editable state when the target property supports the required update path.

`DataContext` remains useful in code-first views; an explicit `Source` is shown here so the example
does not depend on inheritance from a parent. Assign `Command` directly when that command instance
is stable; bind the command property if the application may replace it.

## Preserve existing bindings during imperative updates

Use intent methods such as `Button.Invoke()` or `Dialog.Open()` when they express the action.
For an arbitrary property update, `SetCurrentValue` changes the current value without replacing its
binding, whereas an ordinary property assignment is a local value assignment:

```csharp
saveButton.SetCurrentValue(KitButton.IsLoadingProperty, false);
```

That is not a substitute for updating the source of a one-way binding: the source can overwrite the
temporary target value on its next notification. Application-owned loading state should normally
be changed in the view model.

See [Button](/csharp/button), [Dialog](/csharp/dialog), and the [MVVM recipe](/recipes/mvvm-dialog).
