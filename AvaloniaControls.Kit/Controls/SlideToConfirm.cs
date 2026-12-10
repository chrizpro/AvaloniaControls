using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A pill-shaped track with a circle you drag from the left to the right, and hold at the far end,
/// before the action happens.
/// </summary>
/// <remarks>
/// For actions that are hard to undo and easy to trigger by accident on a touch screen: sending a
/// payment, ending a shift, unlocking a door. A tap does nothing, a half-finished drag springs back,
/// and the event fires only after the circle has been held at the end for <see cref="HoldDuration"/>.
/// Keyboard and screen-reader users get the same confirmation from Enter or Space, since dragging is
/// not available to everyone.
/// </remarks>
[TemplatePart("PART_Track", typeof(Border))]
[TemplatePart("PART_Fill", typeof(Border))]
[TemplatePart("PART_Thumb", typeof(Border))]
[TemplatePart("PART_Label", typeof(Avalonia.Controls.Presenters.ContentPresenter))]
[PseudoClasses(":dragging", ":holding", ":confirmed", ":small", ":medium", ":large", ":readonly")]
public class SlideToConfirm : ContentControl
{
    /// <summary>Defines the <see cref="ConfirmedContent"/> property.</summary>
    public static readonly StyledProperty<object?> ConfirmedContentProperty =
        AvaloniaProperty.Register<SlideToConfirm, object?>(nameof(ConfirmedContent));

    /// <summary>Defines the <see cref="HoldDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> HoldDurationProperty =
        AvaloniaProperty.Register<SlideToConfirm, TimeSpan>(nameof(HoldDuration), TimeSpan.FromMilliseconds(600), validate: value => value >= TimeSpan.Zero);

    /// <summary>Defines the <see cref="IsConfirmed"/> property.</summary>
    public static readonly StyledProperty<bool> IsConfirmedProperty =
        AvaloniaProperty.Register<SlideToConfirm, bool>(nameof(IsConfirmed), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="AutoReset"/> property.</summary>
    public static readonly StyledProperty<bool> AutoResetProperty =
        AvaloniaProperty.Register<SlideToConfirm, bool>(nameof(AutoReset));

    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<SlideToConfirm, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<SlideToConfirm, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<SlideToConfirm, ICommand?>(nameof(Command));

    /// <summary>Defines the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<SlideToConfirm, object?>(nameof(CommandParameter));

    /// <summary>Defines the <see cref="Progress"/> property.</summary>
    public static readonly DirectProperty<SlideToConfirm, double> ProgressProperty =
        AvaloniaProperty.RegisterDirect<SlideToConfirm, double>(nameof(Progress), o => o.Progress);

    private const double AtEnd = 0.995;

    private readonly DispatcherTimer _holdTimer = new();
    private readonly DispatcherTimer _settleTimer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private Border? _track;
    private Border? _fill;
    private Border? _thumb;
    private Avalonia.Controls.Presenters.ContentPresenter? _label;
    private double _progress;
    private bool _dragging;
    private double _grabOffset;
    private double _settleFrom;
    private double _settleTo;
    private DateTime _settleStarted;

    /// <summary>Creates a slide-to-confirm control.</summary>
    public SlideToConfirm()
    {
        Focusable = true;
        _holdTimer.Tick += (_, _) => { _holdTimer.Stop(); PseudoClasses.Set(":holding", false); if (_dragging && _progress >= AtEnd) Confirm(); };
        _settleTimer.Tick += OnSettleTick;
        UpdateState();
    }

    /// <summary>What the track says once confirmed. Leave it unset to keep showing <c>Content</c>.</summary>
    public object? ConfirmedContent { get => GetValue(ConfirmedContentProperty); set => SetValue(ConfirmedContentProperty, value); }

    /// <summary>
    /// How long the circle must be held at the far end before the action fires. Zero fires the moment
    /// it arrives. The hold is what stops a quick flick, or a brush with the edge, from confirming.
    /// </summary>
    public TimeSpan HoldDuration { get => GetValue(HoldDurationProperty); set => SetValue(HoldDurationProperty, value); }

    /// <summary>True once confirmed, with the circle resting at the end. Binds two-way; set it to false, or call <see cref="Reset"/>, to slide it back.</summary>
    public bool IsConfirmed { get => GetValue(IsConfirmedProperty); set => SetValue(IsConfirmedProperty, value); }

    /// <summary>
    /// Slides back to the start shortly after confirming, ready to be used again. Leave it off for a
    /// one-time action, where staying confirmed tells people it is done.
    /// </summary>
    public bool AutoReset { get => GetValue(AutoResetProperty); set => SetValue(AutoResetProperty, value); }

    /// <summary>Prevents dragging and keyboard confirmation while still showing the state.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>Height of the track and size of the circle.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <summary>Executed when the action is confirmed.</summary>
    public ICommand? Command { get => GetValue(CommandProperty); set => SetValue(CommandProperty, value); }

    /// <summary>Passed to <see cref="Command"/>.</summary>
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }

