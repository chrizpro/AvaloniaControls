using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using AvaloniaButton = Avalonia.Controls.Button;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How many days a <see cref="Calendar"/> lets a person choose, and how.</summary>
public enum DateSelectionMode
{
    /// <summary>One day at a time, in <see cref="Calendar.SelectedDate"/>. The default.</summary>
    Single,

    /// <summary>Any number of separate days, in <see cref="Calendar.SelectedDates"/>. Pressing a chosen day clears it.</summary>
    Multiple,

    /// <summary>A run of days: press the first day, then the last. The range is in <see cref="Calendar.RangeStart"/> and <see cref="Calendar.RangeEnd"/>.</summary>
    Range,

    /// <summary>Days cannot be chosen. The calendar only shows dates and markers.</summary>
    None,
}

/// <summary>A small mark under a day of a <see cref="Calendar"/>: an appointment, a deadline, a day with something on it.</summary>
public sealed class CalendarMarker
{
    /// <summary>Creates an empty marker.</summary>
    public CalendarMarker() { }

    /// <summary>Creates a marker for a day.</summary>
    public CalendarMarker(DateTimeOffset date, IBrush? brush = null, string? label = null)
    {
        Date = date;
        Brush = brush;
        Label = label;
    }

    /// <summary>The day the marker belongs to. Only the date counts, not the time.</summary>
    public DateTimeOffset Date { get; set; }

    /// <summary>The color of the dot. Unset, it uses the primary color.</summary>
    public IBrush? Brush { get; set; }

    /// <summary>What is on that day, such as "Dentist". Read by screen readers.</summary>
    public string? Label { get; set; }
}

/// <summary>
/// A month at a glance, always on the page: choose a day, several days or a stretch of days, and mark the days that
/// have something on them. It is the inline version of the calendar inside <see cref="DateTimeField"/>.
/// </summary>
/// <remarks>
/// The title steps up from days to months to years, so a date years away is a few presses and not a hundred.
/// Dates outside <see cref="Minimum"/> and <see cref="Maximum"/>, listed in <see cref="DisabledDates"/> or refused by
/// <see cref="DateFilter"/> are shown but cannot be chosen. The arrow keys, Page Up and Page Down, Home and End move around the
/// month, and Enter or Space chooses the focused day.
/// </remarks>
[TemplatePart("PART_Previous", typeof(AvaloniaButton))]
[TemplatePart("PART_Next", typeof(AvaloniaButton))]
[TemplatePart("PART_Title", typeof(AvaloniaButton))]
[TemplatePart("PART_Grid", typeof(Grid))]
[TemplatePart("PART_TodayButton", typeof(AvaloniaButton))]
[PseudoClasses(":small", ":medium", ":large", ":readonly")]
public class Calendar : TemplatedControl
{
    /// <summary>Defines the <see cref="SelectionMode"/> property.</summary>
    public static readonly StyledProperty<DateSelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<Calendar, DateSelectionMode>(nameof(SelectionMode));

