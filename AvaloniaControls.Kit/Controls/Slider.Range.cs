using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

public partial class Slider
{
    /// <summary>Defines the <see cref="IsRange"/> property.</summary>
    public static readonly StyledProperty<bool> IsRangeProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(IsRange));

    /// <summary>Defines the <see cref="UpperValue"/> property.</summary>
    public static readonly StyledProperty<double> UpperValueProperty =
        AvaloniaProperty.Register<Slider, double>(nameof(UpperValue), 100d, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, validate: double.IsFinite);

    /// <summary>Defines the <see cref="MinimumDistance"/> property.</summary>
    public static readonly StyledProperty<double> MinimumDistanceProperty =
        AvaloniaProperty.Register<Slider, double>(nameof(MinimumDistance), 0d, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 0);

    /// <summary>Defines the <see cref="AllowThumbSwap"/> property.</summary>
    public static readonly StyledProperty<bool> AllowThumbSwapProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(AllowThumbSwap));

    /// <summary>Defines the <see cref="Mapping"/> property.</summary>
    public static readonly StyledProperty<ISliderScale?> MappingProperty =
        AvaloniaProperty.Register<Slider, ISliderScale?>(nameof(Mapping));

    /// <summary>Defines the <see cref="CanChangeRange"/> property.</summary>
    public static readonly StyledProperty<Func<SliderRange, bool>?> CanChangeRangeProperty =
        AvaloniaProperty.Register<Slider, Func<SliderRange, bool>?>(nameof(CanChangeRange));

    /// <summary>Defines the <see cref="Range"/> property.</summary>
    public static readonly DirectProperty<Slider, SliderRange> RangeProperty =
        AvaloniaProperty.RegisterDirect<Slider, SliderRange>(nameof(Range), slider => slider.Range);

    private SliderRangeTrack? _rangeTrack;
    private SliderRange _range;
    private bool _syncingRange;
    private bool _marksHooked;

    /// <summary>
    /// Turns the slider into a range slider with two thumbs. <see cref="Avalonia.Controls.Primitives.RangeBase.Value"/> is the lower
    /// end and <see cref="UpperValue"/> the upper. Everything else, such as the label, the readout, marks, sizes
    /// and helper text, works the same.
    /// </summary>
    public bool IsRange { get => GetValue(IsRangeProperty); set => SetValue(IsRangeProperty, value); }

    /// <summary>The upper end of a range slider, kept between <c>Value</c> and <c>Maximum</c>. Binds two-way.</summary>
    public double UpperValue { get => GetValue(UpperValueProperty); set => SetValue(UpperValueProperty, value); }

    /// <summary>The nearest the two thumbs may come to each other. Zero lets them meet.</summary>
    public double MinimumDistance { get => GetValue(MinimumDistanceProperty); set => SetValue(MinimumDistanceProperty, value); }

    /// <summary>Lets a thumb be dragged past the other, trading places, when <see cref="MinimumDistance"/> is zero.</summary>
    public bool AllowThumbSwap { get => GetValue(AllowThumbSwapProperty); set => SetValue(AllowThumbSwapProperty, value); }

    /// <summary>
    /// How values are spread along a range slider's track. Null is even. Use <see cref="LogarithmicSliderScale"/> for
    /// a track where each step is a multiple, such as 1 to 10,000. It applies in range mode only.
    /// </summary>
    public ISliderScale? Mapping { get => GetValue(MappingProperty); set => SetValue(MappingProperty, value); }

    /// <summary>Optional policy evaluated before a range changes. Return false to refuse it.</summary>
    public Func<SliderRange, bool>? CanChangeRange { get => GetValue(CanChangeRangeProperty); set => SetValue(CanChangeRangeProperty, value); }

    /// <summary>The two ends as one pair, whichever way they were set.</summary>
    public SliderRange Range { get => _range; private set => SetAndRaise(RangeProperty, ref _range, value); }

    /// <summary>Raised continuously while a thumb is dragged or a key is held, with the range so far.</summary>
    public event EventHandler<RangeSelectionEventArgs>? RangePreviewChanged;

    /// <summary>Raised once when a drag, or a run of key presses, finishes and the range has changed.</summary>
    public event EventHandler<RangeSelectionEventArgs>? RangeCommitted;

    /// <summary>Raised when Escape or a lost pointer cancels a gesture and the range returns to where it started.</summary>
    public event EventHandler? RangeInteractionCanceled;

    /// <summary>Abandons a range gesture in progress and restores the range it began with.</summary>
    /// <returns>Whether there was a gesture to cancel.</returns>
    public bool CancelRangeInteraction() => _rangeTrack?.CancelInteraction() ?? false;

    private void ApplyRangeTemplate(TemplateAppliedEventArgs e)
    {
        if (_rangeTrack is not null)
        {
            _rangeTrack.PreviewChanged -= OnRangePreview;
            _rangeTrack.ValueCommitted -= OnRangeCommitted;
            _rangeTrack.InteractionCanceled -= OnRangeCanceled;
        }

        _rangeTrack = e.NameScope.Find<SliderRangeTrack>("PART_RangeTrack");

        if (_rangeTrack is not null)
        {
            _rangeTrack.PreviewChanged += OnRangePreview;
            _rangeTrack.ValueCommitted += OnRangeCommitted;
            _rangeTrack.InteractionCanceled += OnRangeCanceled;
        }

        if (!_marksHooked)
        {
            _marksHooked = true;
            Marks.CollectionChanged += (_, _) => SyncRangeTrack();
        }

        SyncRangeTrack();
    }

    private void UpdateRangeProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsRangeProperty)
        {
            PseudoClasses.Set(":range", IsRange);
            SetCurrentValue(FocusableProperty, !IsRange);
        }

        if (change.Property == IsRangeProperty || change.Property == ValueProperty || change.Property == UpperValueProperty ||
            change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == MinimumDistanceProperty ||
            change.Property == AllowThumbSwapProperty || change.Property == MappingProperty || change.Property == SmallChangeProperty ||
            change.Property == SnapToMarksOnlyProperty || change.Property == IsReadOnlyProperty || change.Property == IsEnabledProperty ||
            change.Property == CanChangeRangeProperty || change.Property == ValueTextFormatterProperty || change.Property == SizeProperty)
        {
            if (!_syncingRange) SyncRangeTrack();
        }

        if (change.Property == ValueProperty || change.Property == UpperValueProperty)
        {
            Range = new SliderRange(Value, Math.Max(Value, UpperValue));
        }
    }

    private void SyncRangeTrack()
    {
        if (_rangeTrack is null) return;

        _syncingRange = true;
        try
        {
            _rangeTrack.IsVisible = IsRange;
            _rangeTrack.SetMetrics(
                Size switch { ControlSize.Small => 3, ControlSize.Large => 6, _ => 4 },
                Size switch { ControlSize.Small => 7, ControlSize.Large => 12, _ => 9 });
            _rangeTrack.Minimum = Minimum;
            _rangeTrack.Maximum = Maximum;
            _rangeTrack.MinimumDistance = MinimumDistance;
            _rangeTrack.Step = SmallChange > 0 ? SmallChange : 1;
            _rangeTrack.Scale = Mapping;
            _rangeTrack.SnapToMarksOnly = SnapToMarksOnly;
            _rangeTrack.AllowThumbSwap = AllowThumbSwap;
            _rangeTrack.IsReadOnly = IsReadOnly || !IsEffectivelyEnabled;
            _rangeTrack.CanChangeValue = CanChangeRange;
            _rangeTrack.ValueTextFormatter = ValueTextFormatter is null ? null : value => ValueTextFormatter(Scale?.Invoke(value) ?? value);

            _rangeTrack.Marks.Clear();
            foreach (var mark in Marks) _rangeTrack.Marks.Add(mark);

            _rangeTrack.SetCurrentValue(SliderRangeTrack.ValueProperty, new SliderRange(Value, Math.Max(Value, UpperValue)));
        }
        finally { _syncingRange = false; }
    }

    private void OnRangePreview(object? sender, RangeSelectionEventArgs e)
    {
        PushRange(e.Value);
        RangePreviewChanged?.Invoke(this, e);
    }

    private void OnRangeCommitted(object? sender, RangeSelectionEventArgs e)
    {
        PushRange(e.Value);
        RangeCommitted?.Invoke(this, e);
    }

    private void OnRangeCanceled(object? sender, EventArgs e)
    {
        if (_rangeTrack is { } track) PushRange(track.Value);
        RangeInteractionCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void PushRange(SliderRange range)
    {
        _syncingRange = true;
        try
        {
            SetCurrentValue(ValueProperty, range.Start);
            SetCurrentValue(UpperValueProperty, range.End);
        }
        finally { _syncingRange = false; }

        UpdateDisplayValue();
    }

    private string RangeDisplayText()
    {
        string One(double raw)
        {
            var scaled = Scale?.Invoke(raw) ?? raw;
            var text = ValueTextFormatter?.Invoke(scaled) ?? scaled.ToString(ValueFormat ?? "0.##", CultureInfo.CurrentCulture);
            return string.IsNullOrEmpty(ValueSuffix) ? text : text + ValueSuffix;
        }

        return $"{One(Value)} – {One(Math.Max(Value, UpperValue))}";
    }
}
