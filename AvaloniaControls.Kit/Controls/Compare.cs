using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// Shows two pieces of content in the same space, with a draggable divider that reveals one or the other:
/// a before-and-after photo, two versions of a design, a light and a dark theme.
/// </summary>
/// <remarks>
/// Both contents are laid out at the full size of the control, so they line up exactly and neither is
/// squeezed or stretched as the divider moves. <see cref="First"/> shows on the left (or the top when the
/// <see cref="Orientation"/> is vertical) and <see cref="Second"/> on the right (or the bottom). The
/// divider can be pressed or dragged anywhere on the control, which keeps it usable on a touch screen,
/// and moved from the keyboard with the arrow keys.
/// </remarks>
[TemplatePart("PART_SecondHost", typeof(Panel))]
[TemplatePart("PART_DividerHost", typeof(Panel))]
[PseudoClasses(":vertical", ":dragging", ":readonly", ":no-handle")]
public class Compare : TemplatedControl
{
    /// <summary>Defines the <see cref="First"/> property.</summary>
    public static readonly StyledProperty<object?> FirstProperty =
        AvaloniaProperty.Register<Compare, object?>(nameof(First));

    /// <summary>Defines the <see cref="Second"/> property.</summary>
    public static readonly StyledProperty<object?> SecondProperty =
        AvaloniaProperty.Register<Compare, object?>(nameof(Second));

    /// <summary>Defines the <see cref="FirstLabel"/> property.</summary>
    public static readonly StyledProperty<string?> FirstLabelProperty =
        AvaloniaProperty.Register<Compare, string?>(nameof(FirstLabel));

    /// <summary>Defines the <see cref="SecondLabel"/> property.</summary>
    public static readonly StyledProperty<string?> SecondLabelProperty =
        AvaloniaProperty.Register<Compare, string?>(nameof(SecondLabel));

    /// <summary>Defines the <see cref="Position"/> property.</summary>
    public static readonly StyledProperty<double> PositionProperty =
        AvaloniaProperty.Register<Compare, double>(nameof(Position), 0.5, defaultBindingMode: BindingMode.TwoWay, coerce: (_, value) => double.IsNaN(value) ? 0.5 : Math.Clamp(value, 0, 1));

    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<Compare, Orientation>(nameof(Orientation), Orientation.Horizontal);

    /// <summary>Defines the <see cref="ShowHandle"/> property.</summary>
    public static readonly StyledProperty<bool> ShowHandleProperty =
        AvaloniaProperty.Register<Compare, bool>(nameof(ShowHandle), true);

    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Compare, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="KeyboardStep"/> property.</summary>
    public static readonly StyledProperty<double> KeyboardStepProperty =
        AvaloniaProperty.Register<Compare, double>(nameof(KeyboardStep), 0.05, validate: value => value > 0 && value <= 1);

    private Panel? _secondHost;
    private Panel? _dividerHost;
    private bool _dragging;

    static Compare()
    {
        FocusableProperty.OverrideDefaultValue<Compare>(true);
        AffectsArrange<Compare>(PositionProperty, OrientationProperty);
    }

    /// <summary>What shows on the left, or on the top in a vertical comparison. It fills the whole control.</summary>
    public object? First { get => GetValue(FirstProperty); set => SetValue(FirstProperty, value); }

    /// <summary>What shows on the right, or on the bottom in a vertical comparison. It fills the whole control.</summary>
    public object? Second { get => GetValue(SecondProperty); set => SetValue(SecondProperty, value); }

    /// <summary>A short caption for <see cref="First"/>, such as "Before". It is shown in the corner of that side and read by screen readers.</summary>
    public string? FirstLabel { get => GetValue(FirstLabelProperty); set => SetValue(FirstLabelProperty, value); }

    /// <summary>A short caption for <see cref="Second"/>, such as "After".</summary>
    public string? SecondLabel { get => GetValue(SecondLabelProperty); set => SetValue(SecondLabelProperty, value); }

    /// <summary>Where the divider sits, from 0 at the left or top edge to 1 at the right or bottom edge. Binds two-way.</summary>
    public double Position { get => GetValue(PositionProperty); set => SetValue(PositionProperty, value); }

    /// <summary>
    /// <see cref="Orientation.Horizontal"/>, the default, puts the two contents side by side with an upright divider
    /// that moves left and right. <see cref="Orientation.Vertical"/> stacks them with a flat divider that moves up and down.
    /// </summary>
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

    /// <summary>Shows the round grip on the divider. Turn it off for a plain line.</summary>
    public bool ShowHandle { get => GetValue(ShowHandleProperty); set => SetValue(ShowHandleProperty, value); }

    /// <summary>Shows the current position but ignores the pointer and keyboard. Bindings can still move it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>How far an arrow key moves the divider, as a fraction of the whole. The Page keys move it by four times as much.</summary>
    public double KeyboardStep { get => GetValue(KeyboardStepProperty); set => SetValue(KeyboardStepProperty, value); }

