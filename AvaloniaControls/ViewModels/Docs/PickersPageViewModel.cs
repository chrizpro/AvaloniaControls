using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public enum PickerExample { All, Dial, Knob, ColorPicker, ColorField }

public partial class PickersPageViewModel : ViewModelBase
{
    public PickersPageViewModel(PickerExample example = PickerExample.All) => Example = example;

    public PickerExample Example { get; }
    public bool ShowAll => Example == PickerExample.All;
    public bool ShowDial => ShowAll || Example == PickerExample.Dial;
    public bool ShowKnob => ShowAll || Example == PickerExample.Knob;
    public bool ShowColorPicker => ShowAll || Example == PickerExample.ColorPicker;
    public bool ShowColorField => ShowAll || Example == PickerExample.ColorField;
    public bool ShowColorOptions => ShowColorPicker || ShowColorField;
    public string Heading => Example switch
    {
        PickerExample.Dial => "Dial", PickerExample.Knob => "Knob", PickerExample.ColorPicker => "Color picker",
        PickerExample.ColorField => "Color field", _ => "Dial, knob and color",
    };

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    [ObservableProperty] private double _volume = 62;
    [ObservableProperty] private double _temperature = 21;
    [ObservableProperty] private double _bearing = 45;
    [ObservableProperty] private ControlSize _dialSize = ControlSize.Large;
    [ObservableProperty] private bool _snap = true;
    [ObservableProperty] private double _sweep = 270;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(AccentBrush))] private Color _accent = Color.FromRgb(0x1E, 0x88, 0xE5);
    [ObservableProperty] private Color _background = Color.FromRgb(0xFB, 0x8C, 0x00);
    [ObservableProperty] private bool _isAlphaEnabled;
    [ObservableProperty] private bool _showPalette = true;
    [ObservableProperty] private bool _showHex = true;

    public IBrush AccentBrush => new SolidColorBrush(Accent);
}
