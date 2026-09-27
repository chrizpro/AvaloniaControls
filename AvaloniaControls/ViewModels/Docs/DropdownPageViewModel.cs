using System;
using System.Collections.Generic;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which slice of the Dropdown surface an embedded example puts knobs on.</summary>
public enum DropdownExample
{
    /// <summary>Every property. The standalone playground uses this.</summary>
    All,

    /// <summary>The field itself: label, placeholder, treatment, size and icon.</summary>
    Field,

    /// <summary>Helper and error text.</summary>
    Validation,

    /// <summary>Clearing, loading and disabled.</summary>
    States,

    /// <summary>Popup or sheet, and what forces either.</summary>
    Presentation,
}

/// <summary>Drives every Dropdown example.</summary>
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

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private DropdownPresentation _presentation = DropdownPresentation.Auto;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _sheetTitle = string.Empty;

    /// <summary>Creates a view model showing the editors for one example.</summary>
    public DropdownPageViewModel(DropdownExample example = DropdownExample.All)
    {
        Example = example;

        // Each example opens on the state that makes its own point.
        switch (example)
        {
            case DropdownExample.Validation:
                ErrorText = "Pick an environment before continuing.";
                break;

            case DropdownExample.States:
                SelectedItem = Items[1];
                break;

            case DropdownExample.Presentation:
                Presentation = DropdownPresentation.Sheet;
                SheetTitle = "Choose an environment";
                break;
        }
    }

    /// <summary>Which example this instance is driving.</summary>
    public DropdownExample Example { get; }

    public DropdownPresentation[] Presentations { get; } = Enum.GetValues<DropdownPresentation>();

    // One flag per editor group, so the view can show a focused set of rows without a converter.
    public bool ShowFieldRows => Example is DropdownExample.All or DropdownExample.Field;

    public bool ShowValidationRows => Example is DropdownExample.All or DropdownExample.Validation;

    public bool ShowStateRows => Example is DropdownExample.All or DropdownExample.States;

    public bool ShowPresentationRows => Example is DropdownExample.All or DropdownExample.Presentation;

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
        .Attr("Presentation", Presentation, DropdownPresentation.Auto)
        .Attr("SheetTitle", SheetTitle)
        .Attr("ItemsSource", "{Binding Environments}")
        .ToString();
}
