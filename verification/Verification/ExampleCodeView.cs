using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Highlighting;

namespace AvaloniaControls.Verification;

// Read the exact compiled source rather than trying to reconstruct generated assignments.
public sealed class ExampleCodeView : UserControl
{
    private readonly TextEditor _editor = new()
    {
        IsReadOnly = true,
        ShowLineNumbers = true,
        FontFamily = new FontFamily("Cascadia Code,Consolas,Menlo,monospace"),
        FontSize = 13,
        SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("C#"),
        Background = Brushes.White,
        Foreground = Brushes.Black,
        Height = 300,
        HorizontalAlignment = HorizontalAlignment.Stretch
    };
    private readonly ComboBox _source = new()
    {
        ItemsSource = new[] { "Selected example", "Source file", "Shared setup", "Sample data" },
        SelectedIndex = 0,
        MinWidth = 170
    };
    private readonly TextBlock _path = new() { TextWrapping = TextWrapping.Wrap };
    private ComponentDefinition? _component;
    private VerificationCase? _example;

    public ExampleCodeView()
    {
        var copy = new Button { Content = "Copy code" };
        copy.Click += async (_, _) =>
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
                await clipboard.SetTextAsync(_editor.Text);
        };
        var toolbar = new WrapPanel();
        toolbar.Children.Add(_source);
        toolbar.Children.Add(copy);
        Content = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                new TextBlock { Text = "Example code · C#", FontWeight = FontWeight.Bold },
                toolbar, _path,
                new Border { BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Child = _editor },
                new TextBlock
                {
                    Text = "Source from this build. Edit the file in Rider and rebuild to change the running example.",
                    TextWrapping = TextWrapping.Wrap
                }
            }
        };
        _source.SelectionChanged += (_, _) => Refresh();
    }

    public void ShowExample(ComponentDefinition component, VerificationCase example)
    {
        _component = component;
        _example = example;
        Refresh();
    }

    private void Refresh()
    {
        if (_component is null || _example is null) return;
        var integration = _example.Id.StartsWith("Integration/", StringComparison.Ordinal);
        var file = _source.SelectedIndex switch
        {
            2 => "SampleSetup.cs",
            3 => "SampleData.cs",
            _ => integration ? "IntegrationCases.cs" : _component.Name + "Cases.cs"
        };
        _path.Text = "verification/Verification/" +
            (file.EndsWith("Cases.cs") && file != "IntegrationCases.cs" ? "Pages/" : "") + file;
        if (_source.SelectedIndex == 0)
        {
            // The full-file option is authoritative, including prerequisites and lambdas.
            _editor.Text = "// " + _component.Name + " · " + _example.Id + "\n" +
                "// Selected snippet; see Source file for the complete implementation.\n\n" + _example.Code;
            _editor.ScrollToHome();
            return;
        }
        using var stream = typeof(ExampleCodeView).Assembly.GetManifestResourceStream("Source/" + file);
        using var reader = stream is null ? null : new StreamReader(stream);
        _editor.Text = reader?.ReadToEnd() ?? "// Source unavailable. Rebuild the verification app.";
        var offset = _source.SelectedIndex == 1
            ? _editor.Text.IndexOf("\"" + _example.Id + "\"", StringComparison.Ordinal) : -1;
        _editor.ScrollToHome();
        if (offset >= 0)
        {
            _editor.Select(offset, _example.Id.Length + 2);
            _editor.ScrollToLine(_editor.Document.GetLineByOffset(offset).LineNumber);
        }
    }
}
