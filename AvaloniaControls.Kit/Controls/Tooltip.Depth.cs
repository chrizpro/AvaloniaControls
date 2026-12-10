using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides tooltip. depth.</summary>
public partial class Tooltip
{
    /// <summary>Provides show on focus.</summary>
    public bool ShowOnFocus { get; set; } = true;
    /// <summary>Provides leave delay.</summary>
    public int LeaveDelay { get; set; } = 150;
    /// <summary>Provides recent open delay.</summary>
    public int RecentOpenDelay { get; set; } = 800;
    /// <summary>Provides touch enter delay.</summary>
    public int TouchEnterDelay { get; set; } = 700;
    /// <summary>Provides touch leave delay.</summary>
    public int TouchLeaveDelay { get; set; } = 1500;
    /// <summary>Provides accessible description.</summary>
    public string? AccessibleDescription { get; set; }
    private Control? _target;
    private int _enterDelay;
    private Point? _touchStart;
    private readonly DispatcherTimer _delayTimer = new();
    private Action? _pendingAction;
    private static DateTimeOffset _lastClosed;
    private void InitializeTooltipDepth()
    {
        _delayTimer.Tick += (_, _) => { _delayTimer.Stop(); var action = _pendingAction; _pendingAction = null; action?.Invoke(); };
        PointerEntered += (_, _) => _delayTimer.Stop();
        PointerExited += (_, _) => ScheduleHide(LeaveDelay);
    }
    private void InstallTarget(Control target, int delay)
    {
        Detach(); _target = target; _enterDelay = Math.Max(0, delay);
        ToolTip.SetTip(target, this); ToolTip.SetServiceEnabled(target, false);
        target.PointerEntered += TargetPointerEntered; target.PointerExited += TargetPointerExited;
        target.GotFocus += TargetGotFocus; target.LostFocus += TargetLostFocus;
        target.PointerPressed += TargetPointerPressed; target.PointerReleased += TargetPointerReleased;
        target.PointerMoved += TargetPointerMoved; target.DetachedFromVisualTree += TargetDetached;
        target.KeyDown += TargetKeyDown;
        if ((AccessibleDescription ?? Content as string) is { } description) Avalonia.Automation.AutomationProperties.SetHelpText(target, description);
    }
    /// <summary>Provides detach.</summary>
    public void Detach()
    {
        _delayTimer.Stop(); _pendingAction = null;
        if (_target is not { } target) return;
        target.PointerEntered -= TargetPointerEntered; target.PointerExited -= TargetPointerExited;
        target.GotFocus -= TargetGotFocus; target.LostFocus -= TargetLostFocus;
        target.PointerPressed -= TargetPointerPressed; target.PointerReleased -= TargetPointerReleased;
        target.PointerMoved -= TargetPointerMoved; target.DetachedFromVisualTree -= TargetDetached;
        target.KeyDown -= TargetKeyDown;
        if (ReferenceEquals(ToolTip.GetTip(target), this)) { HideFor(target); ToolTip.SetServiceEnabled(target, true); ToolTip.SetTip(target, null); }
        _target = null;
    }
    private void Schedule(int milliseconds, Action action)
    { _delayTimer.Stop(); _pendingAction = action; _delayTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(1, milliseconds)); _delayTimer.Start(); }
    private void ScheduleHide(int delay)
    {
        Schedule(delay, () =>
        {
            if (_target is not { } target || IsPointerOver || target.IsPointerOver || ShowOnFocus && target.IsKeyboardFocusWithin) return;
            HideFor(target); _lastClosed = DateTimeOffset.UtcNow;
        });
    }
    private void TargetPointerEntered(object? sender, PointerEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Touch) return;
        Schedule(DateTimeOffset.UtcNow - _lastClosed < TimeSpan.FromMilliseconds(RecentOpenDelay) ? 1 : _enterDelay, () => { if (_target is { } target) ShowFor(target); });
    }
    private void TargetPointerExited(object? sender, PointerEventArgs e) => ScheduleHide(LeaveDelay);
    private void TargetGotFocus(object? sender, GotFocusEventArgs e) { if (ShowOnFocus && _target is { } target) { _delayTimer.Stop(); ShowFor(target); } }
    private void TargetLostFocus(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => ScheduleHide(LeaveDelay);
    private void TargetPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Pointer.Type != PointerType.Touch || _target is not { } target) return;
        _touchStart = e.GetPosition(target); Schedule(TouchEnterDelay, () => ShowFor(target));
    }
    private void TargetPointerReleased(object? sender, PointerReleasedEventArgs e)
    { if (_touchStart is not null) { _touchStart = null; _delayTimer.Stop(); ScheduleHide(TouchLeaveDelay); } }
    private void TargetPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_touchStart is { } start && _target is { } target)
        { var point = e.GetPosition(target); if (Math.Abs(start.X - point.X) + Math.Abs(start.Y - point.Y) > 12) { _touchStart = null; _delayTimer.Stop(); } }
    }
    private void TargetDetached(object? sender, VisualTreeAttachmentEventArgs e) { _delayTimer.Stop(); if (_target is { } target) HideFor(target); }
    private void TargetKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || _target is not { } target || !ToolTip.GetIsOpen(target)) return;
        _delayTimer.Stop(); _pendingAction = null; HideFor(target); _lastClosed = DateTimeOffset.UtcNow; e.Handled = true;
    }
}