    /// <summary>How far the circle is along the track, from 0 at the start to 1 at the end.</summary>
    public double Progress
    {
        get => _progress;
        private set
        {
            var clamped = Math.Clamp(value, 0, 1);
            if (SetAndRaise(ProgressProperty, ref _progress, clamped)) UpdateVisuals();
        }
    }

    /// <summary>Raised once, after the circle has been held at the end for <see cref="HoldDuration"/>, or confirmed from the keyboard.</summary>
    public event EventHandler? Confirmed;

    /// <summary>Raised when a confirmed control slides back to the start.</summary>
    public event EventHandler? ResetCompleted;

    /// <summary>Confirms as if the circle had been dragged to the end and held. Returns false if already confirmed, read-only or disabled.</summary>
    public bool Confirm()
    {
        if (IsConfirmed || IsReadOnly || !IsEffectivelyEnabled) return false;
        _holdTimer.Stop();
        _dragging = false;
        PseudoClasses.Set(":dragging", false);
        PseudoClasses.Set(":holding", false);
        SetCurrentValue(IsConfirmedProperty, true);
        SettleTo(1);
        OnConfirmed();
        Command?.Execute(CommandParameter);
        if (AutoReset)
        {
            DispatcherTimer.RunOnce(() => Reset(), TimeSpan.FromMilliseconds(900));
        }

        return true;
    }

    /// <summary>Slides the circle back to the start and clears <see cref="IsConfirmed"/>.</summary>
    public bool Reset()
    {
        if (!IsConfirmed && _progress == 0) return false;
        _holdTimer.Stop();
        _dragging = false;
        SetCurrentValue(IsConfirmedProperty, false);
        SettleTo(0);
        return true;
    }

