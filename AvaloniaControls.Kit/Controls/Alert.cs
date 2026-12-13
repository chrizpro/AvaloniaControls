using System.ComponentModel;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How an <see cref="Alert"/> is presented.</summary>
public enum AlertPresentation
{
    /// <summary>A message in the flow of the page, tinted by its severity. The default.</summary>
    Inline,

    /// <summary>A short-lived bar floating at the bottom of the screen, like the snackbars of a phone app.</summary>
    Snackbar,
}

/// <summary>Why an alert was asked to close.</summary>
public enum AlertCloseReason
{
    /// <summary>Application code or a binding requested closure.</summary>
    Programmatic,

    /// <summary>The auto-hide interval expired.</summary>
    Timeout,

    /// <summary>The action was used and <see cref="Alert.DismissOnAction"/> closed the alert.</summary>
    Action,

    /// <summary>Escape was pressed inside the alert.</summary>
    EscapeKey,

    /// <summary>The close button was pressed.</summary>
    CloseButton,
}

/// <summary>Cancelable closure arguments carrying the reason.</summary>
public sealed class AlertClosingEventArgs(AlertCloseReason reason) : CancelEventArgs
{
    /// <summary>The reason for the request.</summary>
    public AlertCloseReason Reason { get; } = reason;
}

/// <summary>
/// A message with an optional title, action and close button. In the flow of a page it is an inline
/// alert; with <see cref="Presentation"/> set to <see cref="AlertPresentation.Snackbar"/> it is a
/// transient bar that hides itself.
/// </summary>
/// <remarks>
/// One control for both, because they are the same thing at different volumes: a message with a meaning
/// (<see cref="Severity"/>), a way to act on it and a way to dismiss it. Timing, pausing, the action and
/// the open and close lifecycle work in either presentation, so an inline alert can also hide itself.
/// For many fire-and-forget messages queued over a screen, use <see cref="ToastHost"/>.
/// </remarks>
[TemplatePart("PART_CloseButton", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_ActionButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":info", ":success", ":warning", ":error", ":closable", ":closed", ":has-title", ":no-icon", ":custom-icon", ":has-action", ":custom-action", ":snackbar", ":full-width", ":neutral", ":solid", ":outline", ":loading")]
public partial class Alert : ContentControl
{
    /// <summary>Defines the <see cref="Presentation"/> property.</summary>
    public static readonly StyledProperty<AlertPresentation> PresentationProperty =
        AvaloniaProperty.Register<Alert, AlertPresentation>(nameof(Presentation));

    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Alert, bool>(nameof(IsOpen), true, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="ShowIcon"/> property.</summary>
    public static readonly StyledProperty<bool> ShowIconProperty = AvaloniaProperty.Register<Alert, bool>(nameof(ShowIcon), true);

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<Alert, object?>(nameof(Icon), null);

    /// <summary>Defines the <see cref="IconTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty = AvaloniaProperty.Register<Alert, IDataTemplate?>(nameof(IconTemplate), null);

    /// <summary>Defines the <see cref="ActionContent"/> property.</summary>
    public static readonly StyledProperty<object?> ActionContentProperty = AvaloniaProperty.Register<Alert, object?>(nameof(ActionContent), null);

    /// <summary>Defines the <see cref="ActionContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ActionContentTemplateProperty = AvaloniaProperty.Register<Alert, IDataTemplate?>(nameof(ActionContentTemplate), null);

    /// <summary>Defines the <see cref="ActionText"/> property.</summary>
    public static readonly StyledProperty<string?> ActionTextProperty = AvaloniaProperty.Register<Alert, string?>(nameof(ActionText));

    /// <summary>Defines the <see cref="ActionCommand"/> property.</summary>
    public static readonly StyledProperty<System.Windows.Input.ICommand?> ActionCommandProperty = AvaloniaProperty.Register<Alert, System.Windows.Input.ICommand?>(nameof(ActionCommand));

    /// <summary>Defines the <see cref="ActionCommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> ActionCommandParameterProperty = AvaloniaProperty.Register<Alert, object?>(nameof(ActionCommandParameter));

    /// <summary>Defines the <see cref="DismissOnAction"/> property.</summary>
    public static readonly StyledProperty<bool> DismissOnActionProperty = AvaloniaProperty.Register<Alert, bool>(nameof(DismissOnAction), true);

    /// <summary>Defines the <see cref="CloseButtonText"/> property.</summary>
    public static readonly StyledProperty<string> CloseButtonTextProperty = AvaloniaProperty.Register<Alert, string>(nameof(CloseButtonText), "Dismiss");

    /// <summary>Defines the <see cref="Appearance"/> property.</summary>
    public static readonly StyledProperty<Appearance> AppearanceProperty = AvaloniaProperty.Register<Alert, Appearance>(nameof(Appearance), Appearance.Subtle);
    /// <summary>Defines the <see cref="IsLoading"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoadingProperty = AvaloniaProperty.Register<Alert, bool>(nameof(IsLoading));
    /// <summary>Defines the <see cref="Severity"/> property.</summary>
    public static readonly StyledProperty<AlertSeverity> SeverityProperty = AvaloniaProperty.Register<Alert, AlertSeverity>(nameof(Severity));

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<Alert, string?>(nameof(Title));

    /// <summary>Defines the <see cref="IsClosable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClosableProperty = AvaloniaProperty.Register<Alert, bool>(nameof(IsClosable));

    /// <summary>Defines the <see cref="IsFullWidth"/> property.</summary>
    public static readonly StyledProperty<bool> IsFullWidthProperty = AvaloniaProperty.Register<Alert, bool>(nameof(IsFullWidth));

    /// <summary>Defines the <see cref="AutoHideDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> AutoHideDurationProperty = AvaloniaProperty.Register<Alert, TimeSpan>(nameof(AutoHideDuration), coerce: (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);

    /// <summary>Defines the <see cref="ResumeHideDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> ResumeHideDurationProperty = AvaloniaProperty.Register<Alert, TimeSpan>(nameof(ResumeHideDuration), coerce: (_, value) => value < TimeSpan.Zero ? TimeSpan.Zero : value);

    /// <summary>Defines the <see cref="PauseOnPointerOver"/> property.</summary>
    public static readonly StyledProperty<bool> PauseOnPointerOverProperty = AvaloniaProperty.Register<Alert, bool>(nameof(PauseOnPointerOver), true);

    /// <summary>Defines the <see cref="PauseOnFocus"/> property.</summary>
    public static readonly StyledProperty<bool> PauseOnFocusProperty = AvaloniaProperty.Register<Alert, bool>(nameof(PauseOnFocus), true);

    /// <summary>Defines the <see cref="PauseWhenWindowInactive"/> property.</summary>
    public static readonly StyledProperty<bool> PauseWhenWindowInactiveProperty = AvaloniaProperty.Register<Alert, bool>(nameof(PauseWhenWindowInactive), true);

    /// <summary>Defines the <see cref="CloseOnEscape"/> property.</summary>
    public static readonly StyledProperty<bool> CloseOnEscapeProperty = AvaloniaProperty.Register<Alert, bool>(nameof(CloseOnEscape), true);

    /// <summary>Defines the <see cref="LastCloseReason"/> property.</summary>
    public static readonly DirectProperty<Alert, AlertCloseReason> LastCloseReasonProperty =
        AvaloniaProperty.RegisterDirect<Alert, AlertCloseReason>(nameof(LastCloseReason), owner => owner.LastCloseReason);

    /// <summary>Defines the <see cref="ActionInvoked"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ActionInvokedEvent =
        RoutedEvent.Register<Alert, RoutedEventArgs>(nameof(ActionInvoked), RoutingStrategies.Bubble);

    private readonly DispatcherTimer _timer = new();
    private readonly Stopwatch _clock = new();
    private Avalonia.Controls.Button? _closeButton;
    private Avalonia.Controls.Button? _actionButton;
    private Window? _ownerWindow;
    private AlertCloseReason _lastCloseReason;
    private AlertCloseReason _pendingReason;
    private TimeSpan _remaining;
    private bool _knownOpen = true;
    private bool _changingOpen;
    private bool _manualPause;
    private bool _pointerOver;
    private bool _wasPaused;
    private bool _attached;

    /// <summary>Creates an open, informational, inline alert.</summary>
    public Alert()
    {
        _timer.Tick += (_, _) => { StopTimer(); _remaining = TimeSpan.Zero; Close(AlertCloseReason.Timeout); };
        UpdatePseudoClasses();
    }

    /// <summary>Inline in the page, or a floating snackbar bar. Inline by default.</summary>
    public AlertPresentation Presentation { get => GetValue(PresentationProperty); set => SetValue(PresentationProperty, value); }

    /// <summary>
    /// Whether the message is shown. True by default, so an inline alert is visible as soon as it exists.
    /// Start a snackbar with <c>IsOpen="False"</c> and call <see cref="Open"/> when there is something to say.
    /// Binds two-way.
    /// </summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }

    /// <summary>Whether severity or custom icons are shown.</summary>
    public bool ShowIcon { get => GetValue(ShowIconProperty); set => SetValue(ShowIconProperty, value); }

    /// <summary>Custom icon replacing the severity glyph.</summary>
    public object? Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }

