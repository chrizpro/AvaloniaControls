using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using System.Diagnostics;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Why a snackbar was asked to close.</summary>
public enum SnackbarCloseReason
{
    /// <summary>Application code or a binding requested closure.</summary>
    Programmatic,
    /// <summary>The auto-hide interval expired.</summary>
    Timeout,
    /// <summary>The optional action completed.</summary>
    Action,
    /// <summary>Escape was pressed inside the snackbar.</summary>
    EscapeKey,
}

/// <summary>Cancelable closure arguments carrying the request reason.</summary>
public sealed class SnackbarClosingEventArgs(SnackbarCloseReason reason) : CancelEventArgs
{
    /// <summary>The reason for the request.</summary>
    public SnackbarCloseReason Reason { get; } = reason;
}

/// <summary>A transient, non-blocking message with an optional action.</summary>
[TemplatePart("PART_ActionButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":open", ":has-action", ":custom-action", ":full-width")]
public class Snackbar : ContentControl
{
    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="ActionText"/> property.</summary>
    public static readonly StyledProperty<string?> ActionTextProperty = AvaloniaProperty.Register<Snackbar, string?>(nameof(ActionText));
    /// <summary>Defines the <see cref="ActionCommand"/> property.</summary>
    public static readonly StyledProperty<System.Windows.Input.ICommand?> ActionCommandProperty = AvaloniaProperty.Register<Snackbar, System.Windows.Input.ICommand?>(nameof(ActionCommand));
    /// <summary>Defines the <see cref="ActionCommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> ActionCommandParameterProperty = AvaloniaProperty.Register<Snackbar, object?>(nameof(ActionCommandParameter));
    /// <summary>Defines the <see cref="DismissOnAction"/> property.</summary>
    public static readonly StyledProperty<bool> DismissOnActionProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(DismissOnAction), true);
    /// <summary>Defines the <see cref="AutoHideDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> AutoHideDurationProperty = AvaloniaProperty.Register<Snackbar, TimeSpan>(nameof(AutoHideDuration), coerce: (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);
    /// <summary>Defines the <see cref="ResumeHideDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> ResumeHideDurationProperty = AvaloniaProperty.Register<Snackbar, TimeSpan>(nameof(ResumeHideDuration), coerce: (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);
    /// <summary>Defines the <see cref="PauseOnPointerOver"/> property.</summary>
    public static readonly StyledProperty<bool> PauseOnPointerOverProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(PauseOnPointerOver), true);
    /// <summary>Defines the <see cref="PauseOnFocus"/> property.</summary>
    public static readonly StyledProperty<bool> PauseOnFocusProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(PauseOnFocus), true);
    /// <summary>Defines the <see cref="CloseOnEscape"/> property.</summary>
    public static readonly StyledProperty<bool> CloseOnEscapeProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(CloseOnEscape), true);
    /// <summary>Defines the <see cref="IsFullWidth"/> property.</summary>
    public static readonly StyledProperty<bool> IsFullWidthProperty = AvaloniaProperty.Register<Snackbar, bool>(nameof(IsFullWidth));
    /// <summary>Defines the <see cref="ActionContent"/> property.</summary>
    public static readonly StyledProperty<object?> ActionContentProperty = AvaloniaProperty.Register<Snackbar, object?>(nameof(ActionContent));
    /// <summary>Defines the <see cref="ActionContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ActionContentTemplateProperty = AvaloniaProperty.Register<Snackbar, IDataTemplate?>(nameof(ActionContentTemplate));
    /// <summary>Defines the <see cref="LastCloseReason"/> property.</summary>
    public static readonly DirectProperty<Snackbar, SnackbarCloseReason> LastCloseReasonProperty = AvaloniaProperty.RegisterDirect<Snackbar, SnackbarCloseReason>(nameof(LastCloseReason), owner => owner.LastCloseReason);

    /// <summary>Delay before automatic closure. Zero disables the timer.</summary>
    public TimeSpan AutoHideDuration { get => GetValue(AutoHideDurationProperty); set => SetValue(AutoHideDurationProperty, value); }
    /// <summary>Delay after resuming. Zero uses the time remaining when paused.</summary>
    public TimeSpan ResumeHideDuration { get => GetValue(ResumeHideDurationProperty); set => SetValue(ResumeHideDurationProperty, value); }
    /// <summary>Pauses auto-hide while the pointer is over the snackbar.</summary>
    public bool PauseOnPointerOver { get => GetValue(PauseOnPointerOverProperty); set => SetValue(PauseOnPointerOverProperty, value); }
    /// <summary>Pauses auto-hide while keyboard focus is inside the snackbar.</summary>
    public bool PauseOnFocus { get => GetValue(PauseOnFocusProperty); set => SetValue(PauseOnFocusProperty, value); }
    /// <summary>Allows Escape inside the snackbar to close it.</summary>
    public bool CloseOnEscape { get => GetValue(CloseOnEscapeProperty); set => SetValue(CloseOnEscapeProperty, value); }
    /// <summary>Stretches across the available width, up to the inherited MaxWidth.</summary>
    public bool IsFullWidth { get => GetValue(IsFullWidthProperty); set => SetValue(IsFullWidthProperty, value); }
    /// <summary>Optional replacement for the built-in action button.</summary>
    public object? ActionContent { get => GetValue(ActionContentProperty); set => SetValue(ActionContentProperty, value); }
    /// <summary>Template for custom action content.</summary>
    public IDataTemplate? ActionContentTemplate { get => GetValue(ActionContentTemplateProperty); set => SetValue(ActionContentTemplateProperty, value); }
    /// <summary>The reason of the most recently committed close, available in Closed.</summary>
    public SnackbarCloseReason LastCloseReason => _lastCloseReason;
    private SnackbarCloseReason _lastCloseReason;
    private SnackbarCloseReason _pendingReason;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();
    private TimeSpan _remaining;
    private bool _manualPause;
    private bool _pointerOver;
    private bool _wasPaused;
    private bool _attached;
    /// <summary>Defines the <see cref="ActionInvoked"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ActionInvokedEvent = RoutedEvent.Register<Snackbar, RoutedEventArgs>(nameof(ActionInvoked), RoutingStrategies.Bubble);

    private Avalonia.Controls.Button? _actionButton;
    private bool _knownOpen;
    private bool _changingOpen;

    /// <summary>Gets or sets whether the message is shown.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    /// <summary>Gets or sets the optional action caption.</summary>
    public string? ActionText { get => GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    /// <summary>Gets or sets the command run by the optional action.</summary>
    public System.Windows.Input.ICommand? ActionCommand { get => GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    /// <summary>Gets or sets the parameter passed to <see cref="ActionCommand"/>.</summary>
    public object? ActionCommandParameter { get => GetValue(ActionCommandParameterProperty); set => SetValue(ActionCommandParameterProperty, value); }
    /// <summary>Whether a successful action closes the snackbar.</summary>
    public bool DismissOnAction { get => GetValue(DismissOnActionProperty); set => SetValue(DismissOnActionProperty, value); }
    /// <summary>Raised after the optional action is invoked.</summary>
    public event EventHandler<RoutedEventArgs> ActionInvoked { add => AddHandler(ActionInvokedEvent, value); remove => RemoveHandler(ActionInvokedEvent, value); }
    /// <summary>Raised before opening. Set Cancel to keep the snackbar closed.</summary>
    public event EventHandler<CancelEventArgs>? Opening;
    /// <summary>Raised after opening.</summary>
    public event EventHandler? Opened;
    /// <summary>Raised before closing. Set Cancel to keep the snackbar open.</summary>
    public event EventHandler<CancelEventArgs>? Closing;
    /// <summary>Raised after closing.</summary>
    public event EventHandler? Closed;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Snackbar);

    /// <summary>Creates a closed snackbar.</summary>
    public Snackbar()
    {
        _timer = new DispatcherTimer();
        _timer.Tick += (_, _) => { StopTimer(); _remaining = TimeSpan.Zero; Close(SnackbarCloseReason.Timeout); };
        UpdatePseudoClasses();
    }

    /// <summary>Opens the snackbar, returning false when opening is canceled.</summary>
    public bool Open() { if (IsOpen) { RestartAutoHide(); return true; } SetCurrentValue(IsOpenProperty, true); return IsOpen; }

    /// <summary>Closes the snackbar, returning false when already closed or closing is canceled.</summary>
    public bool Close() => Close(SnackbarCloseReason.Programmatic);

    /// <summary>Requests closure with an explicit reason, preserving lifecycle cancellation.</summary>
    public bool Close(SnackbarCloseReason reason)
    {
        if (!IsOpen) return false;
        _pendingReason = reason;
        SetCurrentValue(IsOpenProperty, false);
        return !IsOpen;
    }

    /// <summary>Restarts the interval for a new message without reopening the snackbar.</summary>
    public void RestartAutoHide() { StopTimer(); _remaining = AutoHideDuration; _wasPaused = false; UpdateTimer(); }
    /// <summary>Explicitly pauses the timer until ResumeAutoHide is called.</summary>
    public void PauseAutoHide() { _manualPause = true; UpdateTimer(); }
    /// <summary>Resumes timing once other pointer/focus pauses have ended.</summary>
    public void ResumeAutoHide() { _manualPause = false; UpdateTimer(); }

    /// <summary>Runs the optional action. Returns false when its command cannot execute.</summary>
    public bool InvokeAction()
    {
        if (!IsOpen || !IsEffectivelyEnabled) return false;
        var command = ActionCommand;
        var parameter = ActionCommandParameter;
        if (command is not null && !command.CanExecute(parameter)) return false;
        command?.Execute(parameter);
        OnActionInvoked();
        if (DismissOnAction) Close(SnackbarCloseReason.Action);
        return true;
    }

    /// <summary>Raises the action event. Override to add reusable action behavior.</summary>
    protected virtual void OnActionInvoked() => RaiseEvent(new RoutedEventArgs(ActionInvokedEvent));
    /// <summary>Raises <see cref="Opening"/>.</summary>
    protected virtual void OnOpening(CancelEventArgs e) => Opening?.Invoke(this, e);
    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="Closing"/>.</summary>
    protected virtual void OnClosing(CancelEventArgs e) => Closing?.Invoke(this, e);
    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_actionButton is not null) _actionButton.Click -= OnActionClick;
        base.OnApplyTemplate(e);
        _actionButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_ActionButton");
        if (_actionButton is not null) _actionButton.Click += OnActionClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty || change.Property == ActionTextProperty ||
            change.Property == ActionContentProperty || change.Property == IsFullWidthProperty) UpdatePseudoClasses();
        if (change.Property == IsOpenProperty) ApplyOpenState();
        if (change.Property == AutoHideDurationProperty || (change.Property == ContentProperty && IsOpen)) RestartAutoHide();
        if (change.Property == PauseOnPointerOverProperty || change.Property == PauseOnFocusProperty ||
            change.Property == IsKeyboardFocusWithinProperty) UpdateTimer();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _attached = true; RestartAutoHide(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _attached = false; _pointerOver = false; StopTimer(); base.OnDetachedFromVisualTree(e); }
    /// <inheritdoc />
    protected override void OnPointerEntered(PointerEventArgs e) { base.OnPointerEntered(e); _pointerOver = true; UpdateTimer(); }
    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); _pointerOver = false; UpdateTimer(); }
    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (e.Key == Key.Escape && CloseOnEscape && Close(SnackbarCloseReason.EscapeKey)) e.Handled = true; }

    private void StopTimer() { _timer.Stop(); _clock.Reset(); }

    private void UpdateTimer()
    {
        if (!_attached || !IsOpen || AutoHideDuration == TimeSpan.Zero) { StopTimer(); return; }
        var paused = _manualPause || (PauseOnPointerOver && _pointerOver) || (PauseOnFocus && IsKeyboardFocusWithin);
        if (paused)
        {
            if (_clock.IsRunning) _remaining = _remaining > _clock.Elapsed ? _remaining - _clock.Elapsed : TimeSpan.Zero;
            StopTimer(); _wasPaused = true; return;
        }
        if (_wasPaused && ResumeHideDuration > TimeSpan.Zero) _remaining = ResumeHideDuration;
        _wasPaused = false;
        if (_clock.IsRunning) return;
        // A paused timer can have no time left; queue a short tick rather than close during input routing.
        _timer.Interval = _remaining > TimeSpan.Zero ? _remaining : TimeSpan.FromMilliseconds(1);
        _clock.Restart(); _timer.Start();
    }

    private void OnActionClick(object? sender, RoutedEventArgs e)
    {
        if (InvokeAction()) e.Handled = true;
    }

    private void ApplyOpenState()
    {
        if (_changingOpen || IsOpen == _knownOpen) return;
        var reason = _pendingReason;
        _pendingReason = SnackbarCloseReason.Programmatic;
        CancelEventArgs args = IsOpen ? new CancelEventArgs() : new SnackbarClosingEventArgs(reason);
        if (IsOpen) OnOpening(args); else OnClosing(args);
        if (args.Cancel)
        {
            _changingOpen = true;
            SetCurrentValue(IsOpenProperty, _knownOpen);
            _changingOpen = false;
            return;
        }

        _knownOpen = IsOpen;
        if (IsOpen) { _manualPause = false; RestartAutoHide(); OnOpened(); }
        else { StopTimer(); SetAndRaise(LastCloseReasonProperty, ref _lastCloseReason, reason); OnClosed(); }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":open", IsOpen);
        PseudoClasses.Set(":has-action", !string.IsNullOrWhiteSpace(ActionText));
        PseudoClasses.Set(":custom-action", ActionContent is not null);
        PseudoClasses.Set(":full-width", IsFullWidth);
    }
}