    /// <summary>Raises <see cref="Confirmed"/>.</summary>
    protected virtual void OnConfirmed() => Confirmed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SlideToConfirm);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_thumb is not null)
        {
            _thumb.PointerPressed -= OnThumbPressed;
            _thumb.PointerMoved -= OnThumbMoved;
            _thumb.PointerReleased -= OnThumbReleased;
            _thumb.PointerCaptureLost -= OnThumbCaptureLost;
        }

        if (_track is not null) _track.SizeChanged -= OnLayoutChanged;

        base.OnApplyTemplate(e);
        _track = e.NameScope.Find<Border>("PART_Track");
        _fill = e.NameScope.Find<Border>("PART_Fill");
        _thumb = e.NameScope.Find<Border>("PART_Thumb");
        _label = e.NameScope.Find<Avalonia.Controls.Presenters.ContentPresenter>("PART_Label");

        if (_thumb is not null)
        {
            _thumb.PointerPressed += OnThumbPressed;
            _thumb.PointerMoved += OnThumbMoved;
            _thumb.PointerReleased += OnThumbReleased;
            _thumb.PointerCaptureLost += OnThumbCaptureLost;
        }

        if (_track is not null) _track.SizeChanged += OnLayoutChanged;
        UpdateState();
        UpdateVisuals();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || IsReadOnly || !IsEffectivelyEnabled) return;

        if (e.Key is Key.Enter or Key.Space)
        {
            Confirm();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && IsConfirmed)
        {
            Reset();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsConfirmedProperty)
        {
            // A binding that sets IsConfirmed moves the circle too.
            if (!_dragging && !_settleTimer.IsEnabled) SettleTo(IsConfirmed ? 1 : 0);
            UpdateState();
            UpdateVisuals();
        }
        else if (change.Property == SizeProperty || change.Property == IsReadOnlyProperty || change.Property == ConfirmedContentProperty)
        {
            UpdateState();
            UpdateVisuals();
        }
    }

    private double Travel => _track is null || _thumb is null ? 0 : Math.Max(0, _track.Bounds.Width - _thumb.Bounds.Width - 2 * Inset);

    private double Inset => _track?.Padding.Left ?? 0;

    private void OnThumbPressed(object? sender, PointerPressedEventArgs e)
    {
        if (IsReadOnly || IsConfirmed || !IsEffectivelyEnabled || _thumb is null || _track is null) return;
        if (!e.GetCurrentPoint(_thumb).Properties.IsLeftButtonPressed) return;

        _settleTimer.Stop();
        _dragging = true;
        _grabOffset = e.GetPosition(_thumb).X;
        e.Pointer.Capture(_thumb);
        PseudoClasses.Set(":dragging", true);
        Focus();
        e.Handled = true;
    }

    private void OnThumbMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging || _track is null || Travel <= 0) return;

        var x = e.GetPosition(_track).X - Inset - _grabOffset;
        Progress = x / Travel;

        if (_progress >= AtEnd)
        {
            if (HoldDuration == TimeSpan.Zero) { Confirm(); return; }
            if (!_holdTimer.IsEnabled)
            {
                _holdTimer.Interval = HoldDuration;
                _holdTimer.Start();
                PseudoClasses.Set(":holding", true);
            }
        }
        else if (_holdTimer.IsEnabled)
        {
            _holdTimer.Stop();
            PseudoClasses.Set(":holding", false);
        }

        e.Handled = true;
    }

    private void OnThumbReleased(object? sender, PointerReleasedEventArgs e)
    {
        // Always give the capture back, even when the drag already ended by confirming.
        if (ReferenceEquals(e.Pointer.Captured, _thumb)) e.Pointer.Capture(null);
        if (!_dragging) return;
        EndDrag();
        e.Handled = true;
    }

    private void OnThumbCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (_dragging) EndDrag();
    }

    private void EndDrag()
    {
        _holdTimer.Stop();
        _dragging = false;
        PseudoClasses.Set(":dragging", false);
        PseudoClasses.Set(":holding", false);
        if (!IsConfirmed) SettleTo(0);
    }

    private void SettleTo(double target)
    {
        _settleFrom = _progress;
        _settleTo = target;
        _settleStarted = DateTime.UtcNow;

        if (KitPreferences.GetReduceMotion(this) || Math.Abs(_settleFrom - target) < 0.001)
        {
            FinishSettle();
            return;
        }

        _settleTimer.Start();
    }

    private void OnSettleTick(object? sender, EventArgs e)
    {
        var t = Math.Clamp((DateTime.UtcNow - _settleStarted).TotalMilliseconds / 200d, 0, 1);
        var eased = 1 - Math.Pow(1 - t, 3);
        Progress = _settleFrom + (_settleTo - _settleFrom) * eased;
        if (t >= 1) FinishSettle();
    }

    private void FinishSettle()
    {
        _settleTimer.Stop();
        Progress = _settleTo;

        // The circle may already be where it is going, as when a drag ends at the far end, so the
        // label's text and opacity are refreshed here rather than relying on Progress changing.
        UpdateVisuals();
        if (_settleTo == 0) ResetCompleted?.Invoke(this, EventArgs.Empty);
    }

    private void OnLayoutChanged(object? sender, SizeChangedEventArgs e) => UpdateVisuals();

    private void UpdateState()
    {
        PseudoClasses.Set(":confirmed", IsConfirmed);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":readonly", IsReadOnly);
    }

    private void UpdateVisuals()
    {
        if (_thumb is null || _track is null) return;

        var offset = _progress * Travel;
        _thumb.RenderTransform = new TranslateTransform(offset, 0);
        if (_fill is not null) _fill.Width = Math.Max(0, Inset + offset + _thumb.Bounds.Width);

        if (_label is not null)
        {
            _label.Opacity = IsConfirmed ? 1 : Math.Clamp(1 - _progress * 1.4, 0, 1);
            _label.Content = IsConfirmed && ConfirmedContent is { } done ? done : Content;
        }
    }
}
