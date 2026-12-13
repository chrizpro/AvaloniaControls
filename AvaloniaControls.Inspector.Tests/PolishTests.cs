using System.ComponentModel;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class PolishTests
{
    [AvaloniaFact]
    public async Task Network_entries_use_the_same_local_clock_as_property_entries()
    {
        var mocks = new InspectorHttpMocks();
        mocks.SetRules("""[{"url":"https://example.test/clock","status":200}]""");
        var window = new Window { Content = new Button { Name = "Save" } };
        window.Show();
        using var attachment = window.AttachInspector(new InspectorOptions { HttpMocks = mocks });
        window.OpenInspector();
        try
        {
            using var client = new HttpClient(mocks.CreateHandler());
            using var _ = await client.GetAsync("https://example.test/clock");
            Dispatcher.UIThread.RunJobs();
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            var network = Assert.Single(Timeline(inspector), entry => entry.Category == "Network");
            Assert.Equal(DateTimeOffset.Now.Offset, network.Time.Offset);
            Assert.InRange((DateTimeOffset.Now - network.Time).TotalSeconds, 0, 30);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Combined_flags_enum_values_can_be_edited_in_the_data_context()
    {
        var model = new Model();
        var text = new TextBlock { DataContext = model };
        using var session = new InspectionSession(text);
        session.Select(text);
        var sides = session.GetState().Single(row => row.Name == nameof(Model.Sides));
        Assert.True(session.TryEditState(sides, "Left, Top", out var error), error);
        Assert.Equal(Sides.Left | Sides.Top, model.Sides);
        var count = session.GetState().Single(row => row.Name == nameof(Model.Mode));
        Assert.False(session.TryEditState(count, "42", out _));
    }

    [AvaloniaTheory]
    [InlineData("Margin", "1,2,3,4")]
    [InlineData("Padding", "6")]
    [InlineData("CornerRadius", "4")]
    [InlineData("Background", "#FF336699")]
    [InlineData("BorderBrush", "Red")]
    public void Layout_and_brush_values_are_editable_and_round_trip(string name, string text)
    {
        var border = new Border();
        using var session = new InspectionSession(border);
        session.Select(border);
        var property = session.GetProperties().Single(p => p.Name == name);
        Assert.True(property.CanEdit);
        Assert.True(session.TryEdit(property.Property, text, out var error), error);
        var shown = InspectionSession.Format(border.GetValue(property.Property));
        Assert.True(session.TryEdit(property.Property, shown, out error), $"{shown}: {error}");
        Assert.Equal(shown, InspectionSession.Format(border.GetValue(property.Property)));
        session.Undo();
        session.Undo();
        Assert.Equal(InspectionSession.Format(property.Value), InspectionSession.Format(border.GetValue(property.Property)));
    }

    [AvaloniaFact]
    public void Brush_edit_produces_the_requested_color_and_null_clears_it()
    {
        var border = new Border { Background = Brushes.White };
        using var session = new InspectionSession(border);
        session.Select(border);
        Assert.True(session.TryEdit(Border.BackgroundProperty, "#FF336699", out _));
        Assert.Equal(Color.Parse("#336699"), Assert.IsAssignableFrom<ISolidColorBrush>(border.Background).Color);
        Assert.True(session.TryEdit(Border.BackgroundProperty, "null", out _));
        Assert.Null(border.Background);
        Assert.True(session.TryEdit(Control.MarginProperty, "1,2,3,4", out _));
        Assert.Equal(new Thickness(1, 2, 3, 4), border.Margin);
        Assert.False(session.TryEdit(Control.MarginProperty, "wide", out _));
        Assert.Equal(new Thickness(1, 2, 3, 4), border.Margin);
    }

    [AvaloniaFact]
    public void Animation_priority_changes_collapse_into_one_timeline_entry()
    {
        var border = new Border();
        using var session = new InspectionSession(border);
        session.Select(border);
        for (var step = 1; step <= 20; step++)
            border.SetValue(Visual.OpacityProperty, 1 - step / 40d, BindingPriority.Animation);
        var entry = Assert.Single(session.Changes, change => change.Property == "Opacity");
        Assert.Equal("1", entry.PreviousValue);
        Assert.Equal("0.5", entry.Value);
        border.Width = 10;
        border.Width = 20;
        Assert.Equal(2, session.Changes.Count(change => change.Property == "Width"));
    }

    [AvaloniaFact]
    public void Diagnostics_stop_without_a_capture_explains_what_to_do_and_export_can_be_copied()
    {
        var window = new Window { Content = new Button { Name = "Save" } };
        window.Show();
        window.OpenInspector();
        try
        {
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            Click(inspector, "Diagnostics");
            var diagnostics = Assert.Single(inspector.OwnedWindows, owned => owned.Title == "Diagnostics");
            Click(diagnostics, "Stop");
            var output = Output(diagnostics);
            Assert.Contains("no_capture", output.Text);
            Assert.DoesNotContain("trace_not_found", output.Text);

            Click(diagnostics, "Start capture");
            Click(diagnostics, "Stop");
            Click(diagnostics, "Export");
            Assert.Contains("\"traceId\"", Output(diagnostics).Text);
            Click(diagnostics, "Copy");
            Dispatcher.UIThread.RunJobs();
            var copied = TopLevel.GetTopLevel(diagnostics)!.Clipboard!.TryGetTextAsync().GetAwaiter().GetResult();
            Assert.Equal(Output(diagnostics).Text, copied);
        }
        finally { window.Close(); }
    }

    internal static IEnumerable<InspectionChange> Timeline(InspectorWindow inspector) =>
        ((IEnumerable<InspectionChange>)Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(),
            list => list.ItemsSource is IEnumerable<InspectionChange>).ItemsSource!).ToArray();

    private static TextBox Output(Window window) => Assert.Single(window.GetVisualDescendants().OfType<TextBox>(),
        box => box.IsReadOnly && box.AcceptsReturn);

    internal static void Click(Window window, string label) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, label))
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [Flags]
    public enum Sides { None = 0, Left = 1, Top = 2 }
    public enum Mode { Off, On }

    private sealed class Model : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private Sides _sides;
        public Sides Sides { get => _sides; set { _sides = value; PropertyChanged?.Invoke(this, new(nameof(Sides))); } }
        public Mode Mode { get; set; }
    }
}

public class ButtonStyleTests
{
    [AvaloniaFact]
    public void Every_inspector_button_uses_the_inspector_style()
    {
        var window = new Window { Content = new Button { Name = "Save" } };
        window.Show();
        window.OpenInspector(new InspectorOptions { HttpMocks = new InspectorHttpMocks() });
        try
        {
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            PolishTests.Click(inspector, "Diagnostics");
            PolishTests.Click(inspector, "Network");
            PolishTests.Click(inspector, "Assets");
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            string[] styled = ["inspector-action", "inspector-picker", "accent"];
            var plain = inspector.OwnedWindows.Prepend(inspector)
                .SelectMany(owner => Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(owner))
                .OfType<Avalonia.Controls.Primitives.ToggleButton>().Cast<Control>()
                .Concat(inspector.OwnedWindows.Prepend(inspector)
                    .SelectMany(owner => Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(owner)).OfType<Button>())
                .Where(button => button.TemplatedParent == null && !styled.Any(button.Classes.Contains))
                .Select(button => $"{(button as ContentControl)?.Content}")
                .Distinct().ToArray();
            Assert.Empty(plain);
        }
        finally { window.Close(); }
    }
}
