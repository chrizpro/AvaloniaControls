using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Styling;
using AvaloniaControls.ViewModels.Docs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels;

/// <summary>The documentation shell: navigation, the current page, and the theme switch.</summary>
public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private NavItem? _current;

    [ObservableProperty]
    private bool _isDarkTheme;

    /// <summary>Whether the navigation drawer is showing. Only used in the narrow layout.</summary>
    [ObservableProperty]
    private bool _isNavOpen;

    /// <summary>
    /// Set by the view from its arranged width. Below the breakpoint the rail becomes a drawer.
    /// </summary>
    [ObservableProperty]
    private bool _isNarrow;

    public MainViewModel()
    {
        Sections =
        [
            new NavSection("Getting started",
            [
                new NavItem("Overview", () => new OverviewPageViewModel()),
                new NavItem("Theming", () => new ThemingPageViewModel()),
            ]),
            new NavSection("Components",
            [
                new NavItem("Button", () => new ButtonPageViewModel()),
                new NavItem("Card", () => new CardPageViewModel()),
                new NavItem("Dropdown", () => new DropdownPageViewModel()),
            ]),
        ];

        Select(Sections[0].Items[0]);
    }

    public IReadOnlyList<NavSection> Sections { get; }

    /// <summary>The page view model currently shown in the content area.</summary>
    public ViewModelBase? CurrentPage => Current?.Page;

    [RelayCommand]
    private void Select(NavItem item)
    {
        foreach (var navItem in Sections.SelectMany(section => section.Items))
        {
            navItem.IsCurrent = ReferenceEquals(navItem, item);
        }

        Current = item;
        IsNavOpen = false;
        OnPropertyChanged(nameof(CurrentPage));
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;

        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;
        }
    }

    [RelayCommand]
    private void ToggleNav() => IsNavOpen = !IsNavOpen;

    partial void OnIsNarrowChanged(bool value)
    {
        // Widening the window past the breakpoint should reveal the docked rail, not leave a
        // drawer floating over it.
        if (!value)
        {
            IsNavOpen = false;
        }
    }
}
