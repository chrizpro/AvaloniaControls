using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Metadata;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A stack of pages with push and pop, a slide between them, and the platform back gesture wired
/// to <see cref="Pop"/>.
/// </summary>
/// <remarks>
/// A page is any object: a control is shown as it is, anything else goes through
/// <see cref="PageTemplate"/> or the application's data templates, so a stack of view models works
/// without the stack knowing what a view is.
/// </remarks>
[TemplatePart("PART_Host", typeof(TransitioningContentControl))]
[PseudoClasses(":can-go-back")]
public class NavigationStack : TemplatedControl
{
    /// <summary>Defines the <see cref="Root"/> property.</summary>
    public static readonly StyledProperty<object?> RootProperty =
        AvaloniaProperty.Register<NavigationStack, object?>(nameof(Root));

    /// <summary>Defines the <see cref="PageTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> PageTemplateProperty =
        AvaloniaProperty.Register<NavigationStack, IDataTemplate?>(nameof(PageTemplate));

    /// <summary>Defines the <see cref="CurrentPage"/> property.</summary>
    public static readonly DirectProperty<NavigationStack, object?> CurrentPageProperty =
        AvaloniaProperty.RegisterDirect<NavigationStack, object?>(nameof(CurrentPage), o => o.CurrentPage);

    /// <summary>Defines the <see cref="Depth"/> property.</summary>
    public static readonly DirectProperty<NavigationStack, int> DepthProperty =
        AvaloniaProperty.RegisterDirect<NavigationStack, int>(nameof(Depth), o => o.Depth);

    /// <summary>Defines the <see cref="CanGoBack"/> property.</summary>
    public static readonly DirectProperty<NavigationStack, bool> CanGoBackProperty =
        AvaloniaProperty.RegisterDirect<NavigationStack, bool>(nameof(CanGoBack), o => o.CanGoBack);

    private readonly List<object> _pages = [];
    private readonly DelegateCommand _backCommand;
    private TransitioningContentControl? _host;
    private TopLevel? _topLevel;
    private object? _currentPage;
    private int _depth;
    private bool _canGoBack;

    /// <summary>Creates an empty <see cref="NavigationStack"/>.</summary>
    public NavigationStack() => _backCommand = new DelegateCommand(() => Pop(), () => CanGoBack);

    /// <summary>Raised after the page on top changes.</summary>
    public event EventHandler? Navigated;

    /// <summary>The first page. Setting it discards whatever was stacked above the old one.</summary>
    [Content]
    public object? Root
    {
        get => GetValue(RootProperty);
        set => SetValue(RootProperty, value);
    }

    /// <summary>Builds the view for a page that is not already a control.</summary>
    public IDataTemplate? PageTemplate
    {
        get => GetValue(PageTemplateProperty);
        set => SetValue(PageTemplateProperty, value);
    }

    /// <summary>The page on top of the stack.</summary>
    public object? CurrentPage
    {
        get => _currentPage;
        private set => SetAndRaise(CurrentPageProperty, ref _currentPage, value);
    }

    /// <summary>How many pages are stacked, the root included.</summary>
    public int Depth
    {
        get => _depth;
        private set => SetAndRaise(DepthProperty, ref _depth, value);
    }

    /// <summary>Whether there is a page under the current one.</summary>
    public bool CanGoBack
    {
        get => _canGoBack;
        private set => SetAndRaise(CanGoBackProperty, ref _canGoBack, value);
    }

    /// <summary>Pops one page. Bind a back button to it; it disables itself on the root.</summary>
    public ICommand BackCommand => _backCommand;

    /// <summary>The stacked pages, root first.</summary>
    public IReadOnlyList<object> Pages => _pages;

    /// <summary>Puts a page on top of the stack.</summary>
    public void Push(object page)
    {
        _pages.Add(page);
        Update(reversed: false);
    }

    /// <summary>Removes the top page. Does nothing, and returns false, on the root.</summary>
    public bool Pop()
    {
        if (_pages.Count <= 1)
        {
            return false;
        }

        _pages.RemoveAt(_pages.Count - 1);
        Update(reversed: true);
        return true;
    }

