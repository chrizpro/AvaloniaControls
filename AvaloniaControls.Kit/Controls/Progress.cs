using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How a <see cref="Progress"/> is drawn.</summary>
public enum ProgressVariant
{
    /// <summary>A horizontal bar. The default, and the one with a label, a value readout and a buffer.</summary>
    Linear,

    /// <summary>A ring that fills clockwise from the top. The compact one: it fits inside a button or a table cell.</summary>
    Circular,

    /// <summary>A three-quarter dial open at the bottom, for a score or a gauge, with the value in the middle.</summary>
    Gauge,

    /// <summary>A bar split into equal segments, filled whole segments at a time: steps completed, strength, level.</summary>
    Segmented,
}

/// <summary>One segment of a segmented <see cref="Progress"/>.</summary>
/// <param name="IsFilled">Whether the segment counts as done.</param>
public sealed record ProgressSegment(bool IsFilled);

/// <summary>
/// Shows how far something has got, or that it is busy: a bar, a ring, a gauge or a row of segments.
/// </summary>
/// <remarks>
/// One control with several looks, so the same <c>Value</c>, <c>Minimum</c>, <c>Maximum</c> and
/// <c>IsIndeterminate</c> work wherever it is placed. It sizes itself to its content, which is what
/// lets it sit inside a <see cref="Button"/> as its loading indicator, in a <see cref="DataGrid"/> cell
/// through <see cref="DataGridProgressColumn"/>, over a card, or on a page by itself.
/// </remarks>
[TemplatePart("PART_Track", typeof(Border))]
[TemplatePart("PART_Value", typeof(Border))]
[TemplatePart("PART_Buffer", typeof(Border))]
[PseudoClasses(":linear", ":circular", ":gauge", ":segmented", ":indeterminate", ":animated", ":spinning", ":has-header", ":show-center", ":show-track", ":striped", ":shape-rounded", ":shape-square")]
public partial class Progress : TemplatedControl
{
    private const double CircleSweep = 359.99;
    private const double GaugeSweep = 270;

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ProgressVariant> VariantProperty =
        AvaloniaProperty.Register<Progress, ProgressVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<Progress, double>(nameof(Minimum), 0d, validate: double.IsFinite);

    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<Progress, double>(nameof(Maximum), 100d, validate: double.IsFinite);

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<Progress, double>(nameof(Value), 0d, coerce: CoerceValue);

    /// <summary>Defines the <see cref="IsIndeterminate"/> property.</summary>
    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<Progress, bool>(nameof(IsIndeterminate));

    /// <summary>Defines the <see cref="IsAnimationEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsAnimationEnabledProperty =
        AvaloniaProperty.Register<Progress, bool>(nameof(IsAnimationEnabled), true);

    /// <summary>Defines the <see cref="TrackBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<Progress, IBrush?>(nameof(TrackBrush));

    /// <summary>Defines the <see cref="ShowTrack"/> property.</summary>
    public static readonly StyledProperty<bool> ShowTrackProperty =
        AvaloniaProperty.Register<Progress, bool>(nameof(ShowTrack), true);

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Progress, string?>(nameof(Label));

    /// <summary>Defines the <see cref="IsStriped"/> property.</summary>
    public static readonly StyledProperty<bool> IsStripedProperty = AvaloniaProperty.Register<Progress, bool>(nameof(IsStriped));

    /// <summary>Defines the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ProgressShape> ShapeProperty = AvaloniaProperty.Register<Progress, ProgressShape>(nameof(Shape));

    /// <summary>Draws diagonal stripes over the filled part of a linear bar, a texture that reads as "work in progress".</summary>
    public bool IsStriped { get => GetValue(IsStripedProperty); set => SetValue(IsStripedProperty, value); }

