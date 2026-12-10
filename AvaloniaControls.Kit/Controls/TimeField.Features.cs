using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

public partial class TimeField
{
    /// <summary>Defines the inclusive earliest time of day.</summary>
    public static readonly StyledProperty<TimeSpan?> MinTimeProperty = AvaloniaProperty.Register<TimeField, TimeSpan?>(nameof(MinTime), validate: IsTimeOfDay);
    /// <summary>Defines the inclusive latest time of day.</summary>
    public static readonly StyledProperty<TimeSpan?> MaxTimeProperty = AvaloniaProperty.Register<TimeField, TimeSpan?>(nameof(MaxTime), validate: IsTimeOfDay);
    /// <summary>Defines the unavailable-time rule.</summary>
    public static readonly StyledProperty<Func<TimeSpan, bool>?> IsTimeUnavailableProperty = AvaloniaProperty.Register<TimeField, Func<TimeSpan, bool>?>(nameof(IsTimeUnavailable));
    /// <summary>Defines the optional clear button.</summary>
    public static readonly StyledProperty<bool> IsClearableProperty = AvaloniaProperty.Register<TimeField, bool>(nameof(IsClearable));
    /// <summary>Inclusive earliest accepted time. An earlier maximum makes an overnight interval.</summary>
    public TimeSpan? MinTime { get => GetValue(MinTimeProperty); set => SetValue(MinTimeProperty, value); }
    /// <summary>Inclusive latest accepted time.</summary>
    public TimeSpan? MaxTime { get => GetValue(MaxTimeProperty); set => SetValue(MaxTimeProperty, value); }
    /// <summary>Returns true for an unavailable time, such as a booked appointment.</summary>
    public Func<TimeSpan, bool>? IsTimeUnavailable { get => GetValue(IsTimeUnavailableProperty); set => SetValue(IsTimeUnavailableProperty, value); }
    /// <summary>Individual excluded times. Changes recheck the selected value.</summary>
    public ObservableCollection<TimeSpan> ExcludedTimes { get; } = [];
    /// <summary>Offers a button to clear the selected time.</summary>
    public bool IsClearable { get => GetValue(IsClearableProperty); set => SetValue(IsClearableProperty, value); }

    private bool _syncingPicker;
    private bool _restoringTime;
    private TimeSpan? _acceptedTime;
    private Avalonia.Controls.Button? _clear;

    /// <summary>Creates a time field with independent exclusions.</summary>
    public TimeField()
    {
        ExcludedTimes.CollectionChanged += (_, _) => RefreshConstraints();
        Shortcuts.CollectionChanged += (_, _) => RebuildShortcuts();
    }

    private static bool IsTimeOfDay(TimeSpan? time) => time is null || (time >= TimeSpan.Zero && time < TimeSpan.FromDays(1));

    /// <summary>Checks day bounds, overnight intervals, and excluded times.</summary>
    public bool IsTimeSelectable(TimeSpan time) => ValidateTime(time) == SelectionValidationReason.None;

    /// <summary>Rechecks the selection after external rule data changes.</summary>
    public void RefreshConstraints()
    {
        if (SelectedTime is { } time && !IsTimeSelectable(time))
        {
            if (!PreserveInvalidValue) SetCurrentValue(SelectedTimeProperty, null);
            SetValidation(ValidateTime(time));
        }
        SyncTimePicker();
        RebuildDigitalChoices();
    }

    private void UpdateTimeConstraints(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == SelectedTimeProperty && !_restoringTime)
        {
            if (SelectedTime is { } time && !IsTimeSelectable(time))
            {
                SetValidation(ValidateTime(time));
                if (PreserveInvalidValue) { SyncTimePicker(); return; }
                _restoringTime = true;
                try { SetCurrentValue(SelectedTimeProperty, _acceptedTime); }
                finally { _restoringTime = false; }
            }
            else { _acceptedTime = SelectedTime; SetValidation(SelectionValidationReason.None); }
            SyncTimePicker();
        }
        if (change.Property == MinTimeProperty || change.Property == MaxTimeProperty || change.Property == IsTimeUnavailableProperty)
            RefreshConstraints();
        if (change.Property == IsReadOnlyProperty || change.Property == IsClearableProperty || change.Property == SelectedTimeProperty)
            PseudoClasses.Set(":clearable", IsClearable && SelectedTime is not null && !IsReadOnly);
    }

    private void SyncTimePicker()
    {
        _syncingPicker = true;
        try
        {
            var candidate = IsEditing ? DraftValue : SelectedTime;
            if (candidate is { } value && (value < TimeSpan.Zero || value >= TimeSpan.FromDays(1))) candidate = null;
            if (_picker is not null && _picker.SelectedTime != candidate) _picker.SelectedTime = candidate;
        }
        finally { _syncingPicker = false; }
    }

    private void ApplyTimeFeatures(TemplateAppliedEventArgs e)
    {
        if (_clear is not null) _clear.Click -= OnClearTimeClick;
        _clear = e.NameScope.Find<Avalonia.Controls.Button>("PART_Clear");
        if (_clear is not null) _clear.Click += OnClearTimeClick;
        PseudoClasses.Set(":clearable", IsClearable && SelectedTime is not null && !IsReadOnly);
    }

    private void OnClearTimeClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { ClearTime(); e.Handled = true; }
}
