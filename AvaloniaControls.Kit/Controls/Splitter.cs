using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// Two panes side by side, or one above the other, with a divider the person drags to give more room to one:
/// a sidebar and its content, an editor and its preview, a list and its details.
/// </summary>
/// <remarks>
/// The first pane has a size in pixels that the divider changes; the second takes everything else, so a sidebar
/// keeps its width when the window grows. Neither pane can be dragged smaller than its minimum, and the first can
/// be collapsed entirely. For more than two panes, put a <see cref="Splitter"/> inside one of the panes of another.
/// The divider is a focusable control too, so the arrow keys resize without a pointer.
/// </remarks>
[TemplatePart("PART_Layout", typeof(Grid))]
[TemplatePart("PART_Handle", typeof(Border))]
[TemplatePart("PART_CollapseButton", typeof(Border))]
[TemplatePart("PART_CollapseGlyph", typeof(TextBlock))]
[PseudoClasses(":vertical", ":dragging", ":collapsed", ":collapsible", ":readonly")]
public class Splitter : TemplatedControl
{
    /// <summary>Defines the <see cref="First"/> property.</summary>
    public static readonly StyledProperty<object?> FirstProperty =
        AvaloniaProperty.Register<Splitter, object?>(nameof(First));

    /// <summary>Defines the <see cref="Second"/> property.</summary>
    public static readonly StyledProperty<object?> SecondProperty =
        AvaloniaProperty.Register<Splitter, object?>(nameof(Second));

    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<Splitter, Orientation>(nameof(Orientation), Orientation.Horizontal);

    /// <summary>Defines the <see cref="FirstSize"/> property.</summary>
    public static readonly StyledProperty<double> FirstSizeProperty =
        AvaloniaProperty.Register<Splitter, double>(nameof(FirstSize), double.NaN, defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="FirstMinSize"/> property.</summary>
    public static readonly StyledProperty<double> FirstMinSizeProperty =
        AvaloniaProperty.Register<Splitter, double>(nameof(FirstMinSize), 48, validate: value => value >= 0);

    /// <summary>Defines the <see cref="SecondMinSize"/> property.</summary>
    public static readonly StyledProperty<double> SecondMinSizeProperty =
        AvaloniaProperty.Register<Splitter, double>(nameof(SecondMinSize), 48, validate: value => value >= 0);

    /// <summary>Defines the <see cref="IsCollapsible"/> property.</summary>
    public static readonly StyledProperty<bool> IsCollapsibleProperty =
        AvaloniaProperty.Register<Splitter, bool>(nameof(IsCollapsible));

    /// <summary>Defines the <see cref="IsFirstCollapsed"/> property.</summary>
    public static readonly StyledProperty<bool> IsFirstCollapsedProperty =
        AvaloniaProperty.Register<Splitter, bool>(nameof(IsFirstCollapsed), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Splitter, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="KeyboardStep"/> property.</summary>
    public static readonly StyledProperty<double> KeyboardStepProperty =
        AvaloniaProperty.Register<Splitter, double>(nameof(KeyboardStep), 16, validate: value => value > 0);

    private Grid? _layout;
    private Border? _handle;
    private Border? _collapseButton;
    private TextBlock? _collapseGlyph;
    private bool _dragging;
    private double _grabOffset;

    static Splitter()
    {
        FocusableProperty.OverrideDefaultValue<Splitter>(true);
    }

    /// <summary>The pane on the left, or on the top when the <see cref="Orientation"/> is vertical.</summary>
    public object? First { get => GetValue(FirstProperty); set => SetValue(FirstProperty, value); }

    /// <summary>The pane on the right, or on the bottom. It takes the space the first pane leaves.</summary>
    public object? Second { get => GetValue(SecondProperty); set => SetValue(SecondProperty, value); }

    /// <summary>
    /// <see cref="Orientation.Horizontal"/>, the default, puts the panes side by side with an upright divider.
    /// <see cref="Orientation.Vertical"/> stacks them with a flat divider.
    /// </summary>
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

    /// <summary>
    /// The width of the first pane, or its height when vertical, in pixels. Not a number, the default, splits the space
    /// evenly until the divider is first moved. Binds two-way, so the size can be saved and restored.
    /// </summary>
    public double FirstSize { get => GetValue(FirstSizeProperty); set => SetValue(FirstSizeProperty, value); }

    /// <summary>The smallest the first pane can be dragged to.</summary>
    public double FirstMinSize { get => GetValue(FirstMinSizeProperty); set => SetValue(FirstMinSizeProperty, value); }

    /// <summary>The smallest the second pane can be dragged to.</summary>
    public double SecondMinSize { get => GetValue(SecondMinSizeProperty); set => SetValue(SecondMinSizeProperty, value); }

    /// <summary>Shows a button on the divider, and lets a double press, or Enter, collapse and restore the first pane.</summary>
    public bool IsCollapsible { get => GetValue(IsCollapsibleProperty); set => SetValue(IsCollapsibleProperty, value); }

    /// <summary>True while the first pane is hidden. The size it had comes back when this is cleared. Binds two-way.</summary>
    public bool IsFirstCollapsed { get => GetValue(IsFirstCollapsedProperty); set => SetValue(IsFirstCollapsedProperty, value); }

    /// <summary>Keeps the divider where it is, whatever the pointer and keyboard do. Bindings can still move it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>How far an arrow key moves the divider, in pixels. Page Up and Page Down move it five times as far.</summary>
    public double KeyboardStep { get => GetValue(KeyboardStepProperty); set => SetValue(KeyboardStepProperty, value); }

    /// <summary>The size the first pane has now, whether or not <see cref="FirstSize"/> has been set. Zero while collapsed.</summary>
    public double ActualFirstSize => IsFirstCollapsed ? 0 : EffectiveFirstSize();

    /// <summary>Raised when a drag or a key press finishes moving the divider.</summary>
    public event EventHandler<SplitterEventArgs>? ResizeCompleted;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_handle is not null)
        {
            _handle.PointerPressed -= OnHandlePressed;
            _handle.PointerMoved -= OnHandleMoved;
            _handle.PointerReleased -= OnHandleReleased;
            _handle.PointerCaptureLost -= OnHandleCaptureLost;
        }

        if (_layout is not null) _layout.SizeChanged -= OnLayoutSizeChanged;

        base.OnApplyTemplate(e);
        _layout = e.NameScope.Find<Grid>("PART_Layout");
        _handle = e.NameScope.Find<Border>("PART_Handle");
        _collapseButton = e.NameScope.Find<Border>("PART_CollapseButton");
        _collapseGlyph = e.NameScope.Find<TextBlock>("PART_CollapseGlyph");

        if (_handle is not null)
        {
            _handle.PointerPressed += OnHandlePressed;
            _handle.PointerMoved += OnHandleMoved;
            _handle.PointerReleased += OnHandleReleased;
            _handle.PointerCaptureLost += OnHandleCaptureLost;
        }

        if (_layout is not null) _layout.SizeChanged += OnLayoutSizeChanged;
        UpdateState();
        UpdateLayoutDefinitions();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == OrientationProperty || change.Property == IsCollapsibleProperty
            || change.Property == IsFirstCollapsedProperty || change.Property == IsReadOnlyProperty)
        {
            UpdateState();
            UpdateLayoutDefinitions();
        }
        else if (change.Property == FirstSizeProperty || change.Property == FirstMinSizeProperty || change.Property == SecondMinSizeProperty)
        {
            UpdateLayoutDefinitions();
        }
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

