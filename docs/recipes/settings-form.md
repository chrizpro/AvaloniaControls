# A validated settings form

**Goal:** edit a display name and notification preference, then show a useful error when Save is
pressed. Use normal bindings; the controls should not become your validation or persistence layer.

This recipe keeps validation in the view model. To put rules on the controls instead — required,
lengths, formats, a confirmation field — see the [Validation section](/validation/), and for this
same form with dirty tracking, [Settings with unsaved changes](/validation/unsaved-changes).

## Assemble the form

```xml
<StackPanel Spacing="16" MaxWidth="480">
  <kit:TextField Label="Display name"
                 Text="{Binding DisplayName, Mode=TwoWay}"
                 HelperText="Shown to other members of your team."
                 ErrorText="{Binding DisplayNameError}" />

  <kit:SettingsRow Content="Email notifications"
                   SupportingText="Receive updates about your projects.">
    <kit:SettingsRow.ValueContent>
      <kit:Switch IsChecked="{Binding NotificationsEnabled, Mode=TwoWay}" />
    </kit:SettingsRow.ValueContent>
  </kit:SettingsRow>

  <kit:Button Content="Save changes" Command="{Binding SaveCommand}" />
  <TextBlock Text="{Binding Status}" TextWrapping="Wrap" />
</StackPanel>
```

`ErrorText` takes precedence over helper text. Keep the switch in the settings row's value slot:
the switch owns its interaction, while the row owns the label and layout.

## Own validation in the view model

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
```

This example validates readiness; it does not persist settings. For a real save, inject your settings
service and use an asynchronous command with loading/error feedback. The [MVVM dialog recipe](/recipes/mvvm-dialog)
shows that lifecycle.

## Check the result

Clear the name and press Save: the error should replace the helper. Enter a name: the error and old
status clear. Tab through the field, switch, and button, and try the layout at phone width. Do not
make a successful save depend solely on a color change; keep a textual result or announcement.

Related controls: [Text field](/components/text-field), [Settings row](/components/settings-row),
[Switch](/components/switch), [Button](/components/button).
