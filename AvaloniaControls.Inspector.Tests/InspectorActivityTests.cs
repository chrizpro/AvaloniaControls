using System.Net;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using Button = Avalonia.Controls.Button;

namespace AvaloniaControls.Inspector.Tests;

public class InspectorActivityTests
{
    [AvaloniaFact]
    public async Task Timeline_records_navigation_outcomes_and_mocked_requests()
    {
        var mocks = new InspectorHttpMocks();
        var stack = new NavigationStack { Name = "Workflow", Root = "Home" };
        var window = new Window { Content = stack };
        using var attachment = window.AttachInspector(new InspectorOptions { HttpMocks = mocks, EnableMcp = true });
        window.Show();
        try
        {
            var trace = await LiveInspectorTests.Request(new { operation = "start_trace", selector = "#Workflow" });
            var traceId = trace.GetProperty("traceId").GetGuid();
            Assert.True(stack.Push("Details"));
            stack.NavigationGuard = _ => false;
            Assert.False(stack.Push("Checkout"));
            stack.NavigationGuard = null;
            stack.Navigating += (_, args) => args.Cancel = true;
            Assert.False(stack.Pop());

            mocks.SetRules("""[{"url":"https://example.test/items?private=one","status":503,"body":{"offline":true}}]""");
            using var fallback = new FallbackHandler();
            using var client = new HttpClient(mocks.CreateHandler(fallback));
            using var mock = await client.GetAsync("https://example.test/items?private=one");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, mock.StatusCode);
            Assert.Equal("""{"offline":true}""", await mock.Content.ReadAsStringAsync());
            Assert.Equal("application/json", mock.Content.Headers.ContentType?.MediaType);
            using var forwarded = await client.GetAsync("https://example.test/items?private=two");
            Assert.Equal(HttpStatusCode.Accepted, forwarded.StatusCode);
            Assert.Equal(1, fallback.Calls);
            Assert.Throws<JsonException>(() => mocks.SetRules("["));
            using var sync = new HttpRequestMessage(HttpMethod.Get, "https://example.test/items?private=one");
            using var afterInvalid = client.Send(sync);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, afterInvalid.StatusCode);
            Assert.Equal(1, fallback.Calls);

            Dispatcher.UIThread.RunJobs();
            var recorded = await LiveInspectorTests.Request(new { operation = "stop_trace", traceId });
            var traceEntries = recorded.GetProperty("entries").EnumerateArray().ToArray();
            Assert.Contains(traceEntries, entry => entry.GetProperty("kind").GetString() == "navigation");
            Assert.Contains(traceEntries, entry => entry.GetProperty("kind").GetString() == "network");

