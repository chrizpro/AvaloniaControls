using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An instrument dial: a bounded value read against a scale and needle.</summary>
/// <remarks>
/// Derives from <see cref="RangeBase"/>, so <c>Minimum</c>, <c>Maximum</c>, <c>Value</c>,
/// <c>SmallChange</c> and <c>LargeChange</c> are the framework's. The value follows the angle of the
/// pointer from the centre rather than its distance travelled.
/// </remarks>
[TemplatePart("PART_Gauge", typeof(DialGauge))]
[PseudoClasses(":small", ":medium", ":large", ":has-label", ":dragging")]
public class Dial : RangeBase
{
    /// <summary>Defines the <see cref="CanChangeValue"/> property.</summary>
    public static readonly StyledProperty<Func<double, bool>?> CanChangeValueProperty =
        AvaloniaProperty.Register<Dial, Func<double, bool>?>(nameof(CanChangeValue));
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Dial, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Dial, string?>(nameof(Label));

    /// <summary>Defines the <see cref="ShowValue"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueProperty =
        AvaloniaProperty.Register<Dial, bool>(nameof(ShowValue), true);

    /// <summary>Defines the <see cref="FormatString"/> property.</summary>
    public static readonly StyledProperty<string> FormatStringProperty =
        AvaloniaProperty.Register<Dial, string>(nameof(FormatString), "0.##");

    /// <summary>Defines the <see cref="StartAngle"/> property.</summary>
    public static readonly StyledProperty<double> StartAngleProperty =
        AvaloniaProperty.Register<Dial, double>(nameof(StartAngle), -135d);

    /// <summary>Defines the <see cref="SweepAngle"/> property.</summary>
    public static readonly StyledProperty<double> SweepAngleProperty =
        AvaloniaProperty.Register<Dial, double>(nameof(SweepAngle), 270d, coerce: (_, v) => Math.Clamp(v, 30, 360));

    /// <summary>Defines the <see cref="TickFrequency"/> property.</summary>
    public static readonly StyledProperty<double> TickFrequencyProperty =
        AvaloniaProperty.Register<Dial, double>(nameof(TickFrequency), coerce: (_, v) => Math.Max(0, v));

    /// <summary>Defines the <see cref="IsSnapToTickEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsSnapToTickEnabledProperty =
        AvaloniaProperty.Register<Dial, bool>(nameof(IsSnapToTickEnabled));

    /// <summary>Defines the <see cref="Diameter"/> property.</summary>
    public static readonly StyledProperty<double> DiameterProperty =
        AvaloniaProperty.Register<Dial, double>(nameof(Diameter), 80d);

    /// <summary>Defines the <see cref="TrackThickness"/> property.</summary>
    public static readonly StyledProperty<double> TrackThicknessProperty =
        AvaloniaProperty.Register<Dial, double>(nameof(TrackThickness), 6d);

    /// <summary>Defines the <see cref="Fraction"/> property.</summary>
    public static readonly DirectProperty<Dial, double> FractionProperty =
        AvaloniaProperty.RegisterDirect<Dial, double>(nameof(Fraction), o => o.Fraction);

    /// <summary>Defines the <see cref="TickCount"/> property.</summary>
    public static readonly DirectProperty<Dial, int> TickCountProperty =
        AvaloniaProperty.RegisterDirect<Dial, int>(nameof(TickCount), o => o.TickCount);

    /// <summary>Defines the <see cref="ValueText"/> property.</summary>
    public static readonly DirectProperty<Dial, string> ValueTextProperty =
        AvaloniaProperty.RegisterDirect<Dial, string>(nameof(ValueText), o => o.ValueText);

    private DialGauge? _gauge;
    private double _fraction;
    private int _tickCount;
    private string _valueText = "0";
    private bool _dragging;

    /// <summary>Creates a <see cref="Dial"/>.</summary>
    public Dial() => Sync();

    /// <summary>Diameter, stroke and type scale. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Caption under the dial.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Whether the value is written in the middle of the dial.</summary>
    public bool ShowValue
    {
        get => GetValue(ShowValueProperty);
        set => SetValue(ShowValueProperty, value);
    }

    /// <summary>Numeric format for the value in the middle. A composite string such as <c>{0:0}%</c> works too.</summary>
    public string FormatString
    {
        get => GetValue(FormatStringProperty);
        set => SetValue(FormatStringProperty, value);
    }

