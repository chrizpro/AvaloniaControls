using System;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which part of the CheckBox surface an embedded playground demonstrates.</summary>
public enum CheckBoxExample
{
    /// <summary>Every supported setting.</summary>
    All,

    /// <summary>Checked, mixed and disabled states.</summary>
    States,

    /// <summary>The shared interactive-control size ramp.</summary>
    Sizing,
}

/// <summary>Drives the CheckBox playground and its corresponding XAML snippet.</summary>
public partial class CheckBoxPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _label = "Receive product updates";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool? _isChecked = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isThreeState;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ControlSize _size = ControlSize.Medium;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isEnabled = true;

    /// <summary>Creates a playground with the state most useful to its documentation section.</summary>
    public CheckBoxPageViewModel(CheckBoxExample example = CheckBoxExample.All)
    {
        Example = example;

        if (example == CheckBoxExample.States)
        {
            Label = "Partially selected";
            IsThreeState = true;
            IsChecked = null;
        }
    }

    /// <summary>The documentation example represented by this instance.</summary>
    public CheckBoxExample Example { get; }

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    public bool ShowStateRows => Example is CheckBoxExample.All or CheckBoxExample.States;

    public bool ShowSizingRows => Example is CheckBoxExample.All or CheckBoxExample.Sizing;

    /// <summary>Current nullable state formatted for the hand-written documentation snippet.</summary>
    private string? IsCheckedAttribute => IsChecked?.ToString();

    public string Xaml => new XamlSnippet("kit:CheckBox")
        .Attr("Content", Label)
        .Attr("IsChecked", IsCheckedAttribute)
        .Flag("IsThreeState", IsThreeState)
        .Attr("Size", Size, ControlSize.Medium)
        .Attr("IsEnabled", IsEnabled, true)
        .ToString();
}

