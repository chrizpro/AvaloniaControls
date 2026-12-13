using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using AvaloniaControls.Kit.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How tall a <see cref="Sheet"/> rests when it is open.</summary>
public enum SheetDetent
{
    /// <summary>As tall as its content, up to most of the screen. The default.</summary>
    Content,

    /// <summary>Half the available height.</summary>
    Half,

    /// <summary>Most of the available height, leaving the page visible behind the top edge.</summary>
    Large,
}

/// <summary>Why a <see cref="Sheet"/> was asked to close.</summary>
public enum SheetCloseReason
{
    /// <summary>Application code requested the close.</summary>
    Programmatic,
    /// <summary>The outside scrim was pressed.</summary>
    ScrimPressed,
    /// <summary>Escape was pressed.</summary>
    EscapeKey,
    /// <summary>The handle was dragged beyond the dismissal threshold.</summary>
    Dragged,
}

/// <summary>Cancelable arguments for sheet closing.</summary>
public sealed class SheetClosingEventArgs(SheetCloseReason reason) : CancelEventArgs
{
    /// <summary>Why closing was requested.</summary>
    public SheetCloseReason Reason { get; } = reason;
}

/// <summary>Arguments raised after a sheet closes.</summary>
public sealed class SheetClosedEventArgs(SheetCloseReason reason) : EventArgs
{
    /// <summary>Why the sheet closed.</summary>
    public SheetCloseReason Reason { get; } = reason;
}

/// <summary>
/// A panel that rises from the bottom edge over a scrim, dismissed by dragging it down, tapping
/// outside it, or pressing Escape.
/// </summary>
/// <remarks>
/// <para>
/// <b>Where to put one.</b> A sheet fills its own parent, so it belongs as the last child of a
/// <c>Panel</c> or <c>Grid</c> wrapping the page — not nested inside the content it covers. It does
/// not move itself into the window's overlay layer: doing that would mean pulling the control out
/// of the tree you declared it in, which severs the <c>DataContext</c> it inherits and the bindings
/// that depend on it.
/// </para>
/// <code>
/// &lt;Panel&gt;
///     &lt;local:PageContent /&gt;
///     &lt;kit:Sheet IsOpen="{Binding IsFilterOpen}" Title="Filters"&gt;...&lt;/kit:Sheet&gt;
/// &lt;/Panel&gt;
/// </code>
/// <para>
/// <b>Dragging.</b> Only the handle at the top drags the sheet; the content below it scrolls
/// independently. That split is deliberate — deciding, mid-gesture, whether a downward drag over a
/// scrollable list means "scroll the list" or "close the sheet" needs a gesture layer that can
/// arbitrate between the two, and this control does not pretend to have one.
/// </para>
/// </remarks>
[TemplatePart("PART_Scrim", typeof(Border))]
[TemplatePart("PART_Panel", typeof(Border))]
[TemplatePart("PART_Handle", typeof(Control))]
[PseudoClasses(":open", ":dragging", ":has-title", ":detent-content", ":detent-half", ":detent-large")]
public partial class Sheet : ContentControl
{
    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Sheet, bool>(
            nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<Sheet, string?>(nameof(Title));

    /// <summary>Defines the <see cref="Detent"/> property.</summary>
    public static readonly StyledProperty<SheetDetent> DetentProperty =
        AvaloniaProperty.Register<Sheet, SheetDetent>(nameof(Detent));

    /// <summary>Defines the <see cref="ShowHandle"/> property.</summary>
    public static readonly StyledProperty<bool> ShowHandleProperty =
        AvaloniaProperty.Register<Sheet, bool>(nameof(ShowHandle), true);

    /// <summary>Defines the <see cref="IsDismissable"/> property.</summary>
    public static readonly StyledProperty<bool> IsDismissableProperty =
        AvaloniaProperty.Register<Sheet, bool>(nameof(IsDismissable), true);

    /// <summary>How far down the sheet must be dragged, as a fraction of its own height, to close.</summary>
    private const double DismissFraction = 0.35;

    /// <summary>A downward fling closes the sheet however short the drag was.</summary>
    private const double DismissVelocity = 600;

    /// <summary>Matches the transition in the control theme.</summary>
    private static readonly TimeSpan SettleDuration = TimeSpan.FromMilliseconds(240);

    private Border? _panel;
    private PanTracker? _pan;
    private DispatcherTimer? _closeTimer;
    private double _restingOffset;

    /// <summary>
    /// Whether <see cref="Opened"/> has been raised for the current open. The sheet starts hidden,
    /// so its template is not applied until it is first shown — which means opening runs the state
    /// twice, once from the property change and once from <c>OnApplyTemplate</c>.
    /// </summary>
    private bool _reportedOpen;
    private bool _knownOpen;
    private bool _changingOpen;
    private SheetCloseReason _pendingCloseReason;
    private SheetCloseReason _activeCloseReason;

    /// <summary>Whether the sheet is up. Binds two-way, so dragging it away writes false back.</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Caption above the content. A sheet covers what explained it, so it should say what it is.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>How tall the sheet rests. Defaults to <see cref="SheetDetent.Content"/>.</summary>
    public SheetDetent Detent
    {
        get => GetValue(DetentProperty);
        set => SetValue(DetentProperty, value);
    }

    /// <summary>The grab handle at the top. It is the drag affordance, so hide it only with reason.</summary>
    public bool ShowHandle
    {
        get => GetValue(ShowHandleProperty);
        set => SetValue(ShowHandleProperty, value);
    }

    /// <summary>
    /// Whether the scrim, a downward drag and Escape all close the sheet. Turn it off for a sheet
    /// the person must answer rather than leave, and give them a button that closes it.
    /// </summary>
    public bool IsDismissable
    {
        get => GetValue(IsDismissableProperty);
        set => SetValue(IsDismissableProperty, value);
    }

    /// <summary>Raised once the sheet has finished closing.</summary>
    public event EventHandler? Closed;

    /// <summary>Raised once the sheet is up.</summary>
    public event EventHandler? Opened;
    /// <summary>Raised before opening. Set Cancel to keep the sheet closed.</summary>
    public event EventHandler<CancelEventArgs>? Opening;
    /// <summary>Raised before closing. Set Cancel to keep the sheet open.</summary>
    public event EventHandler<SheetClosingEventArgs>? Closing;
    /// <summary>Raised after closing with the dismissal reason.</summary>
    public event EventHandler<SheetClosedEventArgs>? ClosedDetailed;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Sheet);