    /// <summary>Where the arc begins, in degrees clockwise from twelve o'clock.</summary>
    public double StartAngle
    {
        get => GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>How far round the arc runs, from 30 to 360 degrees.</summary>
    public double SweepAngle
    {
        get => GetValue(SweepAngleProperty);
        set => SetValue(SweepAngleProperty, value);
    }

    /// <summary>Distance between tick marks, in value units. Zero, the default, draws none.</summary>
    public double TickFrequency
    {
        get => GetValue(TickFrequencyProperty);
        set => SetValue(TickFrequencyProperty, value);
    }

    /// <summary>Makes the value land on tick marks only.</summary>
    public bool IsSnapToTickEnabled
    {
        get => GetValue(IsSnapToTickEnabledProperty);
        set => SetValue(IsSnapToTickEnabledProperty, value);
    }

    /// <summary>Width and height of the dial face. Set by <see cref="Size"/> through the theme.</summary>
    public double Diameter
    {
        get => GetValue(DiameterProperty);
        set => SetValue(DiameterProperty, value);
    }

    /// <summary>Stroke width of the arc.</summary>
    public double TrackThickness
    {
        get => GetValue(TrackThicknessProperty);
        set => SetValue(TrackThicknessProperty, value);
    }

    /// <summary>Composable policy for pointer, keyboard, wheel, and imperative value requests.</summary>
    public Func<double, bool>? CanChangeValue
    {
        get => GetValue(CanChangeValueProperty);
        set => SetValue(CanChangeValueProperty, value);
    }

    /// <summary>Raised after a dial value request commits.</summary>
    public event EventHandler<RangeValueCommittedEventArgs>? ValueCommitted;

    /// <summary>Requests a value through snapping, clamping, and the configured policy.</summary>
    public bool SetDialValue(double value) => Commit(value);

    /// <summary>Moves one effective step clockwise.</summary>
    public bool Increase() => Commit(Value + Step);

    /// <summary>Moves one effective step counter-clockwise.</summary>
    public bool Decrease() => Commit(Value - Step);

    /// <summary>Raises <see cref="ValueCommitted"/>.</summary>
    protected virtual void OnValueCommitted(RangeValueCommittedEventArgs e) => ValueCommitted?.Invoke(this, e);

    /// <summary>How far along the arc the value is, from 0 to 1.</summary>
    public double Fraction
    {
        get => _fraction;
        private set => SetAndRaise(FractionProperty, ref _fraction, value);
    }

    /// <summary>How many tick marks <see cref="TickFrequency"/> produces.</summary>
    public int TickCount
    {
        get => _tickCount;
        private set => SetAndRaise(TickCountProperty, ref _tickCount, value);
    }

    /// <summary>The value as the dial shows it.</summary>
    public string ValueText
    {
        get => _valueText;
        private set => SetAndRaise(ValueTextProperty, ref _valueText, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Dial);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_gauge is not null)
        {
            _gauge.PointerPressed -= OnGaugePressed;
            _gauge.PointerMoved -= OnGaugeMoved;
            _gauge.PointerReleased -= OnGaugeReleased;
            _gauge.PointerCaptureLost -= OnGaugeCaptureLost;
        }

        base.OnApplyTemplate(e);
        _gauge = e.NameScope.Find<DialGauge>("PART_Gauge");

        if (_gauge is not null)
        {
            _gauge.PointerPressed += OnGaugePressed;
            _gauge.PointerMoved += OnGaugeMoved;
            _gauge.PointerReleased += OnGaugeReleased;
            _gauge.PointerCaptureLost += OnGaugeCaptureLost;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        double? target = e.Key switch
        {
            Key.Up or Key.Right or Key.Add => Value + Step,
            Key.Down or Key.Left or Key.Subtract => Value - Step,
            Key.PageUp => Value + Math.Max(LargeChange, Step),
            Key.PageDown => Value - Math.Max(LargeChange, Step),
            Key.Home => Minimum,
            Key.End => Maximum,
            _ => null,
        };

        if (target is { } value)
        {
            e.Handled = Commit(value);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);

        // Only while focused: a dial that turns whenever the page scrolls over it changes values
        // nobody meant to change.
        if (IsFocused && e.Delta.Y != 0)
        {
            e.Handled = Commit(Value + Math.Sign(e.Delta.Y) * Step);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ValueProperty || change.Property == MinimumProperty ||
            change.Property == MaximumProperty || change.Property == FormatStringProperty ||
            change.Property == TickFrequencyProperty || change.Property == SizeProperty ||
            change.Property == LabelProperty)
        {
            Sync();
        }
    }

    /// <summary>A step is a tick when the dial snaps, and <c>SmallChange</c> otherwise.</summary>
    private double Step => IsSnapToTickEnabled && TickFrequency > 0 ? TickFrequency : SmallChange;

    private void OnGaugePressed(object? sender, PointerPressedEventArgs e)
    {
        if (_gauge is null || !e.GetCurrentPoint(_gauge).Properties.IsLeftButtonPressed)
        {
            return;
        }

        Focus();
        _dragging = true;
        PseudoClasses.Set(":dragging", true);
        e.Pointer.Capture(_gauge);
        Commit(ValueAt(e.GetPosition(_gauge), continuing: false));
        e.Handled = true;
    }

    private void OnGaugeMoved(object? sender, PointerEventArgs e)
    {
        if (_dragging && _gauge is not null)
        {
            Commit(ValueAt(e.GetPosition(_gauge), continuing: true));
            e.Handled = true;
        }
    }

    private void OnGaugeReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_dragging)
        {
            e.Pointer.Capture(null);
            EndDrag();
            e.Handled = true;
        }
    }

    private void OnGaugeCaptureLost(object? sender, PointerCaptureLostEventArgs e) => EndDrag();

    private void EndDrag()
    {
        _dragging = false;
        PseudoClasses.Set(":dragging", false);
    }

    /// <summary>The value whose place on the arc is nearest a point on the dial face.</summary>
    private double ValueAt(Point point, bool continuing)
    {
        var center = new Point(_gauge!.Bounds.Width / 2, _gauge.Bounds.Height / 2);
        var angle = Math.Atan2(point.X - center.X, center.Y - point.Y) * 180 / Math.PI;
        var along = ((angle - StartAngle) % 360 + 360) % 360;
        var sweep = SweepAngle;

        // In the gap between the two ends of the arc, the nearer end wins.
        var fraction = along <= sweep ? along / sweep : along - sweep < (360 - sweep) / 2 ? 1 : 0;

        // Dragging past one end must not come out at the other: from maximum, a little further
        // round is still maximum, not minimum.
        if (continuing && Math.Abs(fraction - Fraction) > 0.5)
        {
            fraction = Fraction > 0.5 ? 1 : 0;
        }

        return Minimum + fraction * (Maximum - Minimum);
    }

    private bool Commit(double value)
    {
        if (IsSnapToTickEnabled && TickFrequency > 0)
        {
            value = Minimum + Math.Round((value - Minimum) / TickFrequency) * TickFrequency;
        }

        var requested = Math.Clamp(value, Minimum, Math.Max(Minimum, Maximum));
        if (requested.Equals(Value) || CanChangeValue?.Invoke(requested) == false) return false;
        var previous = Value;
        SetCurrentValue(ValueProperty, requested);
        OnValueCommitted(new RangeValueCommittedEventArgs(previous, Value));
        return true;
    }

    private void Sync()
    {
        var range = Maximum - Minimum;
        Fraction = range > 0 ? Math.Clamp((Value - Minimum) / range, 0, 1) : 0;
        TickCount = TickFrequency > 0 && range > 0 ? Math.Min(121, (int)Math.Floor(range / TickFrequency + 1e-9) + 1) : 0;

        var format = FormatString;
        ValueText = format.Contains('{')
            ? string.Format(CultureInfo.CurrentCulture, format, Value)
            : Value.ToString(format, CultureInfo.CurrentCulture);

        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":has-label", !string.IsNullOrWhiteSpace(Label));
    }
}

