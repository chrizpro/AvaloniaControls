using System.Buffers.Binary;
using System.ComponentModel;
using System.Globalization;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class LiveInspectorTests
{
    [AvaloniaFact]
    public async Task Live_inspections_distinguish_ancestor_command_and_binding_failures()
    {
        var command = new TestCommand();
        var save = new Button { Name = "SaveButton", Command = command };
        var parent = new StackPanel { Name = "SavePanel", Children = { save } };
        var status = new TextBlock { Name = "Status", DataContext = new ViewModel() };
        status.Bind(TextBlock.TextProperty, new Binding("MissingMember") { FallbackValue = "Private sample text" });
        var source = new SourceView();
        var valid = new TextBlock { Name = "Valid", DataContext = new ViewModel() };
        var converter = new TestConverter();
        valid.Bind(TextBlock.TextProperty, new Binding(nameof(ViewModel.Message))
        {
            Mode = BindingMode.OneWay, Converter = converter
        });
        var window = new Window { Content = new StackPanel { Children = { parent, status, source, valid } } };
        using var attachment = window.AttachInspector(new InspectorOptions { EnableMcp = true });
        window.Show();
        try
        {
            var calls = command.CanExecuteCalls;
            var disabled = await Inspect("#SaveButton");
            Assert.False(disabled.GetProperty("isEffectivelyEnabled").GetBoolean());
            AssertFinding(disabled, "button_command_gate");
            Assert.Equal(calls, command.CanExecuteCalls);

            command.Allow();
            var enabled = await Inspect("#SaveButton");
            Assert.True(enabled.GetProperty("isEffectivelyEnabled").GetBoolean());
            Assert.Empty(enabled.GetProperty("findings").EnumerateArray());

            parent.IsEnabled = false;
            var inherited = await Inspect("#SaveButton");
            AssertFinding(inherited, "ancestor_disabled");
            Assert.DoesNotContain(inherited.GetProperty("findings").EnumerateArray(),
                finding => finding.GetProperty("code").GetString() == "button_command_gate");
            Assert.Equal("SavePanel", inherited.GetProperty("ancestors")[0].GetProperty("name").GetString());

            var broken = await Inspect("#Status", property: "Text");
            AssertFinding(broken, "binding_error");
            var text = Assert.Single(broken.GetProperty("properties").EnumerateArray(),
                property => property.GetProperty("name").GetString() == "Text");
            var binding = text.GetProperty("binding");
            Assert.Contains("MissingMember", binding.GetProperty("description").GetString()!);
            Assert.True(binding.GetProperty("hasFallback").GetBoolean());
            Assert.True(binding.GetProperty("isFallbackInEffect").GetBoolean());
            Assert.Contains("MissingMember", binding.GetProperty("failurePoint").GetString()!);
            Assert.Equal(JsonValueKind.Null, text.GetProperty("scalarValue").ValueKind);
            Assert.DoesNotContain("Private sample text", broken.GetRawText());

            var conversionCount = converter.Calls;
            var validResult = await Inspect("#Valid", property: "Text");
            var active = Assert.Single(validResult.GetProperty("properties").EnumerateArray(),
                item => item.GetProperty("name").GetString() == "Text").GetProperty("binding");
            Assert.Equal("OneWay", active.GetProperty("mode").GetString());
            Assert.EndsWith(nameof(TestConverter), active.GetProperty("converterType").GetString()!);
            Assert.EndsWith(nameof(ViewModel), active.GetProperty("sourceObjectType").GetString()!);
            Assert.Equal(conversionCount, converter.Calls);

            var candidates = await Inspect("Button");
            Assert.Equal("ambiguous", candidates.GetProperty("status").GetString());
            var first = Assert.Single(candidates.GetProperty("candidates").EnumerateArray(),
                candidate => candidate.GetProperty("name").GetString() == "First");
            var xaml = await Inspect("Button", path: first.GetProperty("path").GetString());
            Assert.Contains("SourceView.axaml", xaml.GetProperty("xaml").GetProperty("location").GetProperty("filePath").GetString()!);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task Trace_correlates_pointer_routing_property_changes_and_binding_errors()
    {
        var model = new TraceModel();
        var target = new Button
        {
            Name = "SaveButton", DataContext = model,
            HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch
        };
        target.Bind(InputElement.IsEnabledProperty, new Binding("Flags.Enabled") { FallbackValue = true });
        var overlay = new Border { Name = "BlockingLayer", Background = Brushes.Transparent };
        overlay.PointerPressed += (_, args) => args.Handled = true;
        var panel = new Grid { Children = { target, overlay } };
        var window = new Window { Content = panel, Width = 320, Height = 240 };
        using var attachment = window.AttachInspector(new InspectorOptions { EnableMcp = true });
        window.Show();
        try
        {
            var start = await Request(new { operation = "start_trace", selector = "#SaveButton", property = "Opacity" });
            Assert.Equal("ok", start.GetProperty("status").GetString());
            var traceId = start.GetProperty("traceId").GetGuid();
            Assert.True(start.GetProperty("recording").GetBoolean());

            window.MouseDown(new Point(20, 12), MouseButton.Left);
            window.MouseUp(new Point(20, 12), MouseButton.Left);
            target.Opacity = 0.5;
            model.BreakBinding();
            Assert.True(target.IsEnabled); // The fallback leaves the effective value unchanged.

            var recorded = await Request(new { operation = "read_trace", traceId });
            var observations = recorded.GetProperty("entries").EnumerateArray().ToArray();
            var pointer = observations.Where(entry => entry.GetProperty("kind").GetString() == "input")
                .Select(entry => entry.GetProperty("evidence"))
                .Where(entry => entry.GetProperty("event").GetString() == "PointerPressed")
                .ToArray();
            Assert.True(pointer.Length == 2, recorded.GetRawText());
            Assert.Collection(pointer,
                tunnel =>
                {
                    Assert.Equal("window_tunnel", tunnel.GetProperty("phase").GetString());
                    Assert.False(tunnel.GetProperty("handled").GetBoolean());
                    Assert.False(tunnel.GetProperty("sourceInsideTarget").GetBoolean());
                    Assert.True(tunnel.GetProperty("pointerWithinTargetBounds").GetBoolean());
                    Assert.Equal("BlockingLayer", tunnel.GetProperty("source").GetProperty("name").GetString());
                },
                bubble =>
                {
                    Assert.Equal("window_bubble", bubble.GetProperty("phase").GetString());
                    Assert.True(bubble.GetProperty("handled").GetBoolean());
                });
            Assert.Equal(pointer[0].GetProperty("inputId").GetInt64(), pointer[1].GetProperty("inputId").GetInt64());
            Assert.Contains(observations, entry => entry.GetProperty("kind").GetString() == "property_changed" &&
                entry.GetProperty("evidence").GetProperty("property").GetString() == "Opacity");
            var binding = Assert.Single(observations, entry => entry.GetProperty("kind").GetString() == "binding_changed");
            Assert.Equal("Error", binding.GetProperty("evidence").GetProperty("current").GetProperty("errorType").GetString());

            for (var index = 0; index < 105; index++)
                target.Opacity = index % 2 == 0 ? 0.25 : 0.75;

            var stopped = await Request(new { operation = "stop_trace", traceId });
            Assert.False(stopped.GetProperty("recording").GetBoolean());
            Assert.Equal("requested", stopped.GetProperty("stopReason").GetString());
            Assert.True(stopped.GetProperty("gap").GetBoolean());
            Assert.True(stopped.GetProperty("hasMore").GetBoolean());
            var cursor = stopped.GetProperty("nextSequence").GetInt64();
            var next = await Request(new { operation = "read_trace", traceId, afterSequence = cursor });
            Assert.False(next.GetProperty("gap").GetBoolean());
            Assert.Equal(cursor + 1, next.GetProperty("entries")[0].GetProperty("sequence").GetInt64());

            var restarted = await Request(new { operation = "start_trace", selector = "#SaveButton" });
            var restartedId = restarted.GetProperty("traceId").GetGuid();
            panel.Children.Remove(target);
            var detached = await Request(new { operation = "read_trace", traceId = restartedId });
            Assert.Equal("target_detached", detached.GetProperty("stopReason").GetString());
        }
        finally
        {
            window.Close();
        }
    }

    private sealed class TraceModel : INotifyPropertyChanged
    {
        public TraceFlags? Flags { get; private set; } = new();
        public event PropertyChangedEventHandler? PropertyChanged;

        public void BreakBinding()
        {
            Flags = null;
            PropertyChanged?.Invoke(this, new(nameof(Flags)));
        }
    }

    private sealed class TraceFlags
    {
        public bool Enabled => true;
    }

    private static void AssertFinding(JsonElement result, string code) =>
        Assert.Contains(result.GetProperty("findings").EnumerateArray(),
            finding => finding.GetProperty("code").GetString() == code);

    private static Task<JsonElement> Inspect(string selector, string? path = null, string? property = null) =>
        Request(new { selector, path, property });

    internal static async Task<JsonElement> Request(object request)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var cancellation = timeout.Token;
        await using var client = new NamedPipeClientStream(".", $"avalonia-controls-inspector-v1-{Environment.ProcessId}",
            PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        await client.ConnectAsync(cancellation);
        var payload = JsonSerializer.SerializeToUtf8Bytes(request);
        var header = new byte[sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(header, payload.Length);
        await client.WriteAsync(header, cancellation);
        await client.WriteAsync(payload, cancellation);
        await client.ReadExactlyAsync(header, cancellation);
        var response = new byte[BinaryPrimitives.ReadInt32LittleEndian(header)];
        await client.ReadExactlyAsync(response, cancellation);
        using var document = JsonDocument.Parse(response);
        return document.RootElement.Clone();
    }

    private sealed class ViewModel
    {
        public string Message => "Ready";
    }

    private sealed class TestConverter : IValueConverter
    {
        public int Calls { get; private set; }
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            Calls++;
            return value;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value;
    }

    private sealed class TestCommand : ICommand
    {
        private bool _allowed;
        public int CanExecuteCalls { get; private set; }
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter)
        {
            CanExecuteCalls++;
            return _allowed;
        }

        public void Execute(object? parameter) => throw new InvalidOperationException("Inspection must never execute a command.");

        public void Allow()
        {
            _allowed = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