    /// <summary>Template for custom icon content.</summary>
    public IDataTemplate? IconTemplate { get => GetValue(IconTemplateProperty); set => SetValue(IconTemplateProperty, value); }

    /// <summary>Optional replacement for the built-in action button, such as a different control. It owns its own interactions; call <see cref="InvokeAction"/> to use the standard policy.</summary>
    public object? ActionContent { get => GetValue(ActionContentProperty); set => SetValue(ActionContentProperty, value); }

    /// <summary>Template for action content.</summary>
    public IDataTemplate? ActionContentTemplate { get => GetValue(ActionContentTemplateProperty); set => SetValue(ActionContentTemplateProperty, value); }

    /// <summary>Caption of the built-in action button, such as "Undo". Empty hides it.</summary>
    public string? ActionText { get => GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }

    /// <summary>The command run by the built-in action.</summary>
    public System.Windows.Input.ICommand? ActionCommand { get => GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }

    /// <summary>The parameter passed to <see cref="ActionCommand"/>.</summary>
    public object? ActionCommandParameter { get => GetValue(ActionCommandParameterProperty); set => SetValue(ActionCommandParameterProperty, value); }

    /// <summary>Whether using the action closes the alert. Turn it off when the result arrives later.</summary>
    public bool DismissOnAction { get => GetValue(DismissOnActionProperty); set => SetValue(DismissOnActionProperty, value); }

