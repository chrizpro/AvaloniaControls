using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.Diagnostics;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public class SourceNavigationTests
{
    [AvaloniaFact]
    public void Compiled_xaml_identifies_the_exact_instance_of_a_repeated_type()
    {
        var view = new SourceView();
        var navigator = new SourceNavigator();
        var first = navigator.Resolve(view.FindControl<Button>("First")!, SourceTarget.XamlDeclaration);
        var second = navigator.Resolve(view.FindControl<Button>("Second")!, SourceTarget.XamlDeclaration);
        Assert.NotNull(first.Location);
        Assert.NotNull(second.Location);
        Assert.EndsWith("SourceView.axaml", second.Location.FilePath);
        Assert.Equal(5, first.Location.Line);
        Assert.Equal(6, second.Location.Line);
        Assert.Equal(first.Location.FilePath, second.Location.FilePath);
    }

    [AvaloniaFact]
    public void Class_and_datacontext_navigation_use_their_own_pdb_documents()
    {
        var view = new SourceView { DataContext = new SourceViewModel() };
        var navigator = new SourceNavigator();
        foreach (var (target, declaration) in new[] {
            (SourceTarget.ControlClass, "public partial class SourceView"),
            (SourceTarget.DataContextClass, "public sealed class SourceViewModel") })
        {
            var result = navigator.Resolve(view, target);
            Assert.NotNull(result.Location);
            Assert.EndsWith("SourceView.axaml.cs", result.Location.FilePath);
            Assert.StartsWith(declaration, File.ReadAllLines(result.Location.FilePath)[result.Location.Line - 1]);
        }
    }

    [AvaloniaFact]
    public void Unavailable_sources_and_context_report_useful_errors()
    {
        var navigator = new SourceNavigator();
        var button = new Button();
        Assert.Contains("no DataContext", navigator.Resolve(button, SourceTarget.DataContextClass).Error);
        Assert.Contains("No XAML source location", navigator.Resolve(button, SourceTarget.XamlDeclaration).Error);
        var external = navigator.Resolve(button, SourceTarget.ControlClass);
        Assert.Null(external.Location);
        Assert.NotNull(external.Error);
        XamlSourceInfo.SetXamlSourceInfo(button, new(23, 4, Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".axaml")));
        Assert.Contains("not available locally", navigator.Resolve(button, SourceTarget.XamlDeclaration).Error);
    }

    [AvaloniaFact]
    public void Moved_checkout_mapping_preserves_line_and_column()
    {
        var view = new SourceView();
        var button = view.FindControl<Button>("First")!;
        var original = new SourceNavigator().Resolve(button, SourceTarget.XamlDeclaration).Location!;
        XamlSourceInfo.SetXamlSourceInfo(button, new(8, 9, "/old-checkout/SourceView.axaml"));
        var navigator = new SourceNavigator(new() { ResolveSourcePath = _ => original.FilePath });
        Assert.Equal(new SourceLocation(original.FilePath, 8, 9), navigator.Resolve(button, SourceTarget.XamlDeclaration).Location);
    }

    [Fact]
    public void Rider_arguments_preserve_paths_as_a_single_argument()
    {
        var path = Path.Combine(Path.GetTempPath(), "source with spaces & symbols", "View.axaml");
        var info = SourceNavigator.CreateRiderStartInfo("rider64.exe", new(path, 27, 6));
        Assert.False(info.UseShellExecute);
        Assert.Equal(new[] { "--line", "27", "--column", "6", Path.GetFullPath(path) }, info.ArgumentList);
    }

    [AvaloniaFact]
    public void Failed_editor_launch_reports_error_without_throwing()
    {
        var source = new SourceNavigator().Resolve(new SourceView(), SourceTarget.XamlDeclaration).Location!;
        var navigator = new SourceNavigator(new() { RiderExecutablePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".exe") });
        Assert.False(navigator.TryOpen(source, out var error));
        Assert.Contains("Could not open source", error);
    }

    [AvaloniaFact]
    public void Right_click_selects_clicked_node_and_menu_opens_its_exact_source()
    {
        var opened = new List<SourceLocation>();
        var view = new SourceView { DataContext = new SourceViewModel() };
        var target = new Window { Content = view, Width = 400, Height = 200 };
        target.Show();
        var inspector = new InspectorWindow(target, new() { OpenSource = opened.Add });
        inspector.Show(target);
        Dispatcher.UIThread.RunJobs();
        var tree = inspector.GetVisualDescendants().OfType<TreeView>().Single();
        var root = Assert.IsType<ControlNode>(Assert.Single(tree.Items));
        tree.ExpandSubTree((TreeViewItem)tree.ContainerFromItem(root)!);
        inspector.UpdateLayout();
        var header = tree.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == "Button #Second");
        var position = header.TranslatePoint(new Point(5, 5), inspector)!.Value;
        inspector.MouseDown(position, MouseButton.Right);
        inspector.MouseUp(position, MouseButton.Right);
        Dispatcher.UIThread.RunJobs();
        Assert.Same(view.FindControl<Button>("Second"), Assert.IsType<ControlNode>(tree.SelectedItem).Control);
        var menu = tree.ContextMenu!;
        Assert.True(menu.IsOpen);
        var item = menu.Items.OfType<MenuItem>().Single(i => Equals(i.Header, "Go to XAML declaration"));
        item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Assert.Equal(6, Assert.Single(opened).Line);
        Assert.Contains(inspector.GetVisualDescendants().OfType<TextBlock>(), t => t.Text != null && t.Text.StartsWith("Opened "));
        menu.Close();
        target.Close();
    }
}
