using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides slider. interaction.</summary>
public enum SliderValueLabelMode
{
    /// <summary>Drag.</summary>
    Drag,
    /// <summary>HoverOrFocus.</summary>
    HoverOrFocus,
    /// <summary>Always.</summary>
    Always,
    /// <summary>Never.</summary>
    Never,
}
/// <summary>Provides slider. interaction.</summary>
public enum SliderTrackMode
{
    /// <summary>Normal.</summary>
    Normal,
    /// <summary>Inverted.</summary>
    Inverted,
    /// <summary>None.</summary>
    None,
}
/// <summary>Provides slider mark.</summary>
public sealed record SliderMark(double Value, string? Label = null);

/// <summary>Provides slider. interaction.</summary>
public partial class Slider
{
    /// <summary>Identifies the Scale property.</summary>
    public static readonly StyledProperty<Func<double, double>?> ScaleProperty = AvaloniaProperty.Register<Slider, Func<double, double>?>(nameof(Scale));
    /// <summary>Identifies the ValueTextFormatter property.</summary>
    public static readonly StyledProperty<Func<double, string>?> ValueTextFormatterProperty = AvaloniaProperty.Register<Slider, Func<double, string>?>(nameof(ValueTextFormatter));
    /// <summary>Identifies the ValueLabelMode property.</summary>
    public static readonly StyledProperty<SliderValueLabelMode> ValueLabelModeProperty = AvaloniaProperty.Register<Slider, SliderValueLabelMode>(nameof(ValueLabelMode));
    /// <summary>Identifies the TrackMode property.</summary>
    public static readonly StyledProperty<SliderTrackMode> TrackModeProperty = AvaloniaProperty.Register<Slider, SliderTrackMode>(nameof(TrackMode));
    /// <summary>Identifies the SnapToMarksOnly property.</summary>
    public static readonly StyledProperty<bool> SnapToMarksOnlyProperty = AvaloniaProperty.Register<Slider, bool>(nameof(SnapToMarksOnly));
    /// <summary>Transforms the raw value for labels. Does not alter the native track's position mapping.</summary>
    public Func<double, double>? Scale { get => GetValue(ScaleProperty); set => SetValue(ScaleProperty, value); }
    /// <summary>Provides value text formatter.</summary>
    public Func<double, string>? ValueTextFormatter { get => GetValue(ValueTextFormatterProperty); set => SetValue(ValueTextFormatterProperty, value); }
    /// <summary>Provides value label mode.</summary>
    public SliderValueLabelMode ValueLabelMode { get => GetValue(ValueLabelModeProperty); set => SetValue(ValueLabelModeProperty, value); }
    /// <summary>Provides track mode.</summary>
    public SliderTrackMode TrackMode { get => GetValue(TrackModeProperty); set => SetValue(TrackModeProperty, value); }
    /// <summary>Provides snap to marks only.</summary>
    public bool SnapToMarksOnly { get => GetValue(SnapToMarksOnlyProperty); set => SetValue(SnapToMarksOnlyProperty, value); }
    /// <summary>Provides marks.</summary>
    public System.Collections.ObjectModel.ObservableCollection<SliderMark> Marks { get; } = [];
    /// <summary>Provides preview changed.</summary>
    public event EventHandler<RangeValueCommittedEventArgs>? PreviewChanged;
    /// <summary>Provides interaction canceled.</summary>
    public event EventHandler? InteractionCanceled;
    private SliderMarksPresenter? _marksPresenter;
    private double[]? _savedTicks;
    private bool _savedSnap, _marksSnapInstalled;
    private bool _interaction;
    private bool _restoringInteraction;
    private double _interactionStart;
    private InputChangeSource _interactionSource;