    /// <summary>The corners of a linear bar: fully rounded, the default, gently rounded, or square.</summary>
    public ProgressShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }

    /// <summary>Defines the <see cref="ShowValue"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueProperty =
        AvaloniaProperty.Register<Progress, bool>(nameof(ShowValue));

    /// <summary>Defines the <see cref="ValueFormat"/> property.</summary>
    public static readonly StyledProperty<string> ValueFormatProperty =
        AvaloniaProperty.Register<Progress, string>(nameof(ValueFormat), "{0:0}%");

    /// <summary>Defines the <see cref="Diameter"/> property.</summary>
    public static readonly StyledProperty<double> DiameterProperty =
        AvaloniaProperty.Register<Progress, double>(nameof(Diameter), 40d, coerce: (_, v) => Math.Max(8, v));

    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<Progress, double>(nameof(StrokeThickness), double.NaN);

    /// <summary>Defines the <see cref="SegmentCount"/> property.</summary>
    public static readonly StyledProperty<int> SegmentCountProperty =
        AvaloniaProperty.Register<Progress, int>(nameof(SegmentCount), 5, coerce: (_, v) => Math.Clamp(v, 2, 24));

    /// <summary>Defines the <see cref="ValueText"/> property.</summary>
    public static readonly DirectProperty<Progress, string> ValueTextProperty =
        AvaloniaProperty.RegisterDirect<Progress, string>(nameof(ValueText), o => o.ValueText);

    /// <summary>Defines the <see cref="SweepAngle"/> property.</summary>
    public static readonly DirectProperty<Progress, double> SweepAngleProperty =
        AvaloniaProperty.RegisterDirect<Progress, double>(nameof(SweepAngle), o => o.SweepAngle);

    /// <summary>Defines the <see cref="ArcStartAngle"/> property.</summary>
    public static readonly DirectProperty<Progress, double> ArcStartAngleProperty =
        AvaloniaProperty.RegisterDirect<Progress, double>(nameof(ArcStartAngle), o => o.ArcStartAngle);

    /// <summary>Defines the <see cref="ArcTrackSweep"/> property.</summary>
    public static readonly DirectProperty<Progress, double> ArcTrackSweepProperty =
        AvaloniaProperty.RegisterDirect<Progress, double>(nameof(ArcTrackSweep), o => o.ArcTrackSweep);

    /// <summary>Defines the <see cref="EffectiveStrokeThickness"/> property.</summary>
    public static readonly DirectProperty<Progress, double> EffectiveStrokeThicknessProperty =
        AvaloniaProperty.RegisterDirect<Progress, double>(nameof(EffectiveStrokeThickness), o => o.EffectiveStrokeThickness);

    /// <summary>Defines the <see cref="CenterFontSize"/> property.</summary>
    public static readonly DirectProperty<Progress, double> CenterFontSizeProperty =
        AvaloniaProperty.RegisterDirect<Progress, double>(nameof(CenterFontSize), o => o.CenterFontSize);

    /// <summary>Defines the <see cref="Segments"/> property.</summary>
    public static readonly DirectProperty<Progress, IReadOnlyList<ProgressSegment>> SegmentsProperty =
        AvaloniaProperty.RegisterDirect<Progress, IReadOnlyList<ProgressSegment>>(nameof(Segments), o => o.Segments);

    private Border? _track;
    private Border? _fill;
    private string _valueText = "0%";
    private double _sweepAngle;
    private double _arcStart = -90;
    private double _arcTrackSweep = CircleSweep;
    private double _effectiveStroke = 2;
    private double _centerFontSize = 12;
    private IReadOnlyList<ProgressSegment> _segments = [];

    /// <summary>Creates a determinate linear progress indicator.</summary>
    public Progress() => Refresh();

    /// <summary>Which look to draw. Linear by default.</summary>
    public ProgressVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>The value at which progress is empty. Zero by default.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }

    /// <summary>The value at which progress is full. One hundred by default.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }

    /// <summary>How far along it is, kept between <see cref="Minimum"/> and <see cref="Maximum"/>.</summary>
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>Shows that something is happening without saying how much is done.</summary>
    public bool IsIndeterminate { get => GetValue(IsIndeterminateProperty); set => SetValue(IsIndeterminateProperty, value); }

    /// <summary>Allows the indeterminate sweep, spin and pulse. It is also off under <c>KitPreferences.ReduceMotion</c>.</summary>
    public bool IsAnimationEnabled { get => GetValue(IsAnimationEnabledProperty); set => SetValue(IsAnimationEnabledProperty, value); }

    /// <summary>Brush for the unfilled part. Null uses the theme's track color.</summary>
    public IBrush? TrackBrush { get => GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }

    /// <summary>Whether the faint unfilled part of a circular or gauge variant is drawn. Turn it off on a busy background.</summary>
    public bool ShowTrack { get => GetValue(ShowTrackProperty); set => SetValue(ShowTrackProperty, value); }

    /// <summary>A caption above a linear or segmented bar.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

    /// <summary>Shows the value as text: above a bar, opposite the label, or in the middle of a ring or gauge.</summary>
    public bool ShowValue { get => GetValue(ShowValueProperty); set => SetValue(ShowValueProperty, value); }

    /// <summary>Composite format for the percentage, such as <c>"{0:0}%"</c> or <c>"{0:0.0} of 100"</c>.</summary>
    public string ValueFormat { get => GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }

    /// <summary>Outer size of a circular or gauge variant, in device-independent pixels.</summary>
    public double Diameter { get => GetValue(DiameterProperty); set => SetValue(DiameterProperty, value); }

    /// <summary>Width of the ring or gauge stroke. NaN, the default, scales it with <see cref="Diameter"/>.</summary>
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }

    /// <summary>How many segments a segmented variant has, from 2 to 24. Five by default.</summary>
    public int SegmentCount { get => GetValue(SegmentCountProperty); set => SetValue(SegmentCountProperty, value); }

    /// <summary>The percentage as text, formatted with <see cref="ValueFormat"/>.</summary>
    public string ValueText { get => _valueText; private set => SetAndRaise(ValueTextProperty, ref _valueText, value); }

    /// <summary>Angle of the filled arc, as the ring and gauge templates draw it.</summary>
    public double SweepAngle { get => _sweepAngle; private set => SetAndRaise(SweepAngleProperty, ref _sweepAngle, value); }

    /// <summary>Where the arc starts, in degrees.</summary>
    public double ArcStartAngle { get => _arcStart; private set => SetAndRaise(ArcStartAngleProperty, ref _arcStart, value); }

    /// <summary>The angle the unfilled track covers: a full circle, or three quarters for a gauge.</summary>
    public double ArcTrackSweep { get => _arcTrackSweep; private set => SetAndRaise(ArcTrackSweepProperty, ref _arcTrackSweep, value); }

    /// <summary>The stroke width actually used once <see cref="StrokeThickness"/> is resolved.</summary>
    public double EffectiveStrokeThickness { get => _effectiveStroke; private set => SetAndRaise(EffectiveStrokeThicknessProperty, ref _effectiveStroke, value); }

    /// <summary>Text size for the value in the middle of a ring or gauge.</summary>
    public double CenterFontSize { get => _centerFontSize; private set => SetAndRaise(CenterFontSizeProperty, ref _centerFontSize, value); }

    /// <summary>The segments of a segmented variant, each filled or not.</summary>
    public IReadOnlyList<ProgressSegment> Segments { get => _segments; private set => SetAndRaise(SegmentsProperty, ref _segments, value); }

    /// <summary>The proportion done, from 0 to 1, whatever the units.</summary>
    public double Fraction => Maximum > Minimum ? Math.Clamp((Value - Minimum) / (Maximum - Minimum), 0, 1) : 0;

    /// <summary>Raised when a determinate value reaches <see cref="Maximum"/>.</summary>
    public event EventHandler? Completed;

    /// <summary>Sets determinate progress, clamps it to the range, and preserves bindings.</summary>
    public bool SetProgress(double value)
    {
        var requested = Math.Clamp(value, Math.Min(Minimum, Maximum), Math.Max(Minimum, Maximum));
        if (requested.Equals(Value)) return false;
        SetCurrentValue(IsIndeterminateProperty, false);
        SetCurrentValue(ValueProperty, requested);
        return true;
    }

    /// <summary>Adds an amount to determinate progress.</summary>
    public bool Increment(double amount = 1) => SetProgress(Value + amount);

    /// <summary>Raises <see cref="Completed"/>.</summary>
    protected virtual void OnCompleted() => Completed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Progress);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_track is not null) _track.SizeChanged -= OnTrackSizeChanged;

        base.OnApplyTemplate(e);
        _track = e.NameScope.Find<Border>("PART_Track");
        _fill = e.NameScope.Find<Border>("PART_Value");
        _buffer = e.NameScope.Find<Border>("PART_Buffer");

        if (_track is not null) _track.SizeChanged += OnTrackSizeChanged;
        Refresh();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MinimumProperty || change.Property == MaximumProperty) CoerceValue(ValueProperty);

        if (change.Property == VariantProperty || change.Property == MinimumProperty || change.Property == MaximumProperty ||
            change.Property == ValueProperty || change.Property == IsIndeterminateProperty || change.Property == IsAnimationEnabledProperty ||
            change.Property == KitPreferences.ReduceMotionProperty || change.Property == ValueFormatProperty || change.Property == LabelProperty ||
            change.Property == ShowValueProperty || change.Property == ShowTrackProperty || change.Property == TrackBrushProperty || change.Property == DiameterProperty ||
            change.Property == StrokeThicknessProperty || change.Property == SegmentCountProperty || change.Property == BufferValueProperty ||
            change.Property == BufferBrushProperty || change.Property == ForegroundProperty ||
            change.Property == IsStripedProperty || change.Property == ShapeProperty)
        {
            Refresh();
        }

        if (change.Property == ValueProperty && !IsIndeterminate && Value >= Maximum) OnCompleted();
    }

    private static double CoerceValue(AvaloniaObject owner, double value)
    {
        var progress = (Progress)owner;
        if (!double.IsFinite(value)) return progress.Minimum;
        return Math.Clamp(value, progress.Minimum, Math.Max(progress.Minimum, progress.Maximum));
    }

    private void OnTrackSizeChanged(object? sender, SizeChangedEventArgs e) => Refresh();

    private void Refresh()
    {
        var variant = Variant;
        var arc = variant is ProgressVariant.Circular or ProgressVariant.Gauge;

        PseudoClasses.Set(":linear", variant == ProgressVariant.Linear);
        PseudoClasses.Set(":circular", variant == ProgressVariant.Circular);
        PseudoClasses.Set(":gauge", variant == ProgressVariant.Gauge);
        PseudoClasses.Set(":segmented", variant == ProgressVariant.Segmented);
        PseudoClasses.Set(":indeterminate", IsIndeterminate);
        PseudoClasses.Set(":animated", IsAnimationEnabled && !KitPreferences.GetReduceMotion(this));
        PseudoClasses.Set(":spinning", arc && IsIndeterminate && IsAnimationEnabled && !KitPreferences.GetReduceMotion(this));
        PseudoClasses.Set(":has-header", !arc && (!string.IsNullOrWhiteSpace(Label) || ShowValue));
        PseudoClasses.Set(":show-center", arc && ShowValue && !IsIndeterminate);
        PseudoClasses.Set(":show-track", ShowTrack);
        PseudoClasses.Set(":striped", IsStriped);
        PseudoClasses.Set(":shape-rounded", Shape == ProgressShape.Rounded);
        PseudoClasses.Set(":shape-square", Shape == ProgressShape.Square);
        PseudoClasses.Set(":custom-track", TrackBrush is not null);

        try { ValueText = string.Format(CultureInfo.CurrentCulture, ValueFormat, Fraction * 100); }
        catch (FormatException) { ValueText = Math.Round(Fraction * 100).ToString(CultureInfo.CurrentCulture) + "%"; }

        // A gauge that is busy has no value to point at, so it spins as a ring.
        var dial = variant == ProgressVariant.Gauge && !IsIndeterminate;
        ArcStartAngle = dial ? 135 : -90;
        ArcTrackSweep = dial ? GaugeSweep : CircleSweep;
        // A full circle is drawn as just short of 360 degrees, because an arc whose end meets its start
        // has no length to draw.
        SweepAngle = IsIndeterminate ? 110 : Math.Min(Fraction * (dial ? GaugeSweep : 360), ArcTrackSweep);
        EffectiveStrokeThickness = double.IsFinite(StrokeThickness) && StrokeThickness > 0
            ? StrokeThickness
            : variant == ProgressVariant.Gauge ? Math.Max(4, Diameter / 9) : Math.Max(2, Diameter / 10);
        CenterFontSize = Math.Clamp(Diameter * (variant == ProgressVariant.Gauge ? 0.24 : 0.26), 9, 40);

        var filled = (int)Math.Round(Fraction * SegmentCount, MidpointRounding.AwayFromZero);
        Segments = Enumerable.Range(0, SegmentCount).Select(i => new ProgressSegment(!IsIndeterminate && i < filled)).ToList();

        if (_buffer is not null)
        {
            _buffer.IsVisible = BufferValue is not null && !IsIndeterminate;
            _buffer.Background = BufferBrush ?? Foreground;
            _buffer.Width = (_track?.Bounds.Width ?? 0) * BufferFraction;
        }

        // The fill is a proportion of the track, which a template binding cannot express: it needs the
        // width of the track, and binding Width to Value made 50 mean fifty pixels rather than half.
        if (_fill is not null)
        {
            if (IsIndeterminate) _fill.ClearValue(Avalonia.Layout.Layoutable.WidthProperty);
            else _fill.Width = (_track?.Bounds.Width ?? 0) * Fraction;
        }
    }
}
