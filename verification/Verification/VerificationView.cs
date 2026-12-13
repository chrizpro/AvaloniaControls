using System.Collections;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace AvaloniaControls.Verification;

// Plain manual-test shell. Pages are selected views, shared by every platform host.
public sealed class VerificationView : UserControl
{
    private readonly ComboBox _components = new() { MinWidth = 220, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ComboBox _cases = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ComboBox _scope = new() { ItemsSource = new[] { "Kit properties", "Inherited properties", "All examples" }, SelectedIndex = 0, MinWidth = 150 };
    private readonly TextBox _componentSearch = new() { Watermark = "Find a component" };
    private readonly TextBox _caseSearch = new() { Watermark = "Find a property or scenario" };
    private readonly TextBlock _heading = new() { FontSize = 20, FontWeight = FontWeight.Bold };
    private readonly TextBlock _instruction = new() { TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _value = new() { TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap };
    private readonly ExampleCodeView _code = new();
    private readonly TextBox _notes = new() { Watermark = "Manual result notes / issue URL", AcceptsReturn = true, MinHeight = 50 };
    private readonly TextBox _events = new() { IsReadOnly = true, AcceptsReturn = true, Height = 110, TextWrapping = TextWrapping.Wrap };
    private readonly TextBox _export = new() { IsReadOnly = true, AcceptsReturn = true, Height = 130, IsVisible = false };
    private readonly Border _preview = new() { MinHeight = 200, Padding = new Thickness(12), BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) };
    private readonly Dictionary<string, ManualResult> _results = [];
    private VerificationCase[] _allCases = [];
    private object? _instance;
    private bool _changing;
    private bool _recording;
    private readonly Queue<string> _log = new();

    public VerificationView()
    {
        var body = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        body.Children.Add(new TextBlock { Text = "NuGet consumer verification · " + Platform(), FontWeight = FontWeight.Bold });
        body.Children.Add(_componentSearch); body.Children.Add(_components);
        var theme = new Button { Content = "Toggle light / dark" };
        theme.Click += (_, _) => { if (Application.Current is { } app) app.RequestedThemeVariant = app.RequestedThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark; };
        body.Children.Add(theme); body.Children.Add(_heading); body.Children.Add(_scope); body.Children.Add(_caseSearch); body.Children.Add(_cases);
        var navigation = new WrapPanel { Orientation = Orientation.Horizontal };
        navigation.Children.Add(ActionButton("Previous", () => Move(-1))); navigation.Children.Add(ActionButton("Next", () => Move(1)));
        navigation.Children.Add(ActionButton("Reset example", ShowCase)); body.Children.Add(navigation);
        body.Children.Add(_instruction); body.Children.Add(_code); body.Children.Add(_preview); body.Children.Add(_value);
        body.Children.Add(new TextBlock { Text = "Observe events and property changes while interacting:" }); body.Children.Add(_events);
        body.Children.Add(_notes);
        var marks = new WrapPanel();
        foreach (var status in new[] { "Pass", "Fail", "Blocked", "Untested" }) marks.Children.Add(ActionButton(status, () => Record(status)));
        marks.Children.Add(ActionButton("Export results", ExportResults)); body.Children.Add(marks); body.Children.Add(_status); body.Children.Add(_export);
        body.Children.Add(new TextBlock { Text = "Examples are editable in verification/Verification/Pages/<Component>Cases.cs. Shared baseline data is in SampleSetup.cs. The property checklist lives in verification/checklists/.", TextWrapping = TextWrapping.Wrap });
        Content = new ScrollViewer { Content = body };
        _components.ItemsSource = ComponentCatalog.All;
        _components.SelectionChanged += (_, _) => SelectComponent();
        _cases.SelectionChanged += (_, _) => { if (!_changing) ShowCase(); };
        _scope.SelectionChanged += (_, _) => FilterCases();
        _componentSearch.TextChanged += (_, _) => { _components.ItemsSource = ComponentCatalog.All.Where(c => c.Name.Contains(_componentSearch.Text ?? "", StringComparison.OrdinalIgnoreCase)).ToArray(); _components.SelectedIndex = 0; };
        _caseSearch.TextChanged += (_, _) => FilterCases();
        _components.SelectedIndex = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        timer.Tick += (_, _) => RefreshValue();
        AttachedToVisualTree += (_, _) => timer.Start();
        DetachedFromVisualTree += (_, _) => { timer.Stop(); SampleData.Log = _ => { }; CloseCurrent(); };
    }

    private static Button ActionButton(string text, Action action)
    {
        var button = new Button { Content = text, Margin = new Thickness(0, 0, 8, 4) };
        button.Click += (_, _) => action(); return button;
    }
    private void SelectComponent()
    {
        if (_components.SelectedItem is not ComponentDefinition component) return;
        _heading.Text = component.Name;
        _allCases = component.Cases().Concat(IntegrationCases.For(component.Name)).ToArray();
        FilterCases();
    }
    private void FilterCases()
    {
        _changing = true;
        _cases.ItemsSource = _allCases.Where(c => (_scope.SelectedIndex == 2 ||
            (_scope.SelectedIndex == 1 ? c.Kind.StartsWith("Inherited") : !c.Kind.StartsWith("Inherited"))) &&
            (c.Property + " " + c.Id + " " + c.Code).Contains(_caseSearch.Text ?? "", StringComparison.OrdinalIgnoreCase)).ToArray();
        _cases.SelectedIndex = 0;
        _changing = false; ShowCase();
    }
    private void Move(int offset)
    {
        var count = _cases.ItemCount;
        if (count > 0) _cases.SelectedIndex = (_cases.SelectedIndex + offset + count) % count;
    }
    private void CloseCurrent()
    {
        _recording = false;
        if (_instance is FlyoutBase flyout) flyout.Hide();
        if (_instance is global::AvaloniaControls.Kit.Controls.Sheet sheet) sheet.IsOpen = false;
        if (_instance is global::AvaloniaControls.Kit.Controls.Dialog dialog) dialog.IsOpen = false;
        _preview.Child = null;
        _instance = null;
    }
    private void ShowCase()
    {
        CloseCurrent(); _log.Clear(); _events.Text = "";
        if (_components.SelectedItem is not ComponentDefinition component || _cases.SelectedItem is not VerificationCase example) { _instruction.Text = "No matching examples."; return; }
        _instruction.Text = example.Kind + " · " + example.Expectation;
        _code.ShowExample(component, example);
        SampleData.Log = Log;
        _notes.Text = _results.TryGetValue(Key(component.Name, example.Id), out var saved) ? saved.Notes : "";
        _status.Text = saved is null ? "Untested — mark a result after checking this example." : $"{saved.Status} · {saved.At:g}";
        try
        {
            _instance = example.CreateOverride?.Invoke() ?? component.Create();
            component.WireEvents(_instance, text => { if (_recording) Log(text); });
            if (_instance is FlyoutBase flyout)
            {
                var trigger = new Button { Content = "Open " + component.Name };
                trigger.Click += (_, _) => flyout.ShowAt(trigger); _preview.Child = trigger;
            }
            else if (_instance is Control control)
            {
                var host = new Grid { MinHeight = 220 };
                host.Children.Add(SampleHost.Wrap(control));
                if (control is global::AvaloniaControls.Kit.Controls.Sheet sheet)
                {
                    var open = ActionButton("Open sheet", () => sheet.IsOpen = true); host.Children.Insert(0, open);
                }
                if (control is global::AvaloniaControls.Kit.Controls.Dialog dialog)
                {
                    var open = ActionButton("Open dialog", () => dialog.IsOpen = true); host.Children.Insert(0, open);
                }
                _preview.Child = host;
                control.PropertyChanged += (_, change) => { if (_recording && change.Property.Name is not "Bounds" and not "DesiredSize" and not "IsMeasureValid" and not "IsArrangeValid") Log($"{change.Property.Name}: {Format(change.NewValue)}"); };
                control.AddHandler(InputElement.PointerPressedEvent, (_, _) => Log("PointerPressed"), handledEventsToo: true);
                control.AddHandler(InputElement.KeyDownEvent, (_, e) => Log("KeyDown: " + e.Key), handledEventsToo: true);
            }
            example.Apply(_instance);
            _recording = true;
            RefreshValue();
        }
        catch (Exception error)
        {
            _recording = false;
            _preview.Child = new TextBlock { Text = error.ToString(), TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Crimson };
            _value.Text = "Example failed to initialize. Record Fail or Blocked and inspect the code.";
            Log(error.Message);
        }
    }
    private void RefreshValue()
    {
        if (_instance is null || _cases.SelectedItem is not VerificationCase example) return;
        try { _value.Text = $"{example.Property} = {Format(example.Read(_instance))}"; }
        catch (Exception error) { _value.Text = "Read failed: " + error.Message; }
    }
    private void Log(string text)
    {
        _log.Enqueue($"{DateTime.Now:HH:mm:ss} {text}"); while (_log.Count > 40) _log.Dequeue();
        _events.Text = string.Join(Environment.NewLine, _log);
    }
    private void Record(string status)
    {
        if (_components.SelectedItem is not ComponentDefinition component || _cases.SelectedItem is not VerificationCase example) return;
        var result = new ManualResult(component.Name, example.Id, Platform(), status, _notes.Text ?? "", DateTimeOffset.Now);
        _results[Key(component.Name, example.Id)] = result;
        _status.Text = $"{status} · {result.At:g} · {_results.Count} results recorded in this session. Export before closing.";
    }
    private async void ExportResults()
    {
        static string Clean(string value) => value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        var text = new StringBuilder("Component\tExample\tPlatform\tStatus\tNotes\tAt\n");
        foreach (var row in _results.Values.OrderBy(r => r.Component).ThenBy(r => r.Example)) text.AppendLine($"{row.Component}\t{row.Example}\t{row.Platform}\t{row.Status}\t{Clean(row.Notes)}\t{row.At:O}");
        _export.Text = text.ToString(); _export.IsVisible = true;
        try
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) { await clipboard.SetTextAsync(text.ToString()); _status.Text = "Results copied as TSV. Paste into a file or spreadsheet. They are also shown below."; }
            else _status.Text = "Select and copy the results below.";
        }
        catch (Exception error) { _status.Text = "Copy the results below; clipboard unavailable: " + error.Message; }
    }
    private static string Key(string component, string id) => component + "/" + id;
    public static string Platform() => OperatingSystem.IsBrowser() ? "Browser" : OperatingSystem.IsAndroid() ? "Android" : OperatingSystem.IsIOS() ? "iOS" : "Desktop";
    public static string Format(object? value) => value switch
    {
        null => "null",
        string text => text,
        IEnumerable items => "[" + string.Join(", ", items.Cast<object?>().Take(12).Select(item => item?.ToString() ?? "null")) + "]",
        _ => value.ToString() ?? value.GetType().Name
    };
}