    private void InitializeInteraction()
    {
        AddHandler(PointerPressedEvent, (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginInteraction(InputChangeSource.Pointer); }, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, (_, _) => EndInteraction(), RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, (_, _) => EndInteraction(), RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape && _interaction) { CancelInteraction(); e.Handled = true; }
            else if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.PageUp or Key.PageDown) BeginInteraction(InputChangeSource.Keyboard);
        }, RoutingStrategies.Tunnel);
        AddHandler(KeyUpEvent, (_, _) => { if (_interactionSource == InputChangeSource.Keyboard) EndInteraction(); }, RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerWheelChangedEvent, (_, _) => { BeginInteraction(InputChangeSource.Wheel); Dispatcher.UIThread.Post(EndInteraction); }, RoutingStrategies.Tunnel);
        LostFocus += (_, _) => { if (_interactionSource == InputChangeSource.Keyboard) EndInteraction(); };
        Marks.CollectionChanged += (_, _) => { RefreshMarks(); InvalidateVisual(); };
    }

    private void BeginInteraction(InputChangeSource source)
    {
        if (_interaction || IsReadOnly || !IsEffectivelyEnabled) return;
        _interaction = true; _interactionStart = Value; _interactionSource = source;
    }
    private void EndInteraction()
    {
        if (!_interaction) return;
        var previous = _interactionStart; var source = _interactionSource; _interaction = false;
        if (!previous.Equals(Value)) OnValueCommitted(new(previous, Value, source));
    }
    /// <summary>Provides cancel interaction.</summary>
    public bool CancelInteraction()
    {
        if (!_interaction) return false;
        _interaction = false; _restoringInteraction = true;
        try { SetCurrentValue(ValueProperty, _interactionStart); }
        finally { _restoringInteraction = false; }
        InteractionCanceled?.Invoke(this, EventArgs.Empty); return true;
    }
    private void UpdateInteractionValue(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsReadOnlyProperty && IsReadOnly || change.Property == IsEnabledProperty && !IsEnabled) CancelInteraction();
        if (change.Property == ValueLabelModeProperty || change.Property == TrackModeProperty) UpdateSliderModes();
        if (change.Property != ValueProperty || !_interaction || _restoringInteraction) return;
        var previous = change.GetOldValue<double>();
        if (CanChangeValue?.Invoke(Value) == false)
        {
            _restoringInteraction = true;
            try { SetCurrentValue(ValueProperty, previous); }
            finally { _restoringInteraction = false; }
            return;
        }
        PreviewChanged?.Invoke(this, new(previous, Value, _interactionSource));
    }
    private void RefreshMarks()
    {
        PseudoClasses.Set(":has-mark-labels", Marks.Any(mark => mark.Label is not null));
        _marksPresenter?.InvalidateVisual();
        if (!SnapToMarksOnly)
        {
            if (_marksSnapInstalled) { _marksSnapInstalled = false; SetCurrentValue(TicksProperty, _savedTicks); SetCurrentValue(IsSnapToTickEnabledProperty, _savedSnap); }
            return;
        }
        if (!_marksSnapInstalled) { _savedTicks = Ticks?.ToArray(); _savedSnap = IsSnapToTickEnabled; _marksSnapInstalled = true; }
        SetCurrentValue(TicksProperty, new Avalonia.Collections.AvaloniaList<double>(Marks.Where(mark => mark.Value >= Minimum && mark.Value <= Maximum).Select(mark => mark.Value)));
        SetCurrentValue(IsSnapToTickEnabledProperty, true);
    }
    private void UpdateSliderModes()
    {
        PseudoClasses.Set(":label-always", ValueLabelMode == SliderValueLabelMode.Always);
        PseudoClasses.Set(":label-hover", ValueLabelMode == SliderValueLabelMode.HoverOrFocus);
        PseudoClasses.Set(":label-never", ValueLabelMode == SliderValueLabelMode.Never);
        PseudoClasses.Set(":track-inverted", TrackMode == SliderTrackMode.Inverted);
        PseudoClasses.Set(":track-none", TrackMode == SliderTrackMode.None);
    }
}
