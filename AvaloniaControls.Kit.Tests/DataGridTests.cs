using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitDataGrid = AvaloniaControls.Kit.Controls.DataGrid;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The grid's view — filter, then sort, then page — and the parts of it a figure cannot show: that
/// the header and the rows agree on column widths, and that selection survives the rows moving.
/// </summary>
public class DataGridTests
{
    private sealed record Person(string Name, int Age, string City);

    private static readonly Person[] People =
    [
        new("Mara", 41, "Oslo"),
        new("anton", 29, "Lisbon"),
        new("Zofia", 35, "Oslo"),
        new("Bea", 29, "Turin"),
        new("Callum", 52, "Lisbon"),
    ];

    private static (KitDataGrid Grid, Window Window) Show(IEnumerable<Person>? items = null, double width = 600)
    {
        var grid = new KitDataGrid
        {
            ItemsSource = items ?? People,
            Columns =
            {
                new DataGridColumn { Header = "Name", ValueSelector = p => ((Person)p).Name },
                new DataGridColumn { Header = "Age", ValueSelector = p => ((Person)p).Age, Width = 100 },
                new DataGridColumn { Header = "City", Binding = new Binding(nameof(Person.City)) },
            },
        };

        var window = new Window { Width = width, Height = 400, Content = grid };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (grid, window);
    }

    private static string[] Names(KitDataGrid grid) => grid.View.Cast<Person>().Select(p => p.Name).ToArray();

    [AvaloniaFact]
    public void Column_filters_combine_with_global_filters_and_survive_hiding()
    {
        var (grid, window) = Show();
        grid.Columns[2].FilterText = "oslo";
        grid.Columns[1].Filter = value => value is int age && age >= 40;
        Assert.Equal(["Mara"], Names(grid));
        grid.Columns[2].IsVisible = false;
        Assert.Equal(["Mara"], Names(grid));
        grid.FilterText = "Zofia";
        Assert.Empty(grid.View);
        grid.ClearFilters(); Assert.Equal(5, grid.ItemCount);
        Assert.Null(grid.Columns[1].Filter); Assert.Null(grid.Columns[2].FilterText);
        window.Close();
    }

    [AvaloniaFact]
    public void Column_filters_reset_paging_and_clearing_preserves_sort()
    {
        var (grid, window) = Show();
        grid.PageSize = 1; grid.PageIndex = 3;
        grid.Sort(grid.Columns[1], DataGridSortDirection.Descending);
        grid.Columns[2].FilterText = "Lisbon";
        Assert.Equal(0, grid.PageIndex); Assert.Equal(2, grid.ItemCount);
        Assert.Equal(["Callum"], Names(grid));
        grid.ClearFilters(); Assert.Equal(5, grid.ItemCount);
        Assert.Same(grid.Columns[1], grid.SortColumn);
        window.Close();
    }

    [AvaloniaFact]
    public void Rows_keep_source_order_until_sorted()
    {
        var (grid, _) = Show();

        Assert.Equal(["Mara", "anton", "Zofia", "Bea", "Callum"], Names(grid));
        Assert.Equal(5, grid.ItemCount);
        Assert.Null(grid.SortColumn);
    }

    [AvaloniaFact]
    public void Text_sorts_ignoring_case_and_numbers_sort_as_numbers()
    {
        var (grid, _) = Show();

        grid.Sort(grid.Columns[0]);
        Assert.Equal(["anton", "Bea", "Callum", "Mara", "Zofia"], Names(grid));

        grid.Sort(grid.Columns[1], DataGridSortDirection.Descending);
        Assert.Equal(["Callum", "Mara", "Zofia", "anton", "Bea"], Names(grid));

        // Only one column carries the sort at a time.
        Assert.Equal(DataGridSortDirection.None, grid.Columns[0].SortDirection);
        Assert.Same(grid.Columns[1], grid.SortColumn);
    }

