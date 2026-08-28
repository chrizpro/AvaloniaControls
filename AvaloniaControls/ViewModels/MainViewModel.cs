using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Styling;
using AvaloniaControls.ViewModels.Docs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels;

/// <summary>One control the playground can open on.</summary>
public sealed class PlaygroundEntry(string route, string title, Func<ViewModelBase> factory)
{
    private ViewModelBase? _page;

    /// <summary>The value the host page passes as <c>?control=</c>.</summary>
    public string Route { get; } = route;

    public string Title { get; } = title;

    /// <summary>Built on first use: each page holds live controls, and only one is ever shown.</summary>
    public ViewModelBase Page => _page ??= factory();

    public override string ToString() => Title;
}

/// <summary>
/// Host for the playground application.
/// </summary>
/// <remarks>
/// This app is embedded in an iframe on each documentation page and also served standalone. The
/// prose, API tables and variant galleries live in the static site; everything here is the part
/// that has to be a running Avalonia app, so the shell is deliberately thin.
/// </remarks>
public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private PlaygroundEntry? _current;

    [ObservableProperty]
    private bool _isDarkTheme;

    public MainViewModel()
    {
        Entries =
        [
            new PlaygroundEntry("button", "Button", () => new ButtonPageViewModel()),
            new PlaygroundEntry("card", "Card", () => new CardPageViewModel()),
            new PlaygroundEntry("dropdown", "Dropdown", () => new DropdownPageViewModel()),
        ];

        Current = Entries[0];
    }

    public IReadOnlyList<PlaygroundEntry> Entries { get; }

    public ViewModelBase? CurrentPage => Current?.Page;

    /// <summary>
    /// Opens the playground on a control by its route name. Unknown values fall back to the first
    /// entry rather than throwing: the route comes from a URL, which anyone can mistype.
    /// </summary>
    public void Navigate(string? route)
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            return;
        }

        Current = Entries.FirstOrDefault(
                      entry => string.Equals(entry.Route, route, StringComparison.OrdinalIgnoreCase))
                  ?? Entries[0];
    }

    /// <summary>Applies the theme the host page asked for, so the frame matches the site around it.</summary>
    public void ApplyTheme(bool dark)
    {
        IsDarkTheme = dark;
        SetApplicationTheme();
    }

    partial void OnCurrentChanged(PlaygroundEntry? value) => OnPropertyChanged(nameof(CurrentPage));

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        SetApplicationTheme();
    }

    private void SetApplicationTheme()
    {
        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;
        }
    }
}
