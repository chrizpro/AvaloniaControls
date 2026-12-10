using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

public partial class DateTimeField
{
    /// <summary>Defines the inclusive earliest date.</summary>
    public static readonly StyledProperty<DateTimeOffset?> MinDateProperty = AvaloniaProperty.Register<DateTimeField, DateTimeOffset?>(nameof(MinDate));
    /// <summary>Defines the inclusive latest date.</summary>
    public static readonly StyledProperty<DateTimeOffset?> MaxDateProperty = AvaloniaProperty.Register<DateTimeField, DateTimeOffset?>(nameof(MaxDate));
    /// <summary>Defines the unavailable-date rule.</summary>
    public static readonly StyledProperty<Func<DateTimeOffset, bool>?> IsDateUnavailableProperty = AvaloniaProperty.Register<DateTimeField, Func<DateTimeOffset, bool>?>(nameof(IsDateUnavailable));
    /// <summary>Defines whether a calendar is offered instead of wheels.</summary>
    public static readonly StyledProperty<bool> UseCalendarProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(UseCalendar));
    /// <summary>Defines the empty-field prompt.</summary>
    public static readonly StyledProperty<string?> PlaceholderProperty = AvaloniaProperty.Register<DateTimeField, string?>(nameof(Placeholder), "Choose a date");
    /// <summary>Defines the calendar's first weekday.</summary>
    public static readonly StyledProperty<DayOfWeek> FirstDayOfWeekProperty = AvaloniaProperty.Register<DateTimeField, DayOfWeek>(nameof(FirstDayOfWeek), DayOfWeek.Sunday);
    /// <summary>Defines the calendar text format.</summary>
    public static readonly StyledProperty<string?> DateFormatProperty = AvaloniaProperty.Register<DateTimeField, string?>(nameof(DateFormat));
    /// <summary>Defines whether a time of day is chosen along with the date.</summary>
    public static readonly StyledProperty<bool> IncludeTimeProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(IncludeTime));
    /// <summary>Defines the 24-hour clock option for the time part.</summary>
    public static readonly StyledProperty<bool> Is24HourProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(Is24Hour));
    /// <summary>Defines the minute step for the time part.</summary>
    public static readonly StyledProperty<int> MinuteIncrementProperty = AvaloniaProperty.Register<DateTimeField, int>(nameof(MinuteIncrement), 1, coerce: (_, v) => Math.Clamp(v, 1, 59));
    /// <summary>Defines the optional clear button.</summary>
    public static readonly StyledProperty<bool> IsClearableProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(IsClearable));

    /// <summary>Inclusive earliest date. Only the local calendar date is compared.</summary>
    public DateTimeOffset? MinDate { get => GetValue(MinDateProperty); set => SetValue(MinDateProperty, value); }
    /// <summary>Inclusive latest date. Only the local calendar date is compared.</summary>
    public DateTimeOffset? MaxDate { get => GetValue(MaxDateProperty); set => SetValue(MaxDateProperty, value); }
    /// <summary>Returns true for a date that cannot be selected, such as a weekend. Call RefreshConstraints after external rule data changes.</summary>
    public Func<DateTimeOffset, bool>? IsDateUnavailable { get => GetValue(IsDateUnavailableProperty); set => SetValue(IsDateUnavailableProperty, value); }
    /// <summary>Individual excluded dates; collection changes update the picker automatically.</summary>
    public ObservableCollection<DateTimeOffset> ExcludedDates { get; } = [];
    /// <summary>Shows a calendar with unavailable days disabled. False preserves the wheel picker.</summary>
    public bool UseCalendar { get => GetValue(UseCalendarProperty); set => SetValue(UseCalendarProperty, value); }
    /// <summary>Empty calendar field prompt.</summary>
    public string? Placeholder { get => GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    /// <summary>First weekday in calendar mode.</summary>
    public DayOfWeek FirstDayOfWeek { get => GetValue(FirstDayOfWeekProperty); set => SetValue(FirstDayOfWeekProperty, value); }
    /// <summary>Custom .NET date format in calendar mode, or null for the culture's short format.</summary>
    public string? DateFormat { get => GetValue(DateFormatProperty); set => SetValue(DateFormatProperty, value); }
    /// <summary>
    /// Adds a time picker beside the date, so <see cref="SelectedDate"/> carries the time of day too.
    /// False, the default, picks a date only.
    /// </summary>
    public bool IncludeTime { get => GetValue(IncludeTimeProperty); set => SetValue(IncludeTimeProperty, value); }
    /// <summary>Uses a 24-hour clock for the time part instead of AM and PM.</summary>
    public bool Is24Hour { get => GetValue(Is24HourProperty); set => SetValue(Is24HourProperty, value); }
    /// <summary>Step between the minutes offered by the time part.</summary>
    public int MinuteIncrement { get => GetValue(MinuteIncrementProperty); set => SetValue(MinuteIncrementProperty, value); }
    /// <summary>Offers a button to clear the selected date.</summary>
    public bool IsClearable { get => GetValue(IsClearableProperty); set => SetValue(IsClearableProperty, value); }

    private CalendarDatePicker? _calendar;
    private TimeField? _time;
    private Avalonia.Controls.Button? _clear;
    private bool _syncingPicker;
    private bool _restoringDate;
    private DateTimeOffset? _acceptedDate;

    /// <summary>Creates a date field with independent exclusions.</summary>
    public DateTimeField()
    {
        ExcludedDates.CollectionChanged += (_, _) => RefreshConstraints();
        Shortcuts.CollectionChanged += (_, _) => RebuildShortcuts();
    }

    /// <summary>Reports whether a date is inside all bounds and not excluded.</summary>
    public bool IsDateSelectable(DateTimeOffset date) => ValidateDate(date) == SelectionValidationReason.None;

    /// <summary>Rechecks the selection and refreshes disabled calendar days after external rule data changes.</summary>
    public void RefreshConstraints()
    {
        _excludedDateIndex = ExcludedDates.Select(date => date.Date).ToHashSet();
        if (SelectedDate is { } date && !IsDateSelectable(date))
        {
            if (!PreserveInvalidValue) SetCurrentValue(SelectedDateProperty, null);
            SetValidation(ValidateDate(date));
        }
        RefreshCalendar();
        SyncDatePicker();
    }

    private void UpdateDateConstraints(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == SelectedDateProperty && !_restoringDate)
        {
            if (SelectedDate is { } date && !IsDateSelectable(date))
            {
                SetValidation(ValidateDate(date));
                if (PreserveInvalidValue) { SyncDatePicker(); return; }
                _restoringDate = true;
                try { SetCurrentValue(SelectedDateProperty, _acceptedDate); }
                finally { _restoringDate = false; }
            }
            else { _acceptedDate = SelectedDate; SetValidation(SelectionValidationReason.None); }
            SyncDatePicker();
        }
        if (change.Property == MinDateProperty || change.Property == MaxDateProperty || change.Property == MinYearProperty ||
            change.Property == MaxYearProperty || change.Property == IsDateUnavailableProperty || change.Property == UseCalendarProperty)
            RefreshConstraints();
        if (change.Property == IncludeTimeProperty || change.Property == Is24HourProperty || change.Property == MinuteIncrementProperty || change.Property == IsReadOnlyProperty)
        {
            UpdateTimeAppearance();
            SyncDatePicker();
        }
        if (change.Property == IsReadOnlyProperty || change.Property == IsClearableProperty || change.Property == SelectedDateProperty || change.Property == UseCalendarProperty || change.Property == DateFormatProperty)
            UpdateDateAppearance();
    }

    private void SyncDatePicker()
    {
        _syncingPicker = true;
        try
        {
            var current = IsEditing ? DraftValue : SelectedDate;
            if (_picker is not null && _picker.SelectedDate?.Date != current?.Date) _picker.SelectedDate = current is { } day ? new DateTimeOffset(day.Date, day.Offset) : null;
            if (_time is not null)
            {
                var timeOfDay = IncludeTime ? current?.TimeOfDay : null;
                if (_time.SelectedTime != timeOfDay) _time.SetCurrentValue(TimeField.SelectedTimeProperty, timeOfDay);
            }
            if (_calendar is not null && _calendar.SelectedDate != (IsEditing ? DraftValue : SelectedDate)?.Date) _calendar.SelectedDate = (IsEditing ? DraftValue : SelectedDate) is { } shown && IsDateSelectable(shown) ? shown.Date : null;
        }
        finally { _syncingPicker = false; }
    }

    private void ApplyCalendarTemplate(TemplateAppliedEventArgs e)
    {
        if (_calendar is not null) _calendar.PropertyChanged -= OnCalendarChanged;
        if (_clear is not null) _clear.Click -= OnClearDateClick;
        _calendar = e.NameScope.Find<CalendarDatePicker>("PART_Calendar");
        _clear = e.NameScope.Find<Avalonia.Controls.Button>("PART_Clear");
        if (_calendar is not null) _calendar.PropertyChanged += OnCalendarChanged;
        if (_clear is not null) _clear.Click += OnClearDateClick;
        if (_calendar is not null && SelectedDate is null && ReferenceValue is { } reference) _calendar.DisplayDate = reference.Date;
        RefreshCalendar();
        SyncDatePicker();
        UpdateDateAppearance();
    }

    /// <summary>
    /// Carries the time of day already chosen over to a newly picked date. Without a time part the
    /// picked value passes through untouched.
    /// </summary>
    private DateTimeOffset? WithTime(DateTimeOffset? picked)
    {
        if (!IncludeTime || picked is not { } day) return picked;
        var current = IsEditing ? DraftValue : SelectedDate;
        return new DateTimeOffset(day.Date + (current?.TimeOfDay ?? TimeSpan.Zero), current?.Offset ?? day.Offset);
    }

    private void ApplyTimeTemplate(TemplateAppliedEventArgs e)
    {
        if (_time is not null) _time.PropertyChanged -= OnTimeChanged;
        _time = e.NameScope.Find<TimeField>("PART_Time");
        if (_time is not null) _time.PropertyChanged += OnTimeChanged;
        UpdateTimeAppearance();
        SyncDatePicker();
    }

    private void OnTimeChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_syncingPicker || e.Property != TimeField.SelectedTimeProperty || _time is null) return;
        if (_time.SelectedTime is not { } time) { SyncDatePicker(); return; }

        // A time chosen before any date lands on the reference day, or today.
        var day = (IsEditing ? DraftValue : SelectedDate) ?? ReferenceValue ?? DateTimeOffset.Now;
        RequestDate(new DateTimeOffset(day.Date + time, day.Offset));
        SyncDatePicker();
    }

    private void UpdateTimeAppearance()
    {
        PseudoClasses.Set(":with-time", IncludeTime);
        if (_time is null) return;
        _time.IsVisible = IncludeTime;
        _time.IsReadOnly = IsReadOnly;
        _time.Is24Hour = Is24Hour;
        _time.MinuteIncrement = MinuteIncrement;
    }

    private void OnClearDateClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { ClearDate(); e.Handled = true; }
    private void OnCalendarChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        // The framework's SelectedDateChanged event is deferred; property changes are immediate,
        // so synchronizing a binding cannot accidentally look like a later user confirmation.
        if (_syncingPicker) return;
        if (e.Property == CalendarDatePicker.DisplayDateProperty) { RefreshCalendar(); return; }
        if (e.Property != CalendarDatePicker.SelectedDateProperty) return;
        RequestDate(WithTime(_calendar?.SelectedDate is { } date ? new DateTimeOffset(date, TimeSpan.Zero) : null));
        SyncDatePicker();
    }

    private void UpdateDateAppearance()
    {
        PseudoClasses.Set(":calendar", UseCalendar);
        PseudoClasses.Set(":clearable", IsClearable && SelectedDate is not null && !IsReadOnly);
        if (_calendar is not null) _calendar.SelectedDateFormat = DateFormat is null ? CalendarDatePickerFormat.Short : CalendarDatePickerFormat.Custom;
        if (IsReadOnly && _calendar is not null) _calendar.IsDropDownOpen = false;
    }

    private void RefreshCalendar()
    {
        if (_calendar is null || !UseCalendar) return;
        _calendar.ApplyTemplate();
        if (_calendar.BlackoutDates is not { } blackoutDates) return;
        _syncingPicker = true;
        try
        {
            _calendar.SelectedDate = null;
            blackoutDates.Clear();
            var first = new DateTime(MinYear.Year, 1, 1);
            var last = new DateTime(MaxYear.Year, 12, 31);
            if (MinDate is { } min && min.Date > first) first = min.Date;
            if (MaxDate is { } max && max.Date < last) last = max.Date;
            // Inverted bounds mean no selectable dates; keep the framework bounds ordered.
            var empty = first > last;
            if (empty) last = first;
            _calendar.DisplayDateStart = null;
            _calendar.DisplayDateEnd = null;
            _calendar.DisplayDateStart = first;
            _calendar.DisplayDateEnd = last;
            var reference = _calendar.DisplayDate;
            var visibleStart = new DateTime(reference.Year, reference.Month, 1);
            visibleStart = visibleStart.Year == 1 && visibleStart.Month == 1 ? visibleStart : visibleStart.AddDays(-7);
            var visibleEnd = reference.Year == 9999 && reference.Month == 12 ? DateTime.MaxValue.Date : new DateTime(reference.Year, reference.Month, 1).AddMonths(1).AddDays(7);
            first = first > visibleStart ? first : visibleStart;
            last = last < visibleEnd ? last : visibleEnd;
            if (first > last) return;
            DateTime? rangeStart = null;
            for (var day = first; ; day = day.AddDays(1))
            {
                var unavailable = empty || !IsDateSelectable(new DateTimeOffset(day, TimeSpan.Zero));
                if (unavailable) rangeStart ??= day;
                else if (rangeStart is { } start)
                {
                    blackoutDates.Add(new CalendarDateRange(start, day.AddDays(-1)));
                    rangeStart = null;
                }
                if (day == last) break;
            }
            if (rangeStart is { } endStart) blackoutDates.Add(new CalendarDateRange(endStart, last));
            _calendar.SelectedDate = (IsEditing ? DraftValue : SelectedDate) is { } shown && IsDateSelectable(shown) ? shown.Date : null;
        }
        finally { _syncingPicker = false; }
    }
}
