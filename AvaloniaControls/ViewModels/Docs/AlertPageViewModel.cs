using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public partial class AlertPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private AlertSeverity _severity = AlertSeverity.Info;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _title = "Update available";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _message = "A newer version is ready to install.";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isClosable = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isDismissed;

    public AlertSeverity[] Severities { get; } = Enum.GetValues<AlertSeverity>();
    public string Xaml => new XamlSnippet("kit:Alert")
        .Attr("Severity", Severity, AlertSeverity.Info).Attr("Title", Title).Flag("IsClosable", IsClosable)
        .Flag("IsDismissed", IsDismissed).Child(Message).ToString();
}

