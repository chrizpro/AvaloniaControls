// Code for the examples whose documentation page has no sample beside them. Each is the setup an example
// builds in code, trimmed to the part worth copying. build-example-code.mjs prefers a sample written in
// the docs and falls back to these.
export default {
  'validation-modes': `<kit:Form kit:Validation.Mode="Eager">
  <StackPanel Spacing="12">
    <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
    <!-- One control can override the form's mode. -->
    <kit:TextField Label="Username" kit:Validation.Mode="Aggressive" kit:Validation.Rule="required|min:3" />
    <kit:TextField IsPassword="True" Label="Password" kit:Validation.Mode="Lazy" kit:Validation.Rule="required|min:12" />
  </StackPanel>
</kit:Form>`,

  'grid-filters': `var amount = new DataGridColumn
{
    Key = "budget", Header = "Budget", FilterValueKind = FilterValueKind.Number,
    FilterCriteria = new(FilterJoin.And,
    [
        new(FilterOperator.Between,
            new(FilterValueKind.Number, Number: 100),
            new(FilterValueKind.Number, Number: 500)),
    ]),
};
grid.Columns.Add(amount);

var editor = grid.CreateFilterEditor(amount);   // a ColumnFilterEditor for this column
string saved = grid.ExportViewStateJson();       // keep the filters and layout
grid.ImportViewStateJson(saved);                 // and bring them back
grid.ClearFilters();`,

  'hierarchy-examples': `var model = new HierarchyModel { SelectionMode = HierarchySelectionMode.Subtree };
var engineering = new HierarchyNode("engineering", "Engineering", 800);
engineering.Children.Add(new("platform", "Platform", 360));
model.Roots.Add(engineering);

// Children that load when the branch is first opened.
var archive = new HierarchyNode("archive", "Archive", 120) { HasUnloadedChildren = true };
archive.LoadChildrenAsync = async (node, token) => await LoadArchiveAsync(token);
model.Roots.Add(archive);

// One model, shown as a field and as a grid.
var field = new TreeSelect { Model = model, Placeholder = "Choose departments" };
var grid = new TreeGrid { Model = model };`,

  'data-view-examples': `var model = new DataCollectionModel
{
    PageSize = 8,
    ItemKeySelector = item => ((Project)item).Name,
    SearchTextSelector = item => ((Project)item).Name,
};
model.DataSource = async (query, token) =>
{
    var page = await api.GetProjectsAsync(query.Search, query.PageIndex, query.PageSize, token);
    return new(page.Items, null, page.HasMore);   // total unknown, more pages available
};

var view = new DataView
{
    Model = model,
    IncrementalLoading = true,
    IsMultiple = true,
    Layout = DataViewLayout.Tiles,
};
await model.ReloadAsync();`,

  'command-palette-examples': `var palette = new CommandPalette();
palette.Commands.Add(new("projects", "Open projects",
    Group: "Navigate", Keywords: "workspace work",
    ExecuteAsync: (_, _) => OpenProjectsAsync()));
palette.Commands.Add(new("export", "Export project records",
    Group: "Actions", Keywords: "download csv",
    CanExecute: () => canExport,
    ExecuteAsync: (_, token) => ExportAsync(token)));

var dialog = palette.CreateDialog("Quick commands");
dialog.IsOpen = true;   // bind this to the shortcut you choose`,

  'record-editing': `var session = new EditSession<Person>(person, draft => new(draft.Name, draft.Age));
session.ValidateAsync = (draft, _) => Task.FromResult<string?>(
    string.IsNullOrWhiteSpace(draft.Name) ? "A name is required." : null);
session.SaveDraftAsync = async (draft, token) =>
{
    await api.SaveAsync(draft, token);
    return null;   // return a message to keep the draft and show it
};

var editor = new RecordEditor
{
    Session = session,
    EditorTemplate = new FuncDataTemplate<Person>((draft, _) => BuildFields(draft, session)),
};`,

  'input-depth': `var date = new DateTimeField
{
    Label = "Appointment date", UseCalendar = true, UseTextEntry = true,
    RequireConfirmation = true, DisablePast = true, IsClearable = true,
};
date.Shortcuts.Add(new("Tomorrow", () => DateTimeOffset.Now.AddDays(1), false));
date.Accepted += (_, args) => Save(args.Value);

var time = new TimeField
{
    Label = "Appointment time", Is24Hour = true, UseDigitalList = true,
    MinTime = TimeSpan.FromHours(9), MaxTime = TimeSpan.FromHours(17),
};
time.ExcludedTimes.Add(TimeSpan.FromHours(12));`,

  'range-examples': `var range = new Slider { IsRange = true, Value = 25, UpperValue = 75, MinimumDistance = 10 };
range.RangeCommitted += (_, args) => Save(args.Value.Start, args.Value.End);

var dates = new DateRangeField();
var times = new TimeRangeField { MinimumDuration = TimeSpan.FromMinutes(30) };   // may cross midnight
var stamps = new DateTimeRangeField { MinimumDuration = TimeSpan.FromHours(1) };`,

  'autocomplete-examples': `var people = new Autocomplete
{
    IsMultiple = true, Placeholder = "Search people", MaximumSelections = 3,
    ItemKeySelector = item => ((Person)item).Id,
    ItemLabelSelector = item => ((Person)item).Name,
};
people.LoadItemsAsync = async (query, token) => await api.FindPeopleAsync(query, token);
people.SelectionCommitted += (_, _) => Save(people.SelectedItems);

var tags = new TagsInput { Placeholder = "Type a tag", MaximumSelections = 5 };`,

  'remote-grid': `var grid = new DataGrid { PageSize = 10, SelectionMode = DataGridSelectionMode.Multiple, RowKeySelector = item => ((Person)item).Id };
grid.DataSource = async (query, token) =>
{
    var page = await api.GetPeopleAsync(query.Search, query.Filters, query.Sorts, query.PageIndex, query.PageSize, token);
    return new(page.Items, page.TotalCount);
};
grid.SaveEditAsync = async (context, token) =>
{
    await api.SaveAsync(context.Item, context.Value, token);
    return null;   // a message here keeps the editor open
};
grid.SelectAllMatchingRows();
string csv = grid.ExportCsv();`,

  'tree-examples': `var tree = new Tree();
var root = new TreeNode { Header = "Projects", Key = "projects", ShowCheckBox = true, CanRename = true };
root.LoadChildrenAsync = async (node, token) => new object[]
{
    new TreeNode { Header = "Website", Key = "website", CanRename = true },
    new TreeNode { Header = "Desktop app", Key = "desktop", CanRename = true },
};
tree.Items.Add(root);`,

  'chart-interaction': `var chart = new LineChart
{
    ShowAxisLabels = true, EnableZoom = true, EnableBrushSelection = true,
    TooltipMode = ChartTooltipMode.Axis,
    CategoryLabels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri" },
};
chart.Series.Add(new ChartSeries { Id = "planned", Label = "Planned", Values = new double[] { 20, 28, 32, 25, 40 } });
chart.ReferenceLines.Add(new(30, "Target"));
chart.ItemActivated += (_, args) => Open(args.Item);

var composed = new ComposedChart();   // bars and a line on one axis
composed.Series.Add(new ChartSeries { Id = "orders", Kind = ChartSeriesKind.Bar, Values = new double[] { 20, 28, 32 } });
composed.Series.Add(new ChartSeries { Id = "target", Kind = ChartSeriesKind.Line, Values = new double[] { 30, 30, 30 } });`,

  'composition-examples': `var avatars = new AvatarGroup { MaxVisible = 3, TotalCount = 8 };
avatars.Items.Add(new Avatar { Initials = "AM" });

var badge = new BadgeDecorator { ChildContent = new Button { Content = "Messages" }, BadgeContent = "4" };

var buttons = new ButtonGroup();
foreach (var text in new[] { "Day", "Week", "Month" }) buttons.Items.Add(new Button { Content = text });

var paginator = new DataPaginator { TotalCount = 47, PageSize = 10 };
var indicator = new PageIndicator { Count = 8, SelectedIndex = 2, Mode = PageIndicatorMode.Text };`,

  'progress-options': `<kit:Progress Label="Upload" Value="65" ShowValue="True"
              ValueFormat="{}{0:0.0}% complete" TrackBrush="LightSlateGray" />
<kit:Progress Variant="Circular" Value="62" ShowValue="True" />
<kit:Progress Variant="Gauge" Value="80" ShowValue="True" />
<kit:Progress IsIndeterminate="True" />`,

  'data-grid-depth': `<kit:DataGrid ItemsSource="{Binding Orders}" IsStriped="True" GridLines="All"
              SelectionMode="Multiple" PageSize="20" ShowGroupFooters="True"
              CanUserEdit="True" CommitEditOnLostFocus="True">
  <kit:DataGridColumn Key="id" Header="Order" FrozenPosition="Left" />
  <kit:DataGridColumn Key="status" Header="Status" FrozenPosition="Right" />
</kit:DataGrid>`,
}