    /// <summary>Removes every page above the root.</summary>
    public void PopToRoot()
    {
        if (_pages.Count > 1)
        {
            _pages.RemoveRange(1, _pages.Count - 1);
            Update(reversed: true);
        }
    }

    /// <summary>Swaps the top page for another without growing the stack.</summary>
    public void Replace(object page)
    {
        if (_pages.Count > 0)
        {
            _pages.RemoveAt(_pages.Count - 1);
        }

        Push(page);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _host = e.NameScope.Find<TransitioningContentControl>("PART_Host");
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _topLevel = TopLevel.GetTopLevel(this);

        if (_topLevel is not null)
        {
            _topLevel.BackRequested += OnBackRequested;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        if (_topLevel is not null)
        {
            _topLevel.BackRequested -= OnBackRequested;
            _topLevel = null;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (!e.Handled && (e.Key == Key.BrowserBack || e is { Key: Key.Left, KeyModifiers: KeyModifiers.Alt }) && Pop())
        {
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == RootProperty)
        {
            _pages.Clear();

            if (Root is { } root)
            {
                _pages.Add(root);
            }

            Update(reversed: true);
        }
    }

    // The system back button, the Android back gesture and the browser's back all arrive here. It is
    // only claimed when there is somewhere to go, so on the root it still leaves the application.
    private void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (!e.Handled && Pop())
        {
            e.Handled = true;
        }
    }

    private void Update(bool reversed)
    {
        if (_host is not null)
        {
            _host.IsTransitionReversed = reversed;
        }

        Depth = _pages.Count;
        CanGoBack = _pages.Count > 1;
        CurrentPage = _pages.Count > 0 ? _pages[^1] : null;
        PseudoClasses.Set(":can-go-back", CanGoBack);
        _backCommand.RaiseCanExecuteChanged();
        Navigated?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>A panel that slides in from the leading edge over a scrim, for top-level destinations.</summary>
[TemplatePart("PART_Scrim", typeof(Border))]
[TemplatePart("PART_Drawer", typeof(Border))]
[PseudoClasses(":open")]
public class NavigationDrawer : ContentControl
{
    /// <summary>Defines the <see cref="Drawer"/> property.</summary>
    public static readonly StyledProperty<object?> DrawerProperty =
        AvaloniaProperty.Register<NavigationDrawer, object?>(nameof(Drawer));

    /// <summary>Defines the <see cref="DrawerTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> DrawerTemplateProperty =
        AvaloniaProperty.Register<NavigationDrawer, IDataTemplate?>(nameof(DrawerTemplate));

    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<NavigationDrawer, bool>(nameof(IsOpen), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="DrawerWidth"/> property.</summary>
    public static readonly StyledProperty<double> DrawerWidthProperty =
        AvaloniaProperty.Register<NavigationDrawer, double>(nameof(DrawerWidth), 288d, coerce: (_, v) => Math.Max(120, v));

    /// <summary>Defines the <see cref="IsDismissable"/> property.</summary>
    public static readonly StyledProperty<bool> IsDismissableProperty =
        AvaloniaProperty.Register<NavigationDrawer, bool>(nameof(IsDismissable), true);

    private Border? _drawer;

    /// <summary>What the drawer holds. The control's own content is the page it slides over.</summary>
    public object? Drawer
    {
        get => GetValue(DrawerProperty);
        set => SetValue(DrawerProperty, value);
    }

    /// <summary>Builds the drawer from <see cref="Drawer"/> when it is not a control.</summary>
    public IDataTemplate? DrawerTemplate
    {
        get => GetValue(DrawerTemplateProperty);
        set => SetValue(DrawerTemplateProperty, value);
    }

    /// <summary>Whether the drawer is showing. Binds two-way.</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Width of the drawer panel.</summary>
    public double DrawerWidth
    {
        get => GetValue(DrawerWidthProperty);
        set => SetValue(DrawerWidthProperty, value);
    }

    /// <summary>Whether a press on the scrim, or Escape, closes the drawer.</summary>
    public bool IsDismissable
    {
        get => GetValue(IsDismissableProperty);
        set => SetValue(IsDismissableProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(NavigationDrawer);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _drawer = e.NameScope.Find<Border>("PART_Drawer");

        if (e.NameScope.Find<Border>("PART_Scrim") is { } scrim)
        {
            scrim.PointerPressed += (_, args) =>
            {
                if (IsDismissable)
                {
                    SetCurrentValue(IsOpenProperty, false);
                }

                args.Handled = true;
            };
        }

        ApplyOpenState();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape && IsOpen && IsDismissable)
        {
            SetCurrentValue(IsOpenProperty, false);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsOpenProperty || change.Property == DrawerWidthProperty)
        {
            ApplyOpenState();
        }
    }

    private void ApplyOpenState()
    {
        PseudoClasses.Set(":open", IsOpen);

        // The closed position depends on the width, which a style setter cannot compute. The extra
        // 32px carries the panel's shadow off the edge with it.
        if (_drawer is not null)
        {
            var offset = IsOpen ? 0 : -(DrawerWidth + 32);
            _drawer.RenderTransform = TransformOperations.Parse($"translateX({offset.ToString(System.Globalization.CultureInfo.InvariantCulture)}px)");
        }
    }
}

/// <summary>A strip of tabs above the content of whichever is selected. Swipe the content to move between them.</summary>
public class Tabs : TabControl
{
    /// <summary>Creates a <see cref="Tabs"/>.</summary>
    public Tabs() => _ = new SwipeWatcher(this, direction =>
    {
        var index = Math.Clamp(SelectedIndex + direction, 0, Math.Max(0, ItemCount - 1));
        SetCurrentValue(SelectedIndexProperty, index);
    });

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Tabs);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new Tab();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<Tab>(item, out recycleKey);
}

/// <summary>One tab of a <see cref="Tabs"/>: a header in the strip and the content it selects.</summary>
public class Tab : TabItem
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Tab);
}

/// <summary>Full-width pages shown one at a time, moved between by swiping, with dots underneath.</summary>
/// <remarks>Derives from <see cref="Carousel"/>, so items, selection and the transition are the framework's.</remarks>
public class Pager : Carousel
{
    /// <summary>Defines the <see cref="ShowIndicator"/> property.</summary>
    public static readonly StyledProperty<bool> ShowIndicatorProperty =
        AvaloniaProperty.Register<Pager, bool>(nameof(ShowIndicator), true);