    /// <summary>Creates a <see cref="Sheet"/>.</summary>
    public Sheet()
    {
        Focusable = true;
        UpdatePseudoClasses();
    }

    /// <summary>Opens the sheet. Returns false when opening is canceled.</summary>
    public bool Open() { if (IsOpen) return true; SetCurrentValue(IsOpenProperty, true); return IsOpen; }

    /// <summary>Closes the sheet, whatever <see cref="IsDismissable"/> says.</summary>
    public bool Close(SheetCloseReason reason = SheetCloseReason.Programmatic)
    {
        if (!IsOpen) return false;
        _pendingCloseReason = reason;
        SetCurrentValue(IsOpenProperty, false);
        return !IsOpen;
    }

    /// <summary>Raises <see cref="Opening"/>.</summary>
    protected virtual void OnOpening(CancelEventArgs e) => Opening?.Invoke(this, e);
    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="Closing"/>.</summary>
    protected virtual void OnClosing(SheetClosingEventArgs e) => Closing?.Invoke(this, e);
    /// <summary>Raises both close completion events.</summary>
    protected virtual void OnClosed(SheetClosedEventArgs e)
    {
        ClosedDetailed?.Invoke(this, e);
        Closed?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _focusSurface = e.NameScope.Find<Control>("PART_Panel");

        _panel = e.NameScope.Find<Border>("PART_Panel");

        // Captured before a drag ever clears them, so the settle animation can put them back.
        _panelTransitions = _panel?.Transitions;

        if (e.NameScope.Find<Border>("PART_Scrim") is { } scrim)
        {
            scrim.PointerPressed += (_, args) =>
            {
                if (IsDismissable)
                {
                    Close(SheetCloseReason.ScrimPressed);
                }

                args.Handled = true;
            };
        }

        _pan?.Detach();

        if (e.NameScope.Find<Control>("PART_Handle") is { } handle)
        {
            _pan = new PanTracker(handle, vertical: true, OnPanStarted, OnPanMoved, OnPanEnded);
        }

        ApplyOpenState(IsOpen, animate: false);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && IsOpen && IsDismissable)
        {
            Close(SheetCloseReason.EscapeKey);
            e.Handled = true;
            return;
        }

        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsOpenProperty)
        {
            if (!ApproveOpenState()) return;
            ApplyOpenState(IsOpen, animate: true);
        }

        if (change.Property == TitleProperty || change.Property == DetentProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void ApplyOpenState(bool open, bool animate)
    {
        _closeTimer?.Stop();
        _closeTimer = null;

        if (open)
        {
            IsVisible = true;
            BeginModalFocus();
            _restingOffset = 0;
            SetPanelOffset(0, animate: false);

            // The rise has to start from the closed position, so the pseudo-class is set on the next
            // layout pass. Setting it in the same frame the sheet becomes visible gives the
            // transition no previous value to animate from and it snaps into place.
            Dispatcher.UIThread.Post(
                () =>
                {
                    if (!IsOpen)
                    {
                        return;
                    }

                    PseudoClasses.Set(":open", true);
                    // ModalFocus chooses the configured target after layout.

                    if (!_reportedOpen)
                    {
                        _reportedOpen = true;
                        OnOpened();
                    }
                },
                DispatcherPriority.Loaded);

            return;
        }

        EndModalFocus();
        PseudoClasses.Set(":open", false);
        PseudoClasses.Set(":dragging", false);
        SetPanelOffset(0, animate: false);

        var wasOpen = _reportedOpen;
        _reportedOpen = false;

        if (!animate || !wasOpen)
        {
            IsVisible = false;
            return;
        }

        // Let the slide out run before the sheet stops being hit-testable. Hiding it immediately
        // would make it vanish, which reads as a glitch rather than a dismissal.
        _closeTimer = new DispatcherTimer { Interval = SettleDuration };
        _closeTimer.Tick += (_, _) =>
        {
            _closeTimer?.Stop();
            _closeTimer = null;

            IsVisible = false;
            OnClosed(new SheetClosedEventArgs(_activeCloseReason));
        };

        _closeTimer.Start();
    }

    private void OnPanStarted()
    {
        if (!IsDismissable)
        {
            return;
        }

        PseudoClasses.Set(":dragging", true);
    }

    private void OnPanMoved(double distance)
    {
        if (!IsDismissable || _panel is null)
        {
            return;
        }

        // Upward drags are resisted rather than followed: there is nowhere above the resting
        // position for the sheet to go, and letting it leave a gap under the bottom edge would look
        // broken. Downward movement is one-to-one, so the sheet stays under the finger.
        var offset = distance >= 0 ? distance : distance / 4;

        _restingOffset = offset;
        SetPanelOffset(offset, animate: false);
    }

    private void OnPanEnded(PanEnd pan)
    {
        if (!IsDismissable || _panel is null)
        {
            return;
        }

        PseudoClasses.Set(":dragging", false);

        var height = _panel.Bounds.Height;
        var draggedFarEnough = height > 0 && _restingOffset > height * DismissFraction;
        var flungDown = pan.Velocity > DismissVelocity;

        if (draggedFarEnough || flungDown)
        {
            Close(SheetCloseReason.Dragged);
            return;
        }

        _restingOffset = 0;
        SetPanelOffset(0, animate: true);
    }

    /// <summary>
    /// Moves the panel down by <paramref name="offset"/> from its resting position.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A render transform, where the open and close animation uses a margin. The two have to differ.
    /// Opening happens while the panel is off screen, and a transform there would leave a list
    /// inside it computing an empty viewport and realizing one row — the bug this library already
    /// hit once. Dragging happens while it is on screen and already realized, so a transform is
    /// safe, and it is the only option left: a margin written from code becomes a local value and
    /// would permanently outrank the style that animates the sheet open.
    /// </para>
    /// <para>
    /// Transitions come off during the drag, because an animation chasing a finger is worse than
    /// none, and go back on for the settle.
    /// </para>
    /// </remarks>
    private void SetPanelOffset(double offset, bool animate)
    {
        if (_panel is null)
        {
            return;
        }

        _panel.Transitions = animate ? _panelTransitions : null;
        _panel.RenderTransform = TransformOperations.Parse(
            "translateY(" + offset.ToString("0.##", CultureInfo.InvariantCulture) + "px)");
    }

    private Transitions? _panelTransitions;

    private bool ApproveOpenState()
    {
        if (_changingOpen || IsOpen == _knownOpen) return true;
        if (IsOpen)
        {
            var opening = new CancelEventArgs();
            OnOpening(opening);
            if (opening.Cancel) { RestoreOpenState(false); return false; }
        }
        else
        {
            var closing = new SheetClosingEventArgs(_pendingCloseReason);
            _pendingCloseReason = SheetCloseReason.Programmatic;
            OnClosing(closing);
            if (closing.Cancel) { RestoreOpenState(true); return false; }
            _activeCloseReason = closing.Reason;
        }

        _knownOpen = IsOpen;
        return true;
    }

    private void RestoreOpenState(bool value)
    {
        _changingOpen = true;
        SetCurrentValue(IsOpenProperty, value);
        _changingOpen = false;
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":has-title", !string.IsNullOrEmpty(Title));
        PseudoClasses.Set(":detent-content", Detent == SheetDetent.Content);
        PseudoClasses.Set(":detent-half", Detent == SheetDetent.Half);
        PseudoClasses.Set(":detent-large", Detent == SheetDetent.Large);
    }
}
