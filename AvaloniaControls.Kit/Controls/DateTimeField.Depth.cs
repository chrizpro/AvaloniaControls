using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides date field. depth.</summary>
public partial class DateTimeField
{
    /// <summary>Identifies the RequireConfirmation property.</summary>
    public static readonly StyledProperty<bool> RequireConfirmationProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(RequireConfirmation));
    /// <summary>Identifies the UseTextEntry property.</summary>
    public static readonly StyledProperty<bool> UseTextEntryProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(UseTextEntry));
    /// <summary>Identifies the PreserveInvalidValue property.</summary>
    public static readonly StyledProperty<bool> PreserveInvalidValueProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(PreserveInvalidValue));
    /// <summary>Identifies the ReferenceValue property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> ReferenceValueProperty = AvaloniaProperty.Register<DateTimeField, DateTimeOffset?>(nameof(ReferenceValue));
    /// <summary>Identifies the DraftValue property.</summary>
    public static readonly DirectProperty<DateTimeField, DateTimeOffset?> DraftValueProperty = AvaloniaProperty.RegisterDirect<DateTimeField, DateTimeOffset?>(nameof(DraftValue), field => field.DraftValue);
    /// <summary>Identifies the IsEditing property.</summary>
    public static readonly DirectProperty<DateTimeField, bool> IsEditingProperty = AvaloniaProperty.RegisterDirect<DateTimeField, bool>(nameof(IsEditing), field => field.IsEditing);
    /// <summary>Identifies the ValidationReason property.</summary>
    public static readonly DirectProperty<DateTimeField, SelectionValidationReason> ValidationReasonProperty = AvaloniaProperty.RegisterDirect<DateTimeField, SelectionValidationReason>(nameof(ValidationReason), field => field.ValidationReason);
    /// <summary>Provides require confirmation.</summary>
    public bool RequireConfirmation { get => GetValue(RequireConfirmationProperty); set => SetValue(RequireConfirmationProperty, value); }
    /// <summary>Provides use text entry.</summary>
    public bool UseTextEntry { get => GetValue(UseTextEntryProperty); set => SetValue(UseTextEntryProperty, value); }
    /// <summary>Provides preserve invalid value.</summary>
    public bool PreserveInvalidValue { get => GetValue(PreserveInvalidValueProperty); set => SetValue(PreserveInvalidValueProperty, value); }
    /// <summary>Provides reference value.</summary>
    public DateTimeOffset? ReferenceValue { get => GetValue(ReferenceValueProperty); set => SetValue(ReferenceValueProperty, value); }
    private DateTimeOffset? _draftValue;
    private bool _isEditing;
    private bool _updatingText;
    private SelectionValidationReason _validationReason;
    private InputChangeSource _draftSource;
    private string? _draftShortcut;
    private TextField? _textEntry;
    private Avalonia.Controls.Button? _acceptButton, _cancelButton;
    private Avalonia.Controls.StackPanel? _shortcutsPanel;
    /// <summary>Provides draft value.</summary>
    public DateTimeOffset? DraftValue { get => _draftValue; private set => SetAndRaise(DraftValueProperty, ref _draftValue, value); }
    /// <summary>Provides is editing.</summary>
    public bool IsEditing { get => _isEditing; private set => SetAndRaise(IsEditingProperty, ref _isEditing, value); }
    /// <summary>Provides validation reason.</summary>
    public SelectionValidationReason ValidationReason { get => _validationReason; private set => SetAndRaise(ValidationReasonProperty, ref _validationReason, value); }
    /// <summary>Provides shortcuts.</summary>
    public ObservableCollection<PickerShortcut<DateTimeOffset>> Shortcuts { get; } = [];
    /// <summary>Provides preview changed.</summary>
    public event EventHandler<PickerValueEventArgs<DateTimeOffset>>? PreviewChanged;
    /// <summary>Provides accepted.</summary>
    public event EventHandler<PickerValueEventArgs<DateTimeOffset>>? Accepted;
    /// <summary>Provides canceled.</summary>
    public event EventHandler? Canceled;
    /// <summary>Provides validation changed.</summary>
    public event EventHandler<SelectionValidationEventArgs>? ValidationChanged;

    /// <summary>Provides begin edit.</summary>
    public bool BeginEdit()
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        if (IsEditing) return true;
        DraftValue = SelectedDate; IsEditing = true;
        UpdateSessionAppearance(); return true;
    }
    /// <summary>Provides preview value.</summary>
    public bool PreviewValue(DateTimeOffset? value, InputChangeSource source = InputChangeSource.Programmatic)
    {
        if (!BeginEdit()) return false;
        var previous = DraftValue; DraftValue = value; _draftSource = source;
        SetValidation(value is { } candidate ? ValidateDate(candidate) : SelectionValidationReason.None);
        PreviewChanged?.Invoke(this, new(previous, value, source, _draftShortcut));
        SyncDatePicker();
        UpdateSessionAppearance();
        return ValidationReason == SelectionValidationReason.None;
    }
    /// <summary>Provides accept.</summary>
    public bool Accept()
    {
        if (!IsEditing || IsReadOnly || !IsEffectivelyEnabled || ValidationReason != SelectionValidationReason.None) return false;
        var candidate = DraftValue;
        if (candidate is { } actual && ValidateDate(actual) != SelectionValidationReason.None) { SetValidation(ValidateDate(actual)); return false; }
        var previous = SelectedDate;
        IsEditing = false;
        SetDate(candidate);
        Accepted?.Invoke(this, new(previous, SelectedDate, _draftSource, _draftShortcut));
        _draftShortcut = null;
        UpdateSessionAppearance(); UpdateEntryText(); SyncDatePicker(); return true;
    }
    /// <summary>Provides cancel.</summary>
    public bool Cancel()
    {
        if (!IsEditing) return false;
        IsEditing = false; DraftValue = SelectedDate; _draftShortcut = null;
        SetValidation(SelectedDate is { } candidate ? ValidateDate(candidate) : SelectionValidationReason.None);
        UpdateSessionAppearance(); UpdateEntryText(); SyncDatePicker();
        Canceled?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <summary>Provides apply shortcut.</summary>
    public bool ApplyShortcut(PickerShortcut<DateTimeOffset> shortcut)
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
            SelectionValidationReason.Incomplete => "Complete the date.",
            SelectionValidationReason.InvalidText => "Enter a valid date.",
            SelectionValidationReason.BeforeMinimum => "The date is before the minimum.",
            SelectionValidationReason.AfterMaximum => "The date is after the maximum.",
            _ => "This date is unavailable."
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
        var pattern = EffectiveFormat;
        var units = System.Text.RegularExpressions.Regex.Matches(pattern, "[dMyHhm]+").Select(match => match.Value[0]).ToArray();
        var unit = units.Length == 0 ? 'd' : units[Math.Clamp(section, 0, units.Length - 1)];
        var candidate = (IsEditing ? DraftValue : SelectedDate) ?? ReferenceValue ?? DateTimeOffset.Now;
        try
        {
            PreviewValue(unit switch
            {
                'y' => candidate.AddYears(direction),
                'M' => candidate.AddMonths(direction),
                'H' or 'h' => candidate.AddHours(direction),
                'm' => candidate.AddMinutes(direction * MinuteIncrement),
                _ => candidate.AddDays(direction),
            }, InputChangeSource.Keyboard);
            UpdateEntryText();
        }
        catch (ArgumentOutOfRangeException) { SetValidation(SelectionValidationReason.InvalidRange); }
    }
    private void OnEntryChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_updatingText || e.Property != Avalonia.Controls.TextBox.TextProperty || _textEntry is null) return;
        if (!BeginEdit()) { UpdateEntryText(); return; }
        var text = _textEntry.Text;
        if (string.IsNullOrWhiteSpace(text)) PreviewValue(null, InputChangeSource.Text);
        else if (TryParseEntry(text, out var value)) PreviewValue(value, InputChangeSource.Text);
        else SetValidation(text.Length < (EffectiveFormat).Length && text.Any(char.IsDigit) ? SelectionValidationReason.Incomplete : SelectionValidationReason.InvalidText);
    }
    private void UpdateEntryText()
    {
        if (_textEntry is null) return;
        _updatingText = true;
        try { _textEntry.Text = (IsEditing ? DraftValue : SelectedDate) is { } value ? value.ToString(EffectiveFormat, CultureInfo.CurrentCulture) : ""; }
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
    /// <summary>Identifies the DisablePast property.</summary>
    public static readonly StyledProperty<bool> DisablePastProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(DisablePast));
    /// <summary>Identifies the DisableFuture property.</summary>
    public static readonly StyledProperty<bool> DisableFutureProperty = AvaloniaProperty.Register<DateTimeField, bool>(nameof(DisableFuture));
    /// <summary>Identifies the IsYearUnavailable property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> IsYearUnavailableProperty = AvaloniaProperty.Register<DateTimeField, Func<int, bool>?>(nameof(IsYearUnavailable));
    /// <summary>Identifies the IsMonthUnavailable property.</summary>
    public static readonly StyledProperty<Func<int, int, bool>?> IsMonthUnavailableProperty = AvaloniaProperty.Register<DateTimeField, Func<int, int, bool>?>(nameof(IsMonthUnavailable));
    /// <summary>Provides disable past.</summary>
    public bool DisablePast { get => GetValue(DisablePastProperty); set => SetValue(DisablePastProperty, value); }
    /// <summary>Provides disable future.</summary>
    public bool DisableFuture { get => GetValue(DisableFutureProperty); set => SetValue(DisableFutureProperty, value); }
    /// <summary>Provides is year unavailable.</summary>
    public Func<int, bool>? IsYearUnavailable { get => GetValue(IsYearUnavailableProperty); set => SetValue(IsYearUnavailableProperty, value); }
    /// <summary>Provides is month unavailable.</summary>
    public Func<int, int, bool>? IsMonthUnavailable { get => GetValue(IsMonthUnavailableProperty); set => SetValue(IsMonthUnavailableProperty, value); }
    private HashSet<DateTime> _excludedDateIndex = [];

    /// <summary>
    /// The text format: the custom <see cref="DateFormat"/>, or the culture's short date, with its
    /// short time added when <see cref="IncludeTime"/> is on.
    /// </summary>
    private string EffectiveFormat
    {
        get
        {
            if (DateFormat is { } custom) return custom;
            var formats = CultureInfo.CurrentCulture.DateTimeFormat;
            var time = Is24Hour ? "HH:mm" : formats.ShortTimePattern;
            return IncludeTime ? $"{formats.ShortDatePattern} {time}" : formats.ShortDatePattern;
        }
    }
    /// <summary>Provides validate date.</summary>
    public SelectionValidationReason ValidateDate(DateTimeOffset date)
    {
        if (date.Year < MinYear.Year || MinDate is { } min && date.Date < min.Date || DisablePast && date.Date < DateTime.Today) return SelectionValidationReason.BeforeMinimum;
        if (date.Year > MaxYear.Year || MaxDate is { } max && date.Date > max.Date || DisableFuture && date.Date > DateTime.Today) return SelectionValidationReason.AfterMaximum;
        if (_excludedDateIndex.Contains(date.Date) || IsYearUnavailable?.Invoke(date.Year) == true || IsMonthUnavailable?.Invoke(date.Year, date.Month) == true || IsDateUnavailable?.Invoke(date) == true) return SelectionValidationReason.Excluded;
        return SelectionValidationReason.None;
    }
    private bool TryParseEntry(string text, out DateTimeOffset value) => DateTimeOffset.TryParseExact(text, EffectiveFormat, CultureInfo.CurrentCulture, DateTimeStyles.None, out value);
    private void UpdateSession(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == KitPreferences.StringsProperty) UpdateSessionAppearance();
        if (change.Property == UseTextEntryProperty || change.Property == RequireConfirmationProperty || change.Property == IsReadOnlyProperty)
        {
            if (IsReadOnly) Cancel();
            UpdateSessionAppearance(); RebuildShortcuts();
        }
        if (change.Property == DisablePastProperty || change.Property == DisableFutureProperty || change.Property == IsYearUnavailableProperty || change.Property == IsMonthUnavailableProperty) RefreshConstraints();
        if (change.Property == SelectedDateProperty && !IsEditing) UpdateEntryText();
    }
}
