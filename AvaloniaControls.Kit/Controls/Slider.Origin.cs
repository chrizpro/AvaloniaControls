using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Where the fill of a <see cref="Slider"/> starts.</summary>
public enum SliderOrigin
{
    /// <summary>At the minimum, so the fill grows from the start to the thumb. The default.</summary>
    Start,

    /// <summary>At the middle of the range. The fill runs from the middle to the thumb, to either side: balance, pan, or a change from zero.</summary>
    Center,

    /// <summary>At the maximum, so the fill runs from the thumb to the end.</summary>
    End,
}

public partial class Slider
{
    /// <summary>Defines the <see cref="Origin"/> property.</summary>
    public static readonly StyledProperty<SliderOrigin> OriginProperty =
        AvaloniaProperty.Register<Slider, SliderOrigin>(nameof(Origin));

    private Track? _originTrack;
    private Border? _originFill;
    private Border? _originRail;
    private IDisposable? _originBounds;

    /// <summary>
    /// Where the colored fill starts. <see cref="SliderOrigin.Center"/> suits a value that is a change from the middle,
    /// such as a balance from -10 to +10. It does not apply to a range.
    /// </summary>
    public SliderOrigin Origin { get => GetValue(OriginProperty); set => SetValue(OriginProperty, value); }

    private void ApplyOriginTemplate(TemplateAppliedEventArgs e)
    {
        _originBounds?.Dispose();
        _originTrack = e.NameScope.Find<Track>("PART_Track");
        _originFill = e.NameScope.Find<Border>("PART_OriginFill");
        _originRail = e.NameScope.Find<Border>("TrackBackground");
        _originBounds = _originTrack?.GetObservable(Visual.BoundsProperty).Subscribe(new OriginObserver(this));
        UpdateOrigin();
    }

    private void UpdateOriginProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == OriginProperty || change.Property == ValueProperty || change.Property == MinimumProperty ||
            change.Property == MaximumProperty || change.Property == OrientationProperty || change.Property == IsRangeProperty ||
            change.Property == IsDirectionReversedProperty)
        {
            UpdateOrigin();
        }
    }

    private void UpdateOrigin()
    {
        var active = Origin != SliderOrigin.Start && !IsRange;
        PseudoClasses.Set(":origin-offset", active);
        if (_originFill is null || _originTrack is null) return;

        _originFill.IsVisible = active;
        if (!active) return;

        var span = Maximum - Minimum;
        var thumb = _originTrack.Thumb;
        var vertical = Orientation == Orientation.Vertical;
        var length = vertical ? _originTrack.Bounds.Height : _originTrack.Bounds.Width;
        var thumbLength = thumb is null ? 0 : (vertical ? thumb.Bounds.Height : thumb.Bounds.Width);
        if (span <= 0 || length <= 0) return;

        // The fill is as thick as the rail behind it, whichever way the slider runs.
        var thickness = _originRail is { } rail && Math.Min(rail.Bounds.Width, rail.Bounds.Height) > 0 ? Math.Min(rail.Bounds.Width, rail.Bounds.Height) : 4;

        // Where a value's thumb is centered along the track, from the track's start. A vertical track starts at
        // the bottom, and a reversed one starts at the far end.
        double At(double value)
        {
            var fraction = Math.Clamp((value - Minimum) / span, 0, 1);
            if (IsDirectionReversed) fraction = 1 - fraction;
            if (vertical) fraction = 1 - fraction;
            return thumbLength / 2 + fraction * Math.Max(0, length - thumbLength);
        }

        var origin = Origin == SliderOrigin.Center ? Minimum + span / 2 : Maximum;
        var from = Math.Min(At(origin), At(Value));
        var size = Math.Abs(At(origin) - At(Value));

        if (vertical)
        {
            _originFill.HorizontalAlignment = HorizontalAlignment.Center;
            _originFill.VerticalAlignment = VerticalAlignment.Top;
            _originFill.Width = thickness;
            _originFill.Height = size;
            _originFill.Margin = new Thickness(0, from, 0, 0);
        }
        else
        {
            _originFill.HorizontalAlignment = HorizontalAlignment.Left;
            _originFill.VerticalAlignment = VerticalAlignment.Center;
            _originFill.Height = thickness;
            _originFill.Width = size;
            _originFill.Margin = new Thickness(from, 0, 0, 0);
        }
    }

    private sealed class OriginObserver(Slider owner) : IObserver<Rect>
    {
        public void OnCompleted() { }
        public void OnError(Exception error) { }
        public void OnNext(Rect value) => owner.UpdateOrigin();
    }
}
