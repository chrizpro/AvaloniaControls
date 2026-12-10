using Avalonia;
using Avalonia.Input;

namespace AvaloniaControls.Kit.Controls;

public partial class ToastHost
{
    /// <summary>Defines pausing timeouts while the pointer is over a toast.</summary>
    public static readonly StyledProperty<bool> PauseOnPointerOverProperty = AvaloniaProperty.Register<ToastHost, bool>(nameof(PauseOnPointerOver), true);
    /// <summary>Keeps hovered messages available; leaving resumes their remaining lifetime.</summary>
    public bool PauseOnPointerOver { get => GetValue(PauseOnPointerOverProperty); set => SetValue(PauseOnPointerOverProperty, value); }

    /// <summary>Pauses a visible toast while retaining its remaining lifetime.</summary>
    public bool Pause(ToastItem toast)
    {
        if (!_timers.TryGetValue(toast, out var timer) || !_deadlines.Remove(toast, out var deadline)) return false;
        _remaining[toast] = deadline - DateTimeOffset.UtcNow;
        timer.Stop();
        return true;
    }

    /// <summary>Resumes a paused toast with its remaining lifetime.</summary>
    public bool Resume(ToastItem toast)
    {
        if (!_remaining.Remove(toast, out var remaining) || !_timers.TryGetValue(toast, out var timer)) return false;
        if (remaining <= TimeSpan.Zero) return Dismiss(toast, ToastDismissReason.TimedOut);
        timer.Interval = remaining;
        _deadlines[toast] = DateTimeOffset.UtcNow + remaining;
        timer.Start();
        return true;
    }

    /// <summary>Updates a visible or queued message and optionally its severity, preserving its timer.</summary>
    public bool Update(ToastItem toast, object message, AlertSeverity? severity = null)
    {
        if (!Items.Contains(toast) && !_pending.Contains(toast)) return false;
        toast.SetCurrentValue(Avalonia.Controls.ContentControl.ContentProperty, message);
        if (severity is { } value) toast.SetCurrentValue(ToastItem.SeverityProperty, value);
        return true;
    }

    private void OnToastPointerEntered(object? sender, PointerEventArgs e) { if (PauseOnPointerOver && sender is ToastItem toast) Pause(toast); }
    private void OnToastPointerExited(object? sender, PointerEventArgs e) { if (sender is ToastItem toast) Resume(toast); }
}
