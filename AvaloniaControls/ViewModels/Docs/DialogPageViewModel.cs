using AvaloniaControls.Docs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels.Docs;

public partial class DialogPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isOpen = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isDismissible = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _closeOnEscape = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _closeOnScrim = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showCloseButton = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isFullWidth;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isFullScreen;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _surfaceMaxWidth = 480;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _surfaceMaxHeight = 280;
    public string Body => "Review the profile settings before saving.\n\nThe body scrolls independently so the heading and action buttons stay available.\n\nDisplay name: Alex Morgan\n\nNotifications: Mentions and replies\n\nLanguage: English\n\nTime zone: America/New_York\n\nVisibility: Team members\n\nChanges take effect after saving.";
    [RelayCommand] private void OpenDialog() => IsOpen = true;
    [RelayCommand] private void Save() => IsOpen = false;

    public string Xaml => new XamlSnippet("kit:Dialog")
        .Attr("Title", "Edit profile")
        .Attr("IsOpen", "{Binding IsEditorOpen, Mode=TwoWay}")
        .Attr("IsDismissible", IsDismissible, true)
        .Attr("CloseOnEscape", CloseOnEscape, true)
        .Attr("CloseOnScrim", CloseOnScrim, true)
        .Attr("ShowCloseButton", ShowCloseButton, true)
        .Flag("IsFullWidth", IsFullWidth)
        .Flag("IsFullScreen", IsFullScreen)
        .Attr("SurfaceMaxWidth", SurfaceMaxWidth, 480d)
        .Attr("SurfaceMaxHeight", SurfaceMaxHeight, double.PositiveInfinity)
        .Child("<!-- Profile editor content -->")
        .ToString();
}
