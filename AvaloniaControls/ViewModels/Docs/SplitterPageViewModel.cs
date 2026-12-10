using Avalonia.Layout;
using AvaloniaControls.Docs;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the Splitter example.</summary>
public partial class SplitterPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private Orientation _orientation = Orientation.Horizontal;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _firstSize = 160;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _firstMinSize = 80;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _secondMinSize = 80;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isCollapsible = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isFirstCollapsed;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isReadOnly;

    public Orientation[] Orientations { get; } = Enum.GetValues<Orientation>();

    public string Xaml => new XamlSnippet("kit:Splitter")
        .Attr("Orientation", Orientation, Orientation.Horizontal).Attr("FirstSize", Math.Round(FirstSize), double.NaN)
        .Attr("FirstMinSize", FirstMinSize, 48).Attr("SecondMinSize", SecondMinSize, 48)
        .Flag("IsCollapsible", IsCollapsible).Flag("IsFirstCollapsed", IsFirstCollapsed).Flag("IsReadOnly", IsReadOnly)
        .Slot("First", "<ListBox ItemsSource=\"{Binding Folders}\" />")
        .Slot("Second", "<ContentControl Content=\"{Binding Selected}\" />")
        .ToString();
}