    [AvaloniaFact]
    public void Rows_that_compare_equal_keep_their_source_order()
    {
        var (grid, _) = Show();

        grid.Sort(grid.Columns[1]);

        // anton and Bea are both 29; anton comes first in the source.
        Assert.Equal(["anton", "Bea", "Zofia", "Mara", "Callum"], Names(grid));
    }

    [AvaloniaFact]
    public void Appended_sorts_apply_in_priority_order()
    {
        var (grid, _) = Show();

        grid.Sort(grid.Columns[2]);
        grid.Sort(grid.Columns[1], DataGridSortDirection.Descending, append: true);

        Assert.Equal(["Callum", "anton", "Mara", "Zofia", "Bea"], Names(grid));
        Assert.Equal(2, grid.SortDescriptions.Count);
        Assert.Same(grid.Columns[2], grid.SortDescriptions[0].Column);
        Assert.Same(grid.Columns[1], grid.SortColumn);
    }

    [AvaloniaFact]
    public void Programmatic_multi_sort_remains_available_when_user_multi_sort_is_disabled()
    {
        var (grid, _) = Show();
        grid.CanUserMultiSort = false;

        grid.Sort(grid.Columns[2]);
        grid.Sort(grid.Columns[1], DataGridSortDirection.Ascending, append: true);

        Assert.Equal(2, grid.SortDescriptions.Count);
        Assert.Same(grid.Columns[1], grid.SortColumn);
    }

    [AvaloniaFact]
    public void A_bound_column_sorts_and_searches_by_its_binding()
    {
        var (grid, _) = Show();

        grid.Sort(grid.Columns[2]);
        Assert.Equal(["anton", "Callum", "Mara", "Zofia", "Bea"], Names(grid));

        grid.FilterText = "turin";
        Assert.Equal(["Bea"], Names(grid));
    }

    [AvaloniaFact]
    public void Pressing_a_header_cycles_ascending_descending_unsorted()
    {
        var (grid, window) = Show();
        var header = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().First();
        var point = header.TranslatePoint(new Point(20, 10), window)!.Value;

        void Press()
        {
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
        }

        Press();
        Assert.Equal(DataGridSortDirection.Ascending, grid.SortDirection);
        Assert.Contains(":asc", header.Classes);

        Press();
        Assert.Equal(DataGridSortDirection.Descending, grid.SortDirection);

        Press();
        Assert.Equal(DataGridSortDirection.None, grid.SortDirection);
        Assert.Equal(["Mara", "anton", "Zofia", "Bea", "Callum"], Names(grid));
    }

