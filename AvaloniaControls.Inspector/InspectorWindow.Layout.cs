using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Themes.Fluent;

namespace AvaloniaControls.Inspector;

public sealed partial class InspectorWindow
{
    private static readonly FontFamily ValueFont = new("Cascadia Mono,Consolas,monospace");
    private static readonly FuncValueConverter<int, bool> IsEmpty = new(count => count == 0);

    private (Grid LiveDetails, ListBox Events) BuildWorkbench()
    {
        Bind(RequestedThemeVariantProperty, new Binding(nameof(ActualThemeVariant)) { Source = _target });
        ApplyInspectorStyles(this);

        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("300,6,*") };
        body.ColumnDefinitions[0].MinWidth = 216;
        _treeColumn = body.ColumnDefinitions[0];
        body.ColumnDefinitions[2].MinWidth = 460;
        body.Children.Add(Surface(BuildTree(), "inspector-sidebar"));
        Place(body, Splitter(GridResizeDirection.Columns), column: 1);

        var live = BuildLiveDetails();
        var details = new Grid { Children = { live } };
        Place(body, Surface(details, "inspector-panel"), column: 2);

        var events = new ListBox
        {
            ItemsSource = _visibleChanges,
            ItemTemplate = RowTemplate<InspectionChange>(EventRow)
        };
        AutomationProperties.SetName(events, "Event timeline");
        var timeline = BuildTimeline(events);
        details.Children.Add(BuildSnapshot(events, live));

