using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels;

/// <summary>One link in the site navigation.</summary>
public partial class NavItem(string title, Func<ViewModelBase> pageFactory) : ObservableObject
{
    private ViewModelBase? _page;

    [ObservableProperty]
    private bool _isCurrent;

    /// <summary>Label shown in the rail.</summary>
    public string Title { get; } = title;

    /// <summary>
    /// The page view model, built on first visit. Pages hold live control instances, so building
    /// them lazily keeps the initial load - which matters most on WebAssembly - down to one page.
    /// </summary>
    public ViewModelBase Page => _page ??= pageFactory();
}

/// <summary>A titled group of navigation links.</summary>
public sealed class NavSection(string title, IReadOnlyList<NavItem> items)
{
    public string Title { get; } = title;

    public IReadOnlyList<NavItem> Items { get; } = items;
}
