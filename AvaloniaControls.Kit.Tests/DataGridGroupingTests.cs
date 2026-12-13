using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;
using GridControl = AvaloniaControls.Kit.Controls.DataGrid;

namespace AvaloniaControls.Kit.Tests;

public class DataGridGroupingTests
{
    private static void Settle(Window window) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); }
    private static (GridControl Grid, Window Window, ObservableCollection<GridDepthRow> Rows) Show()
    {
        var rows = new ObservableCollection<GridDepthRow>(new DataGridDepthPageViewModel().Orders);
        var grid = new GridControl { ItemsSource = rows, SelectionMode = DataGridSelectionMode.Toggle, ShowGroupFooters = true, Columns =
        {
            new() { Header = "Order", Width = 120, ValueSelector = item => ((GridDepthRow)item).Id, Aggregate = DataGridAggregate.Count },
            new() { Header = "Customer", Width = 250, ValueSelector = item => ((GridDepthRow)item).Customer },
            new() { Header = "Total", Width = 180, ValueSelector = item => ((GridDepthRow)item).Total, Aggregate = DataGridAggregate.Sum, IsReadOnly = false, ValueSetter = (item, value) => ((GridDepthRow)item).Total = Convert.ToDouble(value) },
            new() { Header = "Status", Width = 160, ValueSelector = item => ((GridDepthRow)item).Status },
        } };
        grid.GroupDescriptions.Add(new() { Header = "Status", KeySelector = item => ((GridDepthRow)item).Status, SortDirection = DataGridSortDirection.Ascending });
        grid.SummaryRows.Add(new() { Header = "Matching" });
        grid.SummaryRows.Add(new() { Header = "Page", Scope = DataGridSummaryScope.CurrentPage });
        grid.SummaryRows.Add(new() { Header = "Selected", Scope = DataGridSummaryScope.SelectedRows });
        var window = new Window { Width = 650, Height = 650, Content = grid }; window.Show(); Settle(window);
        return (grid, window, rows);
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Grouping_and_summaries_playground(string theme)
    {
        var vm = new DataGridDepthPageViewModel { GroupRows = true, ShowSummaries = true, GroupHeaders = false };
        var view = new DataGridDepthPageView { DataContext = vm };
        SnapshotHarness.CaptureFigure($"fig-data-grid-grouping-{theme.ToLowerInvariant()}", theme, 1060, 1120,
            new Panel { Children = { view } }, after: () => view.FindControl<GridControl>("DepthGrid")!.SetRowSelected(vm.Orders[1]));
    }

    [AvaloniaFact]
    public void Groups_preserve_row_identity_and_table_summaries_have_explicit_scope()
    {
        var (grid, window, rows) = Show();
        try
        {
            Assert.Equal(3, grid.RowGroups.Count); Assert.Equal("Paid", grid.RowGroups[0].Key);
            Assert.Same(rows[1], grid.View[0]); Assert.Same(rows[4], grid.View[1]);
            Assert.Equal(2600d, grid.RowGroups[0].Summary.GetValue(grid.Columns[2]));
            Assert.Equal(7210d, grid.Summaries[0].GetValue(grid.Columns[2]));
            grid.PageSize = 1; grid.SetRowSelected(rows[1]); Settle(window);
            Assert.Equal(6, grid.ItemCount); Assert.Equal(6, grid.PageCount); Assert.Single(grid.View);
            Assert.Equal(7210d, grid.Summaries[0].GetValue(grid.Columns[2]));
            Assert.Equal(860d, grid.Summaries[1].GetValue(grid.Columns[2]));
            Assert.Equal(860d, grid.Summaries[2].GetValue(grid.Columns[2]));
            grid.SelectionMode = DataGridSelectionMode.None;
            Assert.Equal(0m, grid.Summaries[2].GetValue(grid.Columns[2]));
            grid.SelectionMode = DataGridSelectionMode.Toggle; grid.SetRowSelected(rows[1]);
            Assert.Equal(2600d, grid.RowGroups[0].Summary.GetValue(grid.Columns[2]));
            Assert.All(grid.SelectedItems.Cast<object>(), item => Assert.IsType<GridDepthRow>(item));
            grid.NextPage(); Assert.Equal(1740d, grid.Summaries[1].GetValue(grid.Columns[2])); Assert.Empty(grid.SelectedItems);
            Assert.Equal(0m, grid.Summaries[2].GetValue(grid.Columns[2]));
            grid.FilterText = "Cobalt"; Assert.Single(grid.RowGroups); Assert.Equal(860d, grid.Summaries[0].GetValue(grid.Columns[2]));
            Assert.Equal("1–1 of 1", grid.PageSummary);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Nested_groups_sort_within_groups_and_refresh_after_edits_and_source_changes()
    {
        var (grid, window, rows) = Show();
        try
        {
            grid.GroupDescriptions.Add(new() { Header = "Approved", KeySelector = item => ((GridDepthRow)item).Approved });
            grid.Sort(grid.Columns[2], DataGridSortDirection.Descending);
            Assert.Same(rows[4], grid.View[0]); Assert.Same(rows[1], grid.View[1]);
            Assert.Equal(1, grid.RowGroups[0].Groups[0].Level);
            Assert.True(grid.BeginEdit(rows[1], grid.Columns[2])); grid.EditContext!.Value = 900d;
            Assert.True(grid.CommitEdit()); Assert.Equal(2640d, grid.RowGroups[0].Summary.GetValue(grid.Columns[2]));
            rows[1].Status = "Pending"; Assert.Single(grid.RowGroups[0].Items);
            rows.Add(new("SO-2000", "New", 100, "Paid", false)); Assert.Equal(1840d, grid.RowGroups[0].Summary.GetValue(grid.Columns[2]));
            Assert.Equal(2, grid.RowGroups[0].Groups.Count);
            rows.Remove(rows[4]); Assert.Equal(100d, grid.RowGroups[0].Summary.GetValue(grid.Columns[2]));
            grid.GroupDescriptions[0].SortDirection = DataGridSortDirection.Descending; Assert.Equal("Shipped", grid.RowGroups[0].Key);
            grid.GroupDescriptions.Clear(); Assert.Empty(grid.RowGroups); Assert.Same(rows[2], grid.View[0]);
            Assert.Equal(6, grid.ItemCount);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Aggregates_handle_nulls_empty_sets_decimal_precision_custom_values_and_formats()
    {
        object[] items = [0.1m, 0.2m, "text", new object(), double.NaN];
        var column = new DataGridColumn { ValueSelector = item => item is object and not string ? item : null, Aggregate = DataGridAggregate.Sum };
        Assert.Equal(0.3m, column.CalculateAggregate(items));
        column.Aggregate = DataGridAggregate.Average; Assert.Equal(0.15m, column.CalculateAggregate(items)); Assert.Null(column.CalculateAggregate([]));
        column.Aggregate = DataGridAggregate.Count; Assert.Equal(4, column.CalculateAggregate(items)); Assert.Equal(0, column.CalculateAggregate([]));
        column.ValueSelector = item => item; column.Aggregate = DataGridAggregate.Minimum; Assert.Equal(1, column.CalculateAggregate([3, 1, 2]));
        column.Aggregate = DataGridAggregate.Maximum; Assert.Equal(3, column.CalculateAggregate([3, 1, 2]));
        column.Aggregate = DataGridAggregate.Custom; column.AggregateCalculator = values => values.Count(item => item is decimal); Assert.Equal(2, column.CalculateAggregate(items));
        column.AggregateFormat = "{0:0.00} units"; Assert.Contains("units", column.FormatAggregate(0.3m)); Assert.Equal("", column.FormatAggregate(null));
        column.Aggregate = DataGridAggregate.Sum; Assert.Equal(0m, column.CalculateAggregate([]));
        Assert.Equal(3d, column.CalculateAggregate([1d, 2d, double.PositiveInfinity, double.NaN]));
    }

    [AvaloniaFact]
    public void Pinning_visibility_and_group_footer_cells_share_layout_and_do_not_select_subtotals()
    {
        var (grid, window, rows) = Show();
        try
        {
            var events = 0; grid.ColumnStateChanged += (_, _) => events++;
            Assert.True(grid.PinColumn(grid.Columns[0], DataGridFrozenPosition.Left));
            Assert.True(grid.PinColumn(grid.Columns[2], DataGridFrozenPosition.Right)); Settle(window);
            var scroll = grid.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_HorizontalScroll");
            scroll.Offset = new Vector(80, 0); Settle(window);
            var data = grid.GetVisualDescendants().OfType<DataGridCell>().First(cell => cell.Column == grid.Columns[2]);
            var footer = grid.GetVisualDescendants().OfType<DataGridSummaryCellsPresenter>().First();
            var total = footer.Children[^1];
            Assert.Equal(data.TranslatePoint(default, grid)!.Value.X, total.TranslatePoint(default, grid)!.Value.X, 1);
            var header = grid.GetVisualDescendants().OfType<DataGridGroupBoundaryPresenter>().First(p => !p.IsFooter && p.Children.Count > 0);
            var point = header.TranslatePoint(new Point(20, 15), window)!.Value;
            var activations = 0; grid.RowActivated += (_, _) => activations++;
            window.MouseDown(point, MouseButton.Left); window.MouseUp(point, MouseButton.Left);
            window.MouseDown(point, MouseButton.Left); window.MouseUp(point, MouseButton.Left);
            Assert.Empty(grid.SelectedItems); Assert.Equal(0, activations);
            Assert.True(grid.SetColumnVisibility(grid.Columns[2], false)); Settle(window);
            Assert.Equal(7210d, grid.Summaries[0].GetValue(grid.Columns[2]));
            Assert.All(grid.GetVisualDescendants().OfType<DataGridSummaryCellsPresenter>(), panel => Assert.Equal(3, panel.Children.Count));
            Assert.True(grid.SetColumnVisibility(grid.Columns[2], true)); Settle(window);
            Assert.Equal(DataGridFrozenPosition.Right, grid.Columns[2].FrozenPosition); Assert.Equal(4, events);
            Assert.False(grid.PinColumn(new(), DataGridFrozenPosition.Left)); Assert.False(grid.SetColumnVisibility(new(), false));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Sticky_header_and_table_summary_remain_fixed_when_body_scrolls()
    {
        var (grid, window, rows) = Show();
        try
        {
            var headers = grid.GetVisualDescendants().OfType<DataGridHeadersPresenter>().Single();
            grid.HeaderGroups.Add(new() { Header = "Figures", Columns = { grid.Columns[0], grid.Columns[2] } }); Settle(window);
            var summary = grid.GetVisualDescendants().OfType<DataGridSummaryPresenter>().Single();
            var body = grid.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_ScrollViewer");
            var headerY = headers.TranslatePoint(default, grid)!.Value.Y; var footerY = summary.TranslatePoint(default, grid)!.Value.Y;
            body.Offset = new Vector(0, 100); Settle(window);
            Assert.True(body.Offset.Y > 0); Assert.Equal(headerY, headers.TranslatePoint(default, grid)!.Value.Y); Assert.Equal(footerY, summary.TranslatePoint(default, grid)!.Value.Y);
            grid.ShowHeader = false; Settle(window); Assert.False(headers.IsEffectivelyVisible);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Null_keys_templates_and_per_summary_calculators_work_without_changing_selection_items()
    {
        var (grid, window, rows) = Show();
        try
        {
            grid.GroupDescriptions[0].KeySelector = _ => null; Assert.Single(grid.RowGroups); Assert.Contains("(empty)", grid.RowGroups[0].Header);
            grid.GroupHeaderTemplate = new FuncDataTemplate<DataGridRowGroup>((group, _) => new TextBlock { Text = $"Custom header {group!.Items.Count}" });
            grid.GroupFooterTemplate = new FuncDataTemplate<DataGridRowGroup>((group, _) => new TextBlock { Text = $"Custom footer {group!.Summary.GetValue(grid.Columns[2])}" });
            grid.SummaryRows[0].ValueSelector = (column, items) => column == grid.Columns[2] ? items.Count(item => ((GridDepthRow)item).Approved) : null;
            Settle(window);
            Assert.Contains(grid.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "Custom header 6");
            Assert.Equal(4, grid.Summaries[0].GetValue(grid.Columns[2]));
            grid.SetRowSelected(rows[2]); Assert.Same(rows[2], grid.SelectedItem);
            grid.ShowGroupFooters = false; Settle(window);
            Assert.All(grid.GetVisualDescendants().OfType<DataGridGroupBoundaryPresenter>().Where(p => p.IsFooter), presenter => Assert.Empty(presenter.Children));
            var previousGroups = grid.RowGroups;
            window.Content = null; rows[0].Total = 200; Assert.Same(previousGroups, grid.RowGroups);
            window.Content = grid; Settle(window);
            Assert.Equal(6170d, grid.RowGroups[0].Summary.GetValue(grid.Columns[2]));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Column_toolbar_can_pin_any_edge_and_hide_without_losing_state_when_other_options_change()
    {
        var vm = new DataGridDepthPageViewModel(); var view = new DataGridDepthPageView { DataContext = vm };
        var window = new Window { Width = 1060, Height = 1120, Content = view }; window.Show();
        try
        {
            Settle(window); var grid = view.FindControl<GridControl>("DepthGrid")!;
            vm.SelectedColumnIndex = 2;
            var pin = view.GetVisualDescendants().OfType<AvaloniaControls.Kit.Controls.Button>().Single(button => Equals(button.Content, "Pin right"));
            var point = pin.TranslatePoint(new Point(pin.Bounds.Width / 2, pin.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left); window.MouseUp(point, MouseButton.Left); Settle(window);
            Assert.Equal(DataGridFrozenPosition.Right, grid.Columns[2].FrozenPosition);
            vm.GroupRows = true; vm.ShowSummaries = true; Settle(window);
            Assert.Equal(DataGridFrozenPosition.Right, grid.Columns[2].FrozenPosition);
            vm.SelectedColumnIndex = 3;
            var hide = view.GetVisualDescendants().OfType<AvaloniaControls.Kit.Controls.Button>().Single(button => Equals(button.Content, "Show / hide"));
            point = hide.TranslatePoint(new Point(hide.Bounds.Width / 2, hide.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left); window.MouseUp(point, MouseButton.Left); Settle(window);
            Assert.False(grid.Columns[3].IsVisible); Assert.False(vm.ShowCustomer);
            vm.GroupHeaders = false; Assert.False(grid.Columns[3].IsVisible);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Embedded_checkboxes_update_custom_aggregates_without_selecting_rows()
    {
        var vm = new DataGridDepthPageViewModel { GroupRows = true, ShowSummaries = true, GroupHeaders = false };
        var view = new DataGridDepthPageView { DataContext = vm };
        var window = new Window { Width = 1060, Height = 1120, Content = view }; window.Show();
        try
        {
            Settle(window); var grid = view.FindControl<GridControl>("DepthGrid")!;
            grid.Columns[5].Aggregate = DataGridAggregate.Custom;
            grid.Columns[5].AggregateCalculator = items => items.Count(item => ((GridDepthRow)item).Approved); Settle(window);
            Assert.Equal(4, grid.Summaries[0].GetValue(grid.Columns[5]));
            var cell = grid.GetVisualDescendants().OfType<DataGridCell>().Single(cell => cell.Column == grid.Columns[5] && ReferenceEquals(cell.DataContext, vm.Orders[1]));
            var checkbox = cell.GetVisualDescendants().OfType<AvaloniaControls.Kit.Controls.CheckBox>().Single();
            var indicator = checkbox.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_Indicator");
            var point = indicator.TranslatePoint(new Point(indicator.Bounds.Width / 2, indicator.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left); window.MouseUp(point, MouseButton.Left); Settle(window);
            Assert.False(vm.Orders[1].Approved); Assert.Equal(3, grid.Summaries[0].GetValue(grid.Columns[5])); Assert.Empty(grid.SelectedItems);
        }
        finally { window.Close(); }
    }
}
