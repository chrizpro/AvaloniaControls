using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.Kit.Tests.RecipeSamples;

public sealed class SettingsViewModel : ObservableObject
{
    private string _displayName = "Alex Morgan";
    private string? _displayNameError;
    private bool _notificationsEnabled = true;
    private string _status = "";

    public string DisplayName
    {
        get => _displayName;
        set
        {
            if (SetProperty(ref _displayName, value))
            {
                DisplayNameError = null;
                Status = "";
            }
        }
    }

    public string? DisplayNameError
    {
        get => _displayNameError;
        private set => SetProperty(ref _displayNameError, value);
    }

    public bool NotificationsEnabled
    {
        get => _notificationsEnabled;
        set => SetProperty(ref _notificationsEnabled, value);
    }

    public string Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public IRelayCommand SaveCommand { get; }

    public SettingsViewModel() => SaveCommand = new RelayCommand(Save);

    private void Save()
    {
        DisplayNameError = string.IsNullOrWhiteSpace(DisplayName)
            ? "Enter a display name." : null;
        Status = DisplayNameError is null ? "Settings are ready to save." : "";
    }
}
