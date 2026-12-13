using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Date_restrictions_and_half_ratings(string theme)
    {
        Figure("date-time-field-constraints", theme, 420, () => new StackPanel
        {
            Spacing = 24,
            Children =
            {
                Example("Calendar, weekdays in October", new DateTimeField
                {
                    Label = "Appointment", UseCalendar = true, IsClearable = true,
                    MinDate = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
                    MaxDate = new DateTimeOffset(2026, 10, 31, 0, 0, 0, TimeSpan.Zero),
                    IsDateUnavailable = date => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
                    SelectedDate = new DateTimeOffset(2026, 10, 6, 0, 0, 0, TimeSpan.Zero),
                    HelperText = "Weekends are unavailable.",
                }),
                Example("Read-only", new DateTimeField
                {
                    Label = "Recorded date", UseCalendar = true, IsReadOnly = true,
                    SelectedDate = new DateTimeOffset(2026, 10, 2, 0, 0, 0, TimeSpan.Zero),
                }),
                Example("With the time of day", new DateTimeField
                {
                    Label = "Appointment", UseCalendar = true, IncludeTime = true, MinuteIncrement = 15,
                    SelectedDate = new DateTimeOffset(2026, 10, 6, 10, 0, 0, TimeSpan.Zero),
                    HelperText = "Pick a date, then a time.",
                }),
            },
        });
        Figure("time-field-constraints", theme, 420, () => new StackPanel
        {
            Spacing = 24,
            Children =
            {
                Example("Time bounds", new TimeField
                {
                    Label = "Office hours", MinTime = TimeSpan.FromHours(9), MaxTime = TimeSpan.FromHours(17),
                    SelectedTime = TimeSpan.FromHours(10), IsClearable = true, MinuteIncrement = 15,
                    HelperText = "Between 9 a.m. and 5 p.m.",
                }),
                Example("Read-only", new TimeField { Label = "Opens at", SelectedTime = TimeSpan.FromHours(9), IsReadOnly = true }),
            },
        });
        Figure("rating-half", theme, 420, () => new StackPanel
        {
            Spacing = 24,
            Children =
            {
                Example("Half stars", new Rating { Value = 3.5, AllowHalf = true }),
                Example("Read-only half stars", new Rating { Value = 4.5, AllowHalf = true, IsReadOnly = true }),
            },
        });
        SnapshotHarness.Capture("tabs-vertical-" + theme.ToLowerInvariant(), theme, 640, 360, new Tabs
        {
            Margin = new Thickness(24), TabStripPlacement = Dock.Left, ActivationMode = TabActivationMode.Manual,
            Items =
            {
                new Tab { Header = "General", Content = new TextBlock { Text = "General settings", Margin = new Thickness(24) } },
                new Tab { Header = "Permissions", Content = "Permissions" },
                new Tab { Header = "History", Content = "History" },
            },
        });
    }
}
