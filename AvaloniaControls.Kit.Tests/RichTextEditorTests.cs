using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>The editor's wiring: commands, shortcuts, the preview and the adaptive layout.</summary>
public class RichTextEditorTests
{
    [AvaloniaFact]
    public void A_toolbar_command_edits_the_text_through_the_selection()
    {
        var editor = Show(new RichTextEditor { Text = "make this bold", Width = 400 });
        var box = Box(editor);

        box.SelectionStart = 5;
        box.SelectionEnd = 9;
        editor.ToggleBold();

        Assert.Equal("make **this** bold", editor.Text);
    }

    [AvaloniaFact]
    public void A_backwards_selection_is_handled_the_same_way()
    {
        var editor = Show(new RichTextEditor { Text = "make this bold", Width = 400 });
        var box = Box(editor);

        // Dragging right to left reports the ends the other way round.
        box.SelectionStart = 9;
        box.SelectionEnd = 5;
        editor.ToggleItalic();

        Assert.Equal("make *this* bold", editor.Text);
    }

    [AvaloniaTheory]
    [InlineData(Key.B, "**bold**")]
    [InlineData(Key.I, "*bold*")]
    public void Shortcuts_work_with_the_toolbar_hidden(Key key, string expected)
    {
        var editor = Show(new RichTextEditor { Text = "bold", ShowToolbar = false, Width = 400 });
        var box = Box(editor);

        box.SelectionStart = 0;
        box.SelectionEnd = 4;

        editor.RaiseEvent(new KeyEventArgs
        {
            RoutedEvent = InputElement.KeyDownEvent,
            Key = key,
            KeyModifiers = KeyModifiers.Control,
        });

        Assert.Equal(expected, editor.Text);
    }

    [AvaloniaFact]
    public void A_read_only_editor_ignores_formatting_commands()
    {
        var editor = Show(new RichTextEditor { Text = "leave me", IsReadOnly = true, Width = 400 });
        var box = Box(editor);

        box.SelectionStart = 0;
        box.SelectionEnd = 5;
        editor.ToggleBold();

        Assert.Equal("leave me", editor.Text);
    }

    [AvaloniaFact]
    public void The_preview_is_rebuilt_from_the_text()
    {
        var editor = Show(new RichTextEditor { Text = "# Heading\n\nSome **bold** text.", Width = 400 });

        var blocks = editor.Preview!.GetVisualDescendants().OfType<TextBlock>().ToList();

        Assert.NotEmpty(blocks);
        Assert.Contains(blocks, block => block.Inlines?.Text?.Contains("Heading") == true);
        Assert.Contains(blocks, block => block.Inlines?.Text?.Contains("bold") == true);

        // The markers themselves are consumed, not shown.
        Assert.DoesNotContain(blocks, block => block.Inlines?.Text?.Contains("**") == true);
    }

    [AvaloniaFact]
    public void Word_count_follows_the_text()
    {
        var editor = new RichTextEditor();
        Assert.Equal(0, editor.WordCount);

        editor.Text = "one two three";
        Assert.Equal(3, editor.WordCount);

        editor.Text = "   ";
        Assert.Equal(0, editor.WordCount);
    }

    [AvaloniaFact]
    public void Tools_decides_which_buttons_exist()
    {
        var editor = Show(new RichTextEditor
        {
            Tools = RichTextTools.Bold | RichTextTools.Link,
            Width = 400,
        });

        Assert.True(editor.HasTool(RichTextTools.Bold));
        Assert.False(editor.HasTool(RichTextTools.Heading));

        var visible = editor.GetVisualDescendants()
            .OfType<Avalonia.Controls.Button>()
            .Count(button => button.Name?.StartsWith("PART_", StringComparison.Ordinal) == true && button.IsVisible);

        Assert.Equal(2, visible);
    }

    [AvaloniaFact]
    public void No_tools_leaves_no_toolbar()
    {
        var editor = Show(new RichTextEditor { Tools = RichTextTools.None, Width = 400 });

        Assert.DoesNotContain(":toolbar", editor.Classes);
    }

    /// <summary>
    /// A split editor in a narrow window has to stack, or each pane gets half of not enough.
    /// </summary>
    [AvaloniaFact]
    public void A_narrow_split_stacks_instead_of_halving()
    {
        var wide = Show(new RichTextEditor { Mode = RichTextEditorMode.Split, Width = 800 });
        Assert.DoesNotContain(":stacked", wide.Classes);

        var narrow = Show(new RichTextEditor { Mode = RichTextEditorMode.Split, Width = 380 });
        Assert.Contains(":stacked", narrow.Classes);
    }

