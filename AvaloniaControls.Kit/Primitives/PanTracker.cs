using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>How a pan ended, and how fast it was going when it did.</summary>
/// <param name="Distance">Total movement along the tracked axis, in device-independent pixels.</param>
/// <param name="Velocity">Pixels per second along that axis, signed the same way as the distance.</param>
internal readonly record struct PanEnd(double Distance, double Velocity);

/// <summary>
/// Turns raw pointer events on one control into a one-axis drag with a start threshold and an
/// end velocity.
/// </summary>
/// <remarks>
/// <para>
/// Deliberately built on pointer events rather than registered as an Avalonia
/// gesture recognizer. A recognizer is the tidier home for this, but the ones in the
/// framework are shaped around touch, and this has to treat a mouse drag, a trackpad drag and a
/// finger identically — a touchscreen laptop needs that, and so does the device frame on the
/// documentation site, which drives the app with a mouse. A gesture demo that only works with a
/// finger would make that frame a lie.
/// </para>
/// <para>
/// One axis, no conflict resolution with a scrolling ancestor. That is enough for a sheet, which is
/// dragged by its handle while its content scrolls on its own. A control that pans across a
/// scrolling list — swipe actions on a row — needs more than this, and should get it rather than
/// bending this.
/// </para>
/// </remarks>
internal sealed class PanTracker
{
    /// <summary>Movement before a press counts as a drag, so a tap on the handle stays a tap.</summary>
    private const double StartThreshold = 6;

    /// <summary>Window over which the release velocity is measured.</summary>
    private static readonly TimeSpan VelocityWindow = TimeSpan.FromMilliseconds(120);

    private readonly Control _target;
    private readonly bool _vertical;
    private readonly Action _started;
    private readonly Action<double> _moved;
    private readonly Action<PanEnd> _ended;

    private IPointer? _pointer;
    private Point _origin;
    private bool _panning;

    private double _lastSample;
    private DateTime _lastSampleAt;
    private double _velocity;

    public PanTracker(Control target, bool vertical, Action started, Action<double> moved, Action<PanEnd> ended)
    {
        _target = target;
        _vertical = vertical;
        _started = started;
        _moved = moved;
        _ended = ended;

        target.PointerPressed += OnPointerPressed;
        target.PointerMoved += OnPointerMoved;
        target.PointerReleased += OnPointerReleased;
        target.PointerCaptureLost += OnCaptureLost;
    }

    /// <summary>Whether a drag is in progress, past the start threshold.</summary>
    public bool IsPanning => _panning;

    public void Detach()
    {
        _target.PointerPressed -= OnPointerPressed;
        _target.PointerMoved -= OnPointerMoved;
        _target.PointerReleased -= OnPointerReleased;
        _target.PointerCaptureLost -= OnCaptureLost;
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _pointer = e.Pointer;
        _origin = e.GetPosition(null);
        _panning = false;
        _velocity = 0;
        _lastSample = 0;
        _lastSampleAt = DateTime.UtcNow;

        e.Pointer.Capture(_target);
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!ReferenceEquals(e.Pointer, _pointer))
        {
            return;
        }

        var point = e.GetPosition(null);
        var distance = _vertical ? point.Y - _origin.Y : point.X - _origin.X;

        if (!_panning)
        {
            if (Math.Abs(distance) < StartThreshold)
            {
                return;
            }

            _panning = true;
            _started();
        }

        // Sampled rather than differenced frame to frame: a single pointer move can arrive with a
        // sub-millisecond gap, and dividing by that produces a velocity in the thousands.
        var now = DateTime.UtcNow;
        var elapsed = now - _lastSampleAt;

        if (elapsed >= VelocityWindow)
        {
            _velocity = (distance - _lastSample) / elapsed.TotalSeconds;
            _lastSample = distance;
            _lastSampleAt = now;
        }

        _moved(distance);
        e.Handled = true;
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!ReferenceEquals(e.Pointer, _pointer))
        {
            return;
        }

        var point = e.GetPosition(null);
        var distance = _vertical ? point.Y - _origin.Y : point.X - _origin.X;

        Finish(distance);
        e.Pointer.Capture(null);
    }

    private void OnCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (ReferenceEquals(e.Pointer, _pointer))
        {
            Finish(_lastSample);
        }
    }

    private void Finish(double distance)
    {
        _pointer = null;

        if (!_panning)
        {
            return;
        }

        _panning = false;

        // A drag that ends after a pause is not a fling, however fast it was moving earlier.
        var idle = DateTime.UtcNow - _lastSampleAt;
        var velocity = idle > VelocityWindow ? 0 : _velocity;

        _ended(new PanEnd(distance, velocity));
    }
}
