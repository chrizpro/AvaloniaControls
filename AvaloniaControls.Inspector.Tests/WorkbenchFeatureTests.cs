using System.Diagnostics;
using System.Net;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class WorkbenchFeatureTests
{
    [AvaloniaFact]
    public void Tree_picks_up_added_controls_and_keeps_the_selection()
    {
        var save = new Button { Name = "Save" };
        var panel = new StackPanel { Children = { save } };
        var (window, inspector) = Open(panel);
        try
        {
            var tree = Tree(inspector);
            tree.SelectedItem = Nodes(tree).Single(node => node.Control == save);
            panel.Children.Add(new Button { Name = "Late" });
            WaitFor(() => Nodes(tree).Any(node => node.Control.Name == "Late"));
            Assert.Same(save, (tree.SelectedItem as ControlNode)?.Control);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Hovering_a_tree_row_highlights_that_control_in_the_app()
    {
        var save = new Button { Name = "Save", Content = "Save" };
        var (window, inspector) = Open(new StackPanel { Children = { save } });
        try
        {
            var tree = Tree(inspector);
            ExpandAll(tree);
            var row = tree.GetVisualDescendants().OfType<TreeViewItem>().Single(item => item.DataContext is ControlNode { Control: var c } && c == save);
            var header = row.GetVisualDescendants().OfType<TextBlock>().First();
            inspector.MouseMove(header.TranslatePoint(new Point(2, 2), inspector)!.Value);
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(AdornerLayer.GetAdornerLayer(save)!.Children, child => ReferenceEquals(AdornerLayer.GetAdornedElement(child), save));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Copy_actions_put_selector_and_property_value_on_the_clipboard()
    {
        var save = new Button { Name = "Save", Width = 120 };
        var (window, inspector) = Open(new StackPanel { Children = { save } });
        try
        {
            var tree = Tree(inspector);
            tree.SelectedItem = Nodes(tree).Single(node => node.Control == save);
            Invoke(tree.ContextMenu!, "Copy selector");
            Assert.Equal("Button#Save", await Clipboard(inspector));

            var properties = PropertyList(inspector);
            properties.SelectedItem = properties.Items.OfType<InspectedProperty>().Single(p => p.Name == "Width");
            Invoke(properties.ContextMenu!, "Copy value");
            Assert.Equal("120", await Clipboard(inspector));
            Invoke(properties.ContextMenu!, "Copy as XAML attribute");
            Assert.Equal("Width=\"120\"", await Clipboard(inspector));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Forced_states_apply_pseudoclass_styles_and_are_released_on_reselect()
    {
        var card = new Border { Name = "Card" };
        var other = new Border { Name = "Other" };
        var window = new Window { Content = new StackPanel { Children = { card, other } } };
        window.Styles.Add(new Style(s => s.OfType<Border>().Name("Card")) { Setters = { new Setter(Control.WidthProperty, 120d) } });
        window.Styles.Add(new Style(s => s.OfType<Border>().Name("Card").Class(":pointerover"))
        { Setters = { new Setter(Control.WidthProperty, 160d) } });
        window.Show();
        window.OpenInspector();
        var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
        try
        {
            var tree = Tree(inspector);
            tree.SelectedItem = Nodes(tree).Single(node => node.Control == card);
            SelectTab(inspector, "Styles");
            var styles = Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(), list => list.Items.OfType<AppliedStyle>().Any());
            Assert.Contains(styles.Items.OfType<AppliedStyle>(), s => s.Selector.EndsWith("#Card") && s.Active);
            Assert.Contains(styles.Items.OfType<AppliedStyle>(), s => s.Selector.EndsWith(":pointerover") && !s.Active);

            var hover = Assert.Single(inspector.GetVisualDescendants().OfType<ToggleButton>(), b => Equals(b.Content, ":pointerover"));
            hover.IsChecked = true;
            Assert.Equal(160, card.Width);
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(styles.Items.OfType<AppliedStyle>(), s => s.Selector.EndsWith(":pointerover") && s.Active);

            tree.SelectedItem = Nodes(tree).Single(node => node.Control == other);
            Assert.Equal(120, card.Width);
            Assert.False(hover.IsChecked);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Timeline_filters_by_kind_and_text()
    {
        var mocks = new InspectorHttpMocks();
        mocks.SetRules("""[{"url":"https://example.test/filter","status":200}]""");
        var save = new Button { Name = "Save" };
        var window = new Window { Content = new StackPanel { Children = { save } } };
        window.Show();
        using var attachment = window.AttachInspector(new InspectorOptions { HttpMocks = mocks });
        window.OpenInspector();
        var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
        try
        {
            var tree = Tree(inspector);
            tree.SelectedItem = Nodes(tree).Single(node => node.Control == save);
            save.Width = 90;
            using var client = new HttpClient(mocks.CreateHandler());
            using var _ = await client.GetAsync("https://example.test/filter");
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(PolishTests.Timeline(inspector), entry => entry.Property == "Width");

            var kind = Assert.Single(inspector.GetVisualDescendants().OfType<ComboBox>(), box => box.Items.Contains("Network"));
            kind.SelectedItem = "Network";
            Assert.All(PolishTests.Timeline(inspector), entry => Assert.Equal("Network", entry.Category));
            Assert.NotEmpty(PolishTests.Timeline(inspector));

            kind.SelectedItem = "All events";
            var search = Assert.Single(inspector.GetVisualDescendants().OfType<TextBox>(), box => box.Watermark == "Filter events");
            search.Text = "width";
            Assert.All(PolishTests.Timeline(inspector), entry => Assert.Equal("Width", entry.Property));
            save.Width = 95;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, PolishTests.Timeline(inspector).Count());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Keyboard_shortcuts_toggle_the_picker_from_either_window()
    {
        var window = new Window { Content = new Button { Name = "Save" } };
        window.Show();
        using var attachment = window.AttachInspector();
        window.KeyPressQwerty(PhysicalKey.C, RawInputModifiers.Control | RawInputModifiers.Shift);
        var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
        try
        {
            var pick = Assert.Single(inspector.GetVisualDescendants().OfType<ToggleButton>(), b => Equals(b.Content, "Pick control"));
            Assert.True(pick.IsChecked);
            inspector.KeyPressQwerty(PhysicalKey.C, RawInputModifiers.Control | RawInputModifiers.Shift);
            Assert.False(pick.IsChecked);
            inspector.KeyPressQwerty(PhysicalKey.F, RawInputModifiers.Control);
            var search = Assert.Single(inspector.GetVisualDescendants().OfType<TextBox>(), box => box.Watermark == "Find a control or #name");
            Assert.True(search.IsFocused);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Layout_and_tree_mode_are_restored_from_saved_settings()
    {
        var path = Path.Combine(Path.GetTempPath(), $"inspector-settings-{Guid.NewGuid():N}.json");
        try
        {
            var options = new InspectorOptions { SettingsPath = path };
            var first = new Window { Content = new Button() };
            first.Show();
            first.OpenInspector(options);
            var inspector = Assert.Single(first.OwnedWindows.OfType<InspectorWindow>());
            inspector.Width = 990;
            Assert.Single(inspector.GetVisualDescendants().OfType<ComboBox>(), box => box.Items.Contains(InspectionTree.Visual))
                .SelectedItem = InspectionTree.Visual;
            first.Close();
            Assert.True(File.Exists(path));

            var second = new Window { Content = new Button() };
            second.Show();
            second.OpenInspector(options);
            var restored = Assert.Single(second.OwnedWindows.OfType<InspectorWindow>());
            Assert.Equal(990, restored.Width);
            Assert.Equal(InspectionTree.Visual, Assert.Single(restored.GetVisualDescendants().OfType<ComboBox>(),
                box => box.Items.Contains(InspectionTree.Visual)).SelectedItem);
            second.Close();
        }
        finally { File.Delete(path); }
    }

    [AvaloniaFact]
    public void Footer_reports_the_focused_control_in_the_app()
    {
        var name = new TextBox { Name = "UserName" };
        var (window, inspector) = Open(new StackPanel { Children = { new Button { Name = "Save" }, name } });
        try
        {
            name.Focus();
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(inspector.GetVisualDescendants().OfType<TextBlock>(), block => block.Text == "Focus: TextBox #UserName");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Mocks_support_headers_text_bodies_and_prefix_urls()
    {
        var mocks = new InspectorHttpMocks();
        mocks.SetRules("""
            [{"url":"https://example.test/api/*","status":200,"contentType":"text/plain","body":"pong",
              "headers":{"X-Trace":"abc","Retry-After":"5"}}]
            """);
        using var client = new HttpClient(mocks.CreateHandler(new Unreachable()));
        using var response = await client.GetAsync("https://example.test/api/ping?x=1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("pong", await response.Content.ReadAsStringAsync());
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("abc", Assert.Single(response.Headers.GetValues("X-Trace")));
        Assert.Equal(TimeSpan.FromSeconds(5), response.Headers.RetryAfter?.Delta);
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.GetAsync("https://example.test/apix"));
        Assert.Throws<ArgumentException>(() => mocks.SetRules("""[{"url":"https://example.test/*/x"}]"""));
    }

    private sealed class Unreachable : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Forwarded");
    }

    private static (Window Window, InspectorWindow Inspector) Open(Control content)
    {
        var window = new Window { Content = content, Width = 500, Height = 300 };
        window.Show();
        window.OpenInspector();
        return (window, Assert.Single(window.OwnedWindows.OfType<InspectorWindow>()));
    }

    private static TreeView Tree(Window inspector) => Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());

    private static IEnumerable<ControlNode> Nodes(TreeView tree) =>
        tree.ItemsSource!.Cast<ControlNode>().SelectMany(Flatten);

    private static IEnumerable<ControlNode> Flatten(ControlNode node) => new[] { node }.Concat(node.Children.SelectMany(Flatten));

    private static ListBox PropertyList(Window inspector) =>
        inspector.GetVisualDescendants().OfType<ListBox>().First(list => list.Items.OfType<InspectedProperty>().Any());

    private static void ExpandAll(TreeView tree)
    {
        Dispatcher.UIThread.RunJobs();
        foreach (var item in tree.GetVisualDescendants().OfType<TreeViewItem>().ToArray()) tree.ExpandSubTree(item);
        Dispatcher.UIThread.RunJobs();
        tree.UpdateLayout();
    }

    private static void SelectTab(Window inspector, string header)
    {
        var tabs = inspector.GetVisualDescendants().OfType<TabControl>().First(t => t.Items.OfType<TabItem>().Any(i => Equals(i.Header, header)));
        tabs.SelectedItem = tabs.Items.OfType<TabItem>().Single(i => Equals(i.Header, header));
        Dispatcher.UIThread.RunJobs();
        inspector.UpdateLayout();
    }

    private static void Invoke(ContextMenu menu, string header) =>
        menu.Items.OfType<MenuItem>().Single(item => Equals(item.Header, header)).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));

    private static async Task<string?> Clipboard(TopLevel window)
    {
        Dispatcher.UIThread.RunJobs();
        return await window.Clipboard!.TryGetTextAsync();
    }

    internal static void WaitFor(Func<bool> condition, int milliseconds = 3000)
    {
        var clock = Stopwatch.StartNew();
        while (!condition())
        {
            if (clock.ElapsedMilliseconds > milliseconds) Assert.Fail("The condition was not met in time.");
            // Pump the dispatcher loop briefly so DispatcherTimers run, as they would in the app.
            var frame = new DispatcherFrame();
            DispatcherTimer.RunOnce(() => frame.Continue = false, TimeSpan.FromMilliseconds(25));
            Dispatcher.UIThread.PushFrame(frame);
        }
    }
}
