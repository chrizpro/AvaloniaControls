using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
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
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadioButton = AvaloniaControls.Kit.Controls.RadioButton;

namespace AvaloniaControls.Kit.Tests;

public class DataGridFeatureTests
{
    [AvaloniaTheory]
    [InlineData(DataGridDepthExample.Pinning, "pinning", 580)]
    [InlineData(DataGridDepthExample.Headers, "headers", 600)]
    [InlineData(DataGridDepthExample.Details, "details", 660)]
    [InlineData(DataGridDepthExample.Editing, "editing", 630)]
    [InlineData(DataGridDepthExample.Selection, "controls", 590)]
    [InlineData(DataGridDepthExample.Grouping, "groups-focused", 860)]
    public void Focused_documentation_figures(DataGridDepthExample example, string name, int height)
    {
        foreach (var theme in new[] { "Light", "Dark" })
        {
            var vm = new DataGridDepthPageViewModel(example);
            var view = new DataGridDepthPageView { DataContext = vm };
            SnapshotHarness.CaptureFigure($"fig-data-grid-{name}-{theme.ToLowerInvariant()}", theme, 900, height,
                new Panel { Children = { view } }, after: () =>
                {
                    var grid = view.FindControl<GridControl>("DepthGrid")!;
                    if (example == DataGridDepthExample.Details) grid.ExpandRow(vm.Orders[0]);
                    if (example == DataGridDepthExample.Editing) grid.BeginEdit(vm.Orders[0], grid.Columns[4]);
                    if (example is DataGridDepthExample.Selection or DataGridDepthExample.Grouping) grid.SetRowSelected(vm.Orders[1]);
                });
        }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Combined_depth_playground(string theme)
    {
        var vm = new DataGridDepthPageViewModel();
        var view = new DataGridDepthPageView { DataContext = vm };
        SnapshotHarness.CaptureFigure($"fig-data-grid-depth-{theme.ToLowerInvariant()}", theme, 1060, 1120,
            new Panel { Children = { view } }, after: () =>
            {
                var grid = view.FindControl<GridControl>("DepthGrid")!;
                grid.ExpandRow(vm.Orders[0]);
                grid.SetRowSelected(vm.Orders[1]);
                grid.BeginEdit(vm.Orders[2], grid.Columns[4]);
                Assert.NotNull(grid.EditContext);
            });
    }

    [AvaloniaFact]
    public void Combined_playground_writes_typed_drafts_and_keeps_option_bindings_live()
    {
        var vm = new DataGridDepthPageViewModel(); var view = new DataGridDepthPageView { DataContext = vm };
        var window = new Window { Width = 1060, Height = 900, Content = view }; window.Show();
        try
        {
            Settle(window); var grid = view.FindControl<GridControl>("DepthGrid")!;
            Assert.Equal(2, grid.HeaderGroups.Count);
            Assert.True(grid.BeginEdit(vm.Orders[0], grid.Columns[4])); Settle(window);
            var numeric = grid.GetVisualDescendants().OfType<NumericField>().Single();
            numeric.Value = 1550.25; Assert.Equal(1240, vm.Orders[0].Total);
            Assert.True(grid.CommitEdit()); Assert.Equal(1550.25, vm.Orders[0].Total);
            grid.BeginEdit(vm.Orders[0], grid.Columns[6]); Settle(window);
            var combo = grid.GetVisualDescendants().OfType<ComboBox>().Single();
            combo.SelectedItem = "Paid"; Assert.Equal("Pending", vm.Orders[0].Status);
            Assert.True(grid.CommitEdit()); Assert.Equal("Paid", vm.Orders[0].Status);
            vm.GroupHeaders = false; vm.FreezeLeft = false; vm.SelectionControl = DataGridSelectionControl.RadioButton; Settle(window);
            Assert.Empty(grid.HeaderGroups); Assert.Equal(DataGridFrozenPosition.None, grid.Columns[2].FrozenPosition);
            Assert.Equal(DataGridSelectionMode.Single, grid.SelectionMode);
            Assert.Contains(grid.GetVisualDescendants().OfType<KitRadioButton>(), radio => radio.IsVisible);
            vm.CanEdit = false; Settle(window);
            var approved = grid.GetVisualDescendants().OfType<DataGridCell>().First(cell => cell.Column == grid.Columns[5]);
            Assert.False(approved.GetVisualDescendants().OfType<KitCheckBox>().Single().IsEffectivelyEnabled);
        }
        finally { window.Close(); }
    }
    private sealed class Row(string name, int count)
    {
        public string Name { get; set; } = name;
        public int Count { get; set; } = count;
        public bool Approved { get; set; }
    }
    private static (GridControl Grid, Window Window, ObservableCollection<Row> Rows) Show(double width = 450)
    {
        var rows = new ObservableCollection<Row> { new("Ada", 1), new("Grace", 2), new("Linus", 3), new("Mara", 4) };
        var grid = new GridControl { ItemsSource = rows, Columns =
        {
            new() { Header = "Name", Width = 180, ValueSelector = item => ((Row)item).Name, IsReadOnly = false, ValueSetter = (item, value) => ((Row)item).Name = (string)value! },
            new() { Header = "Count", Width = 180, ValueSelector = item => ((Row)item).Count, IsReadOnly = false, ValueSetter = (item, value) => ((Row)item).Count = Convert.ToInt32(value), EditValidator = (_, value) => int.TryParse(Convert.ToString(value), out var n) && n >= 0 ? null : "Use a nonnegative integer" },
            new() { Header = "Other", Width = 180, ValueSelector = item => ((Row)item).Name },
            new() { Header = "Last", Width = 180, ValueSelector = item => ((Row)item).Name },
        } };
        var window = new Window { Width = width, Height = 500, Content = grid };
        window.Show(); Settle(window); return (grid, window, rows);
    }
    private static void Settle(Window window) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); }
    private static Point Position(Control control, Visual relative) => control.TranslatePoint(default, relative)!.Value;

    [AvaloniaFact]
    public void Focus_loss_commits_when_enabled_and_F2_opens_selected_row_editor()
    {
        var (grid, window, rows) = Show();
        try
        {
            grid.SelectedItem = rows[1];
            var row = grid.GetVisualDescendants().OfType<DataGridRow>().Single(row => ReferenceEquals(row.DataContext, rows[1]));
            row.Focus(); window.KeyPressQwerty(PhysicalKey.F2, RawInputModifiers.None); window.KeyReleaseQwerty(PhysicalKey.F2, RawInputModifiers.None); Settle(window);
            Assert.Same(rows[1], grid.EditContext?.Item); Assert.Same(grid.Columns[0], grid.EditContext?.Column);
            grid.CommitEditOnLostFocus = true;
            var field = grid.GetVisualDescendants().OfType<TextField>().Single(); field.Text = "On blur"; field.Focus();
            grid.GetVisualDescendants().OfType<DataGridColumnHeader>().First(header => header.Column is not null).Focus(); Settle(window);
            Assert.Null(grid.EditContext); Assert.Equal("On blur", rows[1].Name);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Numeric_and_checkbox_editors_commit_drafts_without_activating_or_selecting_rows()
    {
        var (grid, window, rows) = Show(); var activations = 0;
        try
        {
            grid.RowActivated += (_, _) => activations++;
            grid.Columns[1].EditTemplate = new FuncDataTemplate<DataGridEditContext>((context, _) =>
            {
                var field = new NumericField { Maximum = 100, UpdateTrigger = NumericUpdateTrigger.Explicit };
                field.Bind(NumericField.ValueProperty, new Binding(nameof(DataGridEditContext.Value)) { Source = context, Mode = BindingMode.TwoWay });
                return field;
            });
            grid.BeginEdit(rows[0], grid.Columns[1]); Settle(window);
            var numeric = grid.GetVisualDescendants().OfType<NumericField>().Single(); numeric.Text = "12"; numeric.Focus();
            Assert.Equal(1, rows[0].Count);
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None); window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None); Settle(window);
            Assert.Equal(12, rows[0].Count); Assert.Null(grid.EditContext); Assert.Equal(0, activations);
            grid.BeginEdit(rows[0], grid.Columns[1]); Settle(window);
            numeric = grid.GetVisualDescendants().OfType<NumericField>().Single(); numeric.Text = "invalid";
            Assert.False(grid.CommitEdit()); Assert.NotNull(grid.EditContext?.ErrorText); Assert.Equal(12, rows[0].Count);
            grid.CancelEdit();
            var column = grid.Columns[0]; column.ValueSelector = item => ((Row)item).Approved;
            column.ValueSetter = (item, value) => ((Row)item).Approved = value is true;
            column.EditTemplate = new FuncDataTemplate<DataGridEditContext>((context, _) =>
            {
                var box = new KitCheckBox(); box.Bind(ToggleButton.IsCheckedProperty, new Binding(nameof(DataGridEditContext.Value)) { Source = context, Mode = BindingMode.TwoWay }); return box;
            });
            grid.BeginEdit(rows[0], column); Settle(window);
            var checkbox = grid.GetVisualDescendants().OfType<KitCheckBox>().Single();
            var indicator = checkbox.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_Indicator");
            var point = indicator.TranslatePoint(new Point(indicator.Bounds.Width / 2, indicator.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left); window.MouseUp(point, MouseButton.Left);
            Assert.True(checkbox.IsChecked); Assert.False(rows[0].Approved); Assert.Null(grid.SelectedItem);
            checkbox.Focus(); window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None); window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None); Settle(window);
            Assert.True(rows[0].Approved); Assert.Equal(0, activations);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Commit_veto_and_setter_source_changes_preserve_event_order()
    {
        var (grid, window, rows) = Show();
        try
        {
            grid.Columns[0].ValueSetter = (item, value) => rows.Remove((Row)item);
            var canceled = 0; grid.CellEditCanceled += (_, _) => canceled++;
            EventHandler<DataGridCellEditEventArgs> veto = (_, e) => e.Cancel = true;
            grid.CellEditCommitting += veto;
            grid.BeginEdit(rows[0], grid.Columns[0]); Assert.False(grid.CommitEdit()); Assert.Equal(4, rows.Count);
            grid.CellEditCommitting -= veto;
            Assert.True(grid.CommitEdit()); Assert.Equal(3, rows.Count); Assert.Equal(0, canceled);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Frozen_columns_and_headers_stay_at_both_edges_while_middle_scrolls()
    {
        var (grid, window, _) = Show();
        try
        {
            grid.Columns[0].FrozenPosition = DataGridFrozenPosition.Left;
            grid.Columns[3].FrozenPosition = DataGridFrozenPosition.Right;
            Settle(window);
            var scroll = grid.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_HorizontalScroll");
            var row = grid.GetVisualDescendants().OfType<DataGridRow>().First();
            DataGridCell Cell(int i) => row.GetVisualDescendants().OfType<DataGridCell>().Single(c => c.Column == grid.Columns[i]);
            DataGridColumnHeader Header(int i) => grid.GetVisualDescendants().OfType<DataGridColumnHeader>().Single(c => c.Column == grid.Columns[i]);
            var left = Position(Cell(0), window).X; var right = Position(Cell(3), window).X; var middle = Position(Cell(1), window).X;
            scroll.Offset = new Vector(130, 0); Settle(window);
            Assert.Equal(left, Position(Cell(0), window).X, 5);
            Assert.Equal(right, Position(Cell(3), window).X, 5);
            Assert.Equal(middle - 130, Position(Cell(1), window).X, 5);
            Assert.Equal(Position(Header(0), window).X, Position(Cell(0), window).X, 5);
            Assert.Equal(Position(Header(3), window).X, Position(Cell(3), window).X, 5);
            Assert.NotNull(Cell(1).Clip);
            grid.Columns[0].Width = 100; Settle(window);
            Assert.Equal(100, Cell(0).Bounds.Width);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Nested_groups_span_visible_columns_and_ungrouped_headers_span_rows()
    {
        var (grid, window, _) = Show(900);
        try
        {
            var child = new DataGridColumnGroup { Header = "Names", Columns = { grid.Columns[0], grid.Columns[1] } };
            var group = new DataGridColumnGroup { Header = "Account", Groups = { child }, Columns = { grid.Columns[2] } };
            grid.HeaderGroups.Add(group); Settle(window);
            var headers = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().ToArray();
            Assert.Equal(540, headers.Single(h => Equals(h.Content, "Account")).Bounds.Width);
            Assert.Equal(360, headers.Single(h => Equals(h.Content, "Names")).Bounds.Width);
            var first = headers.Single(h => h.Column == grid.Columns[0]);
            var last = headers.Single(h => h.Column == grid.Columns[3]);
            Assert.Equal(first.Bounds.Height * 3, last.Bounds.Height);
            grid.Columns[1].IsVisible = false; Settle(window);
            headers = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().ToArray();
            Assert.Equal(360, headers.Single(h => Equals(h.Content, "Account")).Bounds.Width);
            Assert.Equal(180, headers.Single(h => Equals(h.Content, "Names")).Bounds.Width);
            child.Header = "Renamed"; Settle(window);
            Assert.Contains(grid.GetVisualDescendants().OfType<DataGridColumnHeader>(), h => Equals(h.Content, "Renamed"));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Groups_split_at_frozen_boundaries_and_survive_cycles_without_recursing()
    {
        var (grid, window, _) = Show();
        try
        {
            var group = new DataGridColumnGroup { Header = "Shared", Columns = { grid.Columns[0], grid.Columns[1], grid.Columns[3] } };
            group.Groups.Add(group);
            grid.HeaderGroups.Add(group);
            grid.Columns[0].FrozenPosition = DataGridFrozenPosition.Left; grid.Columns[3].FrozenPosition = DataGridFrozenPosition.Right;
            Settle(window);
            Assert.Equal(3, grid.GetVisualDescendants().OfType<DataGridColumnHeader>().Count(h => Equals(h.Content, "Shared")));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Details_are_lazy_persist_through_paging_and_prune_removed_rows()
    {
        var (grid, window, rows) = Show(); var builds = 0; var collapsed = 0;
        try
        {
            grid.RowDetailsTemplate = new FuncDataTemplate<Row>((row, _) => { builds++; return new Border { Height = 80, Child = new TextBlock { Text = row?.Name } }; });
            grid.RowCollapsed += (_, _) => collapsed++;
            Settle(window); Assert.Equal(0, builds);
            var before = grid.GetVisualDescendants().OfType<DataGridRow>().First().Bounds.Height;
            Assert.True(grid.ExpandRow(rows[0])); Settle(window);
            Assert.True(builds > 0);
            Assert.True(grid.GetVisualDescendants().OfType<DataGridRow>().First().Bounds.Height > before + 70);
            grid.PageSize = 1; grid.PageIndex = 1; Settle(window);
            Assert.True(grid.IsRowExpanded(rows[0]));
            Assert.All(grid.GetVisualDescendants().OfType<DataGridRowDetailsPresenter>(), details => Assert.False(details.IsVisible));
            grid.PageIndex = 0; Settle(window);
            Assert.Contains(grid.GetVisualDescendants().OfType<DataGridRowDetailsPresenter>(), details => details.IsVisible);
            rows.RemoveAt(0); Settle(window);
            Assert.Empty(grid.ExpandedItems); Assert.Equal(1, collapsed);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Draft_cancel_validation_commit_and_events_do_not_mutate_model_early()
    {
        var (grid, window, rows) = Show();
        try
        {
            var events = new List<string>();
            grid.CellEditStarting += (_, _) => events.Add("start"); grid.CellEditCommitting += (_, _) => events.Add("commit");
            grid.CellEditCommitted += (_, _) => events.Add("saved"); grid.CellEditCanceled += (_, _) => events.Add("cancel");
            Assert.True(grid.BeginEdit(rows[0], grid.Columns[1]));
            grid.EditContext!.Value = "bad"; Assert.Equal(1, rows[0].Count);
            Assert.False(grid.CommitEdit()); Assert.NotNull(grid.EditContext.ErrorText);
            grid.EditContext.Value = "8"; Assert.True(grid.CommitEdit()); Assert.Equal(8, rows[0].Count); Assert.Null(grid.EditContext);
            Assert.True(grid.BeginEdit(rows[0], grid.Columns[0])); grid.EditContext!.Value = "Changed";
            var context = grid.EditContext; Assert.True(grid.CancelEdit()); Assert.Equal("Ada", rows[0].Name); Assert.False(context.Commit());
            Assert.Equal(new[] { "start", "commit", "commit", "saved", "start", "cancel" }, events);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Filtering_paging_and_permissions_cancel_drafts_and_start_events_can_veto()
    {
        var (grid, window, rows) = Show();
        try
        {
            grid.BeginEdit(rows[0], grid.Columns[0]); grid.EditContext!.Value = "Draft";
            grid.FilterText = "Grace"; Assert.Null(grid.EditContext); Assert.Equal("Ada", rows[0].Name);
            grid.ClearFilters(); grid.BeginEdit(rows[0], grid.Columns[0]);
            grid.CanUserEdit = false; Assert.Null(grid.EditContext); Assert.False(grid.BeginEdit(rows[1], grid.Columns[0]));
            grid.CanUserEdit = true;
            grid.CellEditStarting += (_, e) => e.Cancel = true;
            Assert.False(grid.BeginEdit(rows[0], grid.Columns[0])); Assert.Null(grid.EditContext);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Enter_commits_escape_cancels_and_editing_does_not_activate_rows()
    {
        var (grid, window, rows) = Show(); var activated = 0;
        try
        {
            grid.RowActivated += (_, _) => activated++;
            grid.BeginEdit(rows[0], grid.Columns[0]); Settle(window);
            var field = grid.GetVisualDescendants().OfType<TextField>().Single(); field.Text = "Updated"; field.Focus();
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None); window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None); Settle(window);
            Assert.Equal("Updated", rows[0].Name); Assert.Null(grid.EditContext); Assert.Equal(0, activated);
            grid.BeginEdit(rows[0], grid.Columns[0]); Settle(window);
            field = grid.GetVisualDescendants().OfType<TextField>().Single(); field.Text = "Canceled"; field.Focus();
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None); window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None); Settle(window);
            Assert.Equal("Updated", rows[0].Name); Assert.Null(grid.EditContext);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Selection_checkboxes_select_all_and_radio_controls_keep_one_selected()
    {
        var (grid, window, rows) = Show();
        try
        {
            grid.SelectionMode = DataGridSelectionMode.Toggle;
            grid.Columns[0].SelectionControl = DataGridSelectionControl.CheckBox; Settle(window);
            var header = grid.GetVisualDescendants().OfType<DataGridColumnHeader>().Single(h => h.Column == grid.Columns[0]);
            var all = Assert.IsType<KitCheckBox>(header.Content);
            Assert.False(all.IsChecked); all.IsChecked = true; Assert.Equal(4, grid.SelectedItems!.Count);
            grid.SetRowSelected(rows[1], false); Assert.Null(all.IsChecked);
            all.IsChecked = false; Assert.Empty(grid.SelectedItems!);
            grid.Columns[0].SelectionControl = DataGridSelectionControl.RadioButton; Settle(window);
            var radios = grid.GetVisualDescendants().OfType<KitRadioButton>().ToArray();
            Assert.Equal(4, radios.Length);
            radios[0].IsChecked = true; radios[1].IsChecked = true;
            Assert.Single(grid.SelectedItems!); Assert.Same(rows[1], grid.SelectedItem);
        }
        finally { window.Close(); }
    }
}