    /// <summary>Creates a <see cref="Pager"/>.</summary>
    public Pager() => _ = new SwipeWatcher(this, direction =>
    {
        if (direction > 0)
        {
            Next();
        }
        else
        {
            Previous();
        }
    });

    /// <summary>Whether the row of dots is shown.</summary>
    public bool ShowIndicator
    {
        get => GetValue(ShowIndicatorProperty);
        set => SetValue(ShowIndicatorProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Pager);
}

/// <summary>A row of dots, one per page, with the current one marked. Pressing a dot selects its page.</summary>
public class PageIndicator : Control
{
    /// <summary>Defines the <see cref="Count"/> property.</summary>
    public static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<PageIndicator, int>(nameof(Count), coerce: (_, v) => Math.Max(0, v));

    /// <summary>Defines the <see cref="SelectedIndex"/> property.</summary>
    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<PageIndicator, int>(nameof(SelectedIndex), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="DotSize"/> property.</summary>
    public static readonly StyledProperty<double> DotSizeProperty =
        AvaloniaProperty.Register<PageIndicator, double>(nameof(DotSize), 8d, coerce: (_, v) => Math.Max(2, v));

    /// <summary>Defines the <see cref="Spacing"/> property.</summary>
    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<PageIndicator, double>(nameof(Spacing), 8d, coerce: (_, v) => Math.Max(0, v));

    /// <summary>Breathing room around the dots, which is also what makes them pressable.</summary>
    private const double Inset = 10;

    static PageIndicator()
    {
        AffectsRender<PageIndicator>(CountProperty, SelectedIndexProperty, DotSizeProperty, SpacingProperty);
        AffectsMeasure<PageIndicator>(CountProperty, DotSizeProperty, SpacingProperty);
    }

    /// <summary>How many pages there are.</summary>
    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    /// <summary>The current page. Binds two-way.</summary>
    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>Diameter of a dot.</summary>
    public double DotSize
    {
        get => GetValue(DotSizeProperty);
        set => SetValue(DotSizeProperty, value);
    }

    /// <summary>Gap between dots.</summary>
    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        // Painted across the whole bounds so the gaps between dots take a press too.
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));

