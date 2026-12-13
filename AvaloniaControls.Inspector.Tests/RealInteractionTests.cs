using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Inspector;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

/// <summary>Drives the workbench with real pointer and keyboard input, the way a person uses it.</summary>
public sealed class RealInteractionTests
{
    private static (Window target, InspectorWindow inspector) Open(Control content, double height = 400)
    {
        var target = new Window { Width = 500, Height = height, Content = content };
        target.Show();
        target.OpenInspector();
        var inspector = Assert.Single(target.OwnedWindows.OfType<InspectorWindow>());
        Pump(inspector);
        return (target, inspector);
    }

    private static void Pump(Window window)
    {
        for (var i = 0; i < 4; i++) Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static T Find<T>(InspectorWindow inspector, Func<T, bool> match) where T : Visual =>
        Assert.Single(inspector.GetVisualDescendants().OfType<T>(), new Predicate<T>(match));

    private static ToggleButton Picker(InspectorWindow inspector) => Find<ToggleButton>(inspector, b => Equals(b.Content, "Pick control"));
    private static string Header(InspectorWindow inspector) => Find<TextBlock>(inspector, t => t.FontSize == 20 && t.IsEffectivelyVisible).Text!;
    private static TreeView Tree(InspectorWindow inspector) => Find<TreeView>(inspector, _ => true);
    private static ListBox Timeline(InspectorWindow inspector) =>
        inspector.GetVisualDescendants().OfType<ListBox>().First(list => list.ItemsSource is IEnumerable<InspectionChange>);

    private static void Click(Window window, Visual visual, MouseButton button = MouseButton.Left)
    {
        var point = visual.TranslatePoint(new Point(visual.Bounds.Width / 2, visual.Bounds.Height / 2), window)!.Value;
        window.MouseMove(point);
        window.MouseDown(point, button);
        window.MouseUp(point, button);
        Pump(window);
    }

    private static void Type(Window window, string text)
    {
        window.KeyTextInput(text);
        Pump(window);
    }

    [AvaloniaFact]
    public void Hovering_in_pick_mode_outlines_the_hovered_control_not_the_window()
    {
        var a = new Button { Name = "A", Content = "A", Height = 40 };
        var b = new Button { Name = "B", Content = "B", Height = 40 };
        var (target, inspector) = Open(new StackPanel { Children = { a, b } });
        Picker(inspector).IsChecked = true;
        foreach (var control in new[] { a, b, a })
        {
            target.MouseMove(control.TranslatePoint(new Point(5, 5), target)!.Value);
            Pump(target);
            var adorner = Assert.Single(AdornerLayer.GetAdornerLayer(control)!.Children, c => c.GetType().Name == "LayoutAdorner");
            Assert.Same(control, AdornerLayer.GetAdornedElement(adorner));
        }
        target.Close();
    }

    [AvaloniaFact]
    public void Visual_tree_pick_selects_the_template_part_under_the_pointer()
    {
        var button = new Button { Name = "Save", Content = "Save", Height = 40, Width = 120 };
        var (target, inspector) = Open(new StackPanel { Children = { button } });
        Find<ComboBox>(inspector, c => c.ItemsSource is IEnumerable<InspectionTree>).SelectedItem = InspectionTree.Visual;
        Pump(inspector);
        Picker(inspector).IsChecked = true;
        Click(target, button);
        var picked = Assert.IsType<ControlNode>(Tree(inspector).SelectedItem).Control;
        Assert.True(picked == button || picked.GetVisualAncestors().Contains(button),
            $"Picked {picked.GetType().Name}, expected the button or one of its template parts.");
        target.Close();
    }

    [AvaloniaFact]
    public void Escape_in_the_app_cancels_picking_and_keeps_the_selection()
    {
        var button = new Button { Name = "Keep", Content = "Keep", Height = 40 };
        var (target, inspector) = Open(new StackPanel { Children = { button } });
        Picker(inspector).IsChecked = true;
        Click(target, button);
        Assert.Equal("Button #Keep", Header(inspector));
        Picker(inspector).IsChecked = true;
        target.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Pump(target);
        Assert.False(Picker(inspector).IsChecked);
        Assert.Equal("Button #Keep", Header(inspector));
        target.Close();
    }

    [AvaloniaFact]
    public void Picking_clears_a_tree_search_and_selects_the_control()
    {
        var a = new Button { Name = "Alpha", Content = "Alpha", Height = 40 };
        var b = new Button { Name = "Beta", Content = "Beta", Height = 40 };
        var (target, inspector) = Open(new StackPanel { Children = { a, b } });
        var search = Find<TextBox>(inspector, t => t.Watermark == "Find a control or #name");
        search.Text = "#Alpha";
        Pump(inspector);
        Picker(inspector).IsChecked = true;
        Click(target, b);
        Assert.Equal("", search.Text);
        Assert.Same(b, Assert.IsType<ControlNode>(Tree(inspector).SelectedItem).Control);
        target.Close();
    }

    [AvaloniaFact]
    public void Clicking_a_tree_row_selects_that_control()
    {
        var button = new Button { Name = "Row", Content = "Row", Height = 40 };
        var (target, inspector) = Open(new StackPanel { Children = { button } });
        Picker(inspector).IsChecked = true;
        Click(target, button);
        var row = Find<TreeViewItem>(inspector, item => item.DataContext is ControlNode { Control: StackPanel });
        Click(inspector, row.GetVisualDescendants().OfType<TextBlock>().First());
        Assert.Equal("StackPanel", Header(inspector));
        target.Close();
    }

    [AvaloniaFact]
    public void Typing_a_value_and_pressing_enter_applies_and_ctrl_z_undoes()
    {
        var button = new Button { Name = "Edit", Content = "Edit", Height = 40, Width = 100 };
        var (target, inspector) = Open(new StackPanel { Children = { button } });
        Picker(inspector).IsChecked = true;
        Click(target, button);
        var properties = inspector.GetVisualDescendants().OfType<ListBox>().First(l => l.Items.OfType<InspectedProperty>().Any());
        properties.SelectedItem = properties.Items.OfType<InspectedProperty>().First(p => p.Name == "Width");
        Pump(inspector);
        var editor = Find<TextBox>(inspector, t => t.Watermark == "New value (invariant culture)");
        editor.Focus();
        editor.SelectAll();
        Type(inspector, "150");
        inspector.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Pump(inspector);
        Assert.Equal(150, button.Width);
        // Click the Width row, as a person would, so focus leaves the editor's text box.
        var widthRow = properties.GetVisualDescendants().OfType<ListBoxItem>().First(i => i.DataContext is InspectedProperty { Name: "Width" });
        Click(inspector, widthRow);
        var focused = TopLevel.GetTopLevel(inspector)!.FocusManager!.GetFocusedElement();
        Assert.IsNotType<TextBox>(focused);
        inspector.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        Pump(inspector);
        Assert.Equal(100, button.Width);
        target.Close();
    }

    [AvaloniaFact]
    public void Input_filter_and_text_search_find_key_entries_by_chord()
    {
        var box = new TextBox { Name = "Field" };
        var (target, inspector) = Open(box);
        box.Focus();
        target.KeyPressQwerty(PhysicalKey.Q, RawInputModifiers.None);
        target.KeyPressQwerty(PhysicalKey.Delete, RawInputModifiers.Control);
        Pump(target);
        Find<ComboBox>(inspector, c => c.ItemsSource is IEnumerable<string> kinds && kinds.Contains("Input")).SelectedItem = "Input";
        Find<TextBox>(inspector, t => t.Watermark?.ToString()?.Contains("Filter events") == true || Avalonia.Automation.AutomationProperties.GetName(t) == "Filter events")
            .Text = "Ctrl+Delete";
        Pump(inspector);
        var visible = Timeline(inspector).Items.OfType<InspectionChange>().ToArray();
        var entry = Assert.Single(visible);
        Assert.Equal("KeyDown", entry.Property);
        var row = Timeline(inspector).GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToArray();
        Assert.Contains("KeyDown · Ctrl+Delete", row);
        target.Close();
    }

    [AvaloniaFact]
    public void Selecting_a_key_entry_shows_the_key_in_the_snapshot_and_back_to_live_returns()
    {
        var box = new TextBox { Name = "Field" };
        var (target, inspector) = Open(box);
        box.Focus();
        target.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.Shift);
        Pump(target);
        var timeline = Timeline(inspector);
        timeline.SelectedItem = timeline.Items.OfType<InspectionChange>().Last(change => change.Property == "KeyDown");
        Pump(inspector);
        Assert.Contains(inspector.GetVisualDescendants().OfType<TextBlock>(),
            t => t.IsEffectivelyVisible && t.Text?.StartsWith("KeyDown Shift+Enter from TextBox #Field") == true);
        Click(inspector, Find<Button>(inspector, b => Equals(b.Content, "Back to Live")));
        Assert.Null(timeline.SelectedItem);
        target.Close();
    }

