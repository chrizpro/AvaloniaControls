using System;
using Avalonia.Layout;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which slice of the Slider surface an embedded example puts knobs on.</summary>
public enum SliderExample
{
    /// <summary>Every property. The standalone playground uses this.</summary>
    All,

    /// <summary>Label, value readout, formatting and helper text.</summary>
    Anatomy,

    /// <summary>The size ramp.</summary>
    Sizing,

    /// <summary>Ticks and snapping.</summary>
    Ticks,

    /// <summary>Orientation.</summary>
    Orientation,

    /// <summary>Error and disabled.</summary>
    States,

    /// <summary>Two thumbs: a range.</summary>
    Range,
}

/// <summary>Drives every Slider example.</summary>
public partial class SliderPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _value = 65;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _minimum;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _maximum = 100;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ControlSize _size = ControlSize.Medium;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _label = "Volume";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _helperText = "Applies to notifications only.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _errorText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _showValue = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _valueSuffix = "%";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _valueFormat = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _showTicks;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _tickFrequency = 10;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isSnapToTickEnabled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _showValueTooltip = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(IsVertical))]
    private Orientation _orientation = Orientation.Horizontal;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isEnabled = true;

    /// <summary>Creates a view model showing the editors for one example.</summary>
    public SliderPageViewModel(SliderExample example = SliderExample.All)
    {
        Example = example;

        // Each example opens on the state that makes its own point.
        switch (example)
        {
            case SliderExample.Sizing:
                ShowValue = false;
                HelperText = string.Empty;
                Label = "Track and thumb grow together";
                break;

            case SliderExample.Ticks:
                ShowTicks = true;
                TickFrequency = 10;
                HelperText = string.Empty;
                Label = "Ticks";
                break;

            case SliderExample.Orientation:
                Label = string.Empty;
                HelperText = string.Empty;
                ShowValue = false;
                break;

            case SliderExample.States:
                ErrorText = "Below the minimum for this plan.";
                Label = "Budget";
                break;

            case SliderExample.Range:
                IsRange = true;
                Label = "Price";
                ValueSuffix = " USD";
                HelperText = "Drag either thumb. F6 switches thumbs from the keyboard.";
                break;
        }
    }

    /// <summary>Which example this instance is driving.</summary>
    public SliderExample Example { get; }

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    public Orientation[] Orientations { get; } = Enum.GetValues<Orientation>();

    public double[] TickFrequencies { get; } = [5, 10, 20, 25, 50];

    /// <summary>The vertical preview needs a height; the horizontal one needs a width.</summary>
    public bool IsVertical => Orientation == Orientation.Vertical;

    // One flag per editor group, so the view can show a focused set of rows without a converter.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isRange;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _upperValue = 80;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _minimumDistance;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _allowThumbSwap;

    /// <summary>Whether the range editors are shown.</summary>
    public bool ShowRangeRows => Example is SliderExample.All or SliderExample.Range;

    public bool ShowAnatomyRows => Example is SliderExample.All or SliderExample.Anatomy;

    public bool ShowSizingRows => Example is SliderExample.All or SliderExample.Sizing;

    public bool ShowTickRows => Example is SliderExample.All or SliderExample.Ticks;

    public bool ShowOrientationRows => Example is SliderExample.All or SliderExample.Orientation;

    public bool ShowStateRows => Example is SliderExample.All or SliderExample.States;

    /// <summary>Null rather than empty, so an unset format falls back to the control's default.</summary>
    public string? EffectiveFormat => string.IsNullOrWhiteSpace(ValueFormat) ? null : ValueFormat;

    public string Xaml => new XamlSnippet("kit:Slider")
        .Attr("Label", Label)
        .Attr("Minimum", Minimum.ToString("0.##"), "0")
        .Attr("Maximum", Maximum.ToString("0.##"), "100")
        .Flag("IsRange", IsRange)
        .Attr("Value", Value.ToString("0.##"))
        .Attr("UpperValue", IsRange ? UpperValue.ToString("0.##") : null)
        .Attr("MinimumDistance", IsRange && MinimumDistance > 0 ? MinimumDistance.ToString("0.##") : null)
        .Flag("AllowThumbSwap", IsRange && AllowThumbSwap)
        .Attr("Size", Size, ControlSize.Medium)
        .Attr("Orientation", Orientation, Orientation.Horizontal)
        .Flag("ShowValue", ShowValue)
        .Attr("ValueFormat", EffectiveFormat)
        .Attr("ValueSuffix", ValueSuffix)
        .Attr("HelperText", string.IsNullOrEmpty(ErrorText) ? HelperText : null)
        .Attr("ErrorText", ErrorText)
        .Flag("ShowTicks", ShowTicks)
        .Attr("TickFrequency", ShowTicks || IsSnapToTickEnabled ? TickFrequency.ToString("0.##") : null)
        .Flag("IsSnapToTickEnabled", IsSnapToTickEnabled)
        .Attr("ShowValueTooltip", ShowValueTooltip, true)
        .Attr("IsEnabled", IsEnabled, true)
        .ToString();
}