/// <summary>Shared drawing properties for rotary range faces. The original ring face remains available to custom themes.</summary>
public class DialGauge : Control
{
    /// <summary>Defines the <see cref="Fraction"/> property.</summary>
    public static readonly StyledProperty<double> FractionProperty =
        AvaloniaProperty.Register<DialGauge, double>(nameof(Fraction), coerce: (_, v) => Math.Clamp(v, 0, 1));

    /// <summary>Defines the <see cref="StartAngle"/> property.</summary>
    public static readonly StyledProperty<double> StartAngleProperty =
        AvaloniaProperty.Register<DialGauge, double>(nameof(StartAngle), -135d);

    /// <summary>Defines the <see cref="SweepAngle"/> property.</summary>
    public static readonly StyledProperty<double> SweepAngleProperty =
        AvaloniaProperty.Register<DialGauge, double>(nameof(SweepAngle), 270d);

    /// <summary>Defines the <see cref="Thickness"/> property.</summary>
    public static readonly StyledProperty<double> ThicknessProperty =
        AvaloniaProperty.Register<DialGauge, double>(nameof(Thickness), 6d);

    /// <summary>Defines the <see cref="TickCount"/> property.</summary>
    public static readonly StyledProperty<int> TickCountProperty =
        AvaloniaProperty.Register<DialGauge, int>(nameof(TickCount));