        if (e.Key is Key.Enter && IsCollapsible)
        {
            ToggleCollapsed();
        }
        else if (direction != 0 || e.Key is Key.PageUp or Key.PageDown)
        {
            var step = direction != 0 ? direction * KeyboardStep : (e.Key == Key.PageDown ? 5 : -5) * KeyboardStep;
            Resize(EffectiveFirstSize() + step);
        }
        else if (e.Key == Key.Home)
        {
            Resize(FirstMinSize);
        }
        else if (e.Key == Key.End)
        {
            Resize(MaxFirstSize());
        }
        else
        {
            return;
        }

        e.Handled = true;
        ResizeCompleted?.Invoke(this, new SplitterEventArgs(ActualFirstSize, IsFirstCollapsed));
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SplitterPeer(this);

    private double Total => _layout is null ? 0 : (Orientation == Orientation.Vertical ? _layout.Bounds.Height : _layout.Bounds.Width);

    private double HandleSize => _handle is null ? 0 : (Orientation == Orientation.Vertical ? _handle.Bounds.Height : _handle.Bounds.Width);

    private double MaxFirstSize() => Math.Max(FirstMinSize, Total - HandleSize - SecondMinSize);

    private double EffectiveFirstSize()
    {
        var available = Math.Max(0, Total - HandleSize);
        var size = double.IsNaN(FirstSize) ? available / 2 : FirstSize;
        return Math.Clamp(size, Math.Min(FirstMinSize, available), Math.Max(Math.Min(FirstMinSize, available), MaxFirstSize()));
    }

    private void Resize(double size)
    {
        if (IsFirstCollapsed) SetCurrentValue(IsFirstCollapsedProperty, false);
        SetCurrentValue(FirstSizeProperty, Math.Round(Math.Clamp(size, FirstMinSize, MaxFirstSize())));
    }

    private void ToggleCollapsed()
    {
        if (IsReadOnly || !IsCollapsible) return;

        // Remember how big the pane is now, so expanding brings back the size it had even if it was never dragged.
        if (!IsFirstCollapsed && double.IsNaN(FirstSize)) SetCurrentValue(FirstSizeProperty, Math.Round(EffectiveFirstSize()));
        SetCurrentValue(IsFirstCollapsedProperty, !IsFirstCollapsed);
        ResizeCompleted?.Invoke(this, new SplitterEventArgs(ActualFirstSize, IsFirstCollapsed));
    }

