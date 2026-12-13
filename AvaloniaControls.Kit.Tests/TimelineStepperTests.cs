using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>The stepper mode of <see cref="Timeline"/>.</summary>
public class TimelineStepperTests
{
    private static Timeline Steps(int current = 1, Action<Timeline>? configure = null)
    {
        var timeline = new Timeline
        {
            Mode = TimelineMode.Stepper,
            CurrentIndex = current,
            Items =
            {
                new TimelineItem { Header = "Account" },
                new TimelineItem { Header = "Plan" },
                new TimelineItem { Header = "Payment" },
                new TimelineItem { Header = "Done" },
            },
        };
        configure?.Invoke(timeline);
        return timeline;
    }

    private static Window Show(Control content, double width = 520)
    {
        var window = new Window { Width = width, Height = 400, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static TimelineItem[] Items(Timeline timeline) => [.. timeline.Items.OfType<TimelineItem>()];

    [AvaloniaFact]
    public void An_events_timeline_has_no_step_state()
    {
        var timeline = new Timeline { Items = { new TimelineItem { Header = "Ordered" } } };
        Show(timeline);

        Assert.DoesNotContain(":stepper", Items(timeline)[0].Classes);
        Assert.DoesNotContain(":current", Items(timeline)[0].Classes);
        Assert.Equal("", Items(timeline)[0].StepText);
    }

    [AvaloniaFact]
    public void Steps_before_the_current_one_are_done_and_the_rest_are_upcoming()
    {
        var timeline = Steps(2);
        Show(timeline);
        var items = Items(timeline);

        Assert.Contains(":completed", items[0].Classes);
        Assert.Contains(":completed", items[1].Classes);
        Assert.Contains(":current", items[2].Classes);
        Assert.Contains(":upcoming", items[3].Classes);
        Assert.Equal(new[] { "✓", "✓", "3", "4" }, items.Select(item => item.StepText));
    }

    [AvaloniaFact]
    public void An_error_marks_a_step_without_changing_the_others()
    {
        var timeline = Steps(2);
        Show(timeline);
        var items = Items(timeline);

        items[1].HasError = true;
        Dispatcher.UIThread.RunJobs();

        Assert.Contains(":error", items[1].Classes);
        Assert.DoesNotContain(":completed", items[1].Classes);
        Assert.Equal("!", items[1].StepText);
        Assert.Contains(":completed", items[0].Classes);
    }

    [AvaloniaFact]
    public void Next_back_and_the_policy_move_the_current_step_and_report_it()
    {
        var timeline = Steps(0, t => t.CanMoveTo = index => index != 2);
        Show(timeline);
        var changes = new List<(int Previous, int Current)>();
        timeline.CurrentChanged += (_, e) => changes.Add((e.PreviousIndex, e.Index));

        Assert.True(timeline.Next());
        Assert.Equal(1, timeline.CurrentIndex);
        Assert.False(timeline.Next());
        Assert.False(timeline.CanGoNext);
        Assert.Equal(1, timeline.CurrentIndex);
        Assert.True(timeline.Back());
        Assert.False(timeline.Back());
        Assert.Equal(new[] { (0, 1), (1, 0) }, changes);
    }

    [AvaloniaFact]
    public void Complete_marks_every_step_done()
    {
        var timeline = Steps(0);
        Show(timeline);

        timeline.Complete();
        Dispatcher.UIThread.RunJobs();

        Assert.All(Items(timeline), item => Assert.Contains(":completed", item.Classes));
    }

    [AvaloniaFact]
    public void A_stepper_across_the_page_puts_every_step_on_one_row()
    {
        var timeline = Steps(1, t => t.Orientation = Orientation.Horizontal);
        Show(timeline, 640);
        var items = Items(timeline);

        Assert.Contains(":horizontal", timeline.Classes);
        Assert.Contains(":horizontal", items[0].Classes);
        var tops = items.Select(item => item.Bounds.Top).Distinct().ToList();
        Assert.Single(tops);
        Assert.True(items[3].Bounds.Left > items[0].Bounds.Left);
    }

    [AvaloniaFact]
    public void Pressing_a_step_makes_it_current_only_when_the_stepper_is_interactive()
    {
        var timeline = Steps(0);
        var window = Show(timeline);
        var target = Items(timeline)[2];
        var at = Avalonia.VisualExtensions.TranslatePoint(target, new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;

        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Assert.Equal(0, timeline.CurrentIndex);

        timeline.IsInteractive = true;
        Dispatcher.UIThread.RunJobs();
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Assert.Equal(2, timeline.CurrentIndex);
    }
}
