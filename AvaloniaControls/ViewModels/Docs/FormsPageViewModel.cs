using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the Phase 1 form-control playground.</summary>
public partial class FormsPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _name = "Ada Lovelace";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _notes = "Notify me when the deployment is complete.";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _password = "not-a-real-password";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _search = string.Empty;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _quantity = 2;
    [ObservableProperty] private bool _notifications = true;
    [ObservableProperty] private bool _gridView = true;
    [ObservableProperty] private bool _listView;

    public string Xaml => new XamlSnippet("kit:TextField")
        .Attr("Label", "Name").Attr("Text", Name).Flag("IsClearable", true).ToString();
}

