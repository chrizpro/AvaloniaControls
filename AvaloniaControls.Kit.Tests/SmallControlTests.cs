using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>The small controls whose documentation pages needed more to show than one state.</summary>
public class SmallControlTests
{
    private static void Show(Control content, double width = 400)
    {
        var window = new Window { Width = width, Height = 300, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Badge_count_is_capped_and_hides_at_zero()
    {
        var badge = new Badge { Count = 7 };
        Assert.Equal("7", badge.Content);

        badge.Count = 150;
        Assert.Equal("99+", badge.Content);

        badge.MaxCount = 9;
        Assert.Equal("9+", badge.Content);

        badge.Count = 0;
        Assert.Contains(":hidden", badge.Classes);

        badge.ShowZero = true;
        Assert.DoesNotContain(":hidden", badge.Classes);
        Assert.Equal("0", badge.Content);
    }

    [AvaloniaFact]
    public void Badge_variant_drives_its_pseudo_class()
    {
        var badge = new Badge { Variant = BadgeVariant.Success };
        Assert.Contains(":success", badge.Classes);
        Assert.DoesNotContain(":danger", badge.Classes);
    }

    [AvaloniaFact]
    public void A_badge_does_not_stretch_to_its_container()
    {
        // It once filled the height of a horizontal row, drawing a tall red bar instead of a pill.
        var badge = new Badge { Count = 3 };
        Show(new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Height = 200, Children = { badge } });

        Assert.True(badge.Bounds.Height < 30, $"Badge is {badge.Bounds.Height}px tall.");
    }

    [AvaloniaFact]
    public void Divider_label_applies_only_to_a_horizontal_divider()
    {
        var divider = new Divider { Label = "OR" };
        Assert.Contains(":has-label", divider.Classes);

        divider.Orientation = Avalonia.Layout.Orientation.Vertical;
        Assert.DoesNotContain(":has-label", divider.Classes);
    }

    [AvaloniaFact]
    public void Progress_fill_is_a_proportion_of_the_track_not_a_pixel_count()
    {
        var progress = new LinearProgress { Width = 300, Maximum = 200, Value = 50 };
        Show(new StackPanel { Children = { progress } });
        var fill = progress.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_Value");

        Assert.Equal(75, fill.Bounds.Width, 0);
        Assert.Equal("25%", progress.ValueText);

        progress.Value = 200;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(300, fill.Bounds.Width, 0);
    }

    [AvaloniaFact]
    public void Progress_header_shows_when_it_has_something_to_say()
    {
        var progress = new LinearProgress();
        Assert.DoesNotContain(":has-header", progress.Classes);

        progress.Label = "Uploading";
        Assert.Contains(":has-header", progress.Classes);
    }

    [AvaloniaFact]
    public void Switch_track_keeps_its_size_with_or_without_a_label()
    {
        var bare = new Switch();
        var labelled = new Switch { Content = "Notifications" };
        Show(new StackPanel { Children = { bare, labelled } });

        Border Track(Switch control) => control.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_Track");

        Assert.Equal(Track(bare).Bounds.Size, Track(labelled).Bounds.Size);
        Assert.True(labelled.Bounds.Width > bare.Bounds.Width);
    }

    private sealed class ProbeChart : ChartBase
    {
        public Avalonia.Media.IBrush Series => Primary;
    }

    [AvaloniaFact]
    public void Charts_draw_in_the_theme_colour_not_the_fallback()
    {
        // The lookup once checked only the chart's own resources, so every chart was royal blue.
        var chart = new ProbeChart();
        Show(new StackPanel { Children = { chart } });

        Assert.True(Avalonia.Application.Current!.TryFindResource("KitBrushPrimary", chart.ActualThemeVariant, out var primary));
        Assert.Same(primary, chart.Series);
    }

    [AvaloniaFact]
    public void Rating_draws_its_stars_without_depending_on_a_font()
    {
        var rating = new Rating { Value = 2, Maximum = 5 };
        Show(new StackPanel { Children = { rating } });

        var stars = rating.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().ToList();
        Assert.Equal(5, stars.Count);
        Assert.All(stars, star => Assert.NotNull(star.Fill));
        Assert.NotEqual(stars[1].Fill, stars[2].Fill);
    }
}
