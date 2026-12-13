using System.Reflection;
using System.Text.Json;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

public sealed partial class InspectorWindow
{
    private IEnumerable<Assembly> InventoryAssemblies() =>
        _options.ComponentAssemblies.Prepend(_target.GetType().Assembly).Where(assembly => !assembly.IsDynamic).Distinct();

    private string[]? _inventory;

    private void ShowAbsentComponents()
    {
        // Windows the app opened from this one (dialogs, tool windows) count as in view while they are open.
        var realized = OpenAppWindows(_target).SelectMany(window => window.GetVisualDescendants().OfType<Control>().Prepend(window))
            .Select(control => control.GetType().FullName ?? control.GetType().Name).ToHashSet(StringComparer.Ordinal);
        var filter = _search.Text?.Trim() ?? "";
        var names = Inventory().Where(name => !realized.Contains(name) && name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToArray();
        // Called on every refresh tick while the filter is shown; keep the list (and its selection) when nothing changed.
        if (_absentComponents.ItemsSource is string[] current && current.SequenceEqual(names)) return;
        _absentComponents.ItemsSource = names;
    }

    /// <summary>Component types in the inventory assemblies, read once: assemblies do not change while the app runs.</summary>
    private string[] Inventory() => _inventory ??= InventoryAssemblies().SelectMany(ExportedTypes)
        .Where(type => typeof(Control).IsAssignableFrom(type) && !type.IsAbstract && !type.ContainsGenericParameters)
        .Select(type => type.FullName ?? type.Name)
        .Distinct(StringComparer.Ordinal).OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();

    private static IEnumerable<Window> OpenAppWindows(Window window) =>
        window.OwnedWindows.Where(owned => owned is not InspectorWindow).SelectMany(OpenAppWindows).Prepend(window);

    private static IEnumerable<Type> ExportedTypes(Assembly assembly)
    {
        try { return assembly.GetExportedTypes(); }
        catch (ReflectionTypeLoadException error) { return error.Types.OfType<Type>().Where(type => type.IsVisible); }
    }

    private void OpenNetworkEditor()
    {
        if (_networkWindow != null) { _networkWindow.Activate(); return; }
        if (_options.HttpMocks is not { } mocks) return;

        var requests = new List<InspectorActivity>();
        var search = new TextBox { Watermark = "Filter by endpoint or method" };
        var list = new ListBox { ItemTemplate = RowTemplate<InspectorActivity>(RequestRow) };
        AutomationProperties.SetName(list, "HTTP requests");

        void RefreshRequests()
        {
            var query = search.Text?.Trim() ?? "";
            list.ItemsSource = requests.Where(item =>
                item.Source.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                item.Operation.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
        }

        void AddRequest(InspectorActivity activity)
        {
            if (activity.RequestId is not { } id) return;
            var index = requests.FindIndex(item => item.RequestId == id);
            if (index >= 0) requests[index] = activity;
            else requests.Insert(0, activity);
            if (requests.Count > 100) requests.RemoveAt(requests.Count - 1);
        }

        foreach (var entry in _journal.Entries) AddRequest(entry);
        RefreshRequests();
        search.TextChanged += (_, _) => RefreshRequests();

        void Receive(InspectorActivity activity)
        {
            if (activity.RequestId == null) return;
            AddRequest(activity);
            RefreshRequests();
        }

        var requestPane = new Grid
        {
            Margin = new Thickness(16, 8, 16, 14),
            RowDefinitions = new RowDefinitions("Auto,Auto,*"), RowSpacing = 6
        };
        requestPane.Children.Add(search);
        var columns = RequestColumns("Method", "Endpoint", "Status", "Outcome", "Duration");
        columns.Margin = new Thickness(10, 5);
        Place(requestPane, Surface(columns, "inspector-table-header"), row: 1);
        Place(requestPane, WithEmptyState(list, "No matching requests. Use an HttpClient configured for the Inspector."), row: 2);

        var tabs = new TabControl
        {
            SelectedIndex = 0,
            Classes = { "inspector-tabs" },
            ItemsSource = new[]
            {
                new TabItem { Header = "Requests", Content = requestPane },
                new TabItem { Header = "Mocks", Content = BuildMockEditor(mocks) }
            }
        };
        _networkWindow = ShowToolWindow("Network", tabs, () =>
        {
            _journal.Recorded -= Receive;
            _networkWindow = null;
        }, width: 900);
        _journal.Recorded += Receive;
    }

    private static Grid RequestColumns(params string[] cells)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("72,*,58,86,80"), ColumnSpacing = 8 };
        for (var column = 0; column < cells.Length; column++)
            Place(row, RowText(cells[column], column == 1 ? "inspector-field" : "inspector-value"), column: column);
        return row;
    }

    private static Grid RequestRow(InspectorActivity entry)
    {
        var row = RequestColumns(entry.Operation, entry.Source, entry.StatusCode?.ToString() ?? "-",
            entry.Outcome, entry.DurationMs is { } ms ? $"{ms:0.0} ms" : "-");
        ToolTip.SetTip(row, $"{entry.Operation} {entry.Source} | {entry.Summary}");
        return row;
    }

