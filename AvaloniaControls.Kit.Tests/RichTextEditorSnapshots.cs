using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Figures for the RichTextEditor documentation page.</summary>
public class RichTextEditorSnapshots
{
    private const string Sample = """
        # Release notes

        The **sheet** now closes when you *drag it down*, and the dropdown's list
        inherits that for free.

        - Pointer-agnostic drag
        - Springs back under 35%
        - `IsOpen` binds two-way

        > Every figure on the site is a real frame.

        See the [adaptive axis](/guide/adaptive) for the rest.
        """;

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Split(string theme)
    {
        SnapshotHarness.CaptureFigure($"editor-split-{theme.ToLowerInvariant()}", theme, 820, 450, Host(
            new RichTextEditor
            {
                Label = "Release notes",
                Mode = RichTextEditorMode.Split,
                Text = Sample,
                HelperText = "Markdown. The preview follows a moment after you stop typing.",
                Width = 760,
                MinLines = 14,
            }));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Modes(string theme)
    {
        SnapshotHarness.CaptureFigure($"editor-modes-{theme.ToLowerInvariant()}", theme, 760, 330, Host(
            new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 16,
                Children =
                {
                    new RichTextEditor
                    {
                        Label = "Edit",
                        Text = "## Heading\n\nSource with a **toolbar** above it.",
                        Width = 330,
                        MinLines = 6,
                    },
                    new RichTextEditor
                    {
                        Label = "Preview",
                        Mode = RichTextEditorMode.Preview,
                        Text = "## Heading\n\nRendered, with `code` and *emphasis*.\n\n- A list item\n- And another",
                        Width = 330,
                        MinLines = 6,
                        ShowToolbar = false,
                    },
                },
            }));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Tools(string theme)
    {
        SnapshotHarness.CaptureFigure($"editor-tools-{theme.ToLowerInvariant()}", theme, 480, 260, Host(
            new StackPanel
            {
                Spacing = 16,
                Children =
                {
                    new RichTextEditor
                    {
                        Label = "Everything",
                        Mode = RichTextEditorMode.Edit,
                        Text = "The default toolbar.",
                        Width = 420,
                        MinLines = 2,
                    },
                    new RichTextEditor
                    {
                        Label = "Tools=\"Bold,Italic,Link\"",
                        Mode = RichTextEditorMode.Edit,
                        Tools = RichTextTools.Bold | RichTextTools.Italic | RichTextTools.Link,
                        Text = "A comment box does not need a heading button.",
                        Width = 420,
                        MinLines = 2,
                    },
                },
            }));
    }

    private static Border Host(Control content) => new()
    {
        Padding = new Thickness(20),
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        Child = content,
    };
}
