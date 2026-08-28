using System;
using System.Collections.Generic;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the Dropdown page playground.</summary>
public partial class DropdownPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private FieldVariant _variant = FieldVariant.Outlined;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ControlSize _size = ControlSize.Medium;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _label = "Environment";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _placeholder = "Choose one";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _helperText = "Applies to the next deployment.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _errorText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(Icon))]
    private bool _showIcon;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isClearable = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isEnabled = true;

    [ObservableProperty]
    private object? _selectedItem;

    public IReadOnlyList<string> Items { get; } = ["Development", "Staging", "Production", "Disaster recovery"];

    public FieldVariant[] Variants { get; } = Enum.GetValues<FieldVariant>();

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    public string? Icon => ShowIcon ? "◆" : null;

    public string Xaml => new XamlSnippet("kit:Dropdown")
        .Attr("Label", Label)
        .Attr("PlaceholderText", Placeholder)
        .Attr("HelperText", string.IsNullOrEmpty(ErrorText) ? HelperText : null)
        .Attr("ErrorText", ErrorText)
        .Attr("Icon", ShowIcon ? "◆" : null)
        .Attr("Variant", Variant, FieldVariant.Outlined)
        .Attr("Size", Size, ControlSize.Medium)
        .Flag("IsClearable", IsClearable)
        .Flag("IsLoading", IsLoading)
        .Attr("IsEnabled", IsEnabled, true)
        .Attr("ItemsSource", "{Binding Environments}")
        .ToString();
}
