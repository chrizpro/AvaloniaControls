using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Arguments raised after an imperative range value commits.</summary>
public sealed class RangeValueCommittedEventArgs(double previousValue, double value, InputChangeSource source = InputChangeSource.Programmatic) : EventArgs
{
    /// <summary>The previous value.</summary>
    public double PreviousValue { get; } = previousValue;
    /// <summary>The committed value.</summary>
    public double Value { get; } = value;
    /// <summary>Origin of the accepted edit.</summary>
    public InputChangeSource Source { get; } = source;
}

/// <summary>
/// A themed slider with an optional label, a live value readout, helper and error text, tick marks
/// and a value bubble while dragging.
/// </summary>
/// <remarks>
/// <para>
/// Derives from <see cref="Avalonia.Controls.Slider"/>, so the range model, keyboard navigation,
/// snapping and drag handling are the framework's rather than a reimplementation. Only the template
/// and the furniture around it are new.
/// </para>
/// <para>
/// Both orientations are templated. That is deliberate rather than generous: <c>Orientation</c> is
/// inherited from the base control, so a consumer can set it whatever this library does, and a
/// control theme that only covers one of them produces a visibly broken slider rather than an
/// unsupported one.
/// </para>
/// </remarks>
[TemplatePart("PART_Track", typeof(Track))]
[TemplatePart("PART_DecreaseButton", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_IncreaseButton", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_RangeTrack", typeof(SliderRangeTrack))]
[PseudoClasses(":range", ":origin-offset", ":small", ":medium", ":large", ":error", ":has-label", ":has-helper",
    ":show-value", ":show-ticks", ":value-tooltip", ":dragging",
    ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public partial class Slider : Avalonia.Controls.Slider
{
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Slider, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Slider, string?>(nameof(Label));

    /// <summary>Defines the <see cref="HelperText"/> property.</summary>
    public static readonly StyledProperty<string?> HelperTextProperty =
        AvaloniaProperty.Register<Slider, string?>(nameof(HelperText));

    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<Slider, string?>(nameof(ErrorText));

    /// <summary>Defines the <see cref="ShowValue"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(ShowValue));

    /// <summary>Defines the <see cref="ValueFormat"/> property.</summary>
    public static readonly StyledProperty<string?> ValueFormatProperty =
        AvaloniaProperty.Register<Slider, string?>(nameof(ValueFormat));

    /// <summary>Defines the <see cref="ValueSuffix"/> property.</summary>
    public static readonly StyledProperty<string?> ValueSuffixProperty =
        AvaloniaProperty.Register<Slider, string?>(nameof(ValueSuffix));

    /// <summary>Defines the <see cref="ShowTicks"/> property.</summary>
    public static readonly StyledProperty<bool> ShowTicksProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(ShowTicks));

    /// <summary>Defines the <see cref="ShowValueTooltip"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueTooltipProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(ShowValueTooltip), true);

    /// <summary>Defines the <see cref="DisplayValue"/> property.</summary>
    public static readonly DirectProperty<Slider, string> DisplayValueProperty =
        AvaloniaProperty.RegisterDirect<Slider, string>(nameof(DisplayValue), slider => slider.DisplayValue);

    /// <summary>Defines the <see cref="CanChangeValue"/> property.</summary>
    public static readonly StyledProperty<Func<double, bool>?> CanChangeValueProperty =
        AvaloniaProperty.Register<Slider, Func<double, bool>?>(nameof(CanChangeValue));

    /// <summary>Tracks window width and input modality so the template can respond to both.</summary>
    private readonly AdaptiveWatcher _adaptive;

    private string _displayValue = string.Empty;

    /// <summary>Composable policy for imperative value changes.</summary>
    public Func<double, bool>? CanChangeValue
    {
        get => GetValue(CanChangeValueProperty);
        set => SetValue(CanChangeValueProperty, value);
    }

    /// <summary>Raised after an imperative value change commits.</summary>
    public event EventHandler<RangeValueCommittedEventArgs>? ValueCommitted;

    /// <summary>Requests a value, clamped and optionally snapped by the control's range model.</summary>
    public bool SetSliderValue(double value)
    {
        var requested = Math.Clamp(value, Minimum, Maximum);
        if (!double.IsFinite(requested)) return false;
        if (SnapToMarksOnly)
        {
            var marks = Marks.Where(mark => double.IsFinite(mark.Value) && mark.Value >= Minimum && mark.Value <= Maximum).ToArray();
            if (marks.Length == 0) return false;
            requested = marks.MinBy(mark => Math.Abs(mark.Value - requested))!.Value;
        }
        if (IsReadOnly || !IsEffectivelyEnabled || CanChangeValue?.Invoke(requested) == false || requested.Equals(Value)) return false;
        var previous = Value;
        SetCurrentValue(ValueProperty, requested);
        OnValueCommitted(new RangeValueCommittedEventArgs(previous, Value));
        return true;
    }

    /// <summary>Adds <see cref="RangeBase.SmallChange"/>.</summary>
    public bool Increase() => SetSliderValue(Value + SmallChange);

    /// <summary>Subtracts <see cref="RangeBase.SmallChange"/>.</summary>
    public bool Decrease() => SetSliderValue(Value - SmallChange);

    /// <summary>Raises <see cref="ValueCommitted"/>.</summary>
    protected virtual void OnValueCommitted(RangeValueCommittedEventArgs e) => ValueCommitted?.Invoke(this, e);

    /// <summary>Height of the track, padding and type size. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Caption rendered above the track.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Guidance rendered below the track. Replaced by <see cref="ErrorText"/> when that is set.</summary>
    public string? HelperText
    {
        get => GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>
    /// Validation message. Setting it to a non-empty value puts the control into its error
    /// appearance and takes the place of <see cref="HelperText"/>.
    /// </summary>
    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Shows the current value at the trailing end of the label row.</summary>
    public bool ShowValue
    {
        get => GetValue(ShowValueProperty);
        set => SetValue(ShowValueProperty, value);
    }

    /// <summary>
    /// Standard .NET numeric format string for the readout and the drag bubble. Defaults to
    /// <c>0.##</c>, which prints whole numbers without a trailing decimal point.
    /// </summary>
    public string? ValueFormat
    {
        get => GetValue(ValueFormatProperty);
        set => SetValue(ValueFormatProperty, value);
    }

    /// <summary>
    /// Appended to the formatted value, for a unit that should not go through the format string —
    /// <c>" GB"</c>, <c>"°"</c>, <c>" ms"</c>.
    /// </summary>
    public string? ValueSuffix
    {
        get => GetValue(ValueSuffixProperty);
        set => SetValue(ValueSuffixProperty, value);
    }

    /// <summary>
    /// Draws tick marks along the track from <c>TickFrequency</c> or <c>Ticks</c>. It is a display
    /// switch only — snapping is <c>IsSnapToTickEnabled</c>, and the two are independent on purpose.
    /// </summary>
    public bool ShowTicks
    {
        get => GetValue(ShowTicksProperty);
        set => SetValue(ShowTicksProperty, value);
    }

    /// <summary>
    /// Shows the value in a bubble above the thumb while it is being dragged. On by default: a
    /// finger covers the thumb, and the readout it is covering is the one thing you need to see.
    /// </summary>
    public bool ShowValueTooltip
    {
        get => GetValue(ShowValueTooltipProperty);
        set => SetValue(ShowValueTooltipProperty, value);
    }

    /// <summary>
    /// <see cref="Avalonia.Controls.Primitives.RangeBase.Value"/> formatted for display, with
    /// <see cref="ValueSuffix"/> appended. Read by the readout and the drag bubble so the two can
    /// never disagree.
    /// </summary>
    public string DisplayValue
    {
        get => _displayValue;
        private set => SetAndRaise(DisplayValueProperty, ref _displayValue, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Slider);

    /// <summary>Creates a <see cref="Slider"/>.</summary>
    public Slider()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        ReadOnlyInput.Install(this, () => IsReadOnly);
        InitializeInteraction();
        UpdateDisplayValue();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ApplyRangeTemplate(e);
        ApplyOriginTemplate(e);
        if (e.NameScope.Find<SliderMarksPresenter>("PART_Marks") is { } marks) { marks.Owner = this; _marksPresenter = marks; }

        // The bubble is shown from a pseudo-class driven by the thumb's own drag events. Thumb has
        // a :pressed pseudo-class but no public "is dragging" property, and a style selector cannot
        // reach across from the slider's template to the thumb's state.
        if (e.NameScope.Find<Track>("PART_Track")?.Thumb is { } thumb)
        {
            thumb.DragStarted += (_, _) => PseudoClasses.Set(":dragging", true);
            thumb.DragCompleted += (_, _) => PseudoClasses.Set(":dragging", false);
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        UpdateInteractionValue(change);
        UpdateRangeProperty(change);
        UpdateOriginProperty(change);
        if (change.Property == ScaleProperty || change.Property == ValueTextFormatterProperty) UpdateDisplayValue();
        if (change.Property == SnapToMarksOnlyProperty || change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == OrientationProperty || change.Property == IsDirectionReversedProperty) RefreshMarks();

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == ValueProperty ||
            change.Property == UpperValueProperty ||
            change.Property == IsRangeProperty ||
            change.Property == ValueFormatProperty ||
            change.Property == ValueSuffixProperty)
        {
            UpdateDisplayValue();
        }

        if (change.Property == SizeProperty ||
            change.Property == LabelProperty ||
            change.Property == HelperTextProperty ||
            change.Property == ErrorTextProperty ||
            change.Property == ShowValueProperty ||
            change.Property == ShowTicksProperty ||
            change.Property == ShowValueTooltipProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void UpdateDisplayValue()
    {
        // "0.##" rather than the round-trip default: a slider from 0 to 100 should read "42", not
        // "42.000000000000004" after a drag lands between two floating-point steps.
        if (IsRange) { DisplayValue = RangeDisplayText(); return; }

        var scaled = Scale?.Invoke(Value) ?? Value;
        var text = ValueTextFormatter?.Invoke(scaled) ?? scaled.ToString(ValueFormat ?? "0.##", CultureInfo.CurrentCulture);
        DisplayValue = string.IsNullOrEmpty(ValueSuffix) ? text : text + ValueSuffix;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);

        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);

        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);

        var hasError = !string.IsNullOrEmpty(ErrorText);
        PseudoClasses.Set(":error", hasError);
        PseudoClasses.Set(":has-label", !string.IsNullOrEmpty(Label));
        PseudoClasses.Set(":has-helper", hasError || !string.IsNullOrEmpty(HelperText));
        PseudoClasses.Set(":show-value", ShowValue);
        PseudoClasses.Set(":show-ticks", ShowTicks);
        PseudoClasses.Set(":value-tooltip", ShowValueTooltip);
    }
}