    /// <summary>Accessible label for the close button.</summary>
    public string CloseButtonText { get => GetValue(CloseButtonTextProperty); set => SetValue(CloseButtonTextProperty, value); }

    /// <summary>Semantic message meaning. Defaults to <see cref="AlertSeverity.Info"/>.</summary>
    public AlertSeverity Severity { get => GetValue(SeverityProperty); set => SetValue(SeverityProperty, value); }

    /// <summary>
    /// How strongly the severity color is used: <see cref="Appearance.Subtle"/>, the default, tints the surface;
    /// <see cref="Appearance.Solid"/> fills it with the severity color, for a banner that must be seen;
    /// and <see cref="Appearance.Outline"/> draws only the border and the text.
    /// </summary>
    public Appearance Appearance { get => GetValue(AppearanceProperty); set => SetValue(AppearanceProperty, value); }

    /// <summary>Shows a spinner in place of the icon, for a message about work that is still going on.</summary>
    public bool IsLoading { get => GetValue(IsLoadingProperty); set => SetValue(IsLoadingProperty, value); }

    /// <summary>Optional heading displayed before the content.</summary>
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }

    /// <summary>Whether the template exposes a close button.</summary>
    public bool IsClosable { get => GetValue(IsClosableProperty); set => SetValue(IsClosableProperty, value); }

    /// <summary>Stretches across the available width, up to the inherited MaxWidth. Mostly for snackbars.</summary>
    public bool IsFullWidth { get => GetValue(IsFullWidthProperty); set => SetValue(IsFullWidthProperty, value); }

    /// <summary>Delay before the alert closes itself. Zero, the default, leaves it open until closed.</summary>
    public TimeSpan AutoHideDuration { get => GetValue(AutoHideDurationProperty); set => SetValue(AutoHideDurationProperty, value); }

    /// <summary>Delay after resuming from a pause. Zero uses the time that was left when it paused.</summary>
    public TimeSpan ResumeHideDuration { get => GetValue(ResumeHideDurationProperty); set => SetValue(ResumeHideDurationProperty, value); }

    /// <summary>Pauses auto-hide while the pointer is over the alert.</summary>
    public bool PauseOnPointerOver { get => GetValue(PauseOnPointerOverProperty); set => SetValue(PauseOnPointerOverProperty, value); }

    /// <summary>Pauses auto-hide while keyboard focus is inside the alert.</summary>
    public bool PauseOnFocus { get => GetValue(PauseOnFocusProperty); set => SetValue(PauseOnFocusProperty, value); }

    /// <summary>Pauses auto-hide while the window is in the background, so a message is not missed.</summary>
    public bool PauseWhenWindowInactive { get => GetValue(PauseWhenWindowInactiveProperty); set => SetValue(PauseWhenWindowInactiveProperty, value); }

    /// <summary>Allows Escape inside the alert to close it.</summary>
    public bool CloseOnEscape { get => GetValue(CloseOnEscapeProperty); set => SetValue(CloseOnEscapeProperty, value); }

    /// <summary>The reason of the most recently committed close, available in <see cref="Closed"/>.</summary>
    public AlertCloseReason LastCloseReason => _lastCloseReason;

    /// <summary>Raised after the action is used.</summary>
    public event EventHandler<RoutedEventArgs> ActionInvoked { add => AddHandler(ActionInvokedEvent, value); remove => RemoveHandler(ActionInvokedEvent, value); }

    /// <summary>Raised before opening. Set Cancel to keep the alert closed.</summary>
    public event EventHandler<CancelEventArgs>? Opening;

    /// <summary>Raised after opening.</summary>
    public event EventHandler? Opened;

    /// <summary>Raised before closing. Set Cancel to keep the alert open; the arguments are <see cref="AlertClosingEventArgs"/>.</summary>
    public event EventHandler<CancelEventArgs>? Closing;

    /// <summary>Raised after closing.</summary>
    public event EventHandler? Closed;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Alert);

    /// <summary>Opens the alert, returning false when opening is canceled. Opening an open alert restarts its timer.</summary>
    public bool Open()
    {
        if (IsOpen) { RestartAutoHide(); return true; }
        SetCurrentValue(IsOpenProperty, true);
        return IsOpen;
    }

    /// <summary>Closes the alert, returning false when already closed or closing is canceled.</summary>
    public bool Close() => Close(AlertCloseReason.Programmatic);

    /// <summary>Requests closure with an explicit reason, preserving lifecycle cancellation.</summary>
    public bool Close(AlertCloseReason reason)
    {
        if (!IsOpen) return false;
        _pendingReason = reason;
        SetCurrentValue(IsOpenProperty, false);
        return !IsOpen;
    }

    /// <summary>Restarts the interval, as for a new message, without reopening the alert.</summary>
    public void RestartAutoHide() { StopTimer(); _remaining = AutoHideDuration; _wasPaused = false; UpdateTimer(); }

    /// <summary>Pauses the timer until <see cref="ResumeAutoHide"/>, independently of hover and focus.</summary>
    public void PauseAutoHide() { _manualPause = true; UpdateTimer(); }

    /// <summary>Resumes timing once other pauses have ended.</summary>
    public void ResumeAutoHide() { _manualPause = false; UpdateTimer(); }

    /// <summary>Runs the action. Returns false when the alert is closed or its command cannot execute.</summary>
    public bool InvokeAction()
    {
        if (!IsOpen || !IsEffectivelyEnabled) return false;
        var command = ActionCommand;
        var parameter = ActionCommandParameter;
        if (command is not null && !command.CanExecute(parameter)) return false;
        command?.Execute(parameter);
        OnActionInvoked();
        if (DismissOnAction) Close(AlertCloseReason.Action);
        return true;
    }

    /// <summary>Raises <see cref="ActionInvoked"/>. Override to add reusable action behavior.</summary>
    protected virtual void OnActionInvoked() => RaiseEvent(new RoutedEventArgs(ActionInvokedEvent));

    /// <summary>Raises <see cref="Opening"/>.</summary>
    protected virtual void OnOpening(CancelEventArgs e) => Opening?.Invoke(this, e);

    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);

    /// <summary>Raises <see cref="Closing"/>. Override to apply a reusable closing policy.</summary>
    protected virtual void OnClosing(CancelEventArgs e) => Closing?.Invoke(this, e);

    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_closeButton is not null) _closeButton.Click -= OnCloseClick;
        if (_actionButton is not null) _actionButton.Click -= OnActionClick;

        base.OnApplyTemplate(e);
        _closeButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_CloseButton");
        _actionButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_ActionButton");

        if (_closeButton is not null) _closeButton.Click += OnCloseClick;
        if (_actionButton is not null) _actionButton.Click += OnActionClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SeverityProperty || change.Property == TitleProperty || change.Property == IsClosableProperty || change.Property == IsOpenProperty ||
            change.Property == ShowIconProperty || change.Property == IconProperty || change.Property == ActionContentProperty || change.Property == ActionTextProperty ||
            change.Property == PresentationProperty || change.Property == IsFullWidthProperty ||
            change.Property == AppearanceProperty || change.Property == IsLoadingProperty)
        {
            UpdatePseudoClasses();
        }

        if (change.Property == IsOpenProperty) ApplyOpenState();
        if (change.Property == AutoHideDurationProperty || (change.Property == ContentProperty && IsOpen)) RestartAutoHide();
        if (change.Property == PauseWhenWindowInactiveProperty || change.Property == PauseOnPointerOverProperty || change.Property == PauseOnFocusProperty ||
            change.Property == IsKeyboardFocusWithinProperty) UpdateTimer();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true;
        _ownerWindow = TopLevel.GetTopLevel(this) as Window;
        if (_ownerWindow is not null) _ownerWindow.PropertyChanged += OnWindowActivityChanged;
        RestartAutoHide();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _attached = false;
        if (_ownerWindow is not null) _ownerWindow.PropertyChanged -= OnWindowActivityChanged;
        _ownerWindow = null;
        _pointerOver = false;
        StopTimer();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerEventArgs e) { base.OnPointerEntered(e); _pointerOver = true; UpdateTimer(); }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); _pointerOver = false; UpdateTimer(); }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape && CloseOnEscape && IsOpen && (IsClosable || Presentation == AlertPresentation.Snackbar || AutoHideDuration > TimeSpan.Zero) && Close(AlertCloseReason.EscapeKey)) e.Handled = true;
    }

    private void OnWindowActivityChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == Window.IsActiveProperty) UpdateTimer();
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        if (Close(AlertCloseReason.CloseButton)) e.Handled = true;
    }

    private void OnActionClick(object? sender, RoutedEventArgs e)
    {
        if (InvokeAction()) e.Handled = true;
    }

    private void StopTimer() { _timer.Stop(); _clock.Reset(); }

    private void UpdateTimer()
    {
        if (!_attached || !IsOpen || AutoHideDuration == TimeSpan.Zero) { StopTimer(); return; }

        var paused = (PauseWhenWindowInactive && _ownerWindow is { IsActive: false }) || _manualPause ||
                     (PauseOnPointerOver && _pointerOver) || (PauseOnFocus && IsKeyboardFocusWithin);
        if (paused)
        {
            if (_clock.IsRunning) _remaining = _remaining > _clock.Elapsed ? _remaining - _clock.Elapsed : TimeSpan.Zero;
            StopTimer();
            _wasPaused = true;
            return;
        }

        if (_wasPaused && ResumeHideDuration > TimeSpan.Zero) _remaining = ResumeHideDuration;
        _wasPaused = false;
        if (_clock.IsRunning) return;

        // A paused timer can have no time left; queue a short tick rather than close during input routing.
        _timer.Interval = _remaining > TimeSpan.Zero ? _remaining : TimeSpan.FromMilliseconds(1);
        _clock.Restart();
        _timer.Start();
    }

    private void ApplyOpenState()
    {
        if (_changingOpen || IsOpen == _knownOpen) return;

        var reason = _pendingReason;
        _pendingReason = AlertCloseReason.Programmatic;
        CancelEventArgs args = IsOpen ? new CancelEventArgs() : new AlertClosingEventArgs(reason);
        if (IsOpen) OnOpening(args); else OnClosing(args);

        if (args.Cancel)
        {
            _changingOpen = true;
            SetCurrentValue(IsOpenProperty, _knownOpen);
            _changingOpen = false;
            return;
        }

        _knownOpen = IsOpen;
        if (IsOpen)
        {
            _manualPause = false;
            RestartAutoHide();
            OnOpened();
        }
        else
        {
            StopTimer();
            SetAndRaise(LastCloseReasonProperty, ref _lastCloseReason, reason);
            OnClosed();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":info", Severity == AlertSeverity.Info);
        PseudoClasses.Set(":success", Severity == AlertSeverity.Success);
        PseudoClasses.Set(":warning", Severity == AlertSeverity.Warning);
        PseudoClasses.Set(":error", Severity == AlertSeverity.Error);
        PseudoClasses.Set(":neutral", Severity == AlertSeverity.Neutral);
        PseudoClasses.Set(":solid", Appearance == Appearance.Solid);
        PseudoClasses.Set(":outline", Appearance == Appearance.Outline);
        PseudoClasses.Set(":loading", IsLoading);
        PseudoClasses.Set(":closable", IsClosable);
        PseudoClasses.Set(":closed", !IsOpen);
        PseudoClasses.Set(":has-title", !string.IsNullOrWhiteSpace(Title));
        PseudoClasses.Set(":no-icon", !ShowIcon);
        PseudoClasses.Set(":custom-icon", Icon is not null);
        PseudoClasses.Set(":has-action", !string.IsNullOrWhiteSpace(ActionText));
        PseudoClasses.Set(":custom-action", ActionContent is not null);
        PseudoClasses.Set(":snackbar", Presentation == AlertPresentation.Snackbar);
        PseudoClasses.Set(":full-width", IsFullWidth);
    }
}
