using Avalonia.Layout;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the MeterGroup example.</summary>
public partial class MeterGroupPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _apps = 34;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _photos = 28;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _music = 12;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _maximum = 128;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private Orientation _orientation = Orientation.Horizontal;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private MeterLegendPlacement _legendPlacement = MeterLegendPlacement.Bottom;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showValues = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _thickness = 10;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _segmentGap = 2;

    public Orientation[] Orientations { get; } = Enum.GetValues<Orientation>();
    public MeterLegendPlacement[] Placements { get; } = Enum.GetValues<MeterLegendPlacement>();

    public string Xaml => new XamlSnippet("kit:MeterGroup")
        .Attr("Maximum", Maximum, 100).Attr("Orientation", Orientation, Orientation.Horizontal)
        .Attr("LegendPlacement", LegendPlacement, MeterLegendPlacement.Bottom).Attr("ShowValues", ShowValues, true)
        .Attr("Thickness", Thickness, 10).Attr("SegmentGap", SegmentGap, 2).Attr("ValueSuffix", " GB")
        .Child($"<kit:MeterItem Label=\"Apps\" Value=\"{Apps:0.##}\" />",
               $"<kit:MeterItem Label=\"Photos\" Value=\"{Photos:0.##}\" />",
               $"<kit:MeterItem Label=\"Music\" Value=\"{Music:0.##}\" />")
        .ToString();
}