    /// <summary>Defines the <see cref="SelectedDate"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> SelectedDateProperty =
        AvaloniaProperty.Register<Calendar, DateTimeOffset?>(nameof(SelectedDate), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="RangeStart"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> RangeStartProperty =
        AvaloniaProperty.Register<Calendar, DateTimeOffset?>(nameof(RangeStart), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="RangeEnd"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> RangeEndProperty =
        AvaloniaProperty.Register<Calendar, DateTimeOffset?>(nameof(RangeEnd), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="DisplayDate"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> DisplayDateProperty =
        AvaloniaProperty.Register<Calendar, DateTimeOffset?>(nameof(DisplayDate), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> MinimumProperty =
        AvaloniaProperty.Register<Calendar, DateTimeOffset?>(nameof(Minimum));

    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> MaximumProperty =
        AvaloniaProperty.Register<Calendar, DateTimeOffset?>(nameof(Maximum));

    /// <summary>Defines the <see cref="DateFilter"/> property.</summary>
    public static readonly StyledProperty<Func<DateTimeOffset, bool>?> DateFilterProperty =
        AvaloniaProperty.Register<Calendar, Func<DateTimeOffset, bool>?>(nameof(DateFilter));

    /// <summary>Defines the <see cref="FirstDayOfWeek"/> property.</summary>
    public static readonly StyledProperty<DayOfWeek> FirstDayOfWeekProperty =
        AvaloniaProperty.Register<Calendar, DayOfWeek>(nameof(FirstDayOfWeek), CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);

    /// <summary>Defines the <see cref="ShowWeekNumbers"/> property.</summary>
    public static readonly StyledProperty<bool> ShowWeekNumbersProperty =
        AvaloniaProperty.Register<Calendar, bool>(nameof(ShowWeekNumbers));

    /// <summary>Defines the <see cref="ShowOutsideDays"/> property.</summary>
    public static readonly StyledProperty<bool> ShowOutsideDaysProperty =
        AvaloniaProperty.Register<Calendar, bool>(nameof(ShowOutsideDays), true);

    /// <summary>Defines the <see cref="ShowTodayButton"/> property.</summary>
    public static readonly StyledProperty<bool> ShowTodayButtonProperty =
        AvaloniaProperty.Register<Calendar, bool>(nameof(ShowTodayButton));

    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Calendar, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Calendar, ControlSize>(nameof(Size), ControlSize.Medium);

    private enum View { Days, Months, Years }

    private readonly Dictionary<Border, DateTime> _cells = [];
    private AvaloniaButton? _previous;
    private AvaloniaButton? _next;
    private AvaloniaButton? _title;
    private AvaloniaButton? _today;
    private Grid? _grid;
    private View _view = View.Days;
    private DateTime _focus = DateTime.Today;
    private DateTime? _hover;
    private bool _focusVisible;

    static Calendar()
    {
        FocusableProperty.OverrideDefaultValue<Calendar>(true);
    }

    /// <summary>Creates a calendar.</summary>
    public Calendar()
    {
        SelectedDates.CollectionChanged += OnCollectionChanged;
        DisabledDates.CollectionChanged += OnCollectionChanged;
        Markers.CollectionChanged += OnCollectionChanged;
        UpdateState();
    }

    /// <summary>How days are chosen: one, several, a range, or none.</summary>
    public DateSelectionMode SelectionMode { get => GetValue(SelectionModeProperty); set => SetValue(SelectionModeProperty, value); }

    /// <summary>The chosen day in <see cref="DateSelectionMode.Single"/> mode. Binds two-way. Any time of day it carries is kept.</summary>
    public DateTimeOffset? SelectedDate { get => GetValue(SelectedDateProperty); set => SetValue(SelectedDateProperty, value); }

    /// <summary>The first day of the range in <see cref="DateSelectionMode.Range"/> mode. Binds two-way.</summary>
    public DateTimeOffset? RangeStart { get => GetValue(RangeStartProperty); set => SetValue(RangeStartProperty, value); }

    /// <summary>The last day of the range. It is empty while the first day has been chosen and the last has not. Binds two-way.</summary>
    public DateTimeOffset? RangeEnd { get => GetValue(RangeEndProperty); set => SetValue(RangeEndProperty, value); }

    /// <summary>The days chosen in <see cref="DateSelectionMode.Multiple"/> mode.</summary>
    public AvaloniaList<DateTimeOffset> SelectedDates { get; } = [];

    /// <summary>Any date in the month being shown. Unset, the calendar shows the month of the chosen day, or this month. Binds two-way.</summary>
    public DateTimeOffset? DisplayDate { get => GetValue(DisplayDateProperty); set => SetValue(DisplayDateProperty, value); }

    /// <summary>The earliest day that can be chosen. Earlier days are shown dimmed.</summary>
    public DateTimeOffset? Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }

    /// <summary>The latest day that can be chosen. Later days are shown dimmed.</summary>
    public DateTimeOffset? Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }

    /// <summary>Days that cannot be chosen, such as holidays or days that are fully booked.</summary>
    public AvaloniaList<DateTimeOffset> DisabledDates { get; } = [];

    /// <summary>A rule for the days that can be chosen: return false for a day that cannot, such as every weekend. It is asked once for each shown day.</summary>
    public Func<DateTimeOffset, bool>? DateFilter { get => GetValue(DateFilterProperty); set => SetValue(DateFilterProperty, value); }

    /// <summary>The day each week starts on. It defaults to the current culture's.</summary>
    public DayOfWeek FirstDayOfWeek { get => GetValue(FirstDayOfWeekProperty); set => SetValue(FirstDayOfWeekProperty, value); }

    /// <summary>Adds a column of ISO week numbers before the days.</summary>
    public bool ShowWeekNumbers { get => GetValue(ShowWeekNumbersProperty); set => SetValue(ShowWeekNumbersProperty, value); }

    /// <summary>Shows the last days of the month before and the first days of the month after, dimmed, to fill the first and last weeks.</summary>
    public bool ShowOutsideDays { get => GetValue(ShowOutsideDaysProperty); set => SetValue(ShowOutsideDaysProperty, value); }

    /// <summary>Adds a Today button below the days that shows this month and, when it can be chosen, chooses today in single mode.</summary>
    public bool ShowTodayButton { get => GetValue(ShowTodayButtonProperty); set => SetValue(ShowTodayButtonProperty, value); }

    /// <summary>Shows the dates and the current choice but ignores the pointer and keyboard. Bindings and code can still change it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>Size of the day cells and their text.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <summary>Days that have something on them. Each shows up to three dots under its number.</summary>
    public AvaloniaList<CalendarMarker> Markers { get; } = [];

    /// <summary>Raised when the chosen day, days or range changes, by the person or by code.</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>Shows today's month and, in single mode, chooses today when it can be chosen.</summary>
    public void GoToToday()
    {
        var today = DateTime.Today;
        _view = View.Days;
        _focus = today;
        SetCurrentValue(DisplayDateProperty, ToOffset(today));
        if (SelectionMode == DateSelectionMode.Single && IsSelectable(today)) Choose(today);
        else Refresh();
    }

    /// <summary>Clears the chosen day, days or range.</summary>
    public void ClearSelection()
    {
        SetCurrentValue(SelectedDateProperty, null);
        SetCurrentValue(RangeStartProperty, null);
        SetCurrentValue(RangeEndProperty, null);
        SelectedDates.Clear();
    }

    /// <summary>Whether a day can be chosen: inside <see cref="Minimum"/> and <see cref="Maximum"/>, not disabled, and allowed by <see cref="DateFilter"/>.</summary>
    public bool IsSelectable(DateTimeOffset date) => IsSelectable(date.Date);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_previous is not null) _previous.Click -= OnPreviousClick;
        if (_next is not null) _next.Click -= OnNextClick;
        if (_title is not null) _title.Click -= OnTitleClick;
        if (_today is not null) _today.Click -= OnTodayClick;
        if (_grid is not null) _grid.PointerMoved -= OnGridMoved;
        if (_grid is not null) _grid.PointerExited -= OnGridExited;

        base.OnApplyTemplate(e);
        _previous = e.NameScope.Find<AvaloniaButton>("PART_Previous");
        _next = e.NameScope.Find<AvaloniaButton>("PART_Next");
        _title = e.NameScope.Find<AvaloniaButton>("PART_Title");
        _today = e.NameScope.Find<AvaloniaButton>("PART_TodayButton");
        _grid = e.NameScope.Find<Grid>("PART_Grid");

        if (_previous is not null) _previous.Click += OnPreviousClick;
        if (_next is not null) _next.Click += OnNextClick;
        if (_title is not null) _title.Click += OnTitleClick;
        if (_today is not null) _today.Click += OnTodayClick;
        if (_grid is not null) _grid.PointerMoved += OnGridMoved;
        if (_grid is not null) _grid.PointerExited += OnGridExited;
        Refresh();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;

        if (property == SelectedDateProperty || property == RangeStartProperty || property == RangeEndProperty)
        {
            // Show the month of a choice made from outside, so a bound value is never out of sight.
            var shown = property == SelectedDateProperty ? SelectedDate : RangeStart;
            if (property != RangeEndProperty && shown is { } date && (DisplayDate is not { } display || display.Year != date.Year || display.Month != date.Month))
            {
                _focus = date.Date;
                SetCurrentValue(DisplayDateProperty, date);
            }

            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Refresh();
        }
        else if (property == SizeProperty)
        {
            UpdateState();
            Refresh();
        }
        else if (property == IsReadOnlyProperty)
        {
            UpdateState();
        }
        else if (property == DisplayDateProperty || property == SelectionModeProperty || property == MinimumProperty || property == MaximumProperty
                 || property == DateFilterProperty || property == FirstDayOfWeekProperty || property == ShowWeekNumbersProperty
                 || property == ShowOutsideDaysProperty || property == ShowTodayButtonProperty)
        {
            Refresh();
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(GotFocusEventArgs e)
    {
        base.OnGotFocus(e);

        // The ring on the focused day is for keyboard users; pressing a day with a pointer should not draw one.
        _focusVisible = e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional;
        ApplyState();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        _focusVisible = false;
        ApplyState();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || !IsEffectivelyEnabled || e.Source is AvaloniaButton) return;
        if (_view == View.Days) EnsureFocus();
        if (!_focusVisible) { _focusVisible = true; ApplyState(); }

        var handled = true;
        switch (e.Key)
        {
            case Key.Left: Step(-1, 0); break;
            case Key.Right: Step(1, 0); break;
            case Key.Up: Step(_view == View.Days ? -7 : -3, 0); break;
            case Key.Down: Step(_view == View.Days ? 7 : 3, 0); break;
            case Key.PageUp: Step(0, e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -12 : -1); break;
            case Key.PageDown: Step(0, e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 12 : 1); break;
            case Key.Home when _view == View.Days: Step(-WeekdayIndex(_focus), 0); break;
            case Key.End when _view == View.Days: Step(6 - WeekdayIndex(_focus), 0); break;
            case Key.Enter or Key.Space: Activate(_focus); break;
            case Key.Escape when _view != View.Days: _view = View.Days; Refresh(); break;
            default: handled = false; break;
        }

        e.Handled = handled;
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new CalendarPeer(this);

    private DateTimeFormatInfo Format => CultureInfo.CurrentCulture.DateTimeFormat;

    private DateTime DisplayMonth
    {
        get
        {
            var basis = DisplayDate ?? (SelectionMode switch
            {
                DateSelectionMode.Range => RangeStart,
                DateSelectionMode.Multiple => SelectedDates.Count > 0 ? SelectedDates[0] : null,
                _ => SelectedDate,
            }) ?? DateTimeOffset.Now;
            return new DateTime(basis.Year, basis.Month, 1);
        }
    }

    private double CellHeight => Size switch { ControlSize.Small => 32, ControlSize.Large => 48, _ => 40 };

    private static DateTimeOffset ToOffset(DateTime date)
    {
        var local = DateTime.SpecifyKind(date, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, TimeZoneInfo.Local.GetUtcOffset(local));
    }

    private bool IsSelectable(DateTime date)
    {
        var day = date.Date;
        if (Minimum is { } min && day < min.Date) return false;
        if (Maximum is { } max && day > max.Date) return false;
        if (DisabledDates.Any(disabled => disabled.Date == day)) return false;
        return DateFilter?.Invoke(ToOffset(day)) != false;
    }

    private int WeekdayIndex(DateTime date) => ((int)date.DayOfWeek - (int)FirstDayOfWeek + 7) % 7;

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ReferenceEquals(sender, SelectedDates)) SelectionChanged?.Invoke(this, EventArgs.Empty);
        Refresh();
    }