        var layout = new Grid { RowDefinitions = new RowDefinitions("Auto,3.6*,6,*,Auto") };
        layout.RowDefinitions[1].MinHeight = 400;
        layout.RowDefinitions[3].MinHeight = 78;
        layout.Children.Add(BuildToolbar());
        Place(layout, body, row: 1);
        Place(layout, Splitter(GridResizeDirection.Rows), row: 2);
        Place(layout, timeline, row: 3);
        StyleText(_status, "inspector-muted");
        StyleText(_focus, "inspector-muted");
        BindTextToolTip(_status);
        AutomationProperties.SetName(_focus, "Focused control in the app");
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 16, Margin = new Thickness(18, 6) };
        footer.Children.Add(_status);
        Place(footer, _focus, column: 1);
        Place(layout, Surface(footer, "inspector-footer"), row: 4);
        Content = Surface(layout, "inspector-canvas");
        return (live, events);
    }

    private static void ApplyInspectorStyles(Window window)
    {
        window.Styles.Add(new FluentTheme());
        window.Styles.Add(new StyleInclude((Uri?)null)
        {
            Source = new Uri("avares://AvaloniaControls.Inspector/InspectorTheme.axaml")
        });
    }

    private Border BuildToolbar()
    {
        var title = new TextBlock { Text = Title, FontSize = 21, FontWeight = FontWeight.SemiBold };
        var target = StyleText(new TextBlock(), "inspector-muted");
        target.Bind(TextBlock.TextProperty, new Binding(nameof(Title))
        {
            Source = _target,
            TargetNullValue = _target.GetType().Name,
            Converter = new FuncValueConverter<string, string>(name =>
                string.IsNullOrWhiteSpace(name) ? _target.GetType().Name : name)
        });
        BindTextToolTip(target);
        var identity = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { title, target } };

        _pick.Classes.Add("inspector-picker");
        var refresh = Action("Refresh tree", RefreshTree);
        ToolTip.SetTip(refresh, "The tree also updates on its own when controls change (F5)");
        _showLayout.Classes.Add("inspector-action");
        refresh.Classes.Add("inspector-action");
        _undo.Classes.Add("inspector-action");
        ToolTip.SetTip(_pick, "Select a control directly in the target window (Ctrl+Shift+C)");
        ToolTip.SetTip(_undo, "Restore the previous value (Ctrl+Z)");
        var bar = new Grid { Margin = new Thickness(18, 10), ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 16 };
        bar.Children.Add(identity);
        var actions = Actions(_pick, _showLayout, refresh, _undo);
        if (_options.HttpMocks != null) actions.Children.Add(Action("Network", OpenNetworkEditor));
        actions.Children.Add(Action("Assets", OpenAssets));
        actions.Children.Add(Action("Diagnostics", OpenDiagnostics));
        Place(bar, actions, column: 1);
        return Surface(bar, "inspector-toolbar");
    }

    private Grid BuildTree()
    {
        var panel = new Grid
        {
            Margin = new Thickness(12, 12, 12, 8),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,*"),
            RowSpacing = 8
        };
        var heading = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
        heading.Children.Add(SectionTitle("Control tree"));
        Place(heading, _treeMode, column: 1);
        panel.Children.Add(heading);
        AutomationProperties.SetName(_treeMode, "Tree type");
        AutomationProperties.SetName(_search, "Find a control or name");
        AutomationProperties.SetName(_presence, "Component presence");
        ToolTip.SetTip(_presence, "Active controls are attached and effectively visible. Not in view lists types absent from the realized visual tree.");
        _presence.HorizontalAlignment = HorizontalAlignment.Stretch;
        Place(panel, _presence, row: 1);
        Place(panel, _search, row: 2);
        Place(panel, _tree, row: 3);
        var inventory = WithEmptyState(_absentComponents, "No matching component types.");
        inventory.Bind(IsVisibleProperty, new Binding(nameof(IsVisible)) { Source = _absentComponents });
        inventory.Children[0].SetValue(AutomationProperties.NameProperty, "Component types not in view");
        _absentComponents.ItemTemplate = RowTemplate<string>(name => RowText(name, "inspector-field"));
        Place(panel, inventory, row: 3);

        _tree.ItemTemplate = new FuncTreeDataTemplate<ControlNode>((node, _) =>
            RowText(node?.Label, "inspector-tree-label"), node => node.Children);
        _tree.ContextMenu = new ContextMenu
        {
            ItemsSource = new object[]
            {
                SourceMenuItem("Go to control class", SourceTarget.ControlClass),
                SourceMenuItem("Go to XAML declaration", SourceTarget.XamlDeclaration),
                SourceMenuItem("Go to DataContext class", SourceTarget.DataContextClass)
            }.Concat(TreeCopyItems()).ToArray()
        };
        _tree.AddHandler(InputElement.PointerPressedEvent, OnTreePointerPressed, RoutingStrategies.Tunnel, true);
        return panel;
    }

    private Grid BuildLiveDetails()
    {
        var panel = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto") };
        var heading = new StackPanel { Margin = new Thickness(16, 10, 16, 4), Spacing = 4 };
        StyleText(_selection, "inspector-title");
        StyleText(_metadata, "inspector-muted");
        BindTextToolTip(_selection);
        BindTextToolTip(_metadata);
        heading.Children.Add(_selection);
        heading.Children.Add(_metadata);
        AutomationProperties.SetName(_detailFilter, "Filter properties or state");
        heading.Children.Add(_detailFilter);
        panel.Children.Add(heading);

        _properties.ItemTemplate = RowTemplate<InspectedProperty>(item =>
            ValueRow(item.Name, InspectionSession.Format(item.Value), item.Details));
        _state.ItemTemplate = RowTemplate<StateValue>(item => ValueRow(item.Name, item.Value, item.Details));
        _watches.ItemsSource = _session.Watches;
        _watches.ItemTemplate = RowTemplate<InspectionWatch>(item =>
        {
            var value = RowText(null, "inspector-value");
            value.Bind(TextBlock.TextProperty, new Binding(nameof(InspectionWatch.Display))
            {
                Source = item,
                Converter = new FuncValueConverter<string, string>(_ => item.PreviousValue is { } previous
                    ? $"{previous} → {item.Value}" : item.Value)
            });
            BindTextToolTip(value);
            return ValueRow($"{item.Source}.{item.Property}", value);
        });

        var watchPanel = new DockPanel { Children = { _unpin, ValueTable(_watches, "Watch", "Select a value and click Pin to watch it here.") } };
        DockPanel.SetDock(_unpin, Dock.Bottom);
        _unpin.Margin = new Thickness(0, 8, 0, 0);
        _unpin.HorizontalAlignment = HorizontalAlignment.Left;
        _properties.ContextMenu = PropertyMenu();
        _state.ContextMenu = StateMenu();
        ConfigureTabs(_tabs,
            ValueTable(_properties, "Property", "No matching properties."),
            BuildStatePanel(ValueTable(_state, "Member", "No matching DataContext values.")),
            watchPanel, new TabItem { Header = "Handlers & commands", Content = BuildWiring() },
            new TabItem { Header = "Styles", Content = BuildStyles() });
        Place(panel, _tabs, row: 1);

        StyleText(_propertyDetails, "inspector-muted");
        BindTextToolTip(_propertyDetails);
        _valueSources.MaxHeight = 52;
        _valueSources.Classes.Add("inspector-list");
        _valueSources.ItemTemplate = RowTemplate<PropertySource>(item =>
            ValueRow(item.Wins ? "Effective" : item.Active ? "Overridden" : "Inactive",
                $"{item.Source} · {item.Priority} = {item.Value}"));
        _sources.Classes.Add("inspector-sources");
        _sources.Content = _valueSources;
        _sources.HorizontalAlignment = HorizontalAlignment.Stretch;
        _apply.Classes.Add("accent");
        AutomationProperties.SetName(_value, "New value");
        var editor = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto"), ColumnSpacing = 8 };
        editor.Children.Add(_value);
        Place(editor, _apply, column: 1);
        Place(editor, _pin, column: 2);
        Place(editor, _openState, column: 3);
        var fields = new StackPanel { Margin = new Thickness(16, 8), Spacing = 6, Children = { _propertyDetails, _sources, editor } };
        var tray = Surface(fields, "inspector-editor");
        _tabs.SelectionChanged += (_, e) =>
        {
            if (!ReferenceEquals(e.Source, _tabs)) return;
            tray.IsVisible = _detailFilter.IsVisible = _tabs.SelectedIndex < 2;
        };
        Place(panel, tray, row: 2);
        return panel;
    }

    private Border BuildTimeline(ListBox events)
    {
        var pause = new ToggleButton { Content = "Pause recording", Classes = { "inspector-action" } };
        var clear = Action("Clear", _session.ClearTimeline);
        clear.Classes.Add("inspector-action");
        var recording = StyleText(new TextBlock { Text = "Recording" }, "inspector-recording");
        pause.IsCheckedChanged += (_, _) =>
        {
            _session.IsRecording = pause.IsChecked != true;
            recording.Text = _session.IsRecording ? "Recording" : "Paused";
            recording.Classes.Set("paused", !_session.IsRecording);
        };
        var heading = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
        heading.Children.Add(Actions(SectionTitle("Event timeline"), recording));
        Place(heading, Actions(_timelineKind, _timelineSearch, pause, clear), column: 1);

        var timeline = new Grid
        {
            Margin = new Thickness(16, 8),
            RowDefinitions = new RowDefinitions("Auto,*"),
            RowSpacing = 6
        };
        timeline.Children.Add(heading);
        Place(timeline, WithEmptyState(events, "Interact with the target window to record events here."), row: 1);
        return Surface(timeline, "inspector-panel");
    }

    private Grid BuildSnapshot(ListBox events, Grid live)
    {
        var title = new TextBlock { FontSize = 20, FontWeight = FontWeight.SemiBold };
        var description = StyleText(new TextBlock { TextWrapping = TextWrapping.Wrap, MaxLines = 4 }, "inspector-muted");
        BindTextToolTip(description);
        var properties = SnapshotList();
        var state = SnapshotList();
        var watches = SnapshotList();
        var tabs = new TabControl();
        ConfigureTabs(tabs,
            ValueTable(properties, "Property", "No properties were captured."),
            ValueTable(state, "Member", "No DataContext values were captured."),
            ValueTable(watches, "Watch", "No pinned values were captured."));

        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
        header.Children.Add(title);
        Place(header, Action("Back to Live", () => events.SelectedItem = null), column: 1);
        var summary = new StackPanel
        {
            Margin = new Thickness(16, 12, 16, 6),
            Spacing = 6,
            Children = { header, description }
        };
        var snapshot = new Grid { RowDefinitions = new RowDefinitions("Auto,*"), IsVisible = false };
        snapshot.Children.Add(summary);
        Place(snapshot, tabs, row: 1);

        events.SelectionChanged += (_, _) =>
        {
            var entry = events.SelectedItem as InspectionChange;
            var captured = entry?.Snapshot;
            _viewingHistory = entry != null;
            _undo.IsEnabled = !_viewingHistory && _session.CanUndo;
            live.IsVisible = entry == null;
            snapshot.IsVisible = entry != null;
            properties.ItemsSource = captured?.Properties;
            state.ItemsSource = captured?.State;
            watches.ItemsSource = captured?.Watches;
            if (entry == null)
            {
                RefreshDetails();
                return;
            }

            tabs.IsVisible = captured != null;
            title.Text = entry.Category is { } category ? $"{category} activity" : $"Snapshot · {entry.Time:HH:mm:ss.fff}";
            var eventText = entry.Category != null
                ? $"{entry.Source} / {entry.Property}\n{entry.Value}"
                : entry.Handled is { } handled
                ? $"{entry.Property}{(entry.Value.Length > 0 ? " " + entry.Value : "")} from {entry.Source} · {(handled ? "Handled" : "Unhandled")} at the window"
                : $"{entry.Source}.{entry.Property} · {(entry.PreviousValue is { } previous ? previous + " → " : "")}{entry.Value}";
            description.Text = captured == null ? eventText : $"{eventText}\nCaptured {captured.Control}"
                + (captured.DataContext is { } context ? $" · {context}" : "");
        };
        return snapshot;
    }

    private static FuncDataTemplate<T> RowTemplate<T>(Func<T, Control> build) where T : class =>
        new((item, _) => item == null ? null : build(item));

    private static ListBox SnapshotList() => new()
    {
        ItemTemplate = RowTemplate<SnapshotValue>(item => ValueRow(item.Name, item.Value))
    };

    private static void ConfigureTabs(TabControl tabs, Control properties, Control state, Control watches, params TabItem[] extras)
    {
        tabs.Classes.Add("inspector-tabs");
        var items = new List<TabItem>
        {
            new TabItem { Header = "Properties", Content = properties },
            new TabItem { Header = "DataContext", Content = state },
            new TabItem { Header = "Pinned", Content = watches }
        };
        items.AddRange(extras);
        tabs.ItemsSource = items;
        tabs.SelectedIndex = 0;
    }

    private static Grid ValueTable(ListBox list, string name, string empty)
    {
        AutomationProperties.SetName(list, name == "Watch" ? "Pinned values" : $"{name} values");
        var headings = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,3*"), ColumnSpacing = 12, Margin = new Thickness(10, 5) };
        headings.Children.Add(StyleText(new TextBlock { Text = name }, "inspector-column-label"));
        Place(headings, StyleText(new TextBlock { Text = "Value" }, "inspector-column-label"), column: 1);
        var table = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
        table.Children.Add(Surface(headings, "inspector-table-header"));
        Place(table, WithEmptyState(list, empty), row: 1);
        return table;
    }

    private static Grid WithEmptyState(ListBox list, string text)
    {
        list.Classes.Add("inspector-list");
        var empty = StyleText(new TextBlock
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(10),
            IsHitTestVisible = false
        }, "inspector-muted");
        empty.Bind(IsVisibleProperty, new Binding(nameof(ItemsControl.ItemCount)) { Source = list, Converter = IsEmpty });
        return new Grid { Children = { list, empty } };
    }

    private static Grid ValueRow(string name, string value, string? details = null) =>
        ValueRow(name, RowText(value, "inspector-value"), details);

    private static Grid ValueRow(string name, TextBlock value, string? details = null)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,3*"), ColumnSpacing = 12 };
        var label = RowText(name, "inspector-field");
        if (!string.IsNullOrEmpty(details)) ToolTip.SetTip(label, $"{name}\n{details}");
        row.Children.Add(label);
        Place(row, value, column: 1);
        return row;
    }

    private static Grid EventRow(InspectionChange entry)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("104,2*,3*"), ColumnSpacing = 12 };
        row.Children.Add(RowText($"{entry.Time:HH:mm:ss.fff}", "inspector-time"));
        var label = entry.Category is { } category ? $"{category} / {entry.Source} / {entry.Property}"
            : entry.Handled.HasValue ? (entry.Value.Length > 0 ? $"{entry.Property} · {entry.Value}" : entry.Property)
            : $"{entry.Source}.{entry.Property}";
        Place(row, RowText(label, "inspector-field"), column: 1);
        var summary = entry.Handled is { } handled
            ? $"{entry.Source}{(handled ? " · Handled" : "")}"
            : $"{(entry.IsPinned ? "Pinned · " : "")}{(entry.PreviousValue is { } previous ? previous + " → " : "")}{entry.Value}";
        Place(row, RowText(summary, "inspector-value"), column: 2);
        ToolTip.SetTip(row, entry.ToString());
        return row;
    }

    private static TextBlock RowText(string? text, string style)
    {
        var block = StyleText(new TextBlock { Text = text }, style);
        if (text != null) ToolTip.SetTip(block, text);
        return block;
    }

    private static void BindTextToolTip(TextBlock block) =>
        block.Bind(ToolTip.TipProperty, new Binding(nameof(TextBlock.Text)) { Source = block });

    private static TextBlock StyleText(TextBlock block, string style)
    {
        block.Classes.Add(style);
        if (style is "inspector-value" or "inspector-time") block.FontFamily = ValueFont;
        return block;
    }

    private static TextBlock SectionTitle(string text) => StyleText(new TextBlock { Text = text }, "inspector-section-title");

    private static StackPanel Actions(params Control[] controls)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        foreach (var control in controls) row.Children.Add(control);
        return row;
    }

    private static GridSplitter Splitter(GridResizeDirection direction) => new()
    {
        Classes = { "inspector-splitter" },
        ResizeDirection = direction,
        ResizeBehavior = GridResizeBehavior.PreviousAndNext,
        HorizontalAlignment = HorizontalAlignment.Stretch,
        VerticalAlignment = VerticalAlignment.Stretch
    };

    private static Border Surface(Control child, string style) => new() { Classes = { style }, Child = child };

    private static void Place(Grid grid, Control control, int row = 0, int column = 0)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        grid.Children.Add(control);
    }
}
