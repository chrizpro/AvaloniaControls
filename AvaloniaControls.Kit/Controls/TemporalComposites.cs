using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An inclusive date interval with independently nullable endpoints.</summary>
public readonly record struct DateRange(DateTimeOffset? Start, DateTimeOffset? End);
/// <summary>Two date editors whose interval is validated and committed atomically.</summary>
public class DateRangeField : UserControl
{
    /// <summary>Identifies the external form validation message.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<DateRangeField, string?>(nameof(ErrorText));
    /// <summary>External validation message; domain selection errors retain their own message.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    private readonly TextBlock _validationError = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    /// <summary>Minimum separation of nonempty endpoints, measured in calendar days.</summary>
    public static readonly StyledProperty<TimeSpan?> MinimumDurationProperty = AvaloniaProperty.Register<DateRangeField, TimeSpan?>(nameof(MinimumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>Constrains the accepted interval duration.</summary>
    public TimeSpan? MinimumDuration { get => GetValue(MinimumDurationProperty); set => SetValue(MinimumDurationProperty, value); }
    /// <summary>Maximum separation of nonempty endpoints, measured in calendar days.</summary>
    public static readonly StyledProperty<TimeSpan?> MaximumDurationProperty = AvaloniaProperty.Register<DateRangeField, TimeSpan?>(nameof(MaximumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>Constrains the accepted interval duration.</summary>
    public TimeSpan? MaximumDuration { get => GetValue(MaximumDurationProperty); set => SetValue(MaximumDurationProperty, value); }
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<DateRange> ValueProperty = AvaloniaProperty.Register<DateRangeField, DateRange>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<DateRangeField, bool>(nameof(IsReadOnly));
    /// <summary>Provides value.</summary>
    public DateRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Provides is read only.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Provides allow open ended.</summary>
    public bool AllowOpenEnded { get; set; }
    /// <summary>Provides start.</summary>
    public DateTimeField Start { get; } = new() { Label = "Start", UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Provides end.</summary>
    public DateTimeField End { get; } = new() { Label = "End", UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Provides is range unavailable.</summary>
    public Func<DateRange, bool>? IsRangeUnavailable { get; set; }
    /// <summary>Provides accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Provides canceled.</summary>
    public event EventHandler? Canceled;
    /// <summary>Provides validation message.</summary>
    public string? ValidationMessage { get; private set; }
    private readonly TextBlock _error = new();
    /// <summary>Provides date range field.</summary>
    public DateRangeField()
    {
        var body = new StackPanel { Spacing = 8 };
        var editors = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*") };
        editors.Children.Add(Start); Grid.SetColumn(End, 1); editors.Children.Add(End); body.Children.Add(editors);
        var actions = new StackPanel { Spacing = 8, Orientation = Avalonia.Layout.Orientation.Horizontal };
        var accept = new Button { Content = "Apply range" }; var cancel = new Button { Content = "Cancel" };
        actions.Children.Add(accept); actions.Children.Add(cancel); body.Children.Add(_error); body.Children.Add(_validationError); body.Children.Add(actions); Content = body;
        accept.Click += (_, _) => Accept(); cancel.Click += (_, _) => Cancel();
    }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change); if (change.Property == ErrorTextProperty) _validationError.Text = ErrorText;
        if (change.Property == ValueProperty) Synchronize();
        if (change.Property == IsReadOnlyProperty) Start.IsReadOnly = End.IsReadOnly = IsReadOnly;
    }
    private void Synchronize() { Start.Cancel(); End.Cancel(); Start.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.Start); End.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.End); }
    /// <summary>Provides accept.</summary>
    public bool Accept()
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Start.ValidationReason != SelectionValidationReason.None || End.ValidationReason != SelectionValidationReason.None) return false;
        var candidate = new DateRange(Start.IsEditing ? Start.DraftValue : Start.SelectedDate, End.IsEditing ? End.DraftValue : End.SelectedDate);
        if (candidate.Start is { } first && !Start.IsDateSelectable(first) || candidate.End is { } last && !End.IsDateSelectable(last))
        { ValidationMessage = _error.Text = "An endpoint is unavailable."; return false; }
        if (candidate.Start is { } from && candidate.End is { } to && (MinimumDuration is { } minimum && to.Date - from.Date < minimum || MaximumDuration is { } maximum && to.Date - from.Date > maximum))
        { ValidationMessage = _error.Text = "The range duration is outside the allowed bounds."; return false; }
        if (!AllowOpenEnded && (candidate.Start is null) != (candidate.End is null) || candidate.Start is { } start && candidate.End is { } end && start.Date > end.Date || IsRangeUnavailable?.Invoke(candidate) == true)
        { ValidationMessage = _error.Text = "Choose an ordered, available range."; return false; }
        SetCurrentValue(ValueProperty, candidate); Synchronize(); ValidationMessage = _error.Text = null; Accepted?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <summary>Provides cancel.</summary>
    public void Cancel() { Synchronize(); ValidationMessage = _error.Text = null; Canceled?.Invoke(this, EventArgs.Empty); }
}
