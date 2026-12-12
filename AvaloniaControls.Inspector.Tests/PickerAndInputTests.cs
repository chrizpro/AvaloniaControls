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

public sealed class PickerAndInputTests
{
    private static (Window target, InspectorWindow inspector) Open(Control content, double width = 500, double height = 3000)
    {
        var target = new Window { Width = width, Height = height, Content = content };
        target.Show();
        target.OpenInspector();
        var inspector = Assert.Single(target.OwnedWindows.OfType<InspectorWindow>());
        Dispatcher.UIThread.RunJobs();
        return (target, inspector);
    }

    private static ToggleButton Picker(InspectorWindow inspector) =>
        Assert.Single(inspector.GetVisualDescendants().OfType<ToggleButton>(), b => Equals(b.Content, "Pick control"));

    private static void Pick(Window target, InspectorWindow inspector, Control control)
    {
        Picker(inspector).IsChecked = true;
        var point = control.TranslatePoint(new Point(4, 4), target)!.Value;
        target.MouseMove(point);
        target.MouseDown(point, MouseButton.Left);
        target.MouseUp(point, MouseButton.Left);
        for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
        inspector.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Picking_a_deeply_nested_control_selects_and_reveals_its_tree_row()
    {
        // Many siblings push the picked control far below the tree's initial viewport.
        var panel = new StackPanel();
        for (var i = 0; i < 120; i++)
            panel.Children.Add(new Border { Name = $"Row{i}", Height = 20, Child = new TextBlock { Text = $"Row {i}" } });
        var deep = new Button { Name = "DeepButton", Content = "Deep", Height = 30 };
        panel.Children.Add(new Border { Name = "Outer", Child = new Border { Name = "Inner", Child = deep } });
        var (target, inspector) = Open(panel);

        Pick(target, inspector, deep);

        var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
        Assert.Same(deep, Assert.IsType<ControlNode>(tree.SelectedItem).Control);
        var row = Assert.Single(tree.GetVisualDescendants().OfType<TreeViewItem>(),
            item => item.DataContext is ControlNode node && node.Control == deep);
        Assert.True(row.IsSelected, "The picked control's tree row should be marked selected.");
        var viewer = tree.GetVisualDescendants().OfType<ScrollViewer>().First();
        var top = row.TranslatePoint(new Point(0, 0), viewer)!.Value.Y;
        Assert.InRange(top, 0, viewer.Viewport.Height - 1);
        target.Close();
    }

    [AvaloniaFact]
    public void Picking_twice_moves_the_tree_selection_to_the_new_control()
    {
        var first = new Button { Name = "First", Content = "First", Height = 40 };
        var second = new TextBox { Name = "Second", Height = 40 };
        var (target, inspector) = Open(new StackPanel { Children = { first, new Border { Child = second } } }, height: 400);

        Pick(target, inspector, first);
        Pick(target, inspector, second);

        var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
        Assert.Same(second, Assert.IsType<ControlNode>(tree.SelectedItem).Control);
        Assert.Single(tree.GetVisualDescendants().OfType<TreeViewItem>(), item => item.IsSelected);
        target.Close();
    }

    [AvaloniaFact]
    public void Key_down_entries_name_the_key_and_modifiers()
    {
        var box = new TextBox { Name = "Field" };
        var (target, inspector) = Open(box, height: 300);
        box.Focus();
        Dispatcher.UIThread.RunJobs();

        target.KeyPressQwerty(PhysicalKey.A, RawInputModifiers.None);
        target.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control | RawInputModifiers.Shift);
        Dispatcher.UIThread.RunJobs();

        var events = inspector.GetVisualDescendants().OfType<ListBox>()
            .First(list => list.ItemsSource is IEnumerable<InspectionChange>).Items.OfType<InspectionChange>()
            .Where(change => change.Property == "KeyDown").ToArray();
        Assert.Contains(events, change => change.Value == "A");
        Assert.Contains(events, change => change.Value == "Ctrl+Shift+S");
        Assert.Contains("Ctrl+Shift+S", events.Last().ToString());
        target.Close();
    }
}