            window.OpenInspector();
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            var timeline = Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(),
                list => list.ItemsSource is IEnumerable<InspectionChange>);
            var entries = ((IEnumerable<InspectionChange>)timeline.ItemsSource!).ToArray();
            Assert.Contains(entries, entry => entry.Category == "Navigation" && entry.Property == "Push" &&
                entry.Value.Contains("Completed") && entry.Value.Contains("Current Details"));
            Assert.Contains(entries, entry => entry.Category == "Navigation" && entry.Value.Contains("Rejected by guard") &&
                entry.Value.Contains("Requested Checkout") && entry.Value.Contains("Current Details"));
            Assert.Contains(entries, entry => entry.Category == "Navigation" && entry.Value.Contains("Canceled"));
            var network = entries.Where(entry => entry.Category == "Network").ToArray();
            Assert.Equal(3, network.Length);
            Assert.Contains(network, entry => entry.Value.Contains("Mocked") && entry.Value.Contains("503"));
            Assert.Contains(network, entry => entry.Value.Contains("Forwarded") && entry.Value.Contains("202"));
            Assert.All(network, entry =>
            {
                Assert.EndsWith("/items", entry.Source);
                Assert.DoesNotContain("private", entry.Source);
            });

            Click(inspector, "Network");
            var editor = Assert.Single(inspector.OwnedWindows, owned => owned.Title == "Network");
            var requests = Assert.Single(editor.GetVisualDescendants().OfType<ListBox>());
            Assert.Equal(3, requests.Items.Count);
            var slow = client.GetAsync("https://example.test/slow");
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(4, requests.Items.Count);
            Assert.Contains(requests.GetVisualDescendants().OfType<TextBlock>(), block => block.Text == "Pending");
            fallback.ReleaseSlowResponse();
            using var slowResponse = await slow;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(4, requests.Items.Count);
            Assert.DoesNotContain(requests.GetVisualDescendants().OfType<TextBlock>(), block => block.Text == "Pending");
            var search = Assert.Single(editor.GetVisualDescendants().OfType<TextBox>());
            search.Text = "/slow";
            Dispatcher.UIThread.RunJobs();
            Assert.Single(requests.Items);

            var tabs = Assert.Single(editor.GetVisualDescendants().OfType<TabControl>());
            tabs.SelectedIndex = 1;
            Dispatcher.UIThread.RunJobs();
            var json = Assert.Single(editor.GetVisualDescendants().OfType<TextBox>());
            json.Text = """[{"url":"https://example.test/items?private=one","status":200,"body":[1,2]}]""";
            Click(editor, "Apply rules");
            using var applied = await client.GetAsync("https://example.test/items?private=one");
            Assert.Equal("[1,2]", await applied.Content.ReadAsStringAsync());

            Click(inspector, "Assets");
            Assert.Contains(inspector.OwnedWindows, owned => owned.Title == "Packaged assets");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Presence_filters_preserve_ancestor_context_and_expose_unrealized_types()
    {
        var visible = new Button { Name = "Shown" };
        var hidden = new Button { Name = "Hidden", IsVisible = false };
        var panel = new StackPanel { Name = "Parent", Children = { visible, hidden } };
        var window = new Window { Content = panel };
        window.Show();
        try
        {
            using var session = new InspectionSession(window);
            var active = session.GetTree(InspectionTree.Logical, null, ControlPresence.Active);
            var inactive = session.GetTree(InspectionTree.Logical, "Hidden", ControlPresence.Inactive);
            Assert.Same(visible, Assert.Single(Assert.Single(active.Children).Children).Control);
            var parent = Assert.Single(inactive.Children);
            Assert.Same(panel, parent.Control);
            Assert.Same(hidden, Assert.Single(parent.Children).Control);

            window.OpenInspector(new InspectorOptions
            {
                ComponentAssemblies = [typeof(NavigationStack).Assembly, typeof(InspectorActivityTests).Assembly]
            });
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            var filter = Assert.Single(inspector.GetVisualDescendants().OfType<ComboBox>(),
                combo => combo.Items.Contains("Not in view"));
            filter.SelectedItem = "Not in view";
            var inventory = Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(),
                list => list.Items.Contains(typeof(NavigationStack).FullName));
            Assert.True(inventory.IsEffectivelyVisible);

            Click(inspector, "Assets");
            var assets = Assert.Single(inspector.OwnedWindows, owned => owned.Title == "Packaged assets");
            var types = Assert.Single(assets.GetVisualDescendants().OfType<ComboBox>());
            var list = Assert.Single(assets.GetVisualDescendants().OfType<ListBox>());
            types.SelectedItem = ".json";
            Assert.EndsWith("inspector-sample.JSON", Assert.IsType<string>(Assert.Single(list.Items)));
            types.SelectedItem = "Other";
            Assert.Contains(list.Items, item => item is string uri && uri.EndsWith("inspector-sample.fixture"));
            Assert.Contains(list.Items, item => item is string uri && uri.EndsWith("asset-without-extension"));
            Assert.DoesNotContain(list.Items, item => item is string uri && uri.EndsWith("inspector-sample.JSON"));
        }
        finally
        {
            window.Close();
        }
    }

    private static void Click(Window window, string label) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, label))
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private sealed class FallbackHandler : HttpMessageHandler
    {
        private readonly TaskCompletionSource _slow = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int Calls { get; private set; }
        public void ReleaseSlowResponse() => _slow.SetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            if (request.RequestUri?.AbsolutePath == "/slow") await _slow.Task.WaitAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.Accepted);
        }
    }
}
