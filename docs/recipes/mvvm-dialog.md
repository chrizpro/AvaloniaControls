# Open and save an MVVM dialog

**Goal:** open an editor from a view model, save asynchronously, and keep it open after a failure.
The view model owns visibility and persistence; the view connects the dialog's dismissal lifecycle.

## Put the dialog over the page

The Kit dialog is an in-tree surface, not a separate window. Put it last in a root `Panel` with enough
space to cover the page. Its parent must not be disabled when the dialog opens.

```xml
<Panel>
  <StackPanel IsEnabled="{Binding !IsEditorOpen}" Spacing="12">
    <TextBlock Text="Profile" FontSize="24" />
    <kit:Button Content="Edit profile" Command="{Binding OpenEditorCommand}" />
  </StackPanel>

  <kit:Dialog Title="Edit profile" IsOpen="{Binding IsEditorOpen, Mode=TwoWay}"
              CloseOnScrim="False" Closing="OnEditorClosing">
    <StackPanel Spacing="12">
      <kit:TextField Label="Name" Text="{Binding Name, Mode=TwoWay}"
                     IsReadOnly="{Binding IsSaving}" />
      <TextBlock Text="{Binding SaveError}" TextWrapping="Wrap" />
    </StackPanel>
    <kit:Dialog.Footer>
      <StackPanel Orientation="Horizontal" Spacing="8">
        <kit:Button Content="Cancel" Command="{Binding CancelCommand}" />
        <kit:Button Content="Save" Command="{Binding SaveCommand}"
                    IsLoading="{Binding IsSaving}" />
      </StackPanel>
    </kit:Dialog.Footer>
  </kit:Dialog>
</Panel>
```

## Use notifying state and commands

```csharp
using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public sealed class ProfileViewModel : ObservableObject
{
    private readonly Func<string, Task> _save;
    private bool _isEditorOpen;
    private bool _isSaving;
    private string _name = "Alex Morgan";
    private string? _saveError;

    public bool IsEditorOpen
    {
        get => _isEditorOpen;
        set => SetProperty(ref _isEditorOpen, value);
    }
    public bool IsSaving
    {
        get => _isSaving;
        private set
        {
            if (SetProperty(ref _isSaving, value))
                CancelCommand.NotifyCanExecuteChanged();
        }
    }
    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string? SaveError
    {
        get => _saveError;
        private set => SetProperty(ref _saveError, value);
    }

    public IRelayCommand OpenEditorCommand { get; }
    public IRelayCommand CancelCommand { get; }
    public IAsyncRelayCommand SaveCommand { get; }

    public ProfileViewModel(Func<string, Task> save)
    {
        _save = save;
        OpenEditorCommand = new RelayCommand(() => { SaveError = null; IsEditorOpen = true; });
        CancelCommand = new RelayCommand(() => IsEditorOpen = false, () => !IsSaving);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            SaveError = "Enter a name before saving.";
            return;
        }
        SaveError = null;
        IsSaving = true;
        var saved = false;
        try { await _save(Name.Trim()); saved = true; }
        catch (Exception) { SaveError = "Could not save. Try again."; }
        finally { IsSaving = false; }
        if (saved) IsEditorOpen = false;
    }
}
```

Supply an application save function when creating this view model. Log unexpected exceptions in that
service; show a safe message to users rather than raw exception text. This command uses the default
non-concurrent `AsyncRelayCommand` behavior.

## Guard every close route

In the view's code-behind:

```csharp
using AvaloniaControls.Kit.Controls;

private void OnEditorClosing(object? sender, DialogClosingEventArgs e)
{
    if (DataContext is ProfileViewModel { IsSaving: true })
        e.Cancel = true;
}
```

`Closing` covers Escape, the built-in close button, methods, and a bound `IsOpen` change. Disabling
Cancel alone would not cover those other routes. Clear `IsSaving` before setting `IsEditorOpen=false`
after success, so your own close guard does not reject the successful close.

For a reusable guard, use the [subclass recipe](/recipes/behavior-overrides). The Kit surface does not
promise a full modal focus trap: test keyboard focus in your application, choose an initial editor
focus target, and restore focus to the opener when the editor closes.

Related: [Dialog](/components/dialog), [Button loading](/components/button).
