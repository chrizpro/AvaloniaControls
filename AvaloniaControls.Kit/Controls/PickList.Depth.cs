using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Search and selection summaries for transfer lists.</summary>
public partial class PickList
{
    /// <summary>Identifies the ShowFilters property.</summary>
    public static readonly StyledProperty<bool> ShowFiltersProperty = AvaloniaProperty.Register<PickList, bool>(nameof(ShowFilters));
    /// <summary>Identifies the SourceFilter property.</summary>
    public static readonly StyledProperty<string> SourceFilterProperty = AvaloniaProperty.Register<PickList, string>(nameof(SourceFilter), "");
    /// <summary>Identifies the TargetFilter property.</summary>
    public static readonly StyledProperty<string> TargetFilterProperty = AvaloniaProperty.Register<PickList, string>(nameof(TargetFilter), "");
    /// <summary>Shows search fields and select-all actions above each list.</summary>
    public bool ShowFilters { get => GetValue(ShowFiltersProperty); set => SetValue(ShowFiltersProperty, value); }
    /// <summary>Search text for available items.</summary>
    public string SourceFilter { get => GetValue(SourceFilterProperty); set => SetValue(SourceFilterProperty, value); }
    /// <summary>Search text for chosen items.</summary>
    public string TargetFilter { get => GetValue(TargetFilterProperty); set => SetValue(TargetFilterProperty, value); }
    /// <summary>Optional item-to-search-text mapping; call RefreshFilters after replacing it.</summary>
    public Func<object, string>? ItemTextSelector { get; set; }
    private TextField? _sourceSearch, _targetSearch;
    private Avalonia.Controls.Button? _selectSource, _selectTarget;
    private object[] SourceView => FilterItems(SourceItems, SourceFilter);
    private object[] TargetView => FilterItems(TargetItems, TargetFilter);
    private object[] FilterItems(IList? items, string query) => items?.Cast<object>().Where(item => string.IsNullOrEmpty(query) || (ItemTextSelector?.Invoke(item) ?? item.ToString() ?? "").Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToArray() ?? [];
    /// <summary>Refreshes visible items after plain list or label changes.</summary>
    public void RefreshFilters()
    {
        RefreshList(_source, SourceView); RefreshList(_target, TargetView); UpdateFilterCounts();
    }
    private static void RefreshList(ListBox? list, object[] visible)
    {
        if (list is null) return;
        var selected = list.SelectedItems?.Cast<object>().Where(visible.Contains).ToArray() ?? [];
        list.ItemsSource = visible;
        foreach (var item in selected) if (list.SelectedItems?.Contains(item) == false) list.SelectedItems.Add(item);
    }
    /// <summary>Selects all visible available items, or clears their selection.</summary>
    public void SelectAllVisibleSource(bool select = true) => SelectVisible(_source, SourceView, select);
    /// <summary>Selects all visible chosen items, or clears their selection.</summary>
    public void SelectAllVisibleTarget(bool select = true) => SelectVisible(_target, TargetView, select);
    private void SelectVisible(ListBox? list, object[] visible, bool select)
    {
        if (!IsEffectivelyEnabled || list?.SelectedItems is not { } selection) return;
        selection.Clear(); if (select) foreach (var item in visible) selection.Add(item); UpdateFilterCounts();
    }
    private void ApplyFilterTemplate(TemplateAppliedEventArgs e)
    {
        if (_sourceSearch is not null) _sourceSearch.PropertyChanged -= SearchChanged;
        if (_targetSearch is not null) _targetSearch.PropertyChanged -= SearchChanged;
        if (_selectSource is not null) _selectSource.Click -= SelectSourceClicked;
        if (_selectTarget is not null) _selectTarget.Click -= SelectTargetClicked;
        _sourceSearch = e.NameScope.Find<TextField>("PART_SourceSearch"); _targetSearch = e.NameScope.Find<TextField>("PART_TargetSearch");
        _selectSource = e.NameScope.Find<Avalonia.Controls.Button>("PART_SelectSource"); _selectTarget = e.NameScope.Find<Avalonia.Controls.Button>("PART_SelectTarget");
        if (_sourceSearch is not null) { _sourceSearch.Text = SourceFilter; _sourceSearch.PropertyChanged += SearchChanged; }
        if (_targetSearch is not null) { _targetSearch.Text = TargetFilter; _targetSearch.PropertyChanged += SearchChanged; }
        if (_selectSource is not null) _selectSource.Click += SelectSourceClicked;
        if (_selectTarget is not null) _selectTarget.Click += SelectTargetClicked;
        RefreshFilters();
    }
    private void SearchChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    { if (e.Property == TextField.TextProperty) SetCurrentValue(ReferenceEquals(sender, _sourceSearch) ? SourceFilterProperty : TargetFilterProperty, (sender as TextField)?.Text ?? ""); }
    private void SelectSourceClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => SelectAllVisibleSource((_source?.SelectedItems?.Count ?? 0) != SourceView.Length);
    private void SelectTargetClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => SelectAllVisibleTarget((_target?.SelectedItems?.Count ?? 0) != TargetView.Length);
    private void UpdateFilterCounts()
    {
        if (_selectSource is not null) _selectSource.Content = $"Select all · {_source?.SelectedItems?.Count ?? 0}/{SourceView.Length}";
        if (_selectTarget is not null) _selectTarget.Content = $"Select all · {_target?.SelectedItems?.Count ?? 0}/{TargetView.Length}";
    }
    private void FilterPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ShowFiltersProperty) PseudoClasses.Set(":filters", ShowFilters);
        if (e.Property == SourceFilterProperty || e.Property == TargetFilterProperty)
        {
            if (_sourceSearch is not null) _sourceSearch.Text = SourceFilter;
            if (_targetSearch is not null) _targetSearch.Text = TargetFilter;
            RefreshFilters(); SyncButtons();
        }
    }
}
