using AvaloniaControls.Docs;
using System.Globalization;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the Phase 1 form-control playground.</summary>
public enum FormExample { All, TextField, TextArea, Password, SearchBar, NumericField, Switch }

public partial class FormsPageViewModel : ViewModelBase
{
    private readonly FormExample _example;
    public FormsPageViewModel(FormExample example = FormExample.All) => _example = example;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _name = "Ada Lovelace";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _notes = "Notify me when the deployment is complete.";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _password = "not-a-real-password";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _search = string.Empty;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private double _quantity = 2;
    [ObservableProperty] private NumericUpdateTrigger _numericTrigger;
    [ObservableProperty] private int _decimalPlaces = 2;
    [ObservableProperty] private bool _isSpinEnabled = true;
    [ObservableProperty] private bool _numericReadOnly;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(NumericCulture))] private string _cultureName = "en-US";
    public CultureInfo NumericCulture => CultureInfo.GetCultureInfo(CultureName);
    public string[] CultureNames { get; } = ["en-US", "de-DE", "fr-FR"];
    public NumericUpdateTrigger[] NumericTriggers { get; } = Enum.GetValues<NumericUpdateTrigger>();
    [ObservableProperty] private bool _notifications = true;
    [ObservableProperty] private bool _gridView = true;
    [ObservableProperty] private bool _listView;

    public string Xaml => new XamlSnippet("kit:TextField")
        .Attr("Label", "Name").Attr("Text", Name).Flag("IsClearable", true).ToString();

    public bool ShowTextField => _example is FormExample.All or FormExample.TextField;
    public bool ShowTextArea => _example is FormExample.All or FormExample.TextArea;
    public bool ShowPassword => _example is FormExample.All or FormExample.Password;
    public bool ShowSearchBar => _example is FormExample.All or FormExample.SearchBar;
    public bool ShowNumericField => _example is FormExample.All or FormExample.NumericField;
    public bool ShowSwitch => _example is FormExample.All or FormExample.Switch;
}
