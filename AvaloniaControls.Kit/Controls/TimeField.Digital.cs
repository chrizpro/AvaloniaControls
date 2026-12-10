using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A digital appointment choice, with its availability.</summary>
public sealed record TimeChoice(TimeSpan Value, string Label, bool IsEnabled);
/// <summary>Provides time field. digital.</summary>
public partial class TimeField
{
    /// <summary>Identifies the UseDigitalList property.</summary>
    public static readonly StyledProperty<bool> UseDigitalListProperty = AvaloniaProperty.Register<TimeField, bool>(nameof(UseDigitalList));
    /// <summary>Identifies the DigitalIncrement property.</summary>
    public static readonly StyledProperty<TimeSpan> DigitalIncrementProperty = AvaloniaProperty.Register<TimeField, TimeSpan>(nameof(DigitalIncrement), TimeSpan.FromMinutes(30), validate: value => value >= TimeSpan.FromSeconds(1) && value < TimeSpan.FromDays(1));
    /// <summary>Identifies the HideUnavailableTimes property.</summary>
    public static readonly StyledProperty<bool> HideUnavailableTimesProperty = AvaloniaProperty.Register<TimeField, bool>(nameof(HideUnavailableTimes));
    /// <summary>Provides use digital list.</summary>
    public bool UseDigitalList { get => GetValue(UseDigitalListProperty); set => SetValue(UseDigitalListProperty, value); }
    /// <summary>Provides digital increment.</summary>
    public TimeSpan DigitalIncrement { get => GetValue(DigitalIncrementProperty); set => SetValue(DigitalIncrementProperty, value); }
    /// <summary>Provides hide unavailable times.</summary>
    public bool HideUnavailableTimes { get => GetValue(HideUnavailableTimesProperty); set => SetValue(HideUnavailableTimesProperty, value); }
    private Avalonia.Controls.ListBox? _digitalList;
    /// <summary>Provides get digital choices.</summary>
    public IReadOnlyList<TimeChoice> GetDigitalChoices()
    {
        var choices = new List<TimeChoice>();
        for (var time = TimeSpan.Zero; time < TimeSpan.FromDays(1); time += DigitalIncrement)
        {
            var enabled = IsTimeSelectable(time);
            if (!enabled && HideUnavailableTimes) continue;
            choices.Add(new(time, DateTime.Today.Add(time).ToString(TimeFormat ?? (DigitalIncrement.TotalSeconds % 60 != 0 ? Is24Hour ? "HH:mm:ss" : "hh:mm:ss tt" : Is24Hour ? "HH:mm" : "hh:mm tt"), System.Globalization.CultureInfo.CurrentCulture), enabled));
        }
        return choices;
    }
    private void ApplyDigitalTemplate(TemplateAppliedEventArgs e)
    {
        if (_digitalList is not null) _digitalList.SelectionChanged -= OnDigitalSelected;
        if (_digitalList is not null) _digitalList.ContainerPrepared -= OnDigitalPrepared;
        _digitalList = e.NameScope.Find<Avalonia.Controls.ListBox>("PART_Digital");
        if (_digitalList is not null) _digitalList.SelectionChanged += OnDigitalSelected;
        if (_digitalList is not null) _digitalList.ContainerPrepared += OnDigitalPrepared;
        RebuildDigitalChoices();
    }
    private void RebuildDigitalChoices()
    {
        PseudoClasses.Set(":digital", UseDigitalList);
        if (_digitalList is null || !UseDigitalList) return;
        _syncingPicker = true;
        try
        {
            _digitalList.ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<TimeChoice>((choice, _) => new TextBlock { Text = choice.Label });
            _digitalList.ItemsSource = GetDigitalChoices();
        }
        finally { _syncingPicker = false; }
    }
    private void OnDigitalSelected(object? sender, SelectionChangedEventArgs e)
    { if (!_syncingPicker && _digitalList?.SelectedItem is TimeChoice { Value: var value, IsEnabled: true }) RequestTime(value); }
    private void OnDigitalPrepared(object? sender, ContainerPreparedEventArgs e)
    { if (_digitalList?.Items[e.Index] is TimeChoice choice) e.Container.IsEnabled = choice.IsEnabled && !IsReadOnly; }
    private void UpdateDigital(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == UseDigitalListProperty || change.Property == DigitalIncrementProperty || change.Property == HideUnavailableTimesProperty || change.Property == Is24HourProperty || change.Property == TimeFormatProperty || change.Property == MinTimeProperty || change.Property == MaxTimeProperty || change.Property == IsTimeUnavailableProperty || change.Property == IsReadOnlyProperty) RebuildDigitalChoices();
    }
}
