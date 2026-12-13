using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(AvaloniaControls.Inspector.Tests.TestApp))]
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AvaloniaControls.Inspector.Tests;

public class TestApplication : Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());
}
public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp()
    {
        // Keep the developer's saved workbench settings out of test runs.
        Environment.SetEnvironmentVariable("AVALONIA_INSPECTOR_SETTINGS", "off");
        return AppBuilder.Configure<TestApplication>().UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
    }
}

public class InspectorTests
{
    [AvaloniaFact]
    public void Search_preserves_ancestor_path_and_visual_tree_contains_template_parts()
    {
        var button = new Button { Name = "Save", Content = "Save" };
        var panel = new StackPanel { Children = { button, new TextBlock { Text = "Other" } } };
        var window = new Window { Content = panel };
        window.Show();
        using var session = new InspectionSession(window);
        var tree = session.GetTree(search: "save");
        Assert.Same(button, Assert.Single(Assert.Single(tree.Children).Children).Control);
        Assert.True(Flatten(session.GetTree(InspectionTree.Visual)).Count() > Flatten(session.GetTree()).Count());
        window.Close();
    }

    [AvaloniaFact]
    public void Editing_and_undo_preserve_binding_updates()
    {
        var state = new State();
        var text = new TextBlock();
        text.Bind(TextBlock.TextProperty, new Binding(nameof(State.Name)) { Source = state });
        using var session = new InspectionSession(text);
        session.Select(text);
        Assert.True(session.TryEdit(TextBlock.TextProperty, "Edited", out _));
        Assert.Equal("Edited", text.Text);
        session.Undo();
        Assert.Equal("Initial", text.Text);
        state.Name = "Binding still works";
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Binding still works", text.Text);
        Assert.False(session.CanUndo);
    }

    [AvaloniaFact]
    public void Pinned_control_and_state_follow_changes_after_selection_moves()
    {
        var model = new State { Count = 8 };
        var first = new Button { Name = "First", Width = 40, DataContext = model };
        var second = new Button { Name = "Second", Width = 70 };
        using var session = new InspectionSession(new StackPanel { Children = { first, second } });
        session.Select(first);
        var width = Assert.IsType<InspectionWatch>(session.PinProperty(Control.WidthProperty));
        var count = Assert.IsType<InspectionWatch>(session.PinState(
            session.GetState().Single(row => row.Name == nameof(State.Count))));
        Assert.Same(width, session.PinProperty(Control.WidthProperty));
        session.Select(second);
        Assert.Equal(1, model.Subscribers);
        first.Width = 80;
        model.Count = 50;
        Assert.Equal("80", width.Value);
        Assert.Equal("40", width.PreviousValue);
        Assert.Equal("50", count.Value);
        var entry = Assert.Single(session.Changes, change => change.IsPinned && change.Property == nameof(State.Count));
        Assert.Equal("8", entry.PreviousValue);
        Assert.Contains(entry.Snapshot!.Watches, item => item.Name.EndsWith(".Width") && item.Value == "80");
        session.IsRecording = false;
        model.Count = 51;
        Assert.Equal("51", count.Value);
        Assert.Equal("50", entry.Value);
        session.Unpin(count);
        Assert.Equal(0, model.Subscribers);
        session.Unpin(width);
        first.Width = 90;
        Assert.Equal("80", width.Value);
    }