    /// <summary>
    /// The preview once measured itself against the whole editor and was then arranged into half of
    /// it, so wrapped paragraphs ran past the edge of their pane.
    /// </summary>
    [AvaloniaFact]
    public void The_preview_fits_inside_its_pane()
    {
        var editor = Show(new RichTextEditor
        {
            Mode = RichTextEditorMode.Split,
            Width = 760,
            MinLines = 12,
            Text = "The sheet now closes when you drag it down, and the dropdown's list inherits that for free.",
        });

        var host = editor.GetVisualDescendants().OfType<Control>().First(c => c.Name == "PART_Preview");
        var widest = editor.Preview!.GetVisualDescendants().OfType<TextBlock>().Max(block => block.Bounds.Width);

        Assert.True(widest <= host.Bounds.Width, $"A preview block is {widest} wide inside a {host.Bounds.Width} pane.");
    }

    [AvaloniaFact]
    public void Touch_raises_the_toolbar_buttons_to_the_touch_floor()
    {
        var editor = new RichTextEditor { Width = 400 };
        var host = new StackPanel { Children = { editor } };
        Show(host);

        var bold = editor.GetVisualDescendants()
            .OfType<Avalonia.Controls.Button>()
            .First(button => button.Name == "PART_Bold");

        Assert.Equal(30, bold.Width);

        KitAdaptive.SetInputMode(host, InputMode.Touch);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(44, bold.Width);
    }

    /// <summary>
    /// The test that was missing. Every other one here sets the selection and calls the command
    /// directly, which skips the part that actually broke: pressing a toolbar button is a pointer
    /// press, and a pointer press moves focus. A text box that loses focus drops its selection, so
    /// the command fell back to the word under the caret and quietly did the wrong thing.
    /// </summary>
    [AvaloniaFact]
    public void Clicking_a_toolbar_button_formats_the_whole_selection()
    {
        var editor = new RichTextEditor { Width = 500 };
        var window = ShowInWindow(editor);
        var box = Box(editor);

        box.Focus();
        Dispatcher.UIThread.RunJobs();
        box.SelectAll();
        window.KeyTextInput("alpha beta gamma");
        Dispatcher.UIThread.RunJobs();

        // Two words, so a collapsed selection would format only the first one.
        box.SelectionStart = 0;
        box.SelectionEnd = 10;
        Dispatcher.UIThread.RunJobs();

        Click(window, Tool(editor, "PART_Bold"));

        Assert.Equal("**alpha beta** gamma", editor.Text);
        Assert.Equal("**alpha beta** gamma", box.Text);
    }

    [AvaloniaFact]
    public void A_toolbar_button_does_not_take_focus_from_the_editor()
    {
        var editor = new RichTextEditor { Width = 500, Text = "alpha beta gamma" };
        var window = ShowInWindow(editor);
        var box = Box(editor);

        box.Focus();
        Dispatcher.UIThread.RunJobs();
        box.SelectionStart = 0;
        box.SelectionEnd = 10;

        var bold = Tool(editor, "PART_Bold");
        Assert.False(bold.Focusable, "A toolbar button must not be focusable.");

        var at = ((Visual)bold).TranslatePoint(new Point(bold.Bounds.Width / 2, bold.Bounds.Height / 2), window)!.Value;
        window.MouseDown(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.True(box.IsFocused, "The editor lost focus to the toolbar.");
        Assert.Equal(10, box.SelectionEnd);

        window.MouseUp(at, MouseButton.Left);
    }

    [AvaloniaFact]
    public void Pressing_the_same_button_again_takes_the_formatting_off()
    {
        var editor = new RichTextEditor { Width = 500, Text = "alpha beta gamma" };
        var window = ShowInWindow(editor);
        var box = Box(editor);

        box.Focus();
        Dispatcher.UIThread.RunJobs();
        box.SelectionStart = 0;
        box.SelectionEnd = 10;

        Click(window, Tool(editor, "PART_Bold"));
        Assert.Equal("**alpha beta** gamma", editor.Text);

        Click(window, Tool(editor, "PART_Bold"));
        Assert.Equal("alpha beta gamma", editor.Text);
    }

    private static Avalonia.Controls.Button Tool(RichTextEditor editor, string name) =>
        editor.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(button => button.Name == name);

    private static void Click(Window window, Control target)
    {
        var at = ((Visual)target).TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;

        window.MouseDown(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private static Window ShowInWindow(Control content)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = 900,
            Height = 600,
            Content = content,
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.CaptureRenderedFrame();
        return window;
    }

    private static TextBox Box(RichTextEditor editor) =>
        editor.GetVisualDescendants().OfType<TextBox>().First(box => box.Name == "PART_Editor");

    private static T Show<T>(T content) where T : Control
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = 900,
            Height = 600,
            Content = content,
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.CaptureRenderedFrame();
        return content;
    }
}
