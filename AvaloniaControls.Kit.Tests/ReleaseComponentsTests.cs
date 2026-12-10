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
using KitCalendar = AvaloniaControls.Kit.Controls.Calendar;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Compare, MeterGroup, Calendar and Splitter.</summary>
public class ReleaseComponentsTests
{
    private static Window Show(Control content, double width = 400, double height = 300)
    {
        var window = new Window { Width = width, Height = height, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static Point Center(Visual target, Window window) =>
        Avalonia.VisualExtensions.TranslatePoint(target, new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;

    // ---- Compare ----

    private static Compare MakeCompare(Action<Compare>? configure = null)
    {
        var compare = new Compare
        {
            Width = 300, Height = 200, FirstLabel = "Before", SecondLabel = "After",
            First = new Border { Background = Avalonia.Media.Brushes.Red },
            Second = new Border { Background = Avalonia.Media.Brushes.Blue },
        };
        configure?.Invoke(compare);
        return compare;
    }

    [AvaloniaFact]
    public void Compare_clips_the_second_content_to_what_is_past_the_divider()
    {
        var compare = MakeCompare(c => c.Position = 0.25);
        Show(compare);

        var host = compare.GetVisualDescendants().OfType<Panel>().First(panel => panel.Name == "PART_SecondHost");
        var clip = Assert.IsType<Avalonia.Media.RectangleGeometry>(host.Clip);
        Assert.Equal(0.25 * compare.Bounds.Width, clip.Rect.X, 1);
        Assert.Equal(compare.Bounds.Width * 0.75, clip.Rect.Width, 1);
    }

    [AvaloniaFact]
    public void Compare_follows_the_pointer_and_reports_where_it_stopped()
    {
        var compare = MakeCompare();
        var window = Show(compare);
        CompareEventArgs? committed = null;
        compare.PositionCommitted += (_, e) => committed = e;
        var origin = Avalonia.VisualExtensions.TranslatePoint(compare, new Point(0, compare.Bounds.Height / 2), window)!.Value;

        window.MouseDown(origin + new Point(60, 0), MouseButton.Left);
        window.MouseMove(origin + new Point(225, 0));
        window.MouseUp(origin + new Point(225, 0), MouseButton.Left);

        Assert.Equal(0.75, compare.Position, 2);
        Assert.NotNull(committed);
        Assert.Equal(compare.Position, committed!.Position, 3);
    }

    [AvaloniaFact]
    public void Compare_moves_with_the_arrow_keys_for_its_orientation_and_ignores_the_others()
    {
        var compare = MakeCompare(c => c.KeyboardStep = 0.1);
        var window = Show(compare);
        compare.Focus();

        window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, null);
        Assert.Equal(0.6, compare.Position, 3);
        window.KeyPress(Key.Down, RawInputModifiers.None, PhysicalKey.ArrowDown, null);
        Assert.Equal(0.6, compare.Position, 3);

        compare.Orientation = Orientation.Vertical;
        Dispatcher.UIThread.RunJobs();
        window.KeyPress(Key.Up, RawInputModifiers.None, PhysicalKey.ArrowUp, null);
        Assert.Equal(0.5, compare.Position, 3);
        window.KeyPress(Key.Home, RawInputModifiers.None, PhysicalKey.Home, null);
        Assert.Equal(0, compare.Position);
    }

    [AvaloniaFact]
    public void A_read_only_compare_ignores_the_pointer_but_a_binding_can_still_move_it()
    {
        var compare = MakeCompare(c => c.IsReadOnly = true);
        var window = Show(compare);
        var origin = Avalonia.VisualExtensions.TranslatePoint(compare, new Point(0, 100), window)!.Value;

        window.MouseDown(origin + new Point(30, 0), MouseButton.Left);
        window.MouseUp(origin + new Point(30, 0), MouseButton.Left);
        Assert.Equal(0.5, compare.Position);

        compare.Position = 2; // coerced
        Assert.Equal(1, compare.Position);
    }

    // ---- MeterGroup ----

    [AvaloniaFact]
    public void MeterGroup_lists_each_item_in_its_legend_with_a_formatted_value()
    {
        var group = new MeterGroup
        {
            Width = 320, Maximum = 100, ValueSuffix = " GB",
            Items = { new MeterItem("Apps", 30), new MeterItem("Photos", 12.5) },
        };
        Show(group);

        var texts = group.GetVisualDescendants().OfType<TextBlock>().Select(block => block.Text).ToList();
        Assert.Contains("Apps", texts);
        Assert.Contains("30 GB", texts);
        Assert.Contains("12.5 GB", texts);
    }

    [AvaloniaFact]
    public void MeterGroup_updates_the_legend_when_an_item_changes_and_can_hide_it()
    {
        var item = new MeterItem("Apps", 30);
        var group = new MeterGroup { Width = 320, Items = { item } };
        Show(group);

        item.Value = 45;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains(group.GetVisualDescendants().OfType<TextBlock>(), block => block.Text == "45");

        group.LegendPlacement = MeterLegendPlacement.None;
        Dispatcher.UIThread.RunJobs();
        Assert.DoesNotContain(group.GetVisualDescendants().OfType<TextBlock>(), block => block.Text == "Apps");
    }

    [AvaloniaFact]
    public void MeterGroup_total_counts_negatives_as_zero()
    {
        var group = new MeterGroup { Items = { new MeterItem("A", 10), new MeterItem("B", -5), new MeterItem("C", 5) } };
        Assert.Equal(15, group.Total);
    }

    [AvaloniaFact]
    public void MeterGroup_puts_the_legend_beside_the_bar_when_asked()
    {
        var group = new MeterGroup { Width = 320, LegendPlacement = MeterLegendPlacement.End, Items = { new MeterItem("A", 10) } };
        Show(group);

        var legend = group.GetVisualDescendants().OfType<Panel>().First(panel => panel.Name == "PART_Legend");
        Assert.Equal(Dock.Right, DockPanel.GetDock(legend));
    }

    // ---- Splitter ----

    private static Splitter MakeSplitter(Action<Splitter>? configure = null)
    {
        var splitter = new Splitter
        {
            Width = 400, Height = 200,
            First = new Border { Background = Avalonia.Media.Brushes.Red },
            Second = new Border { Background = Avalonia.Media.Brushes.Blue },
        };
        configure?.Invoke(splitter);
        return splitter;
    }

    private static Border Pane(Splitter splitter, string name) => splitter.GetVisualDescendants().OfType<Border>().First(border => border.Name == name);

    [AvaloniaFact]
    public void Splitter_shares_the_space_until_the_divider_moves_and_then_holds_the_first_size()
    {
        var splitter = MakeSplitter();
        Show(splitter);
        var first = Pane(splitter, "PART_FirstHost");
        var second = Pane(splitter, "PART_SecondHost");
        Assert.InRange(first.Bounds.Width - second.Bounds.Width, -1, 1);

        splitter.FirstSize = 100;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(100, first.Bounds.Width, 1);
        Assert.True(second.Bounds.Width > 250);
    }

    [AvaloniaFact]
    public void Splitter_never_goes_below_either_minimum()
    {
        var splitter = MakeSplitter(s => { s.FirstMinSize = 80; s.SecondMinSize = 120; });
        Show(splitter);

        splitter.FirstSize = 5;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(80, Pane(splitter, "PART_FirstHost").Bounds.Width, 1);

        splitter.FirstSize = 390;
        Dispatcher.UIThread.RunJobs();
        Assert.True(Pane(splitter, "PART_SecondHost").Bounds.Width >= 119);
    }

    [AvaloniaFact]
    public void Splitter_drag_resizes_and_reports_the_final_size()
    {
        var splitter = MakeSplitter(s => s.FirstSize = 150);
        var window = Show(splitter);
        SplitterEventArgs? done = null;
        splitter.ResizeCompleted += (_, e) => done = e;
        var handle = Pane(splitter, "PART_Handle");
        var at = Center(handle, window);

        window.MouseDown(at, MouseButton.Left);
        window.MouseMove(at + new Point(60, 0));
        window.MouseUp(at + new Point(60, 0), MouseButton.Left);

        Assert.InRange(splitter.FirstSize, 205, 215);
        Assert.NotNull(done);
        Assert.Equal(splitter.FirstSize, done!.FirstSize, 1);
    }

    [AvaloniaFact]
    public void Splitter_arrow_keys_resize_and_a_vertical_splitter_uses_up_and_down()
    {
        var splitter = MakeSplitter(s => { s.FirstSize = 100; s.KeyboardStep = 20; });
        var window = Show(splitter);
        splitter.Focus();

        window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, null);
        Assert.Equal(120, splitter.FirstSize);
        window.KeyPress(Key.Down, RawInputModifiers.None, PhysicalKey.ArrowDown, null);
        Assert.Equal(120, splitter.FirstSize);

        splitter.Orientation = Orientation.Vertical;
        Dispatcher.UIThread.RunJobs();
        window.KeyPress(Key.Down, RawInputModifiers.None, PhysicalKey.ArrowDown, null);
        Assert.Equal(140, splitter.FirstSize);
    }

    [AvaloniaFact]
    public void Splitter_collapses_and_restores_the_first_pane()
    {
        var splitter = MakeSplitter(s => { s.FirstSize = 140; s.IsCollapsible = true; });
        Show(splitter);
        var first = Pane(splitter, "PART_FirstHost");

        splitter.IsFirstCollapsed = true;
        Dispatcher.UIThread.RunJobs();
        Assert.False(first.IsVisible);
        Assert.Equal(0, splitter.ActualFirstSize);

        splitter.IsFirstCollapsed = false;
        Dispatcher.UIThread.RunJobs();
        Assert.True(first.IsVisible);
        Assert.Equal(140, first.Bounds.Width, 1);
    }

    [AvaloniaFact]
    public void Splitter_pressing_the_collapse_button_toggles_and_a_read_only_splitter_does_not()
    {
        var splitter = MakeSplitter(s => { s.FirstSize = 140; s.IsCollapsible = true; });
        var window = Show(splitter);
        var button = splitter.GetVisualDescendants().OfType<Border>().First(border => border.Name == "PART_CollapseButton");
        var at = Center(button, window);

        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Assert.True(splitter.IsFirstCollapsed);

        splitter.IsReadOnly = true;
        Dispatcher.UIThread.RunJobs();
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Assert.True(splitter.IsFirstCollapsed);
    }

    // ---- Calendar ----

    private static KitCalendar MakeCalendar(Action<KitCalendar>? configure = null)
    {
        var calendar = new KitCalendar { DisplayDate = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero), FirstDayOfWeek = DayOfWeek.Sunday };
        configure?.Invoke(calendar);
        return calendar;
    }

