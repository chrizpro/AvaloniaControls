using Avalonia.Layout;
using AvaloniaControls.Docs;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the Compare example.</summary>
public partial class ComparePageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _position = 0.5;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private Orientation _orientation = Orientation.Horizontal;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showHandle = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showLabels = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isReadOnly;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isEnabled = true;

    public Orientation[] Orientations { get; } = Enum.GetValues<Orientation>();

    public string? FirstLabel => ShowLabels ? "Before" : null;
    public string? SecondLabel => ShowLabels ? "After" : null;

    partial void OnShowLabelsChanged(bool value)
    {
        OnPropertyChanged(nameof(FirstLabel));
        OnPropertyChanged(nameof(SecondLabel));
    }

    public string Xaml => new XamlSnippet("kit:Compare")
        .Attr("Position", Position, 0.5).Attr("Orientation", Orientation, Orientation.Horizontal)
        .Attr("ShowHandle", ShowHandle, true).Attr("FirstLabel", FirstLabel).Attr("SecondLabel", SecondLabel)
        .Flag("IsReadOnly", IsReadOnly).Attr("IsEnabled", IsEnabled, true)
        .Slot("First", "<Image Source=\"before.jpg\" />")
        .Slot("Second", "<Image Source=\"after.jpg\" />")
        .ToString();
}
