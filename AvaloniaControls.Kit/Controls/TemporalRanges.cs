using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides time range.</summary>
public readonly record struct TimeRange(TimeSpan? Start, TimeSpan? End);
/// <summary>Provides date time range.</summary>
public readonly record struct DateTimeRange(DateTimeOffset? Start, DateTimeOffset? End);
/// <summary>A time-of-day interval, optionally crossing midnight.</summary>
public class TimeRangeField : UserControl
{
    /// <summary>Identifies the external form validation message.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<TimeRangeField, string?>(nameof(ErrorText));
    /// <summary>External validation message; domain selection errors retain their own message.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    private readonly TextBlock _validationError = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<TimeRange> ValueProperty = AvaloniaProperty.Register<TimeRangeField, TimeRange>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<TimeRangeField, bool>(nameof(IsReadOnly));
    /// <summary>Provides value.</summary>
    public TimeRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Provides allow overnight.</summary>
    public bool AllowOvernight { get; set; } = true;
    /// <summary>Provides minimum duration.</summary>
    public static readonly StyledProperty<TimeSpan?> MinimumDurationProperty = AvaloniaProperty.Register<TimeRangeField, TimeSpan?>(nameof(MinimumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>Constrains the accepted interval duration.</summary>
    public TimeSpan? MinimumDuration { get => GetValue(MinimumDurationProperty); set => SetValue(MinimumDurationProperty, value); }
    /// <summary>Provides maximum duration.</summary>
    public static readonly StyledProperty<TimeSpan?> MaximumDurationProperty = AvaloniaProperty.Register<TimeRangeField, TimeSpan?>(nameof(MaximumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>Constrains the accepted interval duration.</summary>
    public TimeSpan? MaximumDuration { get => GetValue(MaximumDurationProperty); set => SetValue(MaximumDurationProperty, value); }
    /// <summary>Provides start.</summary>
    public TimeField Start { get; } = new() { Label = "Start time", Is24Hour = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Provides end.</summary>
    public TimeField End { get; } = new() { Label = "End time", Is24Hour = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Provides accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Provides canceled.</summary>
    public event EventHandler? Canceled;
    /// <summary>Provides validation message.</summary>
    public string? ValidationMessage { get; private set; }
    private readonly TextBlock _error = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    /// <summary>Provides time range field.</summary>
    public TimeRangeField()
    {
        var body = new StackPanel { Spacing = 8 }; body.Children.Add(Start); body.Children.Add(End); body.Children.Add(_error); body.Children.Add(_validationError);
        var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        var accept = new Button { Content = "Apply time range" }; var cancel = new Button { Content = "Cancel" };
        accept.Click += (_, _) => Accept(); cancel.Click += (_, _) => Cancel(); actions.Children.Add(accept); actions.Children.Add(cancel); body.Children.Add(actions); Content = body;
    }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == ErrorTextProperty) _validationError.Text = ErrorText; if (change.Property == ValueProperty) Synchronize(); if (change.Property == IsReadOnlyProperty) Start.IsReadOnly = End.IsReadOnly = IsReadOnly; }
    private void Synchronize() { Start.Cancel(); End.Cancel(); Start.SetCurrentValue(TimeField.SelectedTimeProperty, Value.Start); End.SetCurrentValue(TimeField.SelectedTimeProperty, Value.End); }
    /// <summary>Provides accept.</summary>
    public bool Accept()
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Start.ValidationReason != SelectionValidationReason.None || End.ValidationReason != SelectionValidationReason.None) return false;
        var candidate = new TimeRange(Start.IsEditing ? Start.DraftValue : Start.SelectedTime, End.IsEditing ? End.DraftValue : End.SelectedTime);
        if ((candidate.Start is null) != (candidate.End is null)) return Reject("Complete both endpoints.");
        if (candidate.Start is { } start && candidate.End is { } end)
        {
            if (!Start.IsTimeSelectable(start) || !End.IsTimeSelectable(end)) return Reject("An endpoint is unavailable.");
            var duration = end - start; if (duration < TimeSpan.Zero) { if (!AllowOvernight) return Reject("The end must follow the start."); duration += TimeSpan.FromDays(1); }
            if (MinimumDuration is { } min && duration < min || MaximumDuration is { } max && duration > max) return Reject("The duration is outside the allowed bounds.");
        }
        SetCurrentValue(ValueProperty, candidate); Synchronize(); ValidationMessage = _error.Text = null; Accepted?.Invoke(this, EventArgs.Empty); return true;
    }
    private bool Reject(string message) { ValidationMessage = _error.Text = message; return false; }
    /// <summary>Provides cancel.</summary>
    public void Cancel() { Synchronize(); ValidationMessage = _error.Text = null; Canceled?.Invoke(this, EventArgs.Empty); }
}
/// <summary>An interval of instants. Each endpoint is a date field that includes the time of day.</summary>
public class DateTimeRangeField : UserControl
{
    /// <summary>Identifies the external form validation message.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<DateTimeRangeField, string?>(nameof(ErrorText));
    /// <summary>External validation message; domain selection errors retain their own message.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    private readonly TextBlock _validationError = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<DateTimeRange> ValueProperty = AvaloniaProperty.Register<DateTimeRangeField, DateTimeRange>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<DateTimeRangeField, bool>(nameof(IsReadOnly));
    /// <summary>Provides value.</summary>
    public DateTimeRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Provides minimum duration.</summary>
    public static readonly StyledProperty<TimeSpan?> MinimumDurationProperty = AvaloniaProperty.Register<DateTimeRangeField, TimeSpan?>(nameof(MinimumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>Constrains the accepted interval duration.</summary>
    public TimeSpan? MinimumDuration { get => GetValue(MinimumDurationProperty); set => SetValue(MinimumDurationProperty, value); }
    /// <summary>Provides maximum duration.</summary>
    public static readonly StyledProperty<TimeSpan?> MaximumDurationProperty = AvaloniaProperty.Register<DateTimeRangeField, TimeSpan?>(nameof(MaximumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>Constrains the accepted interval duration.</summary>
    public TimeSpan? MaximumDuration { get => GetValue(MaximumDurationProperty); set => SetValue(MaximumDurationProperty, value); }
    /// <summary>Provides start.</summary>
    public DateTimeField Start { get; } = new() { Label = "Start", IncludeTime = true, UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Provides end.</summary>
    public DateTimeField End { get; } = new() { Label = "End", IncludeTime = true, UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Provides accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Provides canceled.</summary>
    public event EventHandler? Canceled;
    /// <summary>Provides validation message.</summary>
    public string? ValidationMessage { get; private set; }
    private readonly TextBlock _error = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    /// <summary>Provides date time range field.</summary>
    public DateTimeRangeField()
    {
        var body = new StackPanel { Spacing = 8 }; body.Children.Add(Start); body.Children.Add(End); body.Children.Add(_error); body.Children.Add(_validationError);
        var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        var accept = new Button { Content = "Apply date-time range" }; var cancel = new Button { Content = "Cancel" };
        accept.Click += (_, _) => Accept(); cancel.Click += (_, _) => Cancel(); actions.Children.Add(accept); actions.Children.Add(cancel); body.Children.Add(actions); Content = body;
    }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == ErrorTextProperty) _validationError.Text = ErrorText; if (change.Property == ValueProperty) Synchronize(); if (change.Property == IsReadOnlyProperty) Start.IsReadOnly = End.IsReadOnly = IsReadOnly; }
    private void Synchronize() { Start.Cancel(); End.Cancel(); Start.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.Start); End.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.End); }
    /// <summary>Provides accept.</summary>
    public bool Accept()
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Start.ValidationReason != SelectionValidationReason.None || End.ValidationReason != SelectionValidationReason.None) return false;
        var start = Start.IsEditing ? Start.DraftValue : Start.SelectedDate;
        var end = End.IsEditing ? End.DraftValue : End.SelectedDate;
        if (start is { } first && !Start.IsDateSelectable(first) || end is { } last && !End.IsDateSelectable(last))
        { ValidationMessage = _error.Text = "An endpoint is unavailable."; return false; }
        if ((start is null) != (end is null) || start is { } from && end is { } to && (to < from || MinimumDuration is { } min && to - from < min || MaximumDuration is { } max && to - from > max))
        { ValidationMessage = _error.Text = "Choose an ordered interval within the duration bounds."; return false; }
        SetCurrentValue(ValueProperty, new(start, end)); Synchronize(); ValidationMessage = _error.Text = null; Accepted?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <summary>Provides cancel.</summary>
    public void Cancel() { Synchronize(); ValidationMessage = _error.Text = null; Canceled?.Invoke(this, EventArgs.Empty); }
}