    private static List<Border> Cells(KitCalendar calendar) =>
        [.. calendar.GetVisualDescendants().OfType<Border>().Where(border => border.Classes.Contains("cell"))];

    private static Border Day(KitCalendar calendar, int day, int month = 3) =>
        Cells(calendar).First(cell => AutomationNameContains(cell, new DateTime(2026, month, day)));

    private static bool AutomationNameContains(Border cell, DateTime date) =>
        Avalonia.Automation.AutomationProperties.GetName(cell)?.StartsWith(date.ToString("D"), StringComparison.Ordinal) == true;

    private static void Press(Window window, Control target)
    {
        var at = Center(target, window);
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
    }

    [AvaloniaFact]
    public void Calendar_shows_six_weeks_with_the_days_of_the_displayed_month()
    {
        var calendar = MakeCalendar();
        Show(calendar, 400, 500);

        Assert.Equal(42, Cells(calendar).Count);
        var march = Cells(calendar).Where(cell => !cell.Classes.Contains(":outside")).ToList();
        Assert.Equal(31, march.Count);
    }

    [AvaloniaFact]
    public void Calendar_chooses_a_day_by_pressing_it_and_keeps_the_time_of_day()
    {
        var calendar = MakeCalendar(c => c.SelectedDate = new DateTimeOffset(2026, 3, 4, 14, 30, 0, TimeSpan.Zero));
        var window = Show(calendar, 400, 500);

        Press(window, Day(calendar, 17));

        Assert.Equal(new DateTime(2026, 3, 17), calendar.SelectedDate!.Value.Date);
        Assert.Equal(new TimeSpan(14, 30, 0), calendar.SelectedDate.Value.TimeOfDay);
        Assert.Contains(":selected", Day(calendar, 17).Classes);
        Assert.DoesNotContain(":selected", Day(calendar, 4).Classes);
    }