    private void UpdateState()
    {
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":readonly", IsReadOnly);
    }

    private void OnPreviousClick(object? sender, RoutedEventArgs e) => Navigate(-1);

    private void OnNextClick(object? sender, RoutedEventArgs e) => Navigate(1);

    private void OnTodayClick(object? sender, RoutedEventArgs e) => GoToToday();

    private void OnTitleClick(object? sender, RoutedEventArgs e)
    {
        _view = _view switch { View.Days => View.Months, View.Months => View.Years, _ => View.Days };
        Refresh();
        Focus();
    }

    private void Navigate(int direction)
    {
        switch (_view)
        {
            case View.Days: MoveToMonth(DisplayMonth.AddMonths(direction)); break;
            case View.Months: _focus = Clamp(_focus.AddYears(direction)); Refresh(); break;
            default: _focus = Clamp(_focus.AddYears(12 * direction)); Refresh(); break;
        }
    }

    private static DateTime Clamp(DateTime date) => date < DateTime.MinValue.AddYears(1) ? DateTime.MinValue.AddYears(1) : date > DateTime.MaxValue.AddYears(-1) ? DateTime.MaxValue.AddYears(-1) : date;

    private void MoveToMonth(DateTime month)
    {
        // Keep the focused day's position in the month it moves to, so Page Down feels like a step and not a jump.
        var day = Math.Min(_focus.Day, DateTime.DaysInMonth(month.Year, month.Month));
        _focus = new DateTime(month.Year, month.Month, day);
        SetCurrentValue(DisplayDateProperty, ToOffset(new DateTime(month.Year, month.Month, 1)));
    }

    private void Step(int days, int months)
    {
        switch (_view)
        {
            case View.Days:
                var target = Clamp(_focus.AddDays(days).AddMonths(months));
                if (Minimum is { } min && target < min.Date) target = min.Date;
                if (Maximum is { } max && target > max.Date) target = max.Date;
                _focus = target;
                if (target.Year != DisplayMonth.Year || target.Month != DisplayMonth.Month) SetCurrentValue(DisplayDateProperty, ToOffset(new DateTime(target.Year, target.Month, 1)));
                else ApplyState();
                break;
            case View.Months:
                _focus = Clamp(_focus.AddMonths(days + months));
                Refresh();
                break;
            default:
                _focus = Clamp(_focus.AddYears(days + months));
                Refresh();
                break;
        }
    }

    private void Activate(DateTime date)
    {
        switch (_view)
        {
            case View.Years:
                _focus = new DateTime(date.Year, Math.Min(_focus.Month, 12), 1);
                _view = View.Months;
                Refresh();
                break;
            case View.Months:
                _focus = new DateTime(date.Year, date.Month, Math.Min(_focus.Day, DateTime.DaysInMonth(date.Year, date.Month)));
                _view = View.Days;
                SetCurrentValue(DisplayDateProperty, ToOffset(new DateTime(date.Year, date.Month, 1)));
                Refresh();
                break;
            default:
                if (!IsReadOnly && SelectionMode != DateSelectionMode.None && IsSelectable(date)) Choose(date);
                break;
        }
    }

    private void Choose(DateTime date)
    {
        _focus = date;
        var chosen = ToOffset(date);

        switch (SelectionMode)
        {
            case DateSelectionMode.Single:
                SetCurrentValue(SelectedDateProperty, SelectedDate is { } previous ? ToOffset(date.Date + previous.TimeOfDay) : chosen);
                break;

            case DateSelectionMode.Multiple:
                var existing = SelectedDates.FirstOrDefault(selected => selected.Date == date.Date);
                if (existing != default) SelectedDates.Remove(existing);
                else SelectedDates.Add(chosen);
                break;

            case DateSelectionMode.Range:
                if (RangeStart is null || RangeEnd is not null)
                {
                    // A third press starts a new range.
                    SetCurrentValue(RangeEndProperty, null);
                    SetCurrentValue(RangeStartProperty, chosen);
                }
                else if (date.Date < RangeStart.Value.Date)
                {
                    SetCurrentValue(RangeEndProperty, RangeStart);
                    SetCurrentValue(RangeStartProperty, chosen);
                }
                else
                {
                    SetCurrentValue(RangeEndProperty, chosen);
                }

                break;
        }

        // A day from the month before or after brings that month into view.
        if (date.Year != DisplayMonth.Year || date.Month != DisplayMonth.Month) SetCurrentValue(DisplayDateProperty, ToOffset(new DateTime(date.Year, date.Month, 1)));
        else Refresh();
    }

    private void OnCellPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Border cell || !_cells.TryGetValue(cell, out var date)) return;
        if (!e.GetCurrentPoint(cell).Properties.IsLeftButtonPressed) return;

        Focus();
        _focus = date;
        Activate(date);
        e.Handled = true;
    }

    private void OnGridMoved(object? sender, PointerEventArgs e)
    {
        if (_view != View.Days || SelectionMode != DateSelectionMode.Range || RangeStart is null || RangeEnd is not null) return;
        Border? cell = null;
        for (var visual = _grid?.InputHitTest(e.GetPosition(_grid)) as Visual; visual is not null && !ReferenceEquals(visual, _grid); visual = visual.GetVisualParent())
        {
            if (visual is Border border && _cells.ContainsKey(border)) { cell = border; break; }
        }

        var hovered = cell is not null ? _cells[cell] : (DateTime?)null;
        if (hovered == _hover) return;
        _hover = hovered;
        ApplyState();
    }

    private void OnGridExited(object? sender, PointerEventArgs e)
    {
        if (_hover is null) return;
        _hover = null;
        ApplyState();
    }

    private void Refresh()
    {
        if (_grid is null) return;

        _cells.Clear();
        _grid.Children.Clear();
        _hover = null;

        switch (_view)
        {
            case View.Days: BuildDays(); break;
            case View.Months: BuildMonths(); break;
            default: BuildYears(); break;
        }

        UpdateHeader();
        ApplyState();
    }

    private void UpdateHeader()
    {
        var month = DisplayMonth;
        var culture = CultureInfo.CurrentCulture;

        if (_title is not null)
        {
            _title.Content = _view switch
            {
                View.Days => month.ToString("MMMM yyyy", culture),
                View.Months => _focus.Year.ToString(culture),
                _ => $"{YearsStart(_focus.Year).ToString(culture)} – {(YearsStart(_focus.Year) + 11).ToString(culture)}",
            };
            AutomationProperties.SetName(_title, _view switch { View.Days => "Choose a month", View.Months => "Choose a year", _ => "Back to days" });
        }

        if (_previous is not null)
        {
            _previous.IsEnabled = _view != View.Days || Minimum is not { } min || month.AddDays(-1) >= min.Date;
            AutomationProperties.SetName(_previous, _view switch { View.Days => "Previous month", View.Months => "Previous year", _ => "Previous years" });
        }

        if (_next is not null)
        {
            _next.IsEnabled = _view != View.Days || Maximum is not { } max || month.AddMonths(1) <= max.Date;
            AutomationProperties.SetName(_next, _view switch { View.Days => "Next month", View.Months => "Next year", _ => "Next years" });
        }

        if (_today is not null) _today.IsVisible = ShowTodayButton && _view == View.Days;
    }

    private static int YearsStart(int year) => year - year % 12;

    /// <summary>Keeps the focused day inside the month on show: the chosen day, else today, else the first.</summary>
    private void EnsureFocus()
    {
        var month = DisplayMonth;
        if (_focus.Year == month.Year && _focus.Month == month.Month) return;

        var chosen = SelectionMode == DateSelectionMode.Range ? RangeStart : SelectedDate;
        var today = DateTime.Today;
        _focus = chosen is { } c && c.Year == month.Year && c.Month == month.Month ? c.Date
            : today.Year == month.Year && today.Month == month.Month ? today
            : month;
    }

    private void BuildDays()
    {
        EnsureFocus();
        var month = DisplayMonth;
        var culture = CultureInfo.CurrentCulture;
        var weeks = ShowWeekNumbers;
        var offset = weeks ? 1 : 0;
        var height = CellHeight;

        _grid!.ColumnDefinitions = new ColumnDefinitions(weeks ? "Auto,*,*,*,*,*,*,*" : "*,*,*,*,*,*,*");
        _grid.RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto,Auto");

        for (var column = 0; column < 7; column++)
        {
            var day = (DayOfWeek)(((int)FirstDayOfWeek + column) % 7);
            var name = new TextBlock { Text = Format.GetShortestDayName(day), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            name.Classes.Add("weekday");
            var host = new Border { Height = height * 0.8, MinWidth = height, Child = name };
            AutomationProperties.SetName(host, Format.GetDayName(day));
            Grid.SetColumn(host, column + offset);
            _grid.Children.Add(host);
        }

        var first = month.AddDays(-WeekdayIndex(month));
        var markers = Markers.GroupBy(marker => marker.Date.Date).ToDictionary(group => group.Key, group => group.ToList());

        for (var row = 0; row < 6; row++)
        {
            var weekStart = first.AddDays(row * 7);

            if (weeks)
            {
                var number = new TextBlock { Text = ISOWeek.GetWeekOfYear(weekStart.AddDays(3)).ToString(culture), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                number.Classes.Add("weeknumber");
                var host = new Border { Height = height, MinWidth = height * 0.8, Padding = new Thickness(0, 0, 4, 0), Child = number };
                Grid.SetRow(host, row + 1);
                _grid.Children.Add(host);
            }

            for (var column = 0; column < 7; column++)
            {
                var date = weekStart.AddDays(column);
                var outside = date.Month != month.Month;
                var cell = MakeCell(date.Day.ToString(culture), date, height, outside && !ShowOutsideDays, date.ToString("D", culture));
                if (markers.TryGetValue(date, out var found)) AddMarkers(cell, found);
                Grid.SetRow(cell, row + 1);
                Grid.SetColumn(cell, column + offset);
                _grid.Children.Add(cell);
            }
        }
    }

    private void BuildMonths()
    {
        var culture = CultureInfo.CurrentCulture;
        _grid!.ColumnDefinitions = new ColumnDefinitions("*,*,*");
        _grid.RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto");

        for (var index = 0; index < 12; index++)
        {
            var date = new DateTime(_focus.Year, index + 1, 1);
            var cell = MakeCell(Format.GetAbbreviatedMonthName(index + 1), date, CellHeight * 1.3, false, date.ToString("MMMM yyyy", culture), wide: true);
            Grid.SetRow(cell, index / 3);
            Grid.SetColumn(cell, index % 3);
            _grid.Children.Add(cell);
        }
    }

    private void BuildYears()
    {
        var culture = CultureInfo.CurrentCulture;
        var start = YearsStart(_focus.Year);
        _grid!.ColumnDefinitions = new ColumnDefinitions("*,*,*");
        _grid.RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto");

        for (var index = 0; index < 12; index++)
        {
            var year = start + index;
            if (year < 1 || year > 9998) continue;
            var date = new DateTime(year, 1, 1);
            var cell = MakeCell(year.ToString(culture), date, CellHeight * 1.3, false, year.ToString(culture), wide: true);
            Grid.SetRow(cell, index / 3);
            Grid.SetColumn(cell, index % 3);
            _grid.Children.Add(cell);
        }
    }

    private Border MakeCell(string text, DateTime date, double height, bool hidden, string automationName, bool wide = false)
    {
        var diameter = height - 4;
        var number = new TextBlock { Text = text, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        number.Classes.Add("number");

        // The disc is a circle for a day and a pill for a month or a year.
        var disc = new Border
        {
            Height = diameter, MinWidth = diameter, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            Padding = wide ? new Thickness(14, 0) : default, Child = number,
        };
        disc.Classes.Add("disc");

        var cell = new Border { Height = height, MinWidth = height, Child = new Panel { Children = { disc } } };
        cell.Classes.Add("cell");
        AutomationProperties.SetName(cell, automationName);

        if (hidden)
        {
            cell.Child = null;
            cell.IsHitTestVisible = false;
        }
        else
        {
            cell.PointerPressed += OnCellPressed;
        }

        _cells[cell] = date;
        return cell;
    }

    private static void AddMarkers(Border cell, List<CalendarMarker> markers)
    {
        if (cell.Child is not Panel panel) return;

        var dots = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 2), IsHitTestVisible = false };
        foreach (var marker in markers.Take(3))
        {
            var dot = new Border { Width = 4, Height = 4, CornerRadius = new CornerRadius(2) };
            dot.Classes.Add("dot");
            if (marker.Brush is { } brush) dot.Background = brush;
            else dot.Bind(Border.BackgroundProperty, dot.GetResourceObservable("KitBrushPrimary"));
            dots.Children.Add(dot);
        }

        panel.Children.Add(dots);
        var labels = markers.Select(marker => marker.Label).Where(label => !string.IsNullOrEmpty(label)).ToList();
        if (labels.Count > 0)
        {
            AutomationProperties.SetName(cell, $"{AutomationProperties.GetName(cell)}, {string.Join(", ", labels)}");
        }
    }

    private static void Flag(Border cell, string name, bool on) => ((IPseudoClasses)cell.Classes).Set(name, on);

    /// <summary>Re-reads the choice, the focus and the hover into the cells without rebuilding them.</summary>
    private void ApplyState()
    {
        var today = DateTime.Today;
        var month = DisplayMonth;
        var focused = IsFocused && _focusVisible;

        var start = SelectionMode == DateSelectionMode.Range ? RangeStart?.Date : null;
        var end = SelectionMode == DateSelectionMode.Range ? RangeEnd?.Date : null;
        var previewEnd = end ?? (start is not null ? _hover : null);
        DateTime? low = start is null || previewEnd is null ? start : (start <= previewEnd ? start : previewEnd);
        DateTime? high = start is null || previewEnd is null ? null : (start <= previewEnd ? previewEnd : start);

        foreach (var (cell, date) in _cells)
        {
            Flag(cell, ":readonly", IsReadOnly);
            if (_view == View.Days)
            {
                var selected = SelectionMode switch
                {
                    DateSelectionMode.Single => SelectedDate?.Date == date,
                    DateSelectionMode.Multiple => SelectedDates.Any(chosen => chosen.Date == date),
                    DateSelectionMode.Range => start == date || end == date,
                    _ => false,
                };

                var ranged = low is not null && high is not null && high > low;
                Flag(cell, ":today", date == today);
                Flag(cell, ":selected", selected);
                Flag(cell, ":outside", date.Month != month.Month);
                Flag(cell, ":disabled", !IsSelectable(date));
                Flag(cell, ":range-start", ranged && date == low);
                Flag(cell, ":range-end", ranged && date == high);
                Flag(cell, ":in-range", ranged && date > low && date < high);
                Flag(cell, ":focused", focused && date == _focus.Date);
            }
            else if (_view == View.Months)
            {
                Flag(cell, ":today", date.Year == today.Year && date.Month == today.Month);
                Flag(cell, ":selected", date.Year == month.Year && date.Month == month.Month);
                Flag(cell, ":focused", focused && date.Month == _focus.Month);
                Flag(cell, ":disabled", (Minimum is { } min && date.AddMonths(1).AddDays(-1) < min.Date) || (Maximum is { } max && date > max.Date));
            }
            else
            {
                Flag(cell, ":today", date.Year == today.Year);
                Flag(cell, ":selected", date.Year == month.Year);
                Flag(cell, ":focused", focused && date.Year == _focus.Year);
                Flag(cell, ":disabled", (Minimum is { } min && date.AddYears(1).AddDays(-1) < min.Date) || (Maximum is { } max && date > max.Date));
            }
        }
    }

    private sealed class CalendarPeer(Calendar owner) : ControlAutomationPeer(owner)
    {
        protected override string GetClassNameCore() => nameof(Calendar);

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Calendar;

        protected override string? GetNameCore() => base.GetNameCore() ?? owner.DisplayMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
    }
}
