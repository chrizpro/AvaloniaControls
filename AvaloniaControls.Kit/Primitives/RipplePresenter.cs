using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>A clipped activation ripple used by the default button template.</summary>
public sealed class RipplePresenter : Control
{
    /// <summary>Defines the <see cref="RippleBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> RippleBrushProperty = AvaloniaProperty.Register<RipplePresenter, IBrush?>(nameof(RippleBrush));
    /// <summary>Defines the <see cref="FallbackBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> FallbackBrushProperty = AvaloniaProperty.Register<RipplePresenter, IBrush?>(nameof(FallbackBrush));
    /// <summary>Defines the <see cref="CornerRadius"/> property.</summary>
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty = AvaloniaProperty.Register<RipplePresenter, CornerRadius>(nameof(CornerRadius));
    private readonly Stopwatch _clock = new();
    private readonly DispatcherTimer _timer;
    private Point _origin;

    /// <summary>Creates a ripple that does not intercept input.</summary>
    public RipplePresenter()
    {
        IsHitTestVisible = false;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => { if (_clock.Elapsed.TotalMilliseconds >= 420) Stop(); else InvalidateVisual(); };
    }

    /// <summary>The color of the ripple. Its opacity fades automatically.</summary>
    public IBrush? RippleBrush { get => GetValue(RippleBrushProperty); set => SetValue(RippleBrushProperty, value); }
    /// <summary>The template foreground, used when no explicit ripple color is supplied.</summary>
    public IBrush? FallbackBrush { get => GetValue(FallbackBrushProperty); set => SetValue(FallbackBrushProperty, value); }
    /// <summary>The clipping corners, matching the button surface.</summary>
    public CornerRadius CornerRadius { get => GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

    internal void Play(Point? origin)
    {
        if (this.GetVisualRoot() is null) return;
        _origin = origin ?? new Point(Bounds.Width / 2, Bounds.Height / 2);
        _clock.Restart();
        _timer.Start();
        InvalidateVisual();
    }

    internal void Stop() { _timer.Stop(); _clock.Reset(); InvalidateVisual(); }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Stop(); base.OnDetachedFromVisualTree(e); }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var brush = RippleBrush ?? FallbackBrush;
        if (!_clock.IsRunning || brush is null) return;
        var t = Math.Clamp(_clock.Elapsed.TotalMilliseconds / 420, 0, 1);
        var dx = Math.Max(_origin.X, Bounds.Width - _origin.X);
        var dy = Math.Max(_origin.Y, Bounds.Height - _origin.Y);
        var radius = Math.Sqrt(dx * dx + dy * dy) * (1 - Math.Pow(1 - t, 3));
        using (context.PushClip(new RoundedRect(new Rect(Bounds.Size), CornerRadius)))
        using (context.PushOpacity(.22 * (1 - t)))
            context.DrawEllipse(brush, null, _origin, radius, radius);
    }
}