    private static Grid BuildMockEditor(InspectorHttpMocks mocks)
    {
        var help = new TextBlock
        {
            Text = """Paste an array of rules with method, url, status and a JSON body. Only HttpClients using this fixture store match rules.""",
            TextWrapping = TextWrapping.Wrap
        };
        var editor = new TextBox
        {
            Text = mocks.RulesJson == "[]" ? "" : mocks.RulesJson,
            Watermark = """[{"method":"GET","url":"https://example.test/items","status":200,"body":{"items":[]}}]""",
            AcceptsReturn = true,
            FontFamily = ValueFont,
            TextWrapping = TextWrapping.Wrap
        };
        AutomationProperties.SetName(editor, "HTTP mock rules JSON");
        var state = new TextBlock { TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };

        void Apply(string json)
        {
            try
            {
                var count = mocks.SetRules(json);
                state.Text = count == 0 ? "No mock rules are active." : $"{count} mock rule(s) active. Reproduce the request to see it in the timeline.";
            }
            catch (Exception error) when (error is JsonException or ArgumentException or FormatException)
            {
                state.Text = error is JsonException jsonError
                    ? $"Invalid JSON near line {jsonError.LineNumber.GetValueOrDefault() + 1}. Active rules are unchanged."
                    : error.Message;
            }
        }

        var apply = Action("Apply rules", () => Apply(string.IsNullOrWhiteSpace(editor.Text) ? "[]" : editor.Text));
        apply.Classes.Add("accent");
        var clear = Action("Remove mocks", () => { Apply("[]"); editor.Text = ""; });
        var pane = new Grid { Margin = new Thickness(16), RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto"), RowSpacing = 10 };
        pane.Children.Add(help);
        Place(pane, editor, row: 1);
        Place(pane, Actions(apply, clear), row: 2);
        Place(pane, state, row: 3);
        return pane;
    }

    private static readonly HashSet<string> CommonAssetExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".axaml", ".bmp", ".css", ".csv", ".gif", ".ico", ".jpeg", ".jpg", ".js", ".json",
        ".md", ".mp3", ".mp4", ".otf", ".pdf", ".png", ".svg", ".ttf", ".txt",
        ".wav", ".webm", ".webp", ".woff", ".woff2", ".xaml", ".xml"
    };

    private void OpenAssets()
    {
        if (_assetsWindow != null) { _assetsWindow.Activate(); return; }
        var all = InventoryAssemblies().SelectMany(AssemblyAssets).Distinct()
            .OrderBy(uri => uri.AbsoluteUri, StringComparer.OrdinalIgnoreCase)
            .Select(uri => (Uri: uri.AbsoluteUri, Extension: Path.GetExtension(uri.AbsolutePath).ToLowerInvariant())).ToArray();
        var extensions = new[] { "All file types" }.Concat(all.Select(asset => asset.Extension)
            .Where(CommonAssetExtensions.Contains).Distinct().OrderBy(extension => extension)).Append("Other").ToArray();
        var type = new ComboBox { ItemsSource = extensions, SelectedIndex = 0, MinWidth = 140 };
        AutomationProperties.SetName(type, "Asset file extension");
        var search = new TextBox { Watermark = "Filter packaged assets" };
        var selected = new TextBox { IsReadOnly = true, Watermark = "Select an asset to copy its URI" };
        var list = new ListBox { ItemTemplate = RowTemplate<string>(uri => RowText(uri, "inspector-field")) };
        list.SelectionChanged += (_, _) => selected.Text = list.SelectedItem as string;

        void RefreshAssets()
        {
            var choice = type.SelectedItem as string;
            var query = search.Text?.Trim() ?? "";
            list.ItemsSource = all.Where(asset => choice switch
                {
                    "Other" => !CommonAssetExtensions.Contains(asset.Extension),
                    null or "All file types" => true,
                    _ => asset.Extension == choice
                })
                .Where(asset => asset.Uri.Contains(query, StringComparison.OrdinalIgnoreCase)).Select(asset => asset.Uri).ToArray();
        }

        search.TextChanged += (_, _) => RefreshAssets();
        type.SelectionChanged += (_, _) => RefreshAssets();
        RefreshAssets();
        var filters = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
        filters.Children.Add(search);
        Place(filters, type, column: 1);
        var pane = new Grid { Margin = new Thickness(16), RowDefinitions = new RowDefinitions("Auto,Auto,*,Auto"), RowSpacing = 8 };
        pane.Children.Add(new TextBlock { Text = "Packaged Avalonia resources in the app and configured assemblies.", TextWrapping = TextWrapping.Wrap });
        Place(pane, filters, row: 1);
        Place(pane, WithEmptyState(list, "No matching assets."), row: 2);
        Place(pane, selected, row: 3);
        _assetsWindow = ShowToolWindow("Packaged assets", pane, () => _assetsWindow = null);
    }

    private static IEnumerable<Uri> AssemblyAssets(Assembly assembly)
    {
        var name = assembly.GetName().Name;
        return Uri.TryCreate($"avares://{name}/", UriKind.Absolute, out var root) ? AssetLoader.GetAssets(root, null) : [];
    }

    private Window ShowToolWindow(string title, Control content, Action closed, double width = 680)
    {
        var window = new Window
        {
            Title = title, Width = width, Height = 440, MinWidth = 460, MinHeight = 320,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = content
        };
        window.Bind(RequestedThemeVariantProperty, new Binding(nameof(ActualThemeVariant)) { Source = this });
        ApplyInspectorStyles(window);
        window.Closed += (_, _) => closed();
        window.Show(this);
        return window;
    }
}
