using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.ViewModels.Docs;
using K = AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Views.Docs;

public sealed class DataWorkflowExamplesPageView : UserControl
{
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is not DataWorkflowExamplesPageViewModel model) return;
        var body = new StackPanel { Spacing = 14, Margin = new Thickness(16) };
        switch (model.Example)
        {
            case DataWorkflowExamplesExample.Filters: Filters(body); break;
            case DataWorkflowExamplesExample.Hierarchy: Hierarchy(body); break;
            case DataWorkflowExamplesExample.DataView: DataView(body); break;
            case DataWorkflowExamplesExample.Commands: Commands(body); break;
            case DataWorkflowExamplesExample.Editing: Editing(body); break;
        }
        Content = new ScrollViewer { Content = body, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
    }
    private static TextBlock Text(string value) => new() { Text = value, TextWrapping = TextWrapping.Wrap };
    private static Button Action(string label, Action action)
    { var button = new K.Button { Content = label, Margin = new Thickness(0, 0, 6, 0) }; button.Click += (_, _) => action(); return button; }
    private static void Filters(StackPanel body)
    {
        body.Children.Add(Text("Apply multiple typed constraints with AND or OR. The initial filter includes budgets from 100 to 500. Save the layout, change a filter, then restore it."));
        var grid = new K.DataGrid { Height = 330, PageSize = 10 };
        grid.Columns.Add(new() { Key = "name", Header = "Project", ValueSelector = item => ((Project)item).Name });
        var amount = new K.DataGridColumn { Key = "budget", Header = "Budget", Width = 130, ValueSelector = item => ((Project)item).Budget, FilterValueKind = K.FilterValueKind.Number,
            FilterCriteria = new(K.FilterJoin.And, [new(K.FilterOperator.Between, new(K.FilterValueKind.Number, Number: 100), new(K.FilterValueKind.Number, Number: 500))]) };
        var date = new K.DataGridColumn { Key = "due", Header = "Due date", Width = 150, ValueSelector = item => ((Project)item).Due, FilterValueKind = K.FilterValueKind.Date };
        var active = new K.DataGridColumn { Key = "active", Header = "Active", Width = 90, ValueSelector = item => ((Project)item).Active, FilterValueKind = K.FilterValueKind.Boolean };
        grid.Columns.Add(amount); grid.Columns.Add(date); grid.Columns.Add(active);
        grid.ItemsSource = Enumerable.Range(1, 30).Select(index => new Project("Project " + index, index * 45, new DateOnly(2026, 10, 1).AddDays(index), index % 2 == 0)).ToArray();
        var choice = new ComboBox { ItemsSource = new[] { "Budget", "Due date", "Active" }, SelectedIndex = 0 };
        var editor = grid.CreateFilterEditor(amount);
        choice.SelectionChanged += (_, _) => editor.Column = choice.SelectedIndex switch { 1 => date, 2 => active, _ => amount };
        var output = new K.TextArea { Label = "Saved filter state (JSON)", IsReadOnly = true, AutoSize = true, MinRows = 2, MaxRows = 5 };
        string? saved = null;
        var actions = new WrapPanel(); actions.Children.Add(Action("Save layout and filters", () => output.Text = saved = grid.ExportViewStateJson()));
        actions.Children.Add(Action("Restore saved state", () => { if (saved is not null) { grid.ImportViewStateJson(saved); editor.Column = null; editor.Column = choice.SelectedIndex switch { 1 => date, 2 => active, _ => amount }; } }));
        actions.Children.Add(Action("Clear all filters", grid.ClearFilters));
        body.Children.Add(grid); body.Children.Add(choice); body.Children.Add(editor); body.Children.Add(actions); body.Children.Add(output);
    }
    private static void Hierarchy(StackPanel body)
    {
        body.Children.Add(Text("Search keeps ancestor paths. Parent checks include future loaded descendants; excluded branches stay unselected. The field and grid share keys and expansion. Expand Archive to load children."));
        var model = new K.HierarchyModel { SelectionMode = K.HierarchySelectionMode.Subtree };
        var engineering = new K.HierarchyNode("engineering", "Engineering", 800);
        engineering.Children.Add(new("platform", "Platform", 360)); engineering.Children.Add(new("apps", "Applications", 440));
        var design = new K.HierarchyNode("design", "Design", 500);
        design.Children.Add(new("research", "Research", 220)); design.Children.Add(new("visual", "Visual design", 280));
        var fail = new CheckBox { Content = "Fail the next archive load" };
        var archive = new K.HierarchyNode("archive", "Archive", 120) { HasUnloadedChildren = true };
        archive.LoadChildrenAsync = async (_, token) =>
        {
            await Task.Delay(700, token);
            if (fail.IsChecked == true) { fail.IsChecked = false; throw new InvalidOperationException("Example connection failed. Retry the archive load."); }
            return new K.HierarchyNode[] { new("archive-2024", "2024 releases", 60), new("archive-2025", "2025 releases", 60) };
        };
        model.Roots.Add(engineering); model.Roots.Add(design); model.Roots.Add(archive); model.ExpandedKeys.Add(engineering.Key);
        var selector = new K.TreeSelect { Model = model, SelectionMode = K.HierarchySelectionMode.Subtree, Placeholder = "Choose departments" };
        AvaloniaControls.Kit.Validation.Validation.SetRule(selector, "required");
        AvaloniaControls.Kit.Validation.Validation.SetName(selector, "Departments");
        var grid = new K.TreeGrid { Model = model, Height = 360 };
        grid.Columns.Add(new() { Key = "budget", Header = "Budget", Width = 140, FilterValueKind = K.FilterValueKind.Number, ValueSelector = item => ((K.HierarchyNode)item).Data });
        var state = Text("No selected roots."); model.SelectionChanged += (_, _) => state.Text = "Included: " + string.Join(", ", model.SelectedKeys) + " · Excluded: " + string.Join(", ", model.ExcludedKeys);
        body.Children.Add(selector); body.Children.Add(fail); body.Children.Add(grid); body.Children.Add(state);
        body.Children.Add(Action("Validate required department selection", () => AvaloniaControls.Kit.Validation.Validation.Validate(selector)));
        body.Children.Add(Action("Cancel pending child loads", model.CancelLoads));
        body.DetachedFromVisualTree += (_, _) => model.CancelLoads();
    }
    private static void DataView(StackPanel body)
    {
        body.Children.Add(Text("Unknown total count, stable-key selection and manual incremental loading. Try a failed page, Retry, Cancel loading, or switch list/card layouts. Search resets the query."));
        var projects = Enumerable.Range(1, 37).Select(index => new Project("Project " + index, index * 45, new DateOnly(2026, 10, 1).AddDays(index), index % 2 == 0)).ToArray();
        var fail = new CheckBox { Content = "Fail the next request" };
        var model = new K.DataCollectionModel { PageSize = 8, ItemKeySelector = item => ((Project)item).Name, SearchTextSelector = item => ((Project)item).Name };
        model.DataSource = async (query, token) =>
        {
            await Task.Delay(700, token);
            if (fail.IsChecked == true) { fail.IsChecked = false; throw new InvalidOperationException("Example connection failed. Retry this page."); }
            var all = projects.Where(project => string.IsNullOrWhiteSpace(query.Search) || project.Name.Contains(query.Search, StringComparison.OrdinalIgnoreCase)).ToArray();
            return new(all.Skip(query.PageIndex * query.PageSize).Take(query.PageSize).Cast<object>().ToArray(), null, (query.PageIndex + 1) * query.PageSize < all.Length);
        };
        var view = new K.DataView { Model = model, IncrementalLoading = true, IsMultiple = true, Height = 430,
            ItemTemplate = new FuncDataTemplate<Project>((project, _) => new Border { Padding = new Thickness(12), Margin = new Thickness(4), MinWidth = 200, Child = Text(project is null ? "" : $"{project.Name}\nBudget {project.Budget:0} · due {project.Due:yyyy-MM-dd}") }) };
        var tiles = new CheckBox { Content = "Card layout (wrapping, not virtualized)" }; tiles.IsCheckedChanged += (_, _) => view.Layout = tiles.IsChecked == true ? K.DataViewLayout.Tiles : K.DataViewLayout.List;
        var paging = new CheckBox { Content = "Page at a time" }; paging.IsCheckedChanged += async (_, _) => { view.IncrementalLoading = paging.IsChecked != true; await model.ReloadAsync(); };
        var selection = Text("No selected projects."); model.Changed += (_, _) => selection.Text = "Selected keys: " + string.Join(", ", model.SelectedKeys);
        body.Children.Add(fail); body.Children.Add(tiles); body.Children.Add(paging); body.Children.Add(view); body.Children.Add(selection);
        body.AttachedToVisualTree += async (_, _) => await model.ReloadAsync(); body.DetachedFromVisualTree += (_, _) => model.CancelLoad();
    }
    private static void Commands(StackPanel body)
    {
        body.Children.Add(Text("Open the palette, search by label or keywords, use arrows and Enter, or double-click. Try cafe for Café. Escape cancels and closes the dialog. The host chooses the opening shortcut."));
        var output = Text("No action executed."); var allow = new CheckBox { Content = "Allow exporting", IsChecked = true };
        var palette = new K.CommandPalette { Width = 440 };
        palette.Commands.Add(new("projects", "Open projects", Group: "Navigate", Keywords: "workspace work", ExecuteAsync: (_, _) => { output.Text = "Projects navigation requested."; return Task.CompletedTask; }));
        palette.Commands.Add(new("cafe", "Café preferences", Group: "Navigate", Keywords: "settings coffee", ExecuteAsync: (_, _) => { output.Text = "Café preferences requested."; return Task.CompletedTask; }));
        palette.Commands.Add(new("export", "Export project records", Group: "Actions", Keywords: "download csv", CanExecute: () => allow.IsChecked == true, ExecuteAsync: async (_, token) => { await Task.Delay(900, token); output.Text = "Example export completed."; }));
        palette.Commands.Add(new("fail", "Simulate failed action", Group: "Actions", ExecuteAsync: (_, _) => throw new InvalidOperationException("Example action failed; choose another action or retry.")));
        var dialog = palette.CreateDialog("Quick commands"); allow.IsCheckedChanged += (_, _) => palette.RefreshResults();
        body.Children.Add(allow); body.Children.Add(Action("Open command palette", () => dialog.IsOpen = true)); body.Children.Add(output); body.Children.Add(dialog);
    }
    private static void Editing(StackPanel body)
    {
        body.Children.Add(Text("Whole-record drafts are isolated from accepted values. Blank names fail validation; simulated save failures retain your draft. Cancel restores accepted values."));
        var fail = new CheckBox { Content = "Fail the next save" }; var output = Text("Accepted: Morgan · 32");
        var session = new K.EditSession<Person>(new("Morgan", 32), person => new(person.Name, person.Age));
        session.ValidateAsync = (draft, _) => Task.FromResult<string?>(string.IsNullOrWhiteSpace(draft.Name) ? "A name is required." : draft.Age is < 0 or > 130 ? "Age must be between 0 and 130." : null);
        session.SaveDraftAsync = async (_, token) => { await Task.Delay(700, token); if (fail.IsChecked == true) { fail.IsChecked = false; return "Example save failed. Your draft is retained."; } return null; };
        session.Accepted += (_, _) => output.Text = $"Accepted: {session.Value.Name} · {session.Value.Age}";
        var editor = new K.RecordEditor { Session = session, EditorTemplate = new FuncDataTemplate<Person>((draft, _) =>
        {
            if (draft is null) return null;
            var fields = new StackPanel { Spacing = 8 };
            var name = new K.TextField { Label = "Name", Text = draft.Name }; name.PropertyChanged += (_, change) => { if (change.Property == K.TextField.TextProperty) { draft.Name = name.Text ?? ""; session.MarkChanged(); } };
            var age = new K.NumericField { Label = "Age", Value = draft.Age, Minimum = 0, Maximum = 130 }; age.PropertyChanged += (_, change) => { if (change.Property == K.NumericField.ValueProperty) { draft.Age = (int)age.Value; session.MarkChanged(); } };
            fields.Children.Add(name); fields.Children.Add(age); return fields;
        }) };
        body.Children.Add(fail); body.Children.Add(editor); body.Children.Add(output);
        body.Children.Add(Text("Whole-row grid editing uses one SaveRowAsync callback. Click a row, then Edit selected row. Invalid age text cannot be saved."));
        var people = new[] { new Person("Alex", 28), new Person("Sam", 41), new Person("Taylor", 36) };
        var grid = new K.DataGrid { ItemsSource = people, CanUserEdit = true, Height = 210 };
        grid.Columns.Add(new() { Key = "name", Header = "Name", ValueSelector = item => ((Person)item).Name, ValueSetter = (item, value) => ((Person)item).Name = value?.ToString() ?? "", EditValidator = (_, value) => string.IsNullOrWhiteSpace(value?.ToString()) ? "A name is required." : null });
        grid.Columns.Add(new() { Key = "age", Header = "Age", ValueSelector = item => ((Person)item).Age, ValueSetter = (item, value) => ((Person)item).Age = Convert.ToInt32(value), Width = 120, EditValidator = (_, value) => Convert.ToInt32(value) is < 0 or > 130 ? "Age must be between 0 and 130." : null });
        grid.SaveRowAsync = async (draft, token) =>
        {
            await Task.Delay(700, token);
            if (fail.IsChecked == true) { fail.IsChecked = false; return "Example whole-row save failed."; }
            token.ThrowIfCancellationRequested(); foreach (var pair in draft.Values) pair.Key.ValueSetter!(draft.Item, pair.Value); return null;
        };
        var host = new ContentControl();
        body.Children.Add(grid); body.Children.Add(Action("Edit selected row", () => { if (grid.SelectedItem is { } selected) { (host.Content as K.RecordEditor)?.Session?.Cancel(); host.Content = grid.CreateRowEditor(selected); } })); body.Children.Add(host);
        body.DetachedFromVisualTree += (_, _) => { session.Cancel(); (host.Content as K.RecordEditor)?.Session?.Cancel(); };
    }
    private sealed record Project(string Name, double Budget, DateOnly Due, bool Active);
    private sealed class Person(string name, int age) { public string Name { get; set; } = name; public int Age { get; set; } = age; }
}