    /// <summary>Defines the <see cref="TrackBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<DialGauge, IBrush?>(nameof(TrackBrush));

    /// <summary>Defines the <see cref="ValueBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> ValueBrushProperty =
        AvaloniaProperty.Register<DialGauge, IBrush?>(nameof(ValueBrush));

    /// <summary>Defines the <see cref="ThumbBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> ThumbBrushProperty =
        AvaloniaProperty.Register<DialGauge, IBrush?>(nameof(ThumbBrush));

    /// <summary>Defines the <see cref="FocusBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> FocusBrushProperty =
        AvaloniaProperty.Register<DialGauge, IBrush?>(nameof(FocusBrush));

    static DialGauge() => AffectsRender<DialGauge>(
        FractionProperty, StartAngleProperty, SweepAngleProperty, ThicknessProperty, TickCountProperty,
        TrackBrushProperty, ValueBrushProperty, ThumbBrushProperty, FocusBrushProperty);

    /// <summary>How much of the arc is filled, from 0 to 1.</summary>
    public double Fraction
    {
        get => GetValue(FractionProperty);
        set => SetValue(FractionProperty, value);
    }

    /// <summary>Where the arc begins, in degrees clockwise from twelve o'clock.</summary>
    public double StartAngle
    {
        get => GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>How far round the arc runs, in degrees.</summary>
    public double SweepAngle
    {
        get => GetValue(SweepAngleProperty);
        set => SetValue(SweepAngleProperty, value);
    }

    /// <summary>Stroke width of the arc.</summary>
    public double Thickness
    {
        get => GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    /// <summary>How many tick marks are spread along the arc.</summary>
    public int TickCount
    {
        get => GetValue(TickCountProperty);
        set => SetValue(TickCountProperty, value);
    }

    /// <summary>Brush of the unfilled arc and the tick marks.</summary>
    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    /// <summary>Brush of the filled arc and the rim of the thumb.</summary>
    public IBrush? ValueBrush
    {
        get => GetValue(ValueBrushProperty);
        set => SetValue(ValueBrushProperty, value);
    }

    /// <summary>Fill of the thumb.</summary>
    public IBrush? ThumbBrush
    {
        get => GetValue(ThumbBrushProperty);
        set => SetValue(ThumbBrushProperty, value);
    }

    /// <summary>When set, a ring in this brush is drawn round the thumb.</summary>
    public IBrush? FocusBrush
    {
        get => GetValue(FocusBrushProperty);
        set => SetValue(FocusBrushProperty, value);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var size = Bounds.Size;

        // Painted across the whole face, so a press between the arc and the centre still lands.
        context.DrawEllipse(Brushes.Transparent, null, new Rect(size));

        var thumb = Thickness * 0.75 + 3;
        var radius = Math.Min(size.Width, size.Height) / 2 - thumb - 3;

        if (radius <= 0)
        {
            return;
        }

        var center = new Point(size.Width / 2, size.Height / 2);
        var sweep = Math.Min(SweepAngle, 359.9);

        context.DrawGeometry(null, new Pen(TrackBrush, Thickness, lineCap: PenLineCap.Round), Arc(center, radius, StartAngle, sweep));

        if (Fraction > 0)
        {
            context.DrawGeometry(null, new Pen(ValueBrush, Thickness, lineCap: PenLineCap.Round), Arc(center, radius, StartAngle, sweep * Fraction));
        }

        if (TickCount > 1)
        {
            var pen = new Pen(TrackBrush, 1.5, lineCap: PenLineCap.Round);
            var outer = radius - Thickness / 2 - 4;

            for (var i = 0; i < TickCount; i++)
            {
                var angle = StartAngle + sweep * i / (TickCount - 1);
                context.DrawLine(pen, At(center, outer, angle), At(center, outer - 4, angle));
            }
        }

        var position = At(center, radius, StartAngle + sweep * Fraction);

        if (FocusBrush is { } focus)
        {
            context.DrawEllipse(null, new Pen(focus, 2), position, thumb + 3, thumb + 3);
        }

        context.DrawEllipse(ThumbBrush, new Pen(ValueBrush, 2), position, thumb, thumb);
    }

    private protected static Point At(Point center, double radius, double degrees)
    {
        var radians = degrees * Math.PI / 180;
        return new Point(center.X + radius * Math.Sin(radians), center.Y - radius * Math.Cos(radians));
    }

    private protected static StreamGeometry Arc(Point center, double radius, double start, double sweep)
    {
        var geometry = new StreamGeometry();
        using var path = geometry.Open();
        path.BeginFigure(At(center, radius, start), false);
        path.ArcTo(At(center, radius, start + sweep), new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise);
        path.EndFigure(false);
        return geometry;
    }
}

/// <summary>A physical rotary control with a raised disc and a short indicator on its face.</summary>
public class Knob : Dial
{
    /// <summary>Requests a value through the inherited range, snapping, and policy.</summary>
    public bool SetKnobValue(double value) => SetDialValue(value);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Knob);
}

/// <summary>The needle and scale drawn for a <see cref="Dial"/>.</summary>
public class DialFace : DialGauge
{
    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var size = Bounds.Size;
        context.DrawEllipse(Brushes.Transparent, null, new Rect(size));
        var center = new Point(size.Width / 2, size.Height / 2);
        var radius = Math.Min(size.Width, size.Height) / 2 - 5;
        if (radius <= 0) return;