    [AvaloniaFact]
    public void Value_sources_show_the_winning_selector_through_pseudoclass_and_local_changes()
    {
        var card = new PseudoBorder { Name = "Card" };
        var window = new Window { Content = card };
        window.Styles.Add(new Style(s => s.OfType<PseudoBorder>().Name("Card"))
        {
            Setters = { new Setter(Control.WidthProperty, 120d) }
        });
        window.Styles.Add(new Style(s => s.OfType<PseudoBorder>().Name("Card").Class(":pointerover"))
        {
            Setters = { new Setter(Control.WidthProperty, 160d) }
        });
        window.Show();
        try
        {
            using var session = new InspectionSession(window);
            session.Select(card);
            IReadOnlyList<PropertySource> Sources() => session.ExplainProperty(Control.WidthProperty);
            Assert.EndsWith("#Card", Assert.Single(Sources(), item => item.Wins).Source);
            Assert.Contains(Sources(), item => !item.Active && item.Source.EndsWith(":pointerover"));
            card.SimulateHover();
            Assert.EndsWith("#Card:pointerover", Assert.Single(Sources(), item => item.Wins).Source);
            card.Width = 200;
            Assert.Equal("Local value", Assert.Single(Sources(), item => item.Wins).Priority);
            Assert.Contains(Sources(), item => item.Active && !item.Wins && item.Source.EndsWith(":pointerover"));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Layout_overlay_attaches_to_selected_control_without_capturing_input()
    {
        var card = new Border { Name = "Card", Margin = new Thickness(10), Padding = new Thickness(6) };
        var window = new Window { Content = card };
        window.Show();
        try
        {
            window.OpenInspector();
            var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
            var tree = Assert.Single(inspector.GetVisualDescendants().OfType<TreeView>());
            var root = Assert.Single(tree.ItemsSource!.Cast<ControlNode>());
            tree.SelectedItem = Assert.Single(root.Children);
            var toggle = Assert.Single(inspector.GetVisualDescendants().OfType<ToggleButton>(),
                button => Equals(button.Content, "Layout Overlay"));
            toggle.IsChecked = true;
            var layer = AdornerLayer.GetAdornerLayer(card);
            Assert.NotNull(layer);
            var adorner = Assert.Single(layer.Children, child => ReferenceEquals(AdornerLayer.GetAdornedElement(child), card));
            Assert.False(adorner.IsHitTestVisible);
            Assert.False(AdornerLayer.GetIsClipEnabled(adorner));
            using var capture = window.CaptureRenderedFrame();
            Assert.NotNull(capture);
            inspector.Close();
            Assert.DoesNotContain(layer.Children, child => ReferenceEquals(child, adorner));
        }
        finally { window.Close(); }
    }

    private sealed class PseudoBorder : Border
    {
        public void SimulateHover() => PseudoClasses.Add(":pointerover");
    }

    [AvaloniaFact]
    public void Property_details_report_effective_style_priority_and_current_value_override()
    {
        var button = new Button();
        var window = new Window { Content = button };
        window.Styles.Add(new Style(s => s.OfType<Button>())
        {
            Setters = { new Setter(Control.WidthProperty, 120d) }
        });
        window.Show();
        try
        {
            using var session = new InspectionSession(window);
            session.Select(button);
            InspectedProperty Width() => session.GetProperties().Single(p => p.Property == Control.WidthProperty);
            Assert.Equal("Style", Width().Source);
            Assert.False(Width().IsLocal);
            Assert.Equal(120d, Width().Value);
            Assert.True(session.TryEdit(Control.WidthProperty, "160", out _));
            Assert.True(Width().IsCurrentValueOverride);
            Assert.Equal("Style", Width().Source);
            Assert.Equal(160d, Width().Value);
            button.Width = 180;
            Assert.Equal("Local value", Width().Source);
            Assert.True(Width().IsLocal);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Invalid_input_and_readonly_properties_do_not_change_target()
    {
        var button = new Button { Width = 100 };
        using var session = new InspectionSession(button);
        session.Select(button);
        Assert.False(session.TryEdit(Control.WidthProperty, "oops", out var error));
        Assert.NotNull(error);
        Assert.Equal(100, button.Width);
        Assert.False(session.CanUndo);
        var readonlyProperty = session.GetProperties().First(p => p.Property.IsReadOnly);
        Assert.False(session.TryEdit(readonlyProperty.Property, "0", out _));
    }

    [AvaloniaFact]
    public void Timeline_is_bounded_and_pause_does_not_record()
    {
        var button = new Button();
        using var session = new InspectionSession(button, 2);
        session.Select(button);
        button.Width = 10; button.Width = 20; button.Width = 30;
        Assert.Equal(2, session.Changes.Count);
        Assert.EndsWith("30", session.Changes.Last().Value);
        session.IsRecording = false;
        button.Width = 40;
        Assert.Equal("30", session.Changes.Last().Value);
        session.ClearTimeline();
        Assert.Empty(session.Changes);
    }

    [AvaloniaFact]
    public void Handled_button_click_keeps_state_at_each_event()
    {
        var state = new State { Count = 8 };
        var button = new Button { Name = "IncrementButton" };
        button.Click += (_, args) => { state.Count++; args.Handled = true; };
        var target = new Window { DataContext = state, Content = button };
        target.Show();
        try
        {
            target.OpenInspector();
            var inspector = Assert.Single(target.OwnedWindows.OfType<InspectorWindow>());
            var timeline = Assert.Single(inspector.GetVisualDescendants().OfType<ListBox>(),
                list => list.ItemsSource is IEnumerable<InspectionChange>);
            var entries = (IEnumerable<InspectionChange>)timeline.ItemsSource!;
            button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            var clicks = entries.Where(entry => entry.Property == "Click").ToArray();
            Assert.Equal(2, clicks.Length);
            Assert.All(clicks, entry =>
            {
                Assert.True(entry.Handled);
                Assert.Equal("Button #IncrementButton", entry.Source);
            });
            timeline.SelectedItem = clicks[0];
            Assert.Contains(inspector.GetVisualDescendants().OfType<TextBlock>(),
                block => block.IsVisible && block.Text == $"Snapshot · {clicks[0].Time:HH:mm:ss.fff}");
            Assert.Equal("9", clicks[0].Snapshot!.State.Single(value => value.Name == nameof(State.Count)).Value);
            Assert.Equal("10", clicks[1].Snapshot!.State.Single(value => value.Name == nameof(State.Count)).Value);
            Assert.Equal(10, state.Count);
        }
        finally
        {
            target.Close();
        }
    }

    [AvaloniaFact]
    public void Replacing_context_and_selection_detaches_old_subscriptions()
    {
        var first = new State(); var second = new State();
        var button = new Button { DataContext = first };
        using var session = new InspectionSession(button);
        session.Select(button);
        Assert.Equal(1, first.Subscribers);
        button.DataContext = second;
        Assert.Equal(0, first.Subscribers);
        Assert.Equal(1, second.Subscribers);
        session.ClearTimeline();
        first.Name = "Old";
        Assert.Empty(session.Changes);
        second.Name = "Current";
        Assert.Single(session.Changes);
        session.Select(null);
        Assert.Equal(0, second.Subscribers);
        session.ClearTimeline();
        button.Width = 80;
        Assert.Empty(session.Changes);
    }

    [AvaloniaFact]
    public void Editing_data_context_updates_the_binding_and_undo_restores_it()
    {
        var state = new State { Count = 8 };
        var text = new TextBlock { DataContext = state };
        text.Bind(TextBlock.TextProperty, new Binding(nameof(State.Count)));
        using var session = new InspectionSession(text);
        session.Select(text);
        var properties = session.GetState();
        var count = properties.Single(p => p.Name == nameof(State.Count));
        Assert.True(count.CanEdit);
        Assert.False(properties.Single(p => p.Name == nameof(State.Subscribers)).CanEdit);
        Assert.False(session.TryEditState(count, "invalid", out _));
        Assert.True(session.TryEditState(count, "50", out _));
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(50, state.Count);
        Assert.Equal("50", text.Text);
        Assert.True(session.TryUndo(out _));
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(8, state.Count);
        Assert.Equal("8", text.Text);
        text.DataContext = new State();
        Assert.False(session.TryEditState(count, "50", out _));
    }

    [AvaloniaFact]
    public void State_getter_failures_are_visible_and_dispose_releases_state()
    {
        var state = new State();
        var button = new Button { DataContext = state };
        var session = new InspectionSession(button);
        session.Select(button);
        Assert.Contains(session.GetState(), p => p.Name == "Broken" && p.Value.Contains("getter failed"));
        session.Dispose(); session.Dispose();
        Assert.Equal(0, state.Subscribers);
        Assert.Throws<ObjectDisposedException>(() => session.GetProperties());
    }

    [AvaloniaFact]
    public void Attachment_is_idempotent_and_target_close_closes_inspector()
    {
        var target = new Window { Content = new Button { Content = "Save" } };
        target.Show();
        var attachment = target.AttachInspector();
        Assert.Same(attachment, target.AttachInspector());
        target.OpenInspector();
        var inspector = Assert.Single(target.OwnedWindows.OfType<InspectorWindow>());
        Assert.True(inspector.IsVisible);
        target.Close();
        Assert.False(inspector.IsVisible);
        attachment.Dispose();
    }

    [AvaloniaFact]
    public void Shortcut_opens_inspector_and_disposal_disables_it()
    {
        var target = new Window();
        target.Show();
        var attachment = target.AttachInspector();
        target.KeyPressQwerty(PhysicalKey.F12, RawInputModifiers.Control | RawInputModifiers.Shift);
        Assert.Single(target.OwnedWindows.OfType<InspectorWindow>());
        attachment.Dispose();
        Assert.Empty(target.OwnedWindows.OfType<InspectorWindow>());
        target.KeyPressQwerty(PhysicalKey.F12, RawInputModifiers.Control | RawInputModifiers.Shift);
        Assert.Empty(target.OwnedWindows.OfType<InspectorWindow>());
        target.Close();
    }

    [AvaloniaFact]
    public void Picker_selects_target_without_activating_button_and_workbench_renders()
    {
        var button = new Button { Name = "Save", Content = "Save settings", Width = 160, Height = 50 };
        var target = new Window { Width = 400, Height = 200, Content = button, DataContext = new State() };
        target.Show();
        target.OpenInspector();
        var inspector = Assert.Single(target.OwnedWindows.OfType<InspectorWindow>());
        Dispatcher.UIThread.RunJobs();
        var pick = inspector.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>()
            .First(b => Equals(b.Content, "Pick control"));
        pick.IsChecked = true;
        var clicks = 0;
        button.Click += (_, _) => clicks++;
        var point = button.TranslatePoint(new Point(10, 10), target)!.Value;
        target.MouseDown(point, MouseButton.Left);
        target.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(0, clicks);
        Assert.False(pick.IsChecked);
        Assert.Contains(inspector.GetVisualDescendants().OfType<TextBlock>(), t => t.FontSize == 20 && t.Text == "Button #Save");
        var properties = inspector.GetVisualDescendants().OfType<ListBox>()
            .First(list => list.Items.OfType<InspectedProperty>().Any());
        properties.SelectedItem = properties.Items.OfType<InspectedProperty>().First(p => p.Name == "Width");
        var editor = inspector.GetVisualDescendants().OfType<TextBox>()
            .First(text => text.Watermark == "New value (invariant culture)");
        editor.Text = "180";
        var apply = inspector.GetVisualDescendants().OfType<Button>().First(b => Equals(b.Content, "Apply"));
        Assert.True(apply.IsEnabled);
        apply.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(180, button.Width);
        Dispatcher.UIThread.RunJobs();
        properties.ScrollIntoView(properties.SelectedItem!);
        using var frame = inspector.CaptureRenderedFrame();
        Assert.NotNull(frame);
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../artifacts/inspector"));
        Directory.CreateDirectory(directory);
        frame.Save(Path.Combine(directory, "workbench.png"));
        target.Close();
    }

    private static IEnumerable<ControlNode> Flatten(ControlNode node) => new[] { node }.Concat(node.Children.SelectMany(Flatten));

    private sealed class State : INotifyPropertyChanged
    {
        private PropertyChangedEventHandler? _changed;
        public int Subscribers { get; private set; }
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { _changed += value; Subscribers++; }
            remove { _changed -= value; Subscribers--; }
        }
        private string _name = "Initial";
        private int _count;
        public string Name { get => _name; set { _name = value; _changed?.Invoke(this, new(nameof(Name))); } }
        public int Count { get => _count; set { _count = value; _changed?.Invoke(this, new(nameof(Count))); } }
        public string Broken => throw new InvalidOperationException("Example failure");
    }
}
