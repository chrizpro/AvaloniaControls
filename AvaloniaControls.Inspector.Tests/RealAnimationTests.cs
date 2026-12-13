using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

public sealed class RealAnimationTests
{
    private static void Run(int ms)
    {
        // The headless render timer drives animations at 60 fps.
        for (var i = 0; i < ms / 16 + 2; i++) { AvaloniaHeadlessPlatform.ForceRenderTimerTick(); Dispatcher.UIThread.RunJobs(); }
    }

    [AvaloniaFact]
    public void A_real_transition_on_the_selected_control_produces_one_animation_entry()
    {
        var button = new Button { Name = "Fade", Width = 200, Opacity = 1 };
        button.Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(300) }];
        var window = new Window { Content = button };
        window.Show();
        using var session = new InspectionSession(window);
        session.Select(button);
        var priorities = new List<string>();
        button.PropertyChanged += (_, e) => { if (e.Property == Visual.OpacityProperty) priorities.Add(e.Priority.ToString()); };
        button.Opacity = 0.2;
        Run(500);
        var entries = session.Changes.Where(change => change.Property == "Opacity").ToArray();
        Assert.True(entries.Any(entry => entry.IsAnimation),
            $"priorities seen: {string.Join(",", priorities.Distinct())}; entries: {string.Join(" | ", entries.Select(e => e.ToString() + " anim=" + e.IsAnimation))}");
        window.Close();
    }

    [AvaloniaFact]
    public void A_real_keyframe_animation_on_the_selected_control_produces_an_animation_entry()
    {
        var box = new Border { Name = "Pulse", Width = 50, Height = 50, Classes = { "pulse" } };
        var window = new Window { Content = box };
        window.Styles.Add(new Style(x => x.OfType<Border>().Class("pulse").Class("pulsing"))
        {
            Animations =
            {
                new Avalonia.Animation.Animation
                {
                    Duration = TimeSpan.FromMilliseconds(300), IterationCount = new IterationCount(2),
                    Children =
                    {
                        new KeyFrame { Cue = new Cue(0), Setters = { new Setter(Visual.OpacityProperty, 1d) } },
                        new KeyFrame { Cue = new Cue(1), Setters = { new Setter(Visual.OpacityProperty, 0.2d) } }
                    }
                }
            }
        });
        window.Show();
        using var session = new InspectionSession(window);
        session.Select(box);
        var priorities = new List<string>();
        box.PropertyChanged += (_, e) => { if (e.Property == Visual.OpacityProperty) priorities.Add(e.Priority.ToString()); };
        box.Classes.Add("pulsing");
        Run(800);
        var entries = session.Changes.Where(change => change.Property == "Opacity").ToArray();
        Assert.True(entries.Any(entry => entry.IsAnimation),
            $"priorities seen: {string.Join(",", priorities.Distinct())} count={priorities.Count}; entries: {string.Join(" | ", entries.Select(e => e.ToString() + " anim=" + e.IsAnimation))}");
        window.Close();
    }
    [AvaloniaFact]
    public void Animations_on_unselected_controls_appear_in_the_timeline_once_per_run()
    {
        var fade = new Button { Name = "Fade", Width = 200 };
        fade.Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(300) },
                            new DoubleTransition { Property = Layoutable.WidthProperty, Duration = TimeSpan.FromMilliseconds(300) }];
        var other = new Button { Name = "Other" };
        var window = new Window { Content = new StackPanel { Children = { fade, other } } };
        window.Show();
        window.OpenInspector();
        var inspector = Assert.Single(window.OwnedWindows.OfType<InspectorWindow>());
        Dispatcher.UIThread.RunJobs();
        // Window stays selected: the animated button is not.
        fade.Opacity = 0.2;
        fade.Width = 120;
        Run(500);
        var timeline = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(inspector).OfType<ListBox>()
            .First(list => list.ItemsSource is IEnumerable<InspectionChange>);
        var animations = timeline.Items.OfType<InspectionChange>().Where(change => change.IsAnimation).ToArray();
        var opacity = Assert.Single(animations, change => change.Property == "Opacity");
        Assert.Equal("Button #Fade", opacity.Source);
        Assert.Equal("0.2", opacity.Value);
        var width = Assert.Single(animations, change => change.Property == "Width");
        Assert.Equal("120", width.Value);
        window.Close();
    }
}
