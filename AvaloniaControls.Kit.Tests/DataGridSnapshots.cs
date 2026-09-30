using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class DataGridSnapshots
{
    [AvaloniaTheory]
    [InlineData(DataGridExample.Basics, "data-grid-basics", "Light")]
    [InlineData(DataGridExample.Basics, "data-grid-basics", "Dark")]
    [InlineData(DataGridExample.Columns, "data-grid-columns", "Light")]
    [InlineData(DataGridExample.Columns, "data-grid-columns", "Dark")]
    [InlineData(DataGridExample.Selection, "data-grid-selection", "Light")]
    [InlineData(DataGridExample.Selection, "data-grid-selection", "Dark")]
    [InlineData(DataGridExample.Paging, "data-grid-paging", "Light")]
    [InlineData(DataGridExample.Paging, "data-grid-paging", "Dark")]
    public void Focused_data_grid(DataGridExample example, string name, string theme)
    {
        var viewModel = new DataGridPageViewModel(example);

        // Each figure shows its section's feature in use rather than at rest.
        switch (example)
        {
            case DataGridExample.Basics:
                viewModel.IsStriped = true;
                break;
            case DataGridExample.Columns:
                viewModel.GridLines = Kit.Controls.DataGridLines.All;
                break;
            case DataGridExample.Selection:
                viewModel.Selected = viewModel.Orders[2];
                break;
        }

        var view = new DataGridPageView { DataContext = viewModel };

        // The panel is not decoration. Figures are drawn through a 2x layout transform, and with a
        // UserControl as the transformed element the effective viewport comes out short, so the
        // virtualizing row list realizes half its rows. One plain element in between fixes it.
        var host = new Panel { Children = { view } };

        SnapshotHarness.CaptureFigure($"{name}-{theme.ToLowerInvariant()}", theme, 900, 620, host, after: () =>
        {
            if (example == DataGridExample.Basics &&
                view.FindControl<Kit.Controls.DataGrid>("OrdersGrid") is { } grid)
            {
                grid.Sort(grid.Columns[4], Kit.Controls.DataGridSortDirection.Descending);
            }
        });
    }
}