        var sweep = Math.Min(SweepAngle, 359.9);
        var scaleRadius = radius - Thickness / 2;
        context.DrawGeometry(null, new Pen(TrackBrush, Math.Max(2, Thickness / 2), lineCap: PenLineCap.Round),
            Arc(center, scaleRadius, StartAngle, sweep));
        if (Fraction > 0)
            context.DrawGeometry(null, new Pen(ValueBrush, Math.Max(2, Thickness / 2), lineCap: PenLineCap.Round),
                Arc(center, scaleRadius, StartAngle, sweep * Fraction));

        var ticks = TickCount > 1 ? TickCount : 11;
        ticks = Math.Min(ticks, 121);
        for (var i = 0; i < ticks; i++)
        {
            var major = i == 0 || i == ticks - 1 || i % Math.Max(1, (ticks - 1) / 5) == 0;
            var outer = radius - Thickness - 6;
            var inner = outer - (major ? 9 : 5);
            var angle = StartAngle + sweep * i / (ticks - 1);
            context.DrawLine(new Pen(i <= Fraction * (ticks - 1) ? ValueBrush : TrackBrush,
                major ? 2 : 1.25, lineCap: PenLineCap.Round), At(center, inner, angle), At(center, outer, angle));
        }

        var needleAngle = StartAngle + sweep * Fraction;
        var tip = At(center, radius * 0.65, needleAngle);
        var tail = At(center, -radius * 0.12, needleAngle);
        context.DrawLine(new Pen(ValueBrush, Math.Max(2.5, Thickness * 0.48), lineCap: PenLineCap.Round), tail, tip);
        context.DrawEllipse(ThumbBrush, new Pen(ValueBrush, 2), center, Math.Max(3.5, Thickness * 0.55), Math.Max(3.5, Thickness * 0.55));
        if (FocusBrush is { } focus)
            context.DrawEllipse(null, new Pen(focus, 2), center, radius + 2, radius + 2);
    }
}

/// <summary>The raised face and short indicator drawn for a <see cref="Knob"/>.</summary>
public class KnobFace : DialGauge
{
    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var size = Bounds.Size;
        context.DrawEllipse(Brushes.Transparent, null, new Rect(size));
        var center = new Point(size.Width / 2, size.Height / 2);
        var radius = Math.Min(size.Width, size.Height) / 2 - 5;
        if (radius <= 0) return;

        var sweep = Math.Min(SweepAngle, 359.9);
        context.DrawGeometry(null, new Pen(TrackBrush, Math.Max(2, Thickness / 2), lineCap: PenLineCap.Round),
            Arc(center, radius - Thickness / 2, StartAngle, sweep));
        if (Fraction > 0)
            context.DrawGeometry(null, new Pen(ValueBrush, Math.Max(2, Thickness / 2), lineCap: PenLineCap.Round),
                Arc(center, radius - Thickness / 2, StartAngle, sweep * Fraction));

        var discRadius = radius * 0.7;
        context.DrawEllipse(ThumbBrush, new Pen(TrackBrush, 1.5), center, discRadius, discRadius);
        var angle = StartAngle + sweep * Fraction;
        context.DrawLine(new Pen(ValueBrush, Math.Max(2.5, Thickness * 0.55), lineCap: PenLineCap.Round),
            At(center, discRadius * 0.38, angle), At(center, discRadius * 0.77, angle));
        if (FocusBrush is { } focus)
            context.DrawEllipse(null, new Pen(focus, 2), center, radius + 2, radius + 2);
    }
}