    [AvaloniaFact]
    public void Calendar_will_not_choose_disabled_days()
    {
        var calendar = MakeCalendar(c =>
        {
            c.Minimum = new DateTimeOffset(2026, 3, 5, 0, 0, 0, TimeSpan.Zero);
            c.DisabledDates.Add(new DateTimeOffset(2026, 3, 12, 0, 0, 0, TimeSpan.Zero));
            c.DateFilter = date => date.DayOfWeek != DayOfWeek.Sunday;
        });
        var window = Show(calendar, 400, 500);

        foreach (var day in new[] { 2, 12, 15 }) Press(window, Day(calendar, day));
        Assert.Null(calendar.SelectedDate);
        Assert.Contains(":disabled", Day(calendar, 15).Classes);

        Press(window, Day(calendar, 13));
        Assert.Equal(13, calendar.SelectedDate!.Value.Day);
    }

    [AvaloniaFact]
    public void Calendar_multiple_mode_toggles_days()
    {
        var calendar = MakeCalendar(c => c.SelectionMode = DateSelectionMode.Multiple);
        var window = Show(calendar, 400, 500);

        Press(window, Day(calendar, 3));
        Press(window, Day(calendar, 9));
        Assert.Equal(2, calendar.SelectedDates.Count);

        Press(window, Day(calendar, 3));
        Assert.Single(calendar.SelectedDates);
        Assert.Equal(9, calendar.SelectedDates[0].Day);
    }

