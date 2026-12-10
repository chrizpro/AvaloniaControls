using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public partial class RatingPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _value = 4;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private int _maximum = 5;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private ControlSize _size = ControlSize.Medium;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isReadOnly;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isEnabled = true;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _allowHalf;

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();
    public int[] Maximums { get; } = [3, 5, 7, 10];
    public string Xaml => new XamlSnippet("kit:Rating")
        .Attr("Value", Value, 0).Attr("Maximum", Maximum, 5).Attr("Size", Size, ControlSize.Medium)
        .Flag("AllowHalf", AllowHalf).Flag("IsReadOnly", IsReadOnly).Attr("IsEnabled", IsEnabled, true).ToString();
}