    private bool IsOverCollapseButton(PointerEventArgs e) =>
        _collapseButton is { IsVisible: true } button && button.Bounds.Contains(e.GetPosition(button.Parent as Visual));

    private void OnHandlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!IsEffectivelyEnabled || _handle is null || !e.GetCurrentPoint(_handle).Properties.IsLeftButtonPressed) return;

        Focus();
        e.Handled = true;
        if (IsReadOnly) return;

        if (IsOverCollapseButton(e) || e.ClickCount == 2)
        {
            ToggleCollapsed();
            return;
        }

        if (IsFirstCollapsed) return;
        _dragging = true;
        _grabOffset = (Orientation == Orientation.Vertical ? e.GetPosition(_handle).Y : e.GetPosition(_handle).X);
        e.Pointer.Capture(_handle);
        PseudoClasses.Set(":dragging", true);
    }

    private void OnHandleMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging || _layout is null) return;
        var point = e.GetPosition(_layout);
        Resize((Orientation == Orientation.Vertical ? point.Y : point.X) - _grabOffset);
        e.Handled = true;
    }

    private void OnHandleReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_dragging) return;
        e.Pointer.Capture(null);
        EndDrag();
        e.Handled = true;
    }

    private void OnHandleCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (_dragging) EndDrag();
    }

    private void EndDrag()
    {
        _dragging = false;
        PseudoClasses.Set(":dragging", false);
        ResizeCompleted?.Invoke(this, new SplitterEventArgs(ActualFirstSize, IsFirstCollapsed));
    }

    private void OnLayoutSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateLayoutDefinitions();

    private void UpdateState()
    {
        PseudoClasses.Set(":vertical", Orientation == Orientation.Vertical);
        PseudoClasses.Set(":collapsed", IsFirstCollapsed);
        PseudoClasses.Set(":collapsible", IsCollapsible);
        PseudoClasses.Set(":readonly", IsReadOnly);

        if (_collapseGlyph is not null)
        {
            _collapseGlyph.Text = Orientation == Orientation.Vertical
                ? (IsFirstCollapsed ? "⌄" : "⌃")
                : (IsFirstCollapsed ? "›" : "‹");
        }
    }

    private void UpdateLayoutDefinitions()
    {
        if (_layout is null) return;

        var vertical = Orientation == Orientation.Vertical;
        GridLength first;
        double firstMin;

        if (IsFirstCollapsed)
        {
            first = new GridLength(0);
            firstMin = 0;
        }
        else if (double.IsNaN(FirstSize))
        {
            // Until the divider moves, the two panes share the space and keep sharing it as the window changes size.
            first = new GridLength(1, GridUnitType.Star);
            firstMin = FirstMinSize;
        }
        else
        {
            first = new GridLength(EffectiveFirstSize());
            firstMin = Math.Min(FirstMinSize, EffectiveFirstSize());
        }

        // Three tracks: the first pane, the divider, and the rest.
        if (vertical)
        {
            _layout.ColumnDefinitions.Clear();
            Replace(_layout.RowDefinitions, new RowDefinition(first) { MinHeight = firstMin }, new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) { MinHeight = SecondMinSize });
        }
        else
        {
            _layout.RowDefinitions.Clear();
            Replace(_layout.ColumnDefinitions, new ColumnDefinition(first) { MinWidth = firstMin }, new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) { MinWidth = SecondMinSize });
        }

        foreach (var child in _layout.Children)
        {
            var index = child.Name switch { "PART_FirstHost" => 0, "PART_Handle" => 1, _ => 2 };
            Grid.SetColumn(child, vertical ? 0 : index);
            Grid.SetRow(child, vertical ? index : 0);
        }

        if (_layout.Children.FirstOrDefault(child => child.Name == "PART_FirstHost") is { } host) host.IsVisible = !IsFirstCollapsed;
    }

    private static void Replace<T>(IList<T> definitions, params T[] replacements)
    {
        definitions.Clear();
        foreach (var definition in replacements) definitions.Add(definition);
    }

    private sealed class SplitterPeer(Splitter owner) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        protected override string GetClassNameCore() => nameof(Splitter);

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;

        protected override string? GetNameCore() => base.GetNameCore() ?? "Resize panes";

        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;

        public double Minimum => owner.FirstMinSize;

        public double Maximum => owner.MaxFirstSize();

        public double Value => owner.ActualFirstSize;

        public double SmallChange => owner.KeyboardStep;

        public double LargeChange => owner.KeyboardStep * 5;

        public void SetValue(double value)
        {
            if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
            if (!IsReadOnly) owner.Resize(value);
        }
    }
}

/// <summary>Carries where the divider of a <see cref="Splitter"/> came to rest.</summary>
public sealed class SplitterEventArgs(double firstSize, bool isFirstCollapsed) : EventArgs
{
    /// <summary>The size of the first pane, in pixels. Zero when collapsed.</summary>
    public double FirstSize { get; } = firstSize;

    /// <summary>Whether the first pane is collapsed.</summary>
    public bool IsFirstCollapsed { get; } = isFirstCollapsed;
}
