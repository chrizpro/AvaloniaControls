using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit;
using AvaloniaControls.ViewModels.Docs;
using K = AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Views.Docs;

/// <summary>Live examples for the advanced inputs, selection, data and chart features.</summary>
public sealed class AdvancedExamplesPageView : UserControl
{
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is not AdvancedExamplesPageViewModel model) return;
        var body = new StackPanel { Spacing = 14, Margin = new Thickness(16) };
        switch (model.Example)
        {
            case AdvancedExamplesExample.Inputs: Inputs(body); break;
            case AdvancedExamplesExample.Ranges: Ranges(body); break;
            case AdvancedExamplesExample.Selection: Selection(body); break;
            case AdvancedExamplesExample.Grid: Grid(body); break;
            case AdvancedExamplesExample.Tree: Tree(body); break;
            case AdvancedExamplesExample.Charts: Charts(body); break;
            case AdvancedExamplesExample.Composition: Composition(body); break;
        }
        Content = new ScrollViewer { Content = body, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
    }
    private static TextBlock Text(string text) => new() { Text = text, TextWrapping = TextWrapping.Wrap };
    private static void Inputs(StackPanel body)
    {
        body.Children.Add(Text("Edit a draft, then Apply or Cancel. In text entry, Up/Down adjusts the date or time section under the caret."));
        var status = Text("No value accepted yet.");
        var date = new K.DateTimeField { Label = "Appointment date", UseCalendar = true, UseTextEntry = true, RequireConfirmation = true, DisablePast = true, DateFormat = "yyyy-MM-dd", IsClearable = true, ReferenceValue = DateTimeOffset.Now };
        date.Shortcuts.Add(new("Tomorrow", () => DateTimeOffset.Now.AddDays(1), false));
        date.Shortcuts.Add(new("Next week", () => DateTimeOffset.Now.AddDays(7), false));
        date.Accepted += (_, args) => status.Text = $"Accepted date: {args.Value:yyyy-MM-dd} · {args.Source}";
        date.ValidationChanged += (_, args) => status.Text = $"Validation: {args.Reason}";
        var time = new K.TimeField { Label = "Appointment time", Is24Hour = true, UseTextEntry = true, UseDigitalList = true, RequireConfirmation = true, MinTime = TimeSpan.FromHours(9), MaxTime = TimeSpan.FromHours(17), DigitalIncrement = TimeSpan.FromMinutes(30) };
        time.ExcludedTimes.Add(TimeSpan.FromHours(12));
        time.Accepted += (_, args) => status.Text = $"Accepted time: {args.Value} · {args.Source}";
        var readOnly = new CheckBox { Content = "Read-only inputs" };
        readOnly.IsCheckedChanged += (_, _) => { date.IsReadOnly = time.IsReadOnly = readOnly.IsChecked == true; };
        body.Children.Add(date); body.Children.Add(time); body.Children.Add(readOnly); body.Children.Add(status);
        body.Children.Add(new K.TextField { Label = "Price", LeadingContent = "$", TrailingContent = "USD", IsRequired = true, ReserveHelperSpace = true, Watermark = "0.00" });
        body.Children.Add(new K.TextArea { Label = "Auto-sized notes", AutoSize = true, MinRows = 2, MaxRows = 5, Watermark = "Type or paste multiple lines" });
        body.Children.Add(new K.Rating { Precision = .25, Value = 3.25 });
        var slider = new K.Slider { Label = "Deployment percentage", Value = 25, SnapToMarksOnly = true, ShowValue = true, ValueLabelMode = K.SliderValueLabelMode.HoverOrFocus };
        foreach (var mark in new[] { new K.SliderMark(0, "Off"), new K.SliderMark(10, "Pilot"), new K.SliderMark(25, "Quarter"), new K.SliderMark(50, "Half"), new K.SliderMark(100, "All") }) slider.Marks.Add(mark);
        slider.ValueCommitted += (_, args) => status.Text = $"Slider accepted {args.Value}, from {args.Source}";
        body.Children.Add(slider); body.Children.Add(new K.Progress { Label = "Downloading", Value = 35, BufferValue = 70, ShowValue = true });
    }
    private static void Ranges(StackPanel body)
    {
        body.Children.Add(Text("Choose both endpoints on one track. Use F6 to switch keyboard endpoint, arrows to adjust, and Escape to cancel."));
        var status = Text("25–75");
        var range = new K.Slider { IsRange = true, Value = 25, UpperValue = 75, MinimumDistance = 10, Label = "Range", ShowValue = true };
        range.RangeCommitted += (_, args) => status.Text = $"Accepted {args.Value.Start:0.##}–{args.Value.End:0.##} · {args.Source}";
        body.Children.Add(range); body.Children.Add(status);
        body.Children.Add(Text("A genuine logarithmic domain (1–10,000):"));
        body.Children.Add(new K.Slider { IsRange = true, Minimum = 1, Maximum = 10000, Value = 10, UpperValue = 1000, Mapping = new K.LogarithmicSliderScale(), Label = "Logarithmic", ShowValue = true });
        body.Children.Add(new K.DateRangeField());
        body.Children.Add(Text("A date field with IncludeTime picks the date and the time of day together, and Apply commits both at once."));
        body.Children.Add(new K.DateTimeField { Label = "Appointment", IncludeTime = true, UseCalendar = true, Is24Hour = true, MinuteIncrement = 15, UseTextEntry = true, RequireConfirmation = true });
        body.Children.Add(Text("Time ranges can cross midnight; timestamp ranges measure elapsed time across DST."));
        body.Children.Add(new K.TimeRangeField { MinimumDuration = TimeSpan.FromMinutes(30) });
        body.Children.Add(new K.DateTimeRangeField { MinimumDuration = TimeSpan.FromHours(1) });
    }
    private static void Selection(StackPanel body)
    {
        body.Children.Add(Text("Search loads after a short delay. Changing the query cancels the preceding request. Pick duplicate labels by their stable item keys."));
        var people = new[] { new Person(1, "Alex", 18), new Person(2, "Alex", 24), new Person(3, "Morgan", 31), new Person(4, "Sam", 27) };
        var select = new K.Autocomplete { IsMultiple = true, Placeholder = "Search people", MaximumSelections = 3, TokenLimit = 2, ItemKeySelector = item => ((Person)item).Id, ItemLabelSelector = item => ((Person)item).Name, ItemGroupSelector = item => ((Person)item).Id % 2 == 0 ? "Design" : "Engineering" };
        select.LoadItemsAsync = async (query, token) => { await Task.Delay(400, token); return people.Where(person => person.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).Cast<object>().ToArray(); };
        var status = Text("Choose up to three people.");
        select.SelectionCommitted += (_, _) => status.Text = string.Join(", ", select.SelectedItems.Cast<Person>().Select(person => $"{person.Name} (#{person.Id})"));
        body.Children.Add(select); body.Children.Add(status);
        body.Children.Add(Text("Tags accept free text; Enter adds a tag and Backspace removes the last tag when the input is empty."));
        body.Children.Add(new K.TagsInput { Placeholder = "Type a tag", MaximumSelections = 5, TokenLimit = 3 });
    }
    private static void Grid(StackPanel body)
    {
        var people = Enumerable.Range(1, 47).Select(index => new Person(index, "Person " + index, 18 + index % 40)).ToArray();
        var grid = new K.DataGrid { Height = 360, PageSize = 10, SelectionMode = K.DataGridSelectionMode.Multiple, RowKeySelector = item => ((Person)item).Id };
        grid.Columns.Add(new K.DataGridColumn { Key = "id", Header = "ID", ValueSelector = item => ((Person)item).Id, Width = 70, IsReadOnly = true });
        grid.Columns.Add(new K.DataGridColumn { Key = "name", Header = "Name", ValueSelector = item => ((Person)item).Name, ValueSetter = (item, value) => ((Person)item).Name = value?.ToString() ?? "", EditValidator = (_, value) => string.IsNullOrWhiteSpace(value?.ToString()) ? "A name is required." : null });
        grid.Columns.Add(new K.DataGridColumn { Key = "age", Header = "Age", ValueSelector = item => ((Person)item).Age, ValueSetter = (item, value) => ((Person)item).Age = Convert.ToInt32(value), PasteParser = text => int.Parse(text), EditValidator = (_, value) => int.TryParse(value?.ToString(), out var age) && age >= 0 ? null : "Enter a nonnegative age.", Width = 90 });
        grid.DataSource = async (query, token) =>
        {
            await Task.Delay(250, token);
            System.Collections.Generic.IEnumerable<Person> rows = people.Where(person => string.IsNullOrEmpty(query.Search) || person.Name.Contains(query.Search, StringComparison.OrdinalIgnoreCase));
            foreach (var filter in query.Filters) rows = rows.Where(person => (filter.ColumnKey == "name" ? person.Name : filter.ColumnKey == "age" ? person.Age.ToString() : person.Id.ToString()).Contains(filter.Text ?? "", StringComparison.OrdinalIgnoreCase));
            foreach (var sort in query.Sorts.Reverse()) rows = sort.Direction == K.DataGridSortDirection.Ascending ? rows.OrderBy(person => sort.ColumnKey == "age" ? person.Age : person.Id) : rows.OrderByDescending(person => sort.ColumnKey == "age" ? person.Age : person.Id);
            var all = rows.ToArray(); return new(all.Skip(query.PageIndex * query.PageSize).Take(query.PageSize).Cast<object>().ToArray(), all.Length);
        };
        grid.SaveEditAsync = async (context, token) => { await Task.Delay(300, token); context.Column.ValueSetter!(context.Item, context.Value); return null; };
        var output = new K.TextArea { Label = "CSV export", IsReadOnly = true, AutoSize = true, MinRows = 2, MaxRows = 5 };
        var actions = new WrapPanel();
        var allButton = new K.Button { Content = "Select across pages", Margin = new Thickness(0, 0, 6, 0) }; allButton.Click += (_, _) => grid.SelectAllMatchingRows();
        var export = new K.Button { Content = "Export loaded page CSV", Margin = new Thickness(0, 0, 6, 0) }; export.Click += (_, _) => output.Text = grid.ExportCsv();
        K.DataGridViewState? saved = null;
        var save = new K.Button { Content = "Save layout", Margin = new Thickness(0, 0, 6, 0) }; save.Click += (_, _) => saved = grid.SaveViewState();
        var restore = new K.Button { Content = "Restore layout" }; restore.Click += (_, _) => { if (saved is not null) grid.RestoreViewState(saved); };
        actions.Children.Add(allButton); actions.Children.Add(export); actions.Children.Add(save); actions.Children.Add(restore);
        var chooser = new K.Button { Content = "Columns", Margin = new Thickness(6, 0, 0, 0) };
        var chooserPopover = new K.Popover { Content = grid.CreateColumnChooser() }; chooser.Click += (_, _) => chooserPopover.OpenFor(chooser); actions.Children.Add(chooser);
        body.Children.Add(Text("Remote pages retain selection by ID. F2 edits a cell; Enter saves asynchronously. Click cells and use Shift+arrows to extend a cell range; Ctrl+C copies it."));
        body.Children.Add(grid); body.Children.Add(actions); body.Children.Add(output);
    }
    private static void Tree(StackPanel body)
    {
        var tree = new K.Tree();
        var root = new K.TreeNode { Header = "Projects", ShowCheckBox = true, CanRename = true, Key = "projects", RenameValidator = text => string.IsNullOrWhiteSpace(text) ? "Enter a label." : null };
        root.LoadChildrenAsync = async (_, token) => { await Task.Delay(450, token); return new object[] { new K.TreeNode { Header = "Website", Key = "website", CanRename = true }, new K.TreeNode { Header = "Desktop app", Key = "desktop", CanRename = true } }; };
        tree.Items.Add(root); body.Children.Add(Text("Expand to load children. Parent checks propagate; mixed children give an indeterminate state. F2 edits a label, Enter saves, Escape cancels.")); body.Children.Add(tree);
    }
    private static void Charts(StackPanel body)
    {
        var chart = new K.LineChart { Height = 250, PlotPadding = new Thickness(52, 16, 16, 30), ShowAxisLabels = true, EnableZoom = true, EnableBrushSelection = true, TooltipMode = K.ChartTooltipMode.Axis, CategoryLabels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri" }, ValueAxis = new K.ChartAxis { LabelFormatter = value => "$" + value.ToString("0") } };
        chart.Series.Add(new K.ChartSeries { Id = "planned", Label = "Planned", Values = new double[] { 20, 28, 32, 25, 40 } });
        chart.Series.Add(new K.ChartSeries { Id = "actual", Label = "Actual", Values = new double[] { 18, 30, 29, 33, 44 } });
        chart.ReferenceLines.Add(new(30, "Target"));
        var status = Text("Hover values, or focus the chart and use arrows. Enter activates. Wheel zooms; Ctrl+drag pans; Escape resets.");
        chart.HighlightChanged += (_, args) => { if (args.Item is { } item) status.Text = $"{item.Label}: {item.Value}"; };
        chart.ItemActivated += (_, args) => status.Text = "Activated: " + args.Item?.Label;
        var reset = new K.Button { Content = "Reset zoom" }; reset.Click += (_, _) => chart.ResetView();
        body.Children.Add(chart); body.Children.Add(new K.ChartLegend { Chart = chart }); body.Children.Add(reset); body.Children.Add(status);
        body.Children.Add(Text("Data alternative: Planned 20, 28, 32, 25, 40; Actual 18, 30, 29, 33, 44."));
        var composed = new K.ComposedChart { Height = 220, PlotPadding = new Thickness(52, 16, 16, 30), ShowAxisLabels = true, CategoryLabels = chart.CategoryLabels };
        composed.Series.Add(new K.ChartSeries { Id = "orders", Label = "Orders", Kind = K.ChartSeriesKind.Bar, Values = new double[] { 20, 28, 32, 25, 40 } });
        composed.Series.Add(new K.ChartSeries { Id = "target", Label = "Target", Kind = K.ChartSeriesKind.Line, Values = new double[] { 30, 30, 30, 30, 30 } });
        body.Children.Add(Text("Composed chart: bars and a line share the category axis.")); body.Children.Add(composed); body.Children.Add(new K.ChartLegend { Chart = composed });
    }
    private static void Composition(StackPanel body)
    {
        var group = new K.AvatarGroup { MaxVisible = 3, TotalCount = 8 }; foreach (var name in new[] { "Alex", "Morgan", "Sam", "Chris" }) group.Items.Add(new K.Avatar { Content = name[..1] });
        body.Children.Add(group);
        body.Children.Add(new K.BadgeDecorator { ChildContent = new K.Button { Content = "Messages" }, BadgeContent = "4" });
        var buttons = new K.ButtonGroup(); foreach (var text in new[] { "Day", "Week", "Month" }) buttons.Items.Add(new K.Button { Content = text }); body.Children.Add(buttons);
        var steps = new K.Steps(); steps.Items.Add(new K.StepItem { Header = "Details", IsComplete = true }); steps.Items.Add(new K.StepItem { Header = "Attachment", IsOptional = true, IsSkipped = true }); steps.Items.Add(new K.StepItem { Header = "Review" }); body.Children.Add(steps);
        var tooltipButton = new K.Button { Content = "Focus or hover for help" }; new K.Tooltip { Content = "Keyboard users can open this tooltip too." }.AttachTo(tooltipButton); body.Children.Add(tooltipButton);
        var motion = new CheckBox { Content = "Reduce loading animations" }; motion.IsCheckedChanged += (_, _) => KitPreferences.SetReduceMotion(body, motion.IsChecked == true); body.Children.Add(motion); body.Children.Add(new K.Progress { IsIndeterminate = true });
        body.Children.Add(new K.DataPaginator { TotalCount = 47, PageSize = 10 });
        body.Children.Add(new K.PageIndicator { Count = 8, SelectedIndex = 2, Mode = K.PageIndicatorMode.Text });
        body.Children.Add(new K.PageIndicator { Count = 8, SelectedIndex = 2, Mode = K.PageIndicatorMode.Progress });
        body.Children.Add(new K.PickList { ShowFilters = true, SourceItems = new System.Collections.ObjectModel.ObservableCollection<string> { "Design", "Engineering", "Support", "Operations" }, TargetItems = new System.Collections.ObjectModel.ObservableCollection<string> { "Product" }, Height = 320 });
    }
    private sealed class Person(int id, string name, int age)
    {
        public int Id { get; } = id;
        public string Name { get; set; } = name;
        public int Age { get; set; } = age;
    }
}

