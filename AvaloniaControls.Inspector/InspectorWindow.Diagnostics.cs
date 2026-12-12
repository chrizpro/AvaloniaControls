using System.Text.Json;
using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Inspector;

public sealed partial class InspectorWindow
{
    private static readonly JsonSerializerOptions DiagnosticJson = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };
    private Window? _diagnosticsWindow;
    private Guid? _currentRecording;
    private Guid? _previousRecording;

    private static WrapPanel DiagnosticActions(params Control[] items)
    {
        var panel = new WrapPanel { ItemSpacing = 8, LineSpacing = 6 };
        foreach (var item in items) panel.Children.Add(item);
        return panel;
    }

    private void OpenDiagnostics()
    {
        if (_diagnosticsWindow != null) { _diagnosticsWindow.Activate(); return; }
        var property = new TextBox { Watermark = "Optional property to watch", Width = 210 };
        var condition = new ComboBox
        {
            ItemsSource = new[] { "Manual stop", "Becomes disabled", "Binding error" }, SelectedIndex = 0
        };
        var resource = new TextBox { Watermark = "Resource key" };
        var output = new TextBox
        {
            IsReadOnly = true, AcceptsReturn = true, FontFamily = ValueFont,
            Watermark = "Diagnostic evidence appears here. Select the text to copy it."
        };
        var resultHost = new ContentControl { Content = output };
        void Show(object evidence)
        {
            output.Text = JsonSerializer.Serialize(evidence, DiagnosticJson);
            resultHost.Content = output;
        }
        void ShowContext()
        {
            if (_session.Selected is not { } selected)
            {
                Show(LiveControlInspection.Error("control_not_found", "Select a control in the Inspector."));
                return;
            }

            var report = AdvancedInspection.Context(selected, _options);
            var content = new StackPanel { Spacing = 12 };
            foreach (var section in report.Sections)
            {
                var rows = new StackPanel { Spacing = 4 };
                rows.Children.Add(SectionTitle(section.Name));
                foreach (var pair in section.Values)
                {
                    var value = StyleText(new TextBlock
                    {
                        Text = pair.Value ?? "(none)", TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        MaxLines = 3
                    }, "inspector-value");
                    ToolTip.SetTip(value, pair.Value);
                    rows.Children.Add(ValueRow(pair.Key, value));
                }
                if (section.Dependencies != null)
                    foreach (var edge in section.Dependencies)
                        rows.Children.Add(ValueRow(edge.Relationship, $"{edge.From} -> {edge.To}"));
                content.Children.Add(rows);
            }
            foreach (var error in report.Errors) content.Children.Add(RowText(error, "inspector-muted"));
            if (content.Children.Count == 0)
                content.Children.Add(new TextBlock { Text = "No bindings or app context were reported for this selection." });
            content.Children.Add(Action("View context JSON", () => Show(report)));
            resultHost.Content = new ScrollViewer { Content = content };
        }
        void WithSelection(Func<Control, object> action) =>
            Show(_session.Selected is { } selected ? action(selected)
                : LiveControlInspection.Error("control_not_found", "Select a control in the Inspector."));
        void Start()
        {
            if (_session.Selected is not { } selected)
            {
                Show(LiveControlInspection.Error("control_not_found", "Select a control in the Inspector."));
                return;
            }
            var result = _diagnostics.StartSelectedTrace(selected, property.Text?.Trim(), condition.SelectedIndex switch
            {
                1 => "disabled",
                2 => "binding_error",
                _ => null
            });
            var json = JsonSerializer.SerializeToElement(result, DiagnosticJson);
            if (json.TryGetProperty("status", out var status) && status.GetString() == "ok" &&
                json.TryGetProperty("traceId", out var id) && id.TryGetGuid(out var trace))
            {
                _previousRecording = _currentRecording;
                _currentRecording = trace;
            }
            Show(result);
        }

        object NoCapture(string action) =>
            LiveControlInspection.Error("no_capture", $"Start a capture before choosing {action}.");
        var tools = new Grid { Margin = new Thickness(16), RowDefinitions = new RowDefinitions("Auto,Auto,Auto,*,Auto"), RowSpacing = 8 };
        tools.Children.Add(DiagnosticActions(property, condition, Action("Start capture", Start),
            Action("Stop", () => Show(_currentRecording == null ? NoCapture("Stop")
                : _diagnostics.Process(new(null, null, null, "stop_trace", _currentRecording)))),
            Action("Export", () => Show(_currentRecording == null ? NoCapture("Export") : _diagnostics.ExportTrace(_currentRecording))),
            Action("Compare", () => Show(_previousRecording == null
                ? LiveControlInspection.Error("no_capture", "Record two captures before comparing them.")
                : _diagnostics.CompareTraces(_previousRecording, _currentRecording)))));
        var lookup = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
        lookup.Children.Add(resource);
        Place(lookup, Action("Find resource", () => WithSelection(control => AdvancedInspection.Resource(control, resource.Text?.Trim()))), column: 1);
        Place(tools, lookup, row: 1);
        Place(tools, DiagnosticActions(
            Action("Hit-test center", () => WithSelection(control => AdvancedInspection.HitTest(control, null, null))),
            Action("Inspect bindings", () => WithSelection(control => LiveControlInspection.InspectSelectedProperties(control, property.Text?.Trim()))),
            Action("App context", ShowContext),
            Action("Recent activity", () => Show(_diagnostics.Process(new(null, null, null, "activity", null))))), row: 2);
        Place(tools, resultHost, row: 3);
        var saved = StyleText(new TextBlock { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center }, "inspector-muted");
        var copy = Action("Copy", () => _ = CopyText(output.Text, saved));
        var save = Action("Save…", () => _ = SaveDiagnostics(output.Text, saved));
        copy.IsEnabled = save.IsEnabled = false;
        output.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty) copy.IsEnabled = save.IsEnabled = !string.IsNullOrEmpty(output.Text);
        };
        Place(tools, DiagnosticActions(copy, save, saved), row: 4);
        _diagnosticsWindow = ShowToolWindow("Diagnostics", tools, () => _diagnosticsWindow = null, width: 930);
    }

    private async Task CopyText(string? text, TextBlock status)
    {
        if (string.IsNullOrEmpty(text) || GetTopLevel(this)?.Clipboard is not { } clipboard) return;
        await clipboard.SetTextAsync(text);
        status.Text = "Copied to the clipboard.";
    }

    private async Task SaveDiagnostics(string? text, TextBlock status)
    {
        if (string.IsNullOrEmpty(text)) return;
        var storage = (_diagnosticsWindow ?? (TopLevel)this).StorageProvider;
        if (!storage.CanSave) { status.Text = "Saving files is unavailable on this platform. Use Copy instead."; return; }
        var file = await storage.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Save diagnostic evidence",
            SuggestedFileName = $"inspector-{DateTime.Now:yyyyMMdd-HHmmss}.json",
            DefaultExtension = "json",
            FileTypeChoices = [new("JSON") { Patterns = ["*.json"] }]
        });
        if (file == null) return;
        await using (var stream = await file.OpenWriteAsync())
        await using (var writer = new StreamWriter(stream))
            await writer.WriteAsync(text);
        status.Text = $"Saved {file.Name}.";
    }
}
