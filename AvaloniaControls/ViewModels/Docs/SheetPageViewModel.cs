using System;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which slice of the Sheet surface an embedded example puts knobs on.</summary>
public enum SheetExample
{
    /// <summary>Every property. The standalone playground uses this.</summary>
    All,

    /// <summary>Title, handle and whether it can be dismissed.</summary>
    Basics,

    /// <summary>How tall it rests.</summary>
    Detents,
}

/// <summary>Drives every Sheet example.</summary>
public partial class SheetPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isOpen;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _title = "Filters";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private SheetDetent _detent = SheetDetent.Content;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _showHandle = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isDismissable = true;

    [ObservableProperty]
    private int _closeCount;

    /// <summary>Creates a view model showing the editors for one example.</summary>
    public SheetPageViewModel(SheetExample example = SheetExample.All)
    {
        Example = example;

        if (example == SheetExample.Detents)
        {
            Detent = SheetDetent.Half;
            Title = "Half";
        }
    }

    /// <summary>Which example this instance is driving.</summary>
    public SheetExample Example { get; }

    public SheetDetent[] Detents { get; } = Enum.GetValues<SheetDetent>();

    // One flag per editor group, so the view can show a focused set of rows without a converter.
    public bool ShowBasicRows => Example is SheetExample.All or SheetExample.Basics;

    public bool ShowDetentRows => Example is SheetExample.All or SheetExample.Detents;

    /// <summary>
    /// Evidence that dragging it away is the same close as pressing the button — the count moves
    /// whichever way the sheet went.
    /// </summary>
    public string CloseSummary => CloseCount switch
    {
        0 => "Not closed yet. Drag the handle down, tap outside, or press Escape.",
        1 => "Closed once.",
        _ => $"Closed {CloseCount} times.",
    };

    public string Xaml => new XamlSnippet("kit:Sheet")
        .Attr("IsOpen", "{Binding IsFilterOpen}")
        .Attr("Title", Title)
        .Attr("Detent", Detent, SheetDetent.Content)
        .Attr("ShowHandle", ShowHandle, true)
        .Attr("IsDismissable", IsDismissable, true)
        .Child("<!-- your content -->")
        .ToString();

    [RelayCommand]
    private void OpenSheet() => IsOpen = true;

    partial void OnCloseCountChanged(int value) => OnPropertyChanged(nameof(CloseSummary));

    /// <summary>
    /// Counted from the two-way binding rather than from the Closed event, which is the point worth
    /// showing: a drag, a tap on the scrim and Escape all arrive as the same property change.
    /// </summary>
    partial void OnIsOpenChanged(bool value)
    {
        if (!value)
        {
            CloseCount++;
        }
    }
}