        var active = Brush("KitBrushPrimary", Brushes.RoyalBlue);
        var idle = Brush("KitBrushOutlineStrong", Brushes.Gray);
        var radius = DotSize / 2;

        for (var i = 0; i < Count; i++)
        {
            var center = new Point(Origin + i * (DotSize + Spacing) + radius, Bounds.Height / 2);
            context.DrawEllipse(i == SelectedIndex ? active : idle, null, center, radius, radius);
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) =>
        new(Count * DotSize + Math.Max(0, Count - 1) * Spacing + Inset * 2, DotSize + Inset * 2);

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (Count == 0)
        {
            return;
        }

        var index = (int)Math.Floor((e.GetPosition(this).X - Origin + Spacing / 2) / (DotSize + Spacing));
        SetCurrentValue(SelectedIndexProperty, Math.Clamp(index, 0, Count - 1));
        e.Handled = true;
    }

    private double Origin => (Bounds.Width - (Count * DotSize + Math.Max(0, Count - 1) * Spacing)) / 2;

    private IBrush Brush(string key, IBrush fallback) =>
        this.TryFindResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
}

/// <summary>
/// Turns a horizontal drag anywhere inside a control into "next" or "previous".
/// </summary>
/// <remarks>
/// The pointer is only captured once the drag has clearly become a swipe, so a button or a list
/// inside the page still gets an ordinary press. That is the difference from
/// <see cref="Primitives.PanTracker"/>, which captures on press because it owns its handle outright.
/// </remarks>
internal sealed class SwipeWatcher
{
    private const double StartThreshold = 16;
    private const double CommitThreshold = 56;

    private readonly Control _owner;
    private readonly Action<int> _swiped;
    private Point? _origin;
    private bool _swiping;

    public SwipeWatcher(Control owner, Action<int> swiped)
    {
        _owner = owner;
        _swiped = swiped;
        owner.AddHandler(InputElement.PointerPressedEvent, OnPressed, RoutingStrategies.Bubble, handledEventsToo: true);
        owner.AddHandler(InputElement.PointerMovedEvent, OnMoved, RoutingStrategies.Bubble, handledEventsToo: true);
        owner.AddHandler(InputElement.PointerReleasedEvent, OnReleased, RoutingStrategies.Bubble, handledEventsToo: true);

        // Taking the capture makes whatever had it (a pressed button, say) report losing it, and
        // that bubbles through here. Only the owner losing its own capture ends the swipe.
        owner.AddHandler(InputElement.PointerCaptureLostEvent, (_, e) =>
        {
            if (ReferenceEquals(e.Source, _owner))
            {
                Reset();
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        _origin = e.GetPosition(_owner);
        _swiping = false;
    }

    private void OnMoved(object? sender, PointerEventArgs e)
    {
        if (_origin is not { } origin || _swiping)
        {
            return;
        }

        var delta = e.GetPosition(_owner) - origin;

        if (Math.Abs(delta.X) > StartThreshold && Math.Abs(delta.X) > Math.Abs(delta.Y) * 1.5)
        {
            _swiping = true;
            e.Pointer.Capture(_owner);
        }
    }

    private void OnReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_origin is { } origin && _swiping)
        {
            var distance = e.GetPosition(_owner).X - origin.X;

            if (Math.Abs(distance) >= CommitThreshold)
            {
                // Dragging the page left brings the next one in.
                _swiped(distance < 0 ? 1 : -1);
            }

            e.Pointer.Capture(null);
            e.Handled = true;
        }

        Reset();
    }

    private void Reset()
    {
        _origin = null;
        _swiping = false;
    }
}

/// <summary>A command over two delegates, for the handful of commands the controls expose themselves.</summary>
internal sealed class DelegateCommand(Action execute, Func<bool>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;

    public void Execute(object? parameter)
    {
        if (CanExecute(parameter))
        {
            execute();
        }
    }

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
