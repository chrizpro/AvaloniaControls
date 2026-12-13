using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides time field. depth.</summary>
public partial class TimeField
{
    /// <summary>Identifies the RequireConfirmation property.</summary>
    public static readonly StyledProperty<bool> RequireConfirmationProperty = AvaloniaProperty.Register<TimeField, bool>(nameof(RequireConfirmation));
    /// <summary>Identifies the UseTextEntry property.</summary>
    public static readonly StyledProperty<bool> UseTextEntryProperty = AvaloniaProperty.Register<TimeField, bool>(nameof(UseTextEntry));
    /// <summary>Identifies the PreserveInvalidValue property.</summary>
    public static readonly StyledProperty<bool> PreserveInvalidValueProperty = AvaloniaProperty.Register<TimeField, bool>(nameof(PreserveInvalidValue));
    /// <summary>Identifies the ReferenceValue property.</summary>
    public static readonly StyledProperty<TimeSpan?> ReferenceValueProperty = AvaloniaProperty.Register<TimeField, TimeSpan?>(nameof(ReferenceValue));
    /// <summary>Identifies the DraftValue property.</summary>
    public static readonly DirectProperty<TimeField, TimeSpan?> DraftValueProperty = AvaloniaProperty.RegisterDirect<TimeField, TimeSpan?>(nameof(DraftValue), field => field.DraftValue);
    /// <summary>Identifies the IsEditing property.</summary>
    public static readonly DirectProperty<TimeField, bool> IsEditingProperty = AvaloniaProperty.RegisterDirect<TimeField, bool>(nameof(IsEditing), field => field.IsEditing);
    /// <summary>Identifies the ValidationReason property.</summary>
    public static readonly DirectProperty<TimeField, SelectionValidationReason> ValidationReasonProperty = AvaloniaProperty.RegisterDirect<TimeField, SelectionValidationReason>(nameof(ValidationReason), field => field.ValidationReason);
    /// <summary>Provides require confirmation.</summary>
    public bool RequireConfirmation { get => GetValue(RequireConfirmationProperty); set => SetValue(RequireConfirmationProperty, value); }
    /// <summary>Provides use text entry.</summary>
    public bool UseTextEntry { get => GetValue(UseTextEntryProperty); set => SetValue(UseTextEntryProperty, value); }
    /// <summary>Provides preserve invalid value.</summary>
    public bool PreserveInvalidValue { get => GetValue(PreserveInvalidValueProperty); set => SetValue(PreserveInvalidValueProperty, value); }
    /// <summary>Provides reference value.</summary>
    public TimeSpan? ReferenceValue { get => GetValue(ReferenceValueProperty); set => SetValue(ReferenceValueProperty, value); }
    private TimeSpan? _draftValue;
    private bool _isEditing;
    private bool _updatingText;
    private SelectionValidationReason _validationReason;
    private InputChangeSource _draftSource;
    private string? _draftShortcut;
    private TextField? _textEntry;
    private Avalonia.Controls.Button? _acceptButton, _cancelButton;
    private Avalonia.Controls.StackPanel? _shortcutsPanel;
    /// <summary>Provides draft value.</summary>
    public TimeSpan? DraftValue { get => _draftValue; private set => SetAndRaise(DraftValueProperty, ref _draftValue, value); }
    /// <summary>Provides is editing.</summary>
    public bool IsEditing { get => _isEditing; private set => SetAndRaise(IsEditingProperty, ref _isEditing, value); }
    /// <summary>Provides validation reason.</summary>
    public SelectionValidationReason ValidationReason { get => _validationReason; private set => SetAndRaise(ValidationReasonProperty, ref _validationReason, value); }
    /// <summary>Provides shortcuts.</summary>
    public ObservableCollection<PickerShortcut<TimeSpan>> Shortcuts { get; } = [];
    /// <summary>Provides preview changed.</summary>
    public event EventHandler<PickerValueEventArgs<TimeSpan>>? PreviewChanged;
    /// <summary>Provides accepted.</summary>
    public event EventHandler<PickerValueEventArgs<TimeSpan>>? Accepted;
    /// <summary>Provides canceled.</summary>
    public event EventHandler? Canceled;
    /// <summary>Provides validation changed.</summary>
    public event EventHandler<SelectionValidationEventArgs>? ValidationChanged;

