using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.Kit.Tests.RecipeSamples;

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