    [AvaloniaFact]
    public void A_header_does_not_sort_when_the_grid_or_the_column_says_no()
    {
        var (grid, window) = Show();

        void Press(int column)
        {
            var header = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().ElementAt(column);
            var point = header.TranslatePoint(new Point(20, 10), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
        }

        grid.Columns[0].IsSortable = false;
        Dispatcher.UIThread.RunJobs();
        Press(0);
        Assert.Null(grid.SortColumn);

        grid.CanUserSort = false;
        Press(1);
        Assert.Null(grid.SortColumn);
        Assert.DoesNotContain(":sortable", grid.GetVisualDescendants().OfType<DataGridColumnHeader>().ElementAt(1).Classes);
    }

    [AvaloniaFact]
    public void Quick_search_needs_every_term_but_in_any_column()
    {
        var (grid, _) = Show();

        grid.FilterText = "oslo";
        Assert.Equal(["Mara", "Zofia"], Names(grid));

        grid.FilterText = "oslo 35";
        Assert.Equal(["Zofia"], Names(grid));

        grid.Columns[2].IsSearchable = false;
        Assert.Empty(grid.View);
        Assert.Contains(":empty", grid.Classes);

        grid.FilterText = null;
        Assert.Equal(5, grid.ItemCount);
    }

    [AvaloniaFact]
    public void The_predicate_filter_composes_with_quick_search()
    {
        var (grid, _) = Show();

        grid.Filter = item => ((Person)item).Age < 40;
        grid.FilterText = "lisbon";

        Assert.Equal(["anton"], Names(grid));
    }

    [AvaloniaFact]
    public void Paging_cuts_the_view_and_reports_where_it_is()
    {
        var (grid, _) = Show();

        grid.PageSize = 2;
        Assert.Equal(3, grid.PageCount);
        Assert.Equal(["Mara", "anton"], Names(grid));
        Assert.Equal("1–2 of 5", grid.PageSummary);
        Assert.Contains(":paged", grid.Classes);

        grid.NextPage();
        grid.NextPage();
        Assert.Equal(["Callum"], Names(grid));
        Assert.Equal("5–5 of 5", grid.PageSummary);

        // There is no fourth page.
        grid.NextPage();
        Assert.Equal(2, grid.PageIndex);

        grid.PageIndex = 40;
        Assert.Equal(2, grid.PageIndex);
    }

    [AvaloniaFact]
    public void Filtering_and_sorting_return_to_the_first_page()
    {
        var (grid, _) = Show();
        grid.PageSize = 2;
        grid.PageIndex = 2;

        grid.FilterText = "o";
        Assert.Equal(0, grid.PageIndex);

        grid.PageIndex = 1;
        grid.Sort(grid.Columns[0]);
        Assert.Equal(0, grid.PageIndex);
    }

    [AvaloniaFact]
    public void The_grid_follows_an_observable_source()
    {
        var people = new ObservableCollection<Person>(People);
        var (grid, _) = Show(people);
        grid.Sort(grid.Columns[0]);

        people.Add(new Person("Aoife", 33, "Cork"));

        Assert.Equal(6, grid.ItemCount);
        Assert.Equal("anton", Names(grid)[0]);
        Assert.Equal("Aoife", Names(grid)[1]);
    }

    [AvaloniaFact]
    public void Selection_survives_the_rows_moving_and_leaves_with_its_row()
    {
        var (grid, _) = Show();

        grid.SelectedItem = People[2];
        grid.Sort(grid.Columns[0], DataGridSortDirection.Descending);
        Assert.Same(People[2], grid.SelectedItem);
        Assert.Single(grid.SelectedItems);

        // Zofia is filtered out, so nothing on screen is selected any more.
        grid.FilterText = "lisbon";
        Assert.Null(grid.SelectedItem);
    }

    [AvaloniaFact]
    public void Pressing_a_row_selects_it_unless_selection_is_off()
    {
        var (grid, window) = Show();
        var row = grid.GetVisualDescendants().OfType<DataGridRow>().First(r => ReferenceEquals(r.DataContext, People[1]));
        var point = row.TranslatePoint(new Point(30, 10), window)!.Value;

        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Assert.Same(People[1], grid.SelectedItem);

        grid.SelectionMode = DataGridSelectionMode.None;
        Assert.Null(grid.SelectedItem);

        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Assert.Null(grid.SelectedItem);
        Assert.Empty(grid.SelectedItems);
    }

    [AvaloniaFact]
    public void Toggle_mode_collects_rows_one_press_at_a_time()
    {
        var (grid, window) = Show();
        grid.SelectionMode = DataGridSelectionMode.Toggle;
        Dispatcher.UIThread.RunJobs();

        foreach (var row in grid.GetVisualDescendants().OfType<DataGridRow>().Take(2).ToList())
        {
            var point = row.TranslatePoint(new Point(30, 10), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
        }

        Assert.Equal(2, grid.SelectedItems.Count);
    }

    [AvaloniaFact]
    public void Enter_activates_the_selected_row()
    {
        var (grid, window) = Show();
        object? activated = null;
        grid.RowActivated += (_, e) => activated = e.Item;

        var row = grid.GetVisualDescendants().OfType<DataGridRow>().First();
        var point = row.TranslatePoint(new Point(30, 10), window)!.Value;
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);

        Assert.Same(People[0], activated);
    }

    [AvaloniaFact]
    public void Flexible_columns_share_what_fixed_columns_leave()
    {
        var (grid, _) = Show(width: 602); // 600 inside a 1px border

        Assert.Equal(100, grid.Columns[1].ActualWidth);
        Assert.Equal(250, grid.Columns[0].ActualWidth);
        Assert.Equal(250, grid.Columns[2].ActualWidth);

        grid.Columns[0].Flex = 3;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(375, grid.Columns[0].ActualWidth);
        Assert.Equal(125, grid.Columns[2].ActualWidth);
    }

    [AvaloniaFact]
    public void A_column_pinned_at_its_minimum_gives_the_room_back_to_the_others()
    {
        var (grid, _) = Show(width: 602);

        grid.Columns[0].MaxWidth = 120;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(120, grid.Columns[0].ActualWidth);
        Assert.Equal(380, grid.Columns[2].ActualWidth);
    }

    [AvaloniaFact]
    public void Header_and_cells_line_up_on_the_same_column_edges()
    {
        // The regression this exists for: a header laid out by one panel and rows by another drift
        // apart the moment either rounds differently.
        var (grid, _) = Show();
        var headers = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().ToList();
        var cells = grid.GetVisualDescendants().OfType<DataGridRow>().First()
            .GetVisualDescendants().OfType<DataGridCell>().ToList();

        Assert.Equal(3, headers.Count);
        Assert.Equal(3, cells.Count);

        for (var i = 0; i < 3; i++)
        {
            Assert.True(headers[i].Bounds.Width > 0);
            Assert.Equal(headers[i].TranslatePoint(default, grid)!.Value.X, cells[i].TranslatePoint(default, grid)!.Value.X);
            Assert.Equal(headers[i].Bounds.Width, cells[i].Bounds.Width);
        }
    }

    [AvaloniaFact]
    public void Dragging_a_header_edge_fixes_the_column_width()
    {
        var (grid, window) = Show(width: 602);
        var grip = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().First()
            .GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Thumb>().Single();
        var start = grip.TranslatePoint(new Point(4, 10), window)!.Value;

        window.MouseDown(start, MouseButton.Left);
        window.MouseMove(start + new Vector(-50, 0));
        window.MouseUp(start + new Vector(-50, 0), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(200, grid.Columns[0].ActualWidth);
        Assert.Equal(300, grid.Columns[2].ActualWidth);

        // A drag on the grip is not a press on the header.
        Assert.Null(grid.SortColumn);
    }

    [AvaloniaFact]
    public void Cells_show_formatted_text_and_hidden_columns_leave_no_cell()
    {
        var (grid, _) = Show();
        grid.Columns[1].Format = "{0} years";
        Dispatcher.UIThread.RunJobs();

        string[] Texts() => grid.GetVisualDescendants().OfType<DataGridRow>().First()
            .GetVisualDescendants().OfType<DataGridCell>()
            .Select(c => (c.Content as TextBlock)?.Text ?? string.Empty).ToArray();

        Assert.Equal(["Mara", "41 years", "Oslo"], Texts());

        grid.Columns[1].IsVisible = false;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(["Mara", "Oslo"], Texts());
    }

    [AvaloniaFact]
    public void Format_accepts_a_specifier_or_a_composite_string()
    {
        var column = new DataGridColumn { Format = "N1" };
        Assert.Equal(12.5.ToString("N1"), column.FormatValue(12.5));

        column.Format = "{0:N0} units";
        Assert.Equal($"{1200:N0} units", column.FormatValue(1200));
        Assert.Equal(string.Empty, column.FormatValue(null));
    }

    [AvaloniaFact]
    public void Appearance_reaches_the_rows_that_already_exist()
    {
        var (grid, _) = Show();
        var rows = grid.GetVisualDescendants().OfType<DataGridRow>().ToList();

        grid.IsStriped = true;
        grid.Size = ControlSize.Small;

        Assert.DoesNotContain(":alt", rows[0].Classes);
        Assert.Contains(":alt", rows[1].Classes);
        Assert.All(rows, row => Assert.Contains(":small", row.Classes));
    }
}