    /// <summary>Provides begin edit.</summary>
    public bool BeginEdit()
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        if (IsEditing) return true;
        DraftValue = SelectedTime; IsEditing = true;
        UpdateSessionAppearance(); return true;
    }
    /// <summary>Provides preview value.</summary>
    public bool PreviewValue(TimeSpan? value, InputChangeSource source = InputChangeSource.Programmatic)
    {
        if (!BeginEdit()) return false;
        var previous = DraftValue; DraftValue = value; _draftSource = source;
        SetValidation(value is { } candidate ? ValidateTime(candidate) : SelectionValidationReason.None);
        PreviewChanged?.Invoke(this, new(previous, value, source, _draftShortcut));
        SyncTimePicker();
        UpdateSessionAppearance();
        return ValidationReason == SelectionValidationReason.None;
    }
    /// <summary>Provides accept.</summary>
    public bool Accept()
    {
        if (!IsEditing || IsReadOnly || !IsEffectivelyEnabled || ValidationReason != SelectionValidationReason.None) return false;
        var candidate = DraftValue;
        if (candidate is { } actual && ValidateTime(actual) != SelectionValidationReason.None) { SetValidation(ValidateTime(actual)); return false; }
        var previous = SelectedTime;
        IsEditing = false;
        SetTime(candidate);
        Accepted?.Invoke(this, new(previous, SelectedTime, _draftSource, _draftShortcut));
        _draftShortcut = null;
        UpdateSessionAppearance(); UpdateEntryText(); SyncTimePicker(); return true;
    }
    /// <summary>Provides cancel.</summary>
    public bool Cancel()
    {
        if (!IsEditing) return false;
        IsEditing = false; DraftValue = SelectedTime; _draftShortcut = null;
        SetValidation(SelectedTime is { } candidate ? ValidateTime(candidate) : SelectionValidationReason.None);
        UpdateSessionAppearance(); UpdateEntryText(); SyncTimePicker();
        Canceled?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <summary>Provides apply shortcut.</summary>
    public bool ApplyShortcut(PickerShortcut<TimeSpan> shortcut)
    {
        ArgumentNullException.ThrowIfNull(shortcut);
        _draftShortcut = shortcut.Label;
        if (!PreviewValue(shortcut.GetValue(), InputChangeSource.Shortcut)) return false;
        UpdateEntryText(); return !shortcut.Accept || Accept();
    }
    private void SetValidation(SelectionValidationReason reason)
    {
        var changed = ValidationReason != reason;
        ValidationReason = reason;
        var message = reason switch
        {
            SelectionValidationReason.None => null,
            SelectionValidationReason.Incomplete => "Complete the time.",
            SelectionValidationReason.InvalidText => "Enter a valid time.",
            SelectionValidationReason.BeforeMinimum => "The time is before the minimum.",
            SelectionValidationReason.AfterMaximum => "The time is after the maximum.",
            _ => "This time is unavailable."
        };
        ReportSelectionError(message);
        if (_acceptButton is not null) _acceptButton.IsEnabled = IsEditing && reason == SelectionValidationReason.None && !IsReadOnly;
        if (changed) ValidationChanged?.Invoke(this, new(reason, message));
    }
    private void ApplySessionTemplate(TemplateAppliedEventArgs e)
    {
        if (_textEntry is not null) { _textEntry.PropertyChanged -= OnEntryChanged; _textEntry.KeyDown -= OnEntryKeyDown; }
        if (_acceptButton is not null) _acceptButton.Click -= OnAcceptClick;
        if (_cancelButton is not null) _cancelButton.Click -= OnCancelClick;
        _textEntry = e.NameScope.Find<TextField>("PART_TextEntry");
        _acceptButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_Accept");
        _cancelButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_Cancel");
        _shortcutsPanel = e.NameScope.Find<Avalonia.Controls.StackPanel>("PART_Shortcuts");
        if (_textEntry is not null) { _textEntry.PropertyChanged += OnEntryChanged; _textEntry.KeyDown += OnEntryKeyDown; }
        if (_acceptButton is not null) _acceptButton.Click += OnAcceptClick;
        if (_cancelButton is not null) _cancelButton.Click += OnCancelClick;
        UpdateEntryText(); UpdateSessionAppearance(); RebuildShortcuts();
    }
    private void RebuildShortcuts()
    {
        if (_shortcutsPanel is null) return;
        _shortcutsPanel.Children.Clear();
        foreach (var shortcut in Shortcuts)
        {
            var button = new Button { Content = shortcut.Label, IsEnabled = !IsReadOnly };
            button.Click += (_, _) => ApplyShortcut(shortcut);
            _shortcutsPanel.Children.Add(button);
        }
    }
    private void OnAcceptClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { Accept(); e.Handled = true; }
    private void OnCancelClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { Cancel(); e.Handled = true; }
    private void OnEntryKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key is Key.Up or Key.Down && _textEntry is not null && !IsReadOnly)
        {
            var section = _textEntry.Text?[..Math.Min(_textEntry.SelectionStart, _textEntry.Text.Length)].Count(character => !char.IsLetterOrDigit(character) && character != ' ') ?? 0;
            AdjustSection(section, e.Key == Key.Up ? 1 : -1);
            e.Handled = true; return;
        }
        if (e.Key == Key.Enter) { Accept(); e.Handled = true; }
        else if (e.Key == Key.Escape) { Cancel(); e.Handled = true; }
    }
    private void AdjustSection(int section, int direction)
    {
        var candidate = (IsEditing ? DraftValue : SelectedTime) ?? ReferenceValue ?? DateTime.Now.TimeOfDay;
        var amount = section == 0 ? TimeSpan.FromHours(direction) : section == 1 ? TimeSpan.FromMinutes(direction * MinuteIncrement) : TimeSpan.FromSeconds(direction);
        var ticks = (candidate + amount).Ticks % TimeSpan.TicksPerDay;
        if (ticks < 0) ticks += TimeSpan.TicksPerDay;
        PreviewValue(TimeSpan.FromTicks(ticks), InputChangeSource.Keyboard); UpdateEntryText();
    }
    private void OnEntryChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_updatingText || e.Property != Avalonia.Controls.TextBox.TextProperty || _textEntry is null) return;
        if (!BeginEdit()) { UpdateEntryText(); return; }
        var text = _textEntry.Text;
        if (string.IsNullOrWhiteSpace(text)) PreviewValue(null, InputChangeSource.Text);
        else if (TryParseEntry(text, out var value)) PreviewValue(value, InputChangeSource.Text);
        else SetValidation(text.Length < (TimeFormat ?? (Is24Hour ? "HH:mm" : "hh:mm tt")).Length && text.Any(char.IsDigit) ? SelectionValidationReason.Incomplete : SelectionValidationReason.InvalidText);
    }
    private void UpdateEntryText()
    {
        if (_textEntry is null) return;
        _updatingText = true;
        try { _textEntry.Text = (IsEditing ? DraftValue : SelectedTime) is { } value ? DateTime.Today.Add(value).ToString(TimeFormat ?? (Is24Hour ? "HH:mm" : "hh:mm tt"), System.Globalization.CultureInfo.CurrentCulture) : ""; }
        finally { _updatingText = false; }
    }
    private void UpdateSessionAppearance()
    {
        var strings = KitPreferences.GetStrings(this);
        if (_acceptButton is not null) _acceptButton.Content = strings.Apply;
        if (_cancelButton is not null) _cancelButton.Content = strings.Cancel;
        PseudoClasses.Set(":text-entry", UseTextEntry);
        PseudoClasses.Set(":confirmation", RequireConfirmation || UseTextEntry);
        PseudoClasses.Set(":editing", IsEditing);
        if (_textEntry is not null) _textEntry.IsReadOnly = IsReadOnly;
        if (_acceptButton is not null) _acceptButton.IsEnabled = IsEditing && ValidationReason == SelectionValidationReason.None && !IsReadOnly;
    }
    /// <summary>Identifies the TimeFormat property.</summary>
    public static readonly StyledProperty<string?> TimeFormatProperty = AvaloniaProperty.Register<TimeField, string?>(nameof(TimeFormat));
    /// <summary>Provides time format.</summary>
    public string? TimeFormat { get => GetValue(TimeFormatProperty); set => SetValue(TimeFormatProperty, value); }
    /// <summary>Provides validate time.</summary>
    public SelectionValidationReason ValidateTime(TimeSpan time)
    {
        if (!IsTimeOfDay(time)) return SelectionValidationReason.InvalidRange;
        if (MinTime is { } min && MaxTime is { } max && min > max)
        { if (time < min && time > max) return SelectionValidationReason.Excluded; }
        else
        {
            if (MinTime is { } lower && time < lower) return SelectionValidationReason.BeforeMinimum;
            if (MaxTime is { } upper && time > upper) return SelectionValidationReason.AfterMaximum;
        }
        return ExcludedTimes.Contains(time) || IsTimeUnavailable?.Invoke(time) == true ? SelectionValidationReason.Excluded : SelectionValidationReason.None;
    }
    private bool TryParseEntry(string text, out TimeSpan value)
    {
        if (DateTime.TryParseExact(text, TimeFormat ?? (Is24Hour ? "HH:mm" : "hh:mm tt"), CultureInfo.CurrentCulture, DateTimeStyles.NoCurrentDateDefault, out var result)) { value = result.TimeOfDay; return true; }
        value = default; return false;
    }
    private void UpdateSession(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == KitPreferences.StringsProperty) UpdateSessionAppearance();
        if (change.Property == UseTextEntryProperty || change.Property == RequireConfirmationProperty || change.Property == IsReadOnlyProperty)
        {
            if (IsReadOnly) Cancel();
            UpdateSessionAppearance(); RebuildShortcuts();
        }
        if (change.Property == SelectedTimeProperty && !IsEditing) UpdateEntryText();
    }
}