    [AvaloniaFact]
    public void Calendar_range_mode_takes_two_presses_in_either_order_and_a_third_starts_over()
    {
        var calendar = MakeCalendar(c => c.SelectionMode = DateSelectionMode.Range);
        var window = Show(calendar, 400, 500);

        Press(window, Day(calendar, 18));
        Assert.Equal(18, calendar.RangeStart!.Value.Day);
        Assert.Null(calendar.RangeEnd);

        Press(window, Day(calendar, 10));
        Assert.Equal(10, calendar.RangeStart!.Value.Day);
        Assert.Equal(18, calendar.RangeEnd!.Value.Day);
        Assert.Contains(":range-start", Day(calendar, 10).Classes);
        Assert.Contains(":in-range", Day(calendar, 14).Classes);
        Assert.Contains(":range-end", Day(calendar, 18).Classes);

        Press(window, Day(calendar, 25));
        Assert.Equal(25, calendar.RangeStart!.Value.Day);
        Assert.Null(calendar.RangeEnd);
    }

    [AvaloniaFact]
    public void Calendar_marks_days_that_have_something_on_them()
    {
        var calendar = MakeCalendar(c =>
        {
            c.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 9, 0, 0, 0, TimeSpan.Zero), label: "Dentist"));
            c.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 9, 15, 0, 0, TimeSpan.Zero)));
        });
        Show(calendar, 400, 500);

        var dots = Day(calendar, 9).GetVisualDescendants().OfType<Border>().Count(border => border.Classes.Contains("dot"));
        Assert.Equal(2, dots);
        Assert.Contains("Dentist", Avalonia.Automation.AutomationProperties.GetName(Day(calendar, 9)));
        Assert.DoesNotContain(Day(calendar, 10).GetVisualDescendants().OfType<Border>(), border => border.Classes.Contains("dot"));
    }

    [AvaloniaFact]
    public void Calendar_arrow_keys_move_the_focused_day_and_page_keys_change_the_month()
    {
        var calendar = MakeCalendar(c => c.SelectedDate = new DateTimeOffset(2026, 3, 31, 0, 0, 0, TimeSpan.Zero));
        var window = Show(calendar, 400, 500);
        calendar.Focus();

        window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, null);
        Assert.Equal(4, calendar.DisplayDate!.Value.Month);

        window.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, null);
        Assert.Equal(new DateTime(2026, 4, 1), calendar.SelectedDate!.Value.Date);

        window.KeyPress(Key.PageDown, RawInputModifiers.None, PhysicalKey.PageDown, null);
        Assert.Equal(5, calendar.DisplayDate!.Value.Month);
    }

    [AvaloniaFact]
    public void Calendar_title_steps_up_to_months_and_back_down_to_days()
    {
        var calendar = MakeCalendar();
        var window = Show(calendar, 400, 500);
        var title = calendar.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(button => button.Name == "PART_Title");
        Assert.Equal("March 2026", title.Content);

        Press(window, title);
        Assert.Equal("2026", title.Content);
        Assert.Equal(12, Cells(calendar).Count);

        var may = Cells(calendar).First(cell => Avalonia.Automation.AutomationProperties.GetName(cell) == new DateTime(2026, 5, 1).ToString("MMMM yyyy"));
        Press(window, may);
        Assert.Equal("May 2026", title.Content);
        Assert.Equal(42, Cells(calendar).Count);
    }

    [AvaloniaFact]
    public void Calendar_previous_stops_at_the_minimum_month_and_a_bound_value_brings_its_month_into_view()
    {
        var calendar = MakeCalendar(c => c.Minimum = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero));
        Show(calendar, 400, 500);
        var previous = calendar.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(button => button.Name == "PART_Previous");
        Assert.False(previous.IsEnabled);

        calendar.SelectedDate = new DateTimeOffset(2026, 9, 14, 0, 0, 0, TimeSpan.Zero);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(9, calendar.DisplayDate!.Value.Month);
    }

    [AvaloniaFact]
    public void Calendar_week_numbers_and_outside_days_can_be_turned_on_and_off()
    {
        var calendar = MakeCalendar(c => { c.ShowWeekNumbers = true; c.ShowOutsideDays = false; });
        Show(calendar, 440, 500);

        Assert.Equal(6, calendar.GetVisualDescendants().OfType<TextBlock>().Count(block => block.Classes.Contains("weeknumber")));
        Assert.Equal(31, Cells(calendar).Count(cell => cell.IsHitTestVisible));
    }

    // ---- TextField as a password field ----

    private static Avalonia.Controls.Button RevealButton(TextField field) =>
        field.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(button => button.Name == "PART_RevealButton");

    [AvaloniaFact]
    public void A_password_text_field_masks_its_text_and_the_reveal_button_toggles_it()
    {
        var field = new TextField { IsPassword = true, Text = "secret", Width = 260 };
        var window = Show(field);
        var button = RevealButton(field);
        var changes = 0;
        field.RevealChanged += (_, _) => changes++;

        Assert.Equal('•', field.PasswordChar);
        Assert.True(button.IsVisible);
        Assert.Equal("Show", button.Content);

        Press(window, button);
        Assert.True(field.IsPasswordRevealed);
        Assert.Equal(' ', field.PasswordChar);
        Assert.Equal("Hide", button.Content);

        Press(window, button);
        Assert.False(field.IsPasswordRevealed);
        Assert.Equal('•', field.PasswordChar);
        Assert.Equal(2, changes);
    }

    [AvaloniaFact]
    public void A_plain_text_field_has_no_mask_or_reveal_button_and_the_button_can_be_turned_off()
    {
        var plain = new TextField { Text = "visible", Width = 260 };
        Show(plain);
        Assert.Equal(' ', plain.PasswordChar);
        Assert.False(RevealButton(plain).IsVisible);
        Assert.False(plain.Reveal());

        var custom = new TextField { IsPassword = true, ShowRevealButton = false, Width = 260 };
        Show(custom);
        Assert.False(RevealButton(custom).IsVisible);
        custom.IsPasswordRevealed = true;
        Assert.Equal(' ', custom.PasswordChar);

        custom.IsPassword = false;
        custom.IsPasswordRevealed = false;
        Assert.Equal(' ', custom.PasswordChar);
    }
}
