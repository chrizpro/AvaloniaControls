using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class AdvancedInspectorTests
{
    [AvaloniaFact]
    public async Task Exports_and_compares_condition_capture_with_a_fixed_run()
    {
        var button = new Button { Name = "Save" };
        var overlay = new Border { Name = "Cover", Background = Brushes.Transparent };
        var parent = new Grid { Children = { button, overlay } };
        var window = new Window
        {
            Content = parent, RequestedThemeVariant = ThemeVariant.Dark, Width = 320, Height = 240
        };
        var deferredReads = 0;
        var dark = new ResourceDictionary
        {
            ["Logo"] = new Uri("avares://App.Assets/logo.svg")
        };
        dark.AddDeferred("Deferred", _ => { deferredReads++; return Brushes.Red; });
        parent.Resources.ThemeDictionaries.Add(ThemeVariant.Dark, dark);
        var mocks = new InspectorHttpMocks();
        mocks.SetRules("""[{"url":"https://example.test/save","body":{"ok":true}}]""");
        using var http = new HttpClient(mocks.CreateHandler());
        window.Show();
        using var attachment = window.AttachInspector(new InspectorOptions
        {
            EnableMcp = true, HttpMocks = mocks, ContextProviders = [new ContextProvider()]
        });
        try
        {
            var found = await Request(new { operation = "resource", selector = "#Save", resourceKey = "Logo" });
            var candidate = found.GetProperty("candidate");
            Assert.Contains("Theme[Dark]", candidate.GetProperty("provider").GetString()!);
            Assert.Equal("App.Assets", candidate.GetProperty("assembly").GetString(), ignoreCase: true);
            var deferred = await Request(new { operation = "resource", selector = "#Save", resourceKey = "Deferred" });
            Assert.True(deferred.GetProperty("candidate").GetProperty("deferred").GetBoolean());
            Assert.Equal(0, deferredReads);

            var hit = await Request(new { operation = "hit_test", selector = "#Save", x = 4, y = 4 });
            Assert.Contains("#Cover", hit.GetProperty("hit").GetString()!);
            Assert.False(hit.GetProperty("hitInsideTarget").GetBoolean());
            var context = await Request(new { operation = "context", selector = "#Save" });
            var appSection = Assert.Single(context.GetProperty("sections").EnumerateArray(),
                section => section.GetProperty("name").GetString() == "Save");
            Assert.Equal("SaveService", appSection.GetProperty("dependencies")[0].GetProperty("to").GetString());

            var first = await Request(new { operation = "start_trace", selector = "#Save", condition = "disabled" });
            var firstId = first.GetProperty("traceId").GetGuid();
            string? activityId;
            using (var activity = new Activity("Save reproduction").Start())
            {
                activityId = activity.Id;
                using var response = await http.GetAsync("https://example.test/save");
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                button.IsEnabled = false;
            }
            Dispatcher.UIThread.RunJobs();
            var export = await Request(new { operation = "export_trace", traceId = firstId });
            Assert.Equal("condition_hit", export.GetProperty("stopReason").GetString());
            var entries = export.GetProperty("entries").EnumerateArray();
            Assert.Contains(entries, entry => entry.GetProperty("kind").GetString() == "breakpoint");
            Assert.Contains(entries, entry => entry.GetProperty("kind").GetString() == "network" &&
                entry.GetProperty("correlationId").GetString() == activityId);

            button.IsEnabled = true;
            var second = await Request(new { operation = "start_trace", selector = "#Save" });
            var secondId = second.GetProperty("traceId").GetGuid();
            await Request(new { operation = "stop_trace", traceId = secondId });
            var diff = await Request(new { operation = "compare_trace", traceId = firstId, otherTraceId = secondId });
            var enabled = Assert.Single(diff.GetProperty("stateChanges").EnumerateArray(),
                change => change.GetProperty("property").GetString() == "IsEffectivelyEnabled");
            Assert.False(enabled.GetProperty("before").GetProperty("value").GetProperty("scalar").GetBoolean());
            Assert.True(enabled.GetProperty("after").GetProperty("value").GetProperty("scalar").GetBoolean());

            window.OpenInspector();
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
            tree.SelectedItem = Assert.IsType<ControlNode>(tree.Items[0]).Children.Single().Children.First();
            Click(inspector, "Diagnostics");
            var tools = Assert.Single(inspector.OwnedWindows, child => child.Title == "Diagnostics");
            var resource = Assert.Single(tools.GetVisualDescendants().OfType<TextBox>(), box => box.Watermark == "Resource key");
            resource.Text = "Logo";
            Click(tools, "Find resource");
            var output = Assert.Single(tools.GetVisualDescendants().OfType<TextBox>(), box => box.IsReadOnly);
            Assert.Contains("logo.svg", output.Text);
            Click(tools, "App context");
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(tools.GetVisualDescendants().OfType<TextBlock>(), block => block.Text?.Contains("SaveService") == true);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Diff_distinguishes_a_guard_rejection_from_success_after_the_same_http_response()
    {
        var save = new Button { Name = "Save" };
        var route = new AvaloniaControls.Kit.Controls.NavigationStack { Name = "Pages", Root = "Editor" };
        var window = new Window { Content = new StackPanel { Children = { save, route } } };
        var mocks = new InspectorHttpMocks();
        mocks.SetRules("""[{"url":"https://example.test/save","body":{"ok":true}}]""");
        using var http = new HttpClient(mocks.CreateHandler());
        window.Show();
        using var attachment = window.AttachInspector(new InspectorOptions { EnableMcp = true, HttpMocks = mocks });
        try
        {
            TaskCompletionSource<bool>? finished = null;
            save.Click += async (_, _) =>
            {
                using var activity = new Activity("Save").Start();
                using var response = await http.GetAsync("https://example.test/save");
                finished!.SetResult(response.IsSuccessStatusCode && route.Push("Saved"));
            };

            async Task<Guid> Record(bool allowed)
            {
                route.NavigationGuard = _ => allowed;
                var started = await Request(new { operation = "start_trace", selector = "#Save" });
                var id = started.GetProperty("traceId").GetGuid();
                finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
                save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(allowed, await finished.Task.WaitAsync(TimeSpan.FromSeconds(3)));
                await Request(new { operation = "stop_trace", traceId = id });
                return id;
            }

            var before = await Record(false);
            var after = await Record(true);
            var first = await Request(new { operation = "export_trace", traceId = before });
            var saved = first.GetProperty("entries").EnumerateArray().ToArray();
            var request = Assert.Single(saved, entry => entry.GetProperty("kind").GetString() == "network" &&
                entry.GetProperty("evidence").GetProperty("statusCode").ValueKind == JsonValueKind.Number);
            Assert.Equal(200, request.GetProperty("evidence").GetProperty("statusCode").GetInt32());
            var navigation = Assert.Single(saved, entry => entry.GetProperty("kind").GetString() == "navigation");
            Assert.Equal(request.GetProperty("correlationId").GetString(), navigation.GetProperty("correlationId").GetString());
            Assert.NotNull(navigation.GetProperty("correlationId").GetString());

            var compare = await Request(new { operation = "compare_trace", traceId = before, otherTraceId = after });
            var changes = compare.GetProperty("eventChanges").EnumerateArray().ToArray();
            Assert.Contains(changes, entry => entry.GetProperty("key").GetString()!.Contains("Rejected by guard") &&
                entry.GetProperty("after").GetInt32() == 0);
            Assert.Contains(changes, entry => entry.GetProperty("key").GetString()!.Contains("Current Saved") &&
                entry.GetProperty("before").GetInt32() == 0);
        }
        finally { window.Close(); }
    }

    [Fact]
    public async Task Network_mock_scenarios_support_retries_timeouts_and_repeat_the_last_step()
    {
        var mocks = new InspectorHttpMocks();
        mocks.SetRules("""
            [{"url":"https://example.test/retry","sequence":[{"status":503},{"timeout":true,"delayMs":10},{"body":{"saved":true}}]}]
            """);
        using var client = new HttpClient(mocks.CreateHandler());
        using var failed = await client.GetAsync("https://example.test/retry");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, failed.StatusCode);
        var timeout = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetAsync("https://example.test/retry"));
        Assert.IsType<TimeoutException>(timeout.InnerException);
        for (var index = 0; index < 2; index++)
        {
            using var success = await client.GetAsync("https://example.test/retry");
            Assert.Equal(HttpStatusCode.OK, success.StatusCode);
            Assert.Equal("""{"saved":true}""", await success.Content.ReadAsStringAsync());
        }
    }

    private static void Click(Window window, string label) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, label))
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static Task<JsonElement> Request(object request) => LiveInspectorTests.Request(request);

    private sealed class ContextProvider : IInspectorContextProvider
    {
        public InspectorContextSection Describe(Control selected) => new("Save",
            new Dictionary<string, string?> { ["Route"] = "home" }, [new(selected.Name!, "SaveService", "Uses")]);
    }
}
