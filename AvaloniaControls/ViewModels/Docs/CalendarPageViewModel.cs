using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Drives the Calendar example.</summary>
public partial class CalendarPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml)), NotifyPropertyChangedFor(nameof(Summary))] private DateSelectionMode _selectionMode = DateSelectionMode.Single;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Summary))] private DateTimeOffset? _selectedDate = DateTimeOffset.Now;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Summary))] private DateTimeOffset? _rangeStart;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Summary))] private DateTimeOffset? _rangeEnd;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showWeekNumbers;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showOutsideDays = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _showTodayButton;
    [ObservableProperty] private bool _showMarkers = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _futureOnly;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _weekdaysOnly;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _mondayFirst;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private ControlSize _size = ControlSize.Medium;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isReadOnly;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isEnabled = true;

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();
    public DateSelectionMode[] Modes { get; } = Enum.GetValues<DateSelectionMode>();

    public DateTimeOffset? Minimum => FutureOnly ? DateTimeOffset.Now : null;
    public DayOfWeek FirstDay => MondayFirst ? DayOfWeek.Monday : DayOfWeek.Sunday;
    public Func<DateTimeOffset, bool>? Filter => WeekdaysOnly ? date => date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) : null;

    partial void OnFutureOnlyChanged(bool value) => OnPropertyChanged(nameof(Minimum));
    partial void OnWeekdaysOnlyChanged(bool value) => OnPropertyChanged(nameof(Filter));
    partial void OnMondayFirstChanged(bool value) => OnPropertyChanged(nameof(FirstDay));

    public string Summary => SelectionMode switch
    {
        DateSelectionMode.Single => SelectedDate is { } day ? $"Chosen: {day:D}" : "Nothing chosen.",
        DateSelectionMode.Range => RangeStart is { } start ? (RangeEnd is { } end ? $"From {start:d} to {end:d}" : $"From {start:d}. Press the last day.") : "Press the first day.",
        DateSelectionMode.Multiple => "Press days to choose or clear them.",
        _ => "Days cannot be chosen.",
    };

    public string Xaml
    {
        get
        {
            var snippet = new XamlSnippet("kit:Calendar")
                .Attr("SelectionMode", SelectionMode, DateSelectionMode.Single);
            snippet = SelectionMode switch
            {
                DateSelectionMode.Single => snippet.Attr("SelectedDate", "{Binding Due}"),
                DateSelectionMode.Range => snippet.Attr("RangeStart", "{Binding From}").Attr("RangeEnd", "{Binding To}"),
                _ => snippet,
            };

            return snippet
                .Flag("ShowWeekNumbers", ShowWeekNumbers).Attr("ShowOutsideDays", ShowOutsideDays, true).Flag("ShowTodayButton", ShowTodayButton)
                .Attr("FirstDayOfWeek", MondayFirst ? "Monday" : null)
                .Attr("Minimum", FutureOnly ? "{Binding Today}" : null).Attr("DateFilter", WeekdaysOnly ? "{Binding IsWeekday}" : null)
                .Attr("Size", Size, ControlSize.Medium).Flag("IsReadOnly", IsReadOnly).Attr("IsEnabled", IsEnabled, true)
                .ToString();
        }
    }
}
