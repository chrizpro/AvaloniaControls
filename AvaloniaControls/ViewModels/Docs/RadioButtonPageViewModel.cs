using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which part of the RadioButton surface an embedded playground demonstrates.</summary>
public enum RadioButtonExample
{
    /// <summary>Every supported setting.</summary>
    All,

    /// <summary>Exclusive selection and the disabled state.</summary>
    States,

    /// <summary>The shared interactive-control size ramp.</summary>
    Sizing,
}

/// <summary>Drives the RadioButton playground and its corresponding XAML snippet.</summary>
public partial class RadioButtonPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _label = "Standard delivery";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _groupName = "delivery";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ControlSize _size = ControlSize.Medium;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isEnabled = true;

    /// <summary>Creates a playground with the state most useful to its documentation section.</summary>
    public RadioButtonPageViewModel(RadioButtonExample example = RadioButtonExample.All) => Example = example;

    /// <summary>The documentation example represented by this instance.</summary>
    public RadioButtonExample Example { get; }

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    public bool ShowStateRows => Example is RadioButtonExample.All or RadioButtonExample.States;

    public bool ShowSizingRows => Example is RadioButtonExample.All or RadioButtonExample.Sizing;

    public string Xaml => new XamlSnippet("kit:RadioButton")
        .Attr("Content", Label)
        .Attr("GroupName", GroupName)
        .Attr("Size", Size, ControlSize.Medium)
        .Attr("IsEnabled", IsEnabled, true)
        .ToString();
}


