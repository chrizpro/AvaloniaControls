using System.ComponentModel;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;

namespace AvaloniaControls.Views.Docs;

public partial class DataGridDepthPageView : UserControl
{
    private DataGridDepthPageViewModel? _viewModel;
    public DataGridDepthPageView()
    {
        AvaloniaXamlLoader.Load(this);
        if (Grid is { } grid)
        {
            grid.Columns[3].ValueSetter = (row, value) => ((GridDepthRow)row).Customer = Convert.ToString(value, CultureInfo.CurrentCulture) ?? "";
            grid.Columns[3].EditValidator = (_, value) => string.IsNullOrWhiteSpace(Convert.ToString(value)) ? "Customer is required" : null;
            grid.Columns[4].ValueSetter = (row, value) => ((GridDepthRow)row).Total = Convert.ToDouble(value, CultureInfo.CurrentCulture);
            grid.Columns[4].EditValidator = (_, value) => double.TryParse(Convert.ToString(value, CultureInfo.CurrentCulture), out var total) && double.IsFinite(total) && total is >= 0 and <= 10000 ? null : "Total must be between 0 and 10000";
            grid.Columns[6].ValueSetter = (row, value) => ((GridDepthRow)row).Status = Convert.ToString(value) ?? "Pending";
            grid.CellEditCommitted += (_, e) => SetFeedback($"Saved {e.Context.Column.Header} for {((GridDepthRow)e.Context.Item).Id}.");
            grid.CellEditCanceled += (_, _) => SetFeedback("Edit canceled; the model value was kept.");
            grid.SelectionChanged += (_, _) => SetFeedback($"Selected {grid.SelectedItems?.Count ?? 0} row(s).");
        }
    }
    private DataGrid? Grid => this.FindControl<DataGrid>("DepthGrid");
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_viewModel is not null) _viewModel.PropertyChanged -= OptionsChanged;
        _viewModel = DataContext as DataGridDepthPageViewModel;
        if (_viewModel is not null) _viewModel.PropertyChanged += OptionsChanged;
        if (_viewModel is { } options && Grid is { } grid)
        {
            grid.Columns[0].IsVisible = options.IsDetails;
            grid.Columns[1].IsVisible = options.IsSelection || options.IsGrouping;
            grid.Columns[5].IsVisible = options.IsEditing;
            if (options.Example == DataGridDepthExample.Pinning)
            {
                grid.Columns[2].Width = 140; grid.Columns[3].Width = 350;
                grid.Columns[4].Width = 220; grid.Columns[6].Width = 200;
            }
            grid.PinColumn(grid.Columns[2], options.FreezeLeft ? DataGridFrozenPosition.Left : DataGridFrozenPosition.None);
            grid.PinColumn(grid.Columns[6], options.FreezeRight ? DataGridFrozenPosition.Right : DataGridFrozenPosition.None);
        }
        ApplyOptions();
    }
    private void OptionsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_viewModel is { } vm && Grid is { } grid)
        {
            if (e.PropertyName == nameof(DataGridDepthPageViewModel.FreezeLeft))
            { grid.PinColumn(grid.Columns[2], vm.FreezeLeft ? DataGridFrozenPosition.Left : DataGridFrozenPosition.None); return; }
            if (e.PropertyName == nameof(DataGridDepthPageViewModel.FreezeRight))
            { grid.PinColumn(grid.Columns[6], vm.FreezeRight ? DataGridFrozenPosition.Right : DataGridFrozenPosition.None); return; }
        }
        if (e.PropertyName is nameof(DataGridDepthPageViewModel.FreezeLeft) or nameof(DataGridDepthPageViewModel.FreezeRight) or nameof(DataGridDepthPageViewModel.GroupHeaders) or nameof(DataGridDepthPageViewModel.SelectionControl) or nameof(DataGridDepthPageViewModel.ShowCustomer) or nameof(DataGridDepthPageViewModel.GroupRows) or nameof(DataGridDepthPageViewModel.ShowSummaries)) ApplyOptions();
    }
    private void ApplyOptions()
    {
        if (_viewModel is not { } vm || Grid is not { } grid) return;
        grid.Columns[1].SelectionControl = vm.SelectionControl;
        grid.SetColumnVisibility(grid.Columns[3], vm.ShowCustomer);
        if (vm.GroupRows && grid.GroupDescriptions.Count == 0)
            grid.GroupDescriptions.Add(new DataGridGroupDescriptor { Header = "Status", KeySelector = row => ((GridDepthRow)row).Status, SortDirection = DataGridSortDirection.Ascending });
        else if (!vm.GroupRows) grid.GroupDescriptions.Clear();
        if (vm.ShowSummaries && grid.SummaryRows.Count == 0)
        {
            grid.SummaryRows.Add(new DataGridSummaryRow { Header = "All matching orders" });
            grid.SummaryRows.Add(new DataGridSummaryRow { Header = "Selected orders", Scope = DataGridSummaryScope.SelectedRows });
        }
        else if (!vm.ShowSummaries) grid.SummaryRows.Clear();
        if (!vm.GroupHeaders) { grid.HeaderGroups.Clear(); return; }
        if (grid.HeaderGroups.Count > 0) return;
        grid.HeaderGroups.Add(new DataGridColumnGroup { Header = "Order identity", Columns = { grid.Columns[2], grid.Columns[3] } });
        grid.HeaderGroups.Add(new DataGridColumnGroup { Header = "Fulfilment", Groups =
        {
            new() { Header = "Billing", Columns = { grid.Columns[4] } },
            new() { Header = "Review", Columns = { grid.Columns[5], grid.Columns[6] } },
        } });
    }
    private void SetFeedback(string text) { if (_viewModel is not null) _viewModel.Feedback = text; }
    private void OnCommit(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (Grid is not { } grid || grid.EditContext is null) { SetFeedback("Double-click a writable cell to begin editing."); return; }
        if (!grid.CommitEdit()) SetFeedback(grid.EditContext?.ErrorText ?? "The commit was rejected.");
    }
    private void OnCancel(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Grid?.CancelEdit();
    private void OnCollapse(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Grid?.CollapseAllRows();
    private void PinSelected(DataGridFrozenPosition position)
    {
        if (_viewModel is not { } vm || Grid is not { } grid || vm.SelectedColumnIndex < 0 || vm.SelectedColumnIndex >= grid.Columns.Count) return;
        var column = grid.Columns[vm.SelectedColumnIndex];
        if (vm.SelectedColumnIndex == 2) vm.FreezeLeft = position == DataGridFrozenPosition.Left;
        if (vm.SelectedColumnIndex == 6) vm.FreezeRight = position == DataGridFrozenPosition.Right;
        grid.PinColumn(column, position);
        SetFeedback($"{column.Header}: pin position {position}.");
    }
    private void OnPinLeft(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => PinSelected(DataGridFrozenPosition.Left);
    private void OnPinRight(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => PinSelected(DataGridFrozenPosition.Right);
    private void OnUnpin(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => PinSelected(DataGridFrozenPosition.None);
    private void OnToggleColumn(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_viewModel is not { } vm || Grid is not { } grid || vm.SelectedColumnIndex < 0 || vm.SelectedColumnIndex >= grid.Columns.Count) return;
        var column = grid.Columns[vm.SelectedColumnIndex]; grid.SetColumnVisibility(column, !column.IsVisible);
        if (vm.SelectedColumnIndex == 3) vm.ShowCustomer = column.IsVisible;
        SetFeedback($"{column.Header}: {(column.IsVisible ? "shown" : "hidden")}.");
    }
}