    [AvaloniaFact]
    public void Pointer_press_entries_name_the_button()
    {
        var border = new Border { Name = "Pad", Height = 60, Background = Avalonia.Media.Brushes.Gray };
        var (target, inspector) = Open(new StackPanel { Children = { border } });
        Click(target, border, MouseButton.Right);
        var entry = Timeline(inspector).Items.OfType<InspectionChange>().Last(change => change.Property == "PointerPressed");
        Assert.Equal("Right", entry.Value);
        target.Close();
    }

    [AvaloniaFact]
    public void Picking_inside_a_scrolled_scroll_viewer_selects_the_visible_control()
    {
        var panel = new StackPanel();
        for (var i = 0; i < 40; i++) panel.Children.Add(new Button { Name = $"Item{i}", Content = $"Item {i}", Height = 30 });
        var viewer = new ScrollViewer { Height = 200, Content = panel };
        var (target, inspector) = Open(viewer);
        viewer.Offset = new Vector(0, 30 * 20);
        Pump(target);
        Picker(inspector).IsChecked = true;
        var point = viewer.TranslatePoint(new Point(20, 5), target)!.Value;
        target.MouseMove(point);
        target.MouseDown(point, MouseButton.Left);
        target.MouseUp(point, MouseButton.Left);
        Pump(target);
        Assert.Equal("Button #Item20", Header(inspector));
        target.Close();
    }

    [AvaloniaFact]
    public void Picking_a_list_item_selects_its_content_in_the_logical_tree()
    {
        var list = new ListBox { Name = "People", ItemsSource = new[] { "Ada", "Grace", "Linus" }, Height = 200 };
        var (target, inspector) = Open(list);
        var item = list.GetVisualDescendants().OfType<ListBoxItem>().ElementAt(1);
        Picker(inspector).IsChecked = true;
        Click(target, item);
        var picked = Assert.IsType<ControlNode>(Tree(inspector).SelectedItem).Control;
        Assert.True(picked == item || picked.GetVisualAncestors().Contains(item), $"Picked {picked.GetType().Name}");
        target.Close();
    }
}