    /// <summary>Raised when the person finishes dragging the divider, with the position it ended at.</summary>
    public event EventHandler<CompareEventArgs>? PositionCommitted;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _secondHost = e.NameScope.Find<Panel>("PART_SecondHost");
        _dividerHost = e.NameScope.Find<Panel>("PART_DividerHost");
        UpdateState();
        UpdateDivider();
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        UpdateDivider(size);
        return size;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == OrientationProperty || change.Property == ShowHandleProperty || change.Property == IsReadOnlyProperty)
        {
            UpdateState();
            UpdateDivider();
        }
        else if (change.Property == PositionProperty)
        {
            UpdateDivider();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || IsReadOnly || !IsEffectivelyEnabled) return;
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;

        _dragging = true;
        e.Pointer.Capture(this);
        PseudoClasses.Set(":dragging", true);
        Focus();
        MoveTo(e.GetPosition(this));
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_dragging) MoveTo(e.GetPosition(this));
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_dragging) return;
        EndDrag();
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (_dragging) EndDrag();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || IsReadOnly || !IsEffectivelyEnabled) return;

        var vertical = Orientation == Orientation.Vertical;
        var direction = e.Key switch
        {
            Key.Left when !vertical => -1,
            Key.Right when !vertical => 1,
            Key.Up when vertical => -1,
            Key.Down when vertical => 1,
            _ => 0,
        };

        if (direction != 0)
        {
            SetPosition(Position + direction * KeyboardStep);
        }
        else if (e.Key is Key.PageUp or Key.PageDown)
        {
            SetPosition(Position + (e.Key == Key.PageDown ? 4 : -4) * KeyboardStep);
        }
        else if (e.Key == Key.Home)
        {
            SetPosition(0);
        }
        else if (e.Key == Key.End)
        {
            SetPosition(1);
        }
        else
        {
            return;
        }

        e.Handled = true;
        OnPositionCommitted(new CompareEventArgs(Position));
    }

    /// <summary>Raises <see cref="PositionCommitted"/>.</summary>
    protected virtual void OnPositionCommitted(CompareEventArgs e) => PositionCommitted?.Invoke(this, e);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ComparePeer(this);

    private void SetPosition(double value) => SetCurrentValue(PositionProperty, value);

    private void MoveTo(Point point)
    {
        var length = Orientation == Orientation.Vertical ? Bounds.Height : Bounds.Width;
        if (length <= 0) return;
        SetPosition((Orientation == Orientation.Vertical ? point.Y : point.X) / length);
    }

    private void EndDrag()
    {
        _dragging = false;
        PseudoClasses.Set(":dragging", false);
        OnPositionCommitted(new CompareEventArgs(Position));
    }

    private void UpdateState()
    {
        PseudoClasses.Set(":vertical", Orientation == Orientation.Vertical);
        PseudoClasses.Set(":readonly", IsReadOnly);
        PseudoClasses.Set(":no-handle", !ShowHandle);
    }

    private void UpdateDivider() => UpdateDivider(Bounds.Size);

    private void UpdateDivider(Size size)
    {
        var width = size.Width;
        var height = size.Height;
        if (width <= 0 || height <= 0) return;

        var vertical = Orientation == Orientation.Vertical;
        var at = Math.Clamp(Position, 0, 1) * (vertical ? height : width);

        // The second content is drawn over the first and cut back to everything past the divider.
        if (_secondHost is not null)
        {
            _secondHost.Clip = new RectangleGeometry(vertical ? new Rect(0, at, width, height - at) : new Rect(at, 0, width - at, height));
        }

        if (_dividerHost is not null)
        {
            // The strip is 32 pixels thick in the theme; the line and grip sit in its middle.
            const double half = 16;
            _dividerHost.RenderTransform = vertical ? new TranslateTransform(0, at - half) : new TranslateTransform(at - half, 0);
        }
    }

    private sealed class ComparePeer(Compare owner) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        protected override string GetClassNameCore() => nameof(Compare);

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;

        protected override string? GetNameCore() =>
            base.GetNameCore() ?? (owner.FirstLabel is { Length: > 0 } a && owner.SecondLabel is { Length: > 0 } b ? $"{a} and {b}" : "Comparison");

        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;

        public double Minimum => 0;

        public double Maximum => 1;

        public double Value => owner.Position;

        public double SmallChange => owner.KeyboardStep;

        public double LargeChange => owner.KeyboardStep * 4;

        public void SetValue(double value)
        {
            if (!double.IsFinite(value) || value < 0 || value > 1) throw new ArgumentOutOfRangeException(nameof(value));
            if (!IsReadOnly) owner.SetPosition(value);
        }
    }
}

/// <summary>Carries where the divider of a <see cref="Compare"/> came to rest.</summary>
public sealed class CompareEventArgs(double position) : EventArgs
{
    /// <summary>The position, from 0 to 1.</summary>
    public double Position { get; } = position;
}
