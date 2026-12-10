using System.Globalization;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitSlider = AvaloniaControls.Kit.Controls.Slider;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Behavior of the slider that a snapshot cannot show.</summary>
public class SliderTests
{
    [AvaloniaFact]
    public void Intent_methods_apply_policy_and_report_commits()
    {
        var slider = new KitSlider { Minimum = 0, Maximum = 10, Value = 2, SmallChange = 2, CanChangeValue = value => value != 6 };
        var commits = 0;
        slider.ValueCommitted += (_, _) => commits++;

        Assert.True(slider.Increase());
        Assert.Equal(4, slider.Value);
        Assert.False(slider.Increase());
        Assert.Equal(1, commits);
    }
    private static (Window Window, KitSlider Slider, Control Track) ShowRange(Action<KitSlider>? configure = null)
    {
        var slider = new KitSlider { IsRange = true, Value = 25, UpperValue = 75, Width = 300 };
        configure?.Invoke(slider);
        var window = new Window { Width = 400, Height = 200, Content = new StackPanel { Children = { slider } } };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var track = slider.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "PART_RangeTrack");
        return (window, slider, track);
    }

    [AvaloniaFact]
    public void A_range_slider_shows_its_range_track_and_reads_out_both_ends()
    {
        var (_, slider, track) = ShowRange(s => s.ShowValue = true);

        Assert.True(track.IsVisible);
        Assert.Equal(new SliderRange(25, 75), slider.Range);
        Assert.Equal("25 – 75", slider.DisplayValue);
        Assert.Contains(":range", slider.Classes);

        slider.IsRange = false;
        Dispatcher.UIThread.RunJobs();
        Assert.False(track.IsVisible);
        Assert.Equal("25", slider.DisplayValue);
    }

    [AvaloniaFact]
    public void Dragging_the_upper_thumb_moves_only_the_upper_value_and_commits_once()
    {
        var (window, slider, track) = ShowRange();
        var commits = new List<SliderRange>();
        slider.RangeCommitted += (_, e) => commits.Add(e.Value);

        // The track draws its thumbs 12px in from each edge, so 75 sits 75% of the way along what is left.
        var y = track.Bounds.Height / 2;
        double X(double value) => 12 + value / 100 * (track.Bounds.Width - 24);
        var from = Avalonia.VisualExtensions.TranslatePoint(track, new Avalonia.Point(X(75), y), window)!.Value;
        var to = Avalonia.VisualExtensions.TranslatePoint(track, new Avalonia.Point(X(50), y), window)!.Value;

        window.MouseDown(from, Avalonia.Input.MouseButton.Left);
        window.MouseMove(to);
        window.MouseUp(to, Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(25, slider.Value);
        Assert.InRange(slider.UpperValue, 49, 51);
        Assert.Single(commits);
        Assert.Equal(slider.UpperValue, commits[0].End);
    }

    [AvaloniaFact]
    public void The_two_ends_never_come_closer_than_the_minimum_distance()
    {
        var (window, slider, track) = ShowRange(s => { s.MinimumDistance = 20; s.Value = 40; s.UpperValue = 70; });

        var y = track.Bounds.Height / 2;
        double X(double value) => 12 + value / 100 * (track.Bounds.Width - 24);
        var from = Avalonia.VisualExtensions.TranslatePoint(track, new Avalonia.Point(X(70), y), window)!.Value;
        var to = Avalonia.VisualExtensions.TranslatePoint(track, new Avalonia.Point(X(10), y), window)!.Value;

        window.MouseDown(from, Avalonia.Input.MouseButton.Left);
        window.MouseMove(to);
        window.MouseUp(to, Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(40, slider.Value);
        Assert.True(slider.UpperValue >= 60);
    }

    [AvaloniaFact]
    public void Display_value_uses_the_format_and_the_suffix()
    {
        var slider = new KitSlider { Minimum = 0, Maximum = 100, Value = 42 };
        Assert.Equal("42", slider.DisplayValue);

        slider.ValueSuffix = "%";
        Assert.Equal("42%", slider.DisplayValue);

        slider.ValueFormat = "0.0";
        Assert.Equal(42.0.ToString("0.0", CultureInfo.CurrentCulture) + "%", slider.DisplayValue);
    }

    [AvaloniaFact]
    public void Display_value_does_not_leak_floating_point_noise()
    {
        // The default format is "0.##" rather than the round-trip default precisely for this: a drag
        // that lands between two steps must not read as "42.000000000000004".
        var slider = new KitSlider { Minimum = 0, Maximum = 1, Value = 0.1 + 0.2 };

        Assert.Equal(0.3.ToString("0.##", CultureInfo.CurrentCulture), slider.DisplayValue);
    }

    [AvaloniaFact]
    public void Error_text_switches_the_appearance_and_replaces_the_helper()
    {
        var slider = new KitSlider { HelperText = "Applies to notifications." };

        Assert.Contains(":has-helper", slider.Classes);
        Assert.DoesNotContain(":error", slider.Classes);

        slider.ErrorText = "Too low.";

        Assert.Contains(":error", slider.Classes);
        Assert.Contains(":has-helper", slider.Classes);
    }

    [AvaloniaFact]
    public void Size_and_slots_drive_pseudo_classes()
    {
        var slider = new KitSlider { Size = ControlSize.Large, Label = "Volume", ShowTicks = true };

        Assert.Contains(":large", slider.Classes);
        Assert.Contains(":has-label", slider.Classes);
        Assert.Contains(":show-ticks", slider.Classes);
        Assert.DoesNotContain(":show-value", slider.Classes);

        slider.ShowValue = true;
        Assert.Contains(":show-value", slider.Classes);
    }

    [AvaloniaFact]
    public void Touch_grows_the_thumb_rather_than_only_its_hit_area()
    {
        var slider = new KitSlider { Width = 240, Minimum = 0, Maximum = 100, Value = 50 };
        var host = new StackPanel { Children = { slider } };
        Show(host);

        var thumb = Thumb(slider);
        Assert.Equal(18, thumb.Width);

        KitAdaptive.SetInputMode(host, InputMode.Touch);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(26, thumb.Width);
    }

    /// <summary>
    /// A regression guard for the vertical template. Everything in it is expressed along the
    /// horizontal axis and swapped by style, and the two ways that goes wrong — a track with no
    /// width, and a fill left center-aligned so it collapses to nothing — both render as a slider
    /// with no visible track at all.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(ControlSize.Small)]
    [InlineData(ControlSize.Medium)]
    [InlineData(ControlSize.Large)]
    public void A_vertical_slider_has_a_track_and_a_fill_at_every_size(ControlSize size)
    {
        var slider = new KitSlider
        {
            Orientation = Orientation.Vertical,
            Size = size,
            Height = 200,
            Minimum = 0,
            Maximum = 100,
            Value = 60,
        };

        Show(slider);

        Assert.Contains(":vertical", slider.Classes);

        var track = Part<Border>(slider, "TrackBackground");
        Assert.True(track.Bounds.Width > 0, "The vertical track has no width.");
        Assert.True(track.Bounds.Height > 100, "The vertical track did not stretch to the slider.");

        var fill = Part<RepeatButton>(slider, "PART_DecreaseButton");
        Assert.True(fill.Bounds.Width > 0, "The vertical fill has no width.");
        Assert.True(fill.Bounds.Height > 0, "The vertical fill collapsed to nothing.");
    }

    [AvaloniaFact]
    public void A_horizontal_slider_has_a_track_and_a_fill()
    {
        var slider = new KitSlider { Width = 240, Minimum = 0, Maximum = 100, Value = 60 };
        Show(slider);

        Assert.Contains(":horizontal", slider.Classes);

        var track = Part<Border>(slider, "TrackBackground");
        Assert.True(track.Bounds.Width > 100, "The horizontal track did not stretch.");
        Assert.True(track.Bounds.Height > 0, "The horizontal track has no height.");

        var fill = Part<RepeatButton>(slider, "PART_DecreaseButton");
        Assert.True(fill.Bounds.Width > 0, "The horizontal fill collapsed to nothing.");
    }

    [AvaloniaFact]
    public void The_value_bubble_only_appears_while_the_thumb_is_dragged()
    {
        var slider = new KitSlider { Width = 240, Minimum = 0, Maximum = 100, Value = 50 };
        Show(slider);

        var host = Part<Panel>(slider, "BubbleHost");
        Assert.False(host.IsVisible);

        // The pseudo-class is what the style keys off; the drag itself comes from the thumb.
        Assert.DoesNotContain(":dragging", slider.Classes);
    }

    private static Thumb Thumb(KitSlider slider) =>
        slider.GetVisualDescendants().OfType<Thumb>().First();

    private static T Part<T>(KitSlider slider, string name) where T : Control =>
        slider.GetVisualDescendants().OfType<T>().First(control => control.Name == name);

    private static void Show(Control content)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = 900,
            Height = 500,
            Content = content,
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.CaptureRenderedFrame();
    }
}
