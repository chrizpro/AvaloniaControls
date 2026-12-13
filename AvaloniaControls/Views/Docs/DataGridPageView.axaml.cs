using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.ComponentModel;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;

namespace AvaloniaControls.Views.Docs;

public partial class DataGridPageView : UserControl
{
    private DataGridPageViewModel? _viewModel;
    public DataGridPageView() => AvaloniaXamlLoader.Load(this);

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_viewModel is not null) _viewModel.PropertyChanged -= OnOptionsChanged;
        _viewModel = DataContext as DataGridPageViewModel;

        // A column is not in the tree, so it has no DataContext to bind against: its visibility is
        // pushed from here instead.
        if (DataContext is DataGridPageViewModel viewModel && this.FindControl<DataGrid>("OrdersGrid") is { } grid)
        {
            var region = grid.Columns[2];
            region.IsVisible = viewModel.ShowRegion;
            viewModel.PropertyChanged += OnOptionsChanged;
            UpdateColumnOptions();
        }
    }

    private void OnOptionsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(DataGridPageViewModel.ShowRegion) or nameof(DataGridPageViewModel.RegionFilter) or nameof(DataGridPageViewModel.MinimumTotal) or nameof(DataGridPageViewModel.OnlyPaid)) UpdateColumnOptions();
    }

    private void UpdateColumnOptions()
    {
        if (_viewModel is not { } vm || this.FindControl<DataGrid>("OrdersGrid") is not { } grid) return;
        grid.Columns[2].IsVisible = vm.ShowRegion;
        grid.Columns[2].FilterText = vm.RegionFilter;
        var minimum = (decimal)vm.MinimumTotal;
        grid.Columns[4].Filter = minimum > 0 ? value => value is decimal total && total >= minimum : null;
        grid.Columns[5].FilterText = vm.OnlyPaid ? "Paid" : null;
    }

    private void OnClearFilters(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_viewModel is not { } vm) return;
        vm.FilterText = null; vm.RegionFilter = null; vm.MinimumTotal = 0; vm.OnlyPaid = false;
    }

    private void OnRowActivated(object? sender, DataGridRowEventArgs e) =>
        (DataContext as DataGridPageViewModel)?.Activate(e.Item);
}
