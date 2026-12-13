using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadioButton = AvaloniaControls.Kit.Controls.RadioButton;
using KitSlider = AvaloniaControls.Kit.Controls.Slider;

namespace AvaloniaControls.Kit.Tests;

public class FieldAndChartOptionTests
{
    private sealed class TestWindow : Window, IDisposable
    {
        public void Dispose() => Close();
    }

    private static DateTimeOffset Date(int day) => new(2026, 10, day, 0, 0, 0, TimeSpan.Zero);
    private static TestWindow Show(Control content)
    {
        var window = new TestWindow { Width = 640, Height = 600, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static void Click(Window window, Control target)
    {
        var at = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Readonly_toggles_block_pointer_keyboard_and_commands_but_accept_model_updates()
    {
        var check = new KitCheckBox { IsReadOnly = true, Content = "Check" };
        var radio = new KitRadioButton { IsReadOnly = true, Content = "Radio" };
        var toggle = new Switch { IsReadOnly = true, Content = "Switch" };
        using var window = Show(new StackPanel { Children = { check, radio, toggle } });
        foreach (var control in new Avalonia.Controls.Primitives.ToggleButton[] { check, radio, toggle })
        {
            Click(window, control);
            Assert.False(control.IsChecked == true);
            control.Focus();
            window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
            Assert.False(control.IsChecked == true);
            control.IsChecked = true;
            Assert.True(control.IsChecked);
        }
        window.Close();
    }

    [AvaloniaFact]
    public void Date_bounds_compare_dates_not_offsets_and_exclusions_cover_every_commit_path()
    {
        var field = new DateTimeField { MinDate = Date(2), MaxDate = Date(9), SelectedDate = Date(5) };
        Assert.True(field.IsDateSelectable(Date(2).ToOffset(TimeSpan.FromHours(2))));
        Assert.True(field.IsDateSelectable(Date(9)));
        Assert.False(field.SetDate(Date(10)));
        Assert.Equal(Date(5), field.SelectedDate);
        Assert.Equal("This date is unavailable.", field.SupportingText);
        field.SelectedDate = Date(1);
        Assert.Equal(Date(5), field.SelectedDate);
        field.ExcludedDates.Add(Date(5));
        Assert.Null(field.SelectedDate);
        field.IsDateUnavailable = date => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        Assert.False(field.SetDate(Date(3)));
        Assert.True(field.SetDate(Date(6)));
        field.IsReadOnly = true;
        Assert.False(field.ClearDate());
        Assert.False(field.SetDate(Date(7)));
        field.SelectedDate = Date(7);
        Assert.Equal(Date(7), field.SelectedDate);
    }

    [AvaloniaFact]
    public void A_date_time_field_without_the_time_hides_the_time_picker()
    {
        var field = new DateTimeField { SelectedDate = Date(5) };
        using var window = Show(field);
        var time = field.GetVisualDescendants().OfType<TimeField>().Single();

        Assert.False(time.IsVisible);
        Assert.Null(time.SelectedTime);
    }

    [AvaloniaFact]
    public void Including_the_time_shows_it_and_keeps_the_date_when_it_changes()
    {
        var field = new DateTimeField { IncludeTime = true, SelectedDate = new DateTimeOffset(2026, 10, 5, 9, 30, 0, TimeSpan.Zero) };
        using var window = Show(field);
        var time = field.GetVisualDescendants().OfType<TimeField>().Single();

        Assert.True(time.IsVisible);
        Assert.Equal(new TimeSpan(9, 30, 0), time.SelectedTime);

        time.SelectedTime = new TimeSpan(14, 15, 0);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(new DateTimeOffset(2026, 10, 5, 14, 15, 0, TimeSpan.Zero), field.SelectedDate);
    }

    [AvaloniaFact]
    public void Picking_a_new_date_keeps_the_time_of_day()
    {
        var field = new DateTimeField { IncludeTime = true, SelectedDate = new DateTimeOffset(2026, 10, 5, 9, 30, 0, TimeSpan.Zero) };
        using var window = Show(field);

        Assert.True(field.SetDate(new DateTimeOffset(2026, 10, 8, 9, 30, 0, TimeSpan.Zero)));
        Dispatcher.UIThread.RunJobs();

        var time = field.GetVisualDescendants().OfType<TimeField>().Single();
        Assert.Equal(new TimeSpan(9, 30, 0), time.SelectedTime);
        Assert.Equal(new DateTimeOffset(2026, 10, 8, 9, 30, 0, TimeSpan.Zero), field.SelectedDate);
    }

    [AvaloniaFact]
    public void Calendar_disables_unavailable_days_and_switches_between_presentations()
    {
        var field = new DateTimeField { UseCalendar = true, MinDate = Date(1), MaxDate = Date(10), SelectedDate = Date(2) };
        field.ExcludedDates.Add(Date(5));
        using var window = Show(field);
        var calendar = field.GetVisualDescendants().OfType<CalendarDatePicker>().Single();
        Assert.True(calendar.IsVisible);
        Assert.True(calendar.BlackoutDates!.Contains(Date(5).Date));
        Assert.Equal(Date(1).Date, calendar.DisplayDateStart);
        Assert.Equal(Date(10).Date, calendar.DisplayDateEnd);
        calendar.SelectedDate = Date(6).Date;
        Assert.Equal(Date(6), field.SelectedDate);
        field.UseCalendar = false;
        Assert.False(calendar.IsVisible);
        Assert.True(field.GetVisualDescendants().OfType<DatePicker>().Single().IsVisible);
        window.Close();
    }

    [AvaloniaFact]
    public void Time_bounds_support_overnight_ranges_and_reject_wheel_confirmation()
    {
        var field = new TimeField { MinTime = TimeSpan.FromHours(22), MaxTime = TimeSpan.FromHours(6), SelectedTime = TimeSpan.FromHours(23) };
        Assert.True(field.IsTimeSelectable(TimeSpan.FromHours(1)));
        Assert.False(field.IsTimeSelectable(TimeSpan.FromHours(12)));
        using var window = Show(field);
        var picker = field.GetVisualDescendants().OfType<TimePicker>().Single();
        picker.SelectedTime = TimeSpan.FromHours(12);
        Assert.Equal(TimeSpan.FromHours(23), field.SelectedTime);
        Assert.Equal(field.SelectedTime, picker.SelectedTime);
        Assert.Equal("This time is unavailable.", field.SupportingText);
        field.ExcludedTimes.Add(TimeSpan.FromHours(23));
        Assert.Null(field.SelectedTime);
        Assert.False(field.SetTime(TimeSpan.FromDays(1)));
        field.IsReadOnly = true;
        Assert.False(field.SetTime(TimeSpan.FromHours(1)));
        window.Close();
    }

    [AvaloniaFact]
    public void Readonly_slider_dropdown_and_segmented_control_block_user_requests()
    {
        var slider = new KitSlider { Value = 40, IsReadOnly = true };
        var dropdown = new Dropdown { IsReadOnly = true, Items = { "A", "B" }, SelectedIndex = 0 };
        var segments = new SegmentedControl { IsReadOnly = true, Items = { "A", "B" }, SelectedIndex = 0 };
        using var window = Show(new StackPanel { Children = { slider, dropdown, segments } });
        slider.Focus();
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(40, slider.Value);
        Assert.False(slider.Increase());
        Assert.False(dropdown.Open());
        dropdown.IsDropDownOpen = true;
        Assert.False(dropdown.IsDropDownOpen);
        dropdown.ClearSelection();
        Assert.Equal(0, dropdown.SelectedIndex);
        Assert.False(segments.SelectNext());
        slider.Value = 60;
        Assert.Equal(60, slider.Value);
        window.Close();
    }

    [AvaloniaFact]
    public void File_rules_reject_small_and_custom_files_and_single_selection_can_replace_at_capacity()
    {
        var upload = new FileUpload { AllowMultiple = false, MinFileSize = 100, MaxFileSize = 1000, MaxFiles = 1, ValidateFile = file => file.Name != "blocked" };
        var reasons = new List<FileRejectionReason>();
        upload.FileRejected += (_, e) => reasons.Add(e.Reason);
        Assert.Empty(upload.AddEntries([new("small", 99), new("blocked", 200)]));
        Assert.Equal(new[] { FileRejectionReason.TooSmall, FileRejectionReason.CustomValidation }, reasons);
        Assert.Single(upload.AddEntries([new("first", 200)]));
        Assert.Single(upload.AddEntries([new("replacement", 200)]));
        Assert.Equal("replacement", upload.Files.Single().Name);
        upload.IsReadOnly = true;
        Assert.Empty(upload.AddEntries([new("another", 200)]));
        Assert.False(upload.Remove(upload.Files.Single()));
    }

    [AvaloniaFact]
    public void Noncollapsible_accordion_keeps_one_open_but_can_switch_to_another()
    {
        var first = new AccordionItem { Header = "First", IsExpanded = true };
        var second = new AccordionItem { Header = "Second" };
        var accordion = new Accordion { IsCollapsible = false, Items = { first, second } };
        using var window = Show(accordion);
        first.Collapse();
        Assert.True(first.IsExpanded);
        Assert.True(accordion.Expand(1));
        Assert.False(first.IsExpanded);
        Assert.True(second.IsExpanded);
        accordion.CollapseAll();
        Assert.True(second.IsExpanded);
        window.Close();
    }

    [AvaloniaFact]
    public void Manual_tabs_move_focus_without_changing_content_and_skip_disabled_headers()
    {
        var first = new Tab { Header = "First", Content = "One" };
        var disabled = new Tab { Header = "Disabled", IsEnabled = false };
        var last = new Tab { Header = "Last", Content = "Three" };
        var tabs = new Tabs { ActivationMode = TabActivationMode.Manual, Items = { first, disabled, last }, SelectedIndex = 0 };
        using var window = Show(tabs);
        first.Focus();
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(last.IsFocused);
        Assert.Equal(0, tabs.SelectedIndex);
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Assert.Equal(2, tabs.SelectedIndex);
        tabs.LoopFocus = false;
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(last.IsFocused);
        window.Close();
    }

    [AvaloniaFact]
    public void Half_ratings_keep_fractional_value_and_keyboard_steps()
    {
        var rating = new Rating { AllowHalf = true, Value = 2.5 };
        using var window = Show(rating);
        rating.Focus();
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal(3d, rating.Value);
        rating.Value = 3.5;
        rating.AllowHalf = false;
        Assert.Equal(4d, rating.Value);
        window.Close();
    }

    [AvaloniaFact]
    public void Modal_focus_enters_configured_field_cycles_and_returns_to_trigger()
    {
        var trigger = new Avalonia.Controls.Button { Content = "Open" };
        var input = new TextBox();
        var last = new Avalonia.Controls.Button { Content = "Save" };
        var dialog = new Dialog { Content = new StackPanel { Children = { input, last } }, InitialFocusControl = input, ShowCloseButton = false };
        using var window = Show(new Grid { Children = { trigger, dialog } });
        trigger.Focus();
        dialog.Open();
        Dispatcher.UIThread.RunJobs();
        Assert.True(input.IsFocused);
        last.Focus();
        window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.None);
        Assert.True(input.IsFocused);
        dialog.Close();
        Assert.True(trigger.IsFocused);
        window.Close();
    }

    [AvaloniaFact]
    public void Toast_can_pause_resume_update_and_clear_with_lifecycle_events()
    {
        var host = new ToastHost { MaxVisible = 1 };
        using var window = Show(host);
        var visible = host.Show("Working", duration: TimeSpan.FromSeconds(10));
        var queued = host.Show("Waiting");
        Assert.True(host.Pause(visible));
        Assert.False(host.Pause(visible));
        Assert.True(host.Update(visible, "Done", AlertSeverity.Success));
        Assert.Equal("Done", visible.Content);
        Assert.True(host.Resume(visible));
        Assert.False(host.Resume(visible));
        var removed = new List<ToastItem>();
        host.ToastDismissed += (_, e) => removed.Add(e.Toast);
        host.Clear();
        Assert.Contains(visible, removed);
        Assert.Contains(queued, removed);
        Assert.False(host.Update(visible, "Too late"));
        window.Close();
    }
}
