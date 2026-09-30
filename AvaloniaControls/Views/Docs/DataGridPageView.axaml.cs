using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;

namespace AvaloniaControls.Views.Docs;

public partial class DataGridPageView : UserControl
{
    public DataGridPageView() => AvaloniaXamlLoader.Load(this);

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        // A column is not in the tree, so it has no DataContext to bind against: its visibility is
        // pushed from here instead.
        if (DataContext is DataGridPageViewModel viewModel && this.FindControl<DataGrid>("OrdersGrid") is { } grid)
        {
            var region = grid.Columns[2];
            region.IsVisible = viewModel.ShowRegion;
            viewModel.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(DataGridPageViewModel.ShowRegion)) region.IsVisible = viewModel.ShowRegion;
            };
        }
    }

    private void OnRowActivated(object? sender, DataGridRowEventArgs e) =>
        (DataContext as DataGridPageViewModel)?.Activate(e.Item);
}
