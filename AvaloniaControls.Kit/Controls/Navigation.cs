using System.ComponentModel;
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

/// <summary>The mutation requested of a <see cref="NavigationStack"/>.</summary>
public enum NavigationOperation
{
    /// <summary>A page was added.</summary>
    Push,
    /// <summary>The top page was removed.</summary>
    Pop,
    /// <summary>Every page above the root was removed.</summary>
    PopToRoot,
    /// <summary>The top page was replaced.</summary>
    Replace,
    /// <summary>The root property reset the stack.</summary>
    Reset,
}

/// <summary>Arguments for navigation policy and lifecycle events.</summary>
public sealed class NavigationStackEventArgs(
    NavigationOperation operation, object? fromPage, object? toPage, int depth) : CancelEventArgs
{
    /// <summary>The kind of stack mutation.</summary>
    public NavigationOperation Operation { get; } = operation;
    /// <summary>The page being left.</summary>
    public object? FromPage { get; } = fromPage;
    /// <summary>The page that would become current.</summary>
    public object? ToPage { get; } = toPage;
    /// <summary>The depth before the mutation.</summary>
    public int Depth { get; } = depth;
}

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

    /// <summary>Defines the <see cref="NavigationGuard"/> property.</summary>
    public static readonly StyledProperty<Func<NavigationStackEventArgs, bool>?> NavigationGuardProperty =
        AvaloniaProperty.Register<NavigationStack, Func<NavigationStackEventArgs, bool>?>(nameof(NavigationGuard));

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
    /// <summary>Raised before a method-driven stack mutation. Set Cancel to reject it.</summary>
    public event EventHandler<NavigationStackEventArgs>? Navigating;
    /// <summary>Raised after a stack mutation with its source, destination, and operation.</summary>
    public event EventHandler<NavigationStackEventArgs>? NavigationCompleted;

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

    /// <summary>Composable policy evaluated before method-driven navigation.</summary>
    public Func<NavigationStackEventArgs, bool>? NavigationGuard
    {
        get => GetValue(NavigationGuardProperty);
        set => SetValue(NavigationGuardProperty, value);
    }

    /// <summary>Pops one page. Bind a back button to it; it disables itself on the root.</summary>
    public ICommand BackCommand => _backCommand;

    /// <summary>The stacked pages, root first.</summary>
    public IReadOnlyList<object> Pages => _pages;

    /// <summary>Puts a page on top of the stack.</summary>
    public bool Push(object page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return TryNavigate(NavigationOperation.Push, page, () => _pages.Add(page), reversed: false);
    }

    /// <summary>Removes the top page. Does nothing, and returns false, on the root.</summary>
    public bool Pop()
    {
        if (_pages.Count <= 1)
        {
            ReportNavigation(NavigationOperation.Pop, "At root", CurrentPage);
            return false;
        }

        var target = _pages[^2];
        return TryNavigate(NavigationOperation.Pop, target, () => _pages.RemoveAt(_pages.Count - 1), reversed: true);
    }

    /// <summary>Removes every page above the root.</summary>
    public bool PopToRoot()
    {
        if (_pages.Count <= 1)
        {
            ReportNavigation(NavigationOperation.PopToRoot, "At root", CurrentPage);
            return false;
        }
        return TryNavigate(NavigationOperation.PopToRoot, _pages[0],
            () => _pages.RemoveRange(1, _pages.Count - 1), reversed: true);
    }

    /// <summary>Swaps the top page for another without growing the stack.</summary>
    public bool Replace(object page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return TryNavigate(NavigationOperation.Replace, page, () =>
        {
            if (_pages.Count > 0) _pages.RemoveAt(_pages.Count - 1);
            _pages.Add(page);
        }, reversed: false);
    }

    /// <summary>Raises <see cref="Navigating"/>. Override to apply a reusable navigation policy.</summary>
    protected virtual void OnNavigating(NavigationStackEventArgs e) => Navigating?.Invoke(this, e);

    /// <summary>Raises the detailed and compatibility completion events.</summary>
    protected virtual void OnNavigated(NavigationStackEventArgs e)
    {
        NavigationCompleted?.Invoke(this, e);
        Navigated?.Invoke(this, EventArgs.Empty);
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
            var previousDepth = Depth;
            _pages.Clear();

            if (Root is { } root)
            {
                _pages.Add(root);
            }

            var from = CurrentPage;
            Update(reversed: true);
            ReportNavigation(NavigationOperation.Reset, "Completed", CurrentPage);
            OnNavigated(new NavigationStackEventArgs(NavigationOperation.Reset, from, CurrentPage, previousDepth));
        }
    }

    // The system back button and the Android back gesture arrive here. It is
    // only claimed when there is somewhere to go, so on the root it still leaves the application.
    private void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (!e.Handled && Pop())
        {
            e.Handled = true;
        }
    }

    private bool TryNavigate(NavigationOperation operation, object? target, Action mutate, bool reversed)
    {
        var args = new NavigationStackEventArgs(operation, CurrentPage, target, Depth);
        if (NavigationGuard?.Invoke(args) == false)
        {
            ReportNavigation(operation, "Rejected by guard", target);
            return false;
        }
        OnNavigating(args);
        if (args.Cancel)
        {
            ReportNavigation(operation, "Canceled", target);
            return false;
        }
        mutate();
        Update(reversed);
        ReportNavigation(operation, "Completed", target);
        OnNavigated(args);
        return true;
    }

    private void ReportNavigation(NavigationOperation operation, string outcome, object? requested) =>
        NavigationDiagnostics.Report(Name ?? nameof(NavigationStack), operation.ToString(), outcome,
            PageLabel(requested), PageLabel(CurrentPage), this, Depth);

    private static string? PageLabel(object? page) => page switch
    {
        string route => route,
        Control { Name: { Length: > 0 } name } control => $"{control.GetType().Name} #{name}",
        _ => page?.GetType().Name
    };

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
    }
}

/// <summary>A panel that slides in from the leading edge over a scrim, for top-level destinations.</summary>
[TemplatePart("PART_Scrim", typeof(Border))]
[TemplatePart("PART_Drawer", typeof(Border))]
[PseudoClasses(":open")]
public partial class NavigationDrawer : ContentControl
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
    private readonly DelegateCommand _openCommand;
    private readonly DelegateCommand _closeCommand;
    private bool _knownOpen;
    private bool _changingOpen;

    /// <summary>Creates a drawer with commands that follow its open state.</summary>
    public NavigationDrawer()
    {
        InitializeDrawerDepth();
        _openCommand = new DelegateCommand(() => Open(), () => !IsOpen);
        _closeCommand = new DelegateCommand(() => Close(), () => IsOpen);
    }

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

    /// <summary>Raised before opening or closing. Set Cancel to reject the transition.</summary>
    public event EventHandler<CancelEventArgs>? Opening;
    /// <inheritdoc cref="Opening"/>
    public event EventHandler<CancelEventArgs>? Closing;
    /// <summary>Raised after opening.</summary>
    public event EventHandler? Opened;
    /// <summary>Raised after closing.</summary>
    public event EventHandler? Closed;

    /// <summary>Opens the drawer from an MVVM command.</summary>
    public ICommand OpenCommand => _openCommand;

    /// <summary>Closes the drawer from an MVVM command.</summary>
    public ICommand CloseCommand => _closeCommand;

    /// <summary>Opens the drawer.</summary>
    public bool Open() { if (IsOpen) return true; SetCurrentValue(IsOpenProperty, true); return IsOpen; }

    /// <summary>Closes the drawer regardless of <see cref="IsDismissable"/>.</summary>
    public bool Close() { if (!IsOpen) return false; SetCurrentValue(IsOpenProperty, false); return !IsOpen; }

    /// <summary>Opens or closes the drawer, preserving an existing <see cref="IsOpen"/> binding.</summary>
    public bool Toggle() => IsOpen ? Close() : Open();

    /// <summary>Raises <see cref="Opening"/>.</summary>
    protected virtual void OnOpening(CancelEventArgs e) => Opening?.Invoke(this, e);
    /// <summary>Raises <see cref="Closing"/>.</summary>
    protected virtual void OnClosing(CancelEventArgs e) => Closing?.Invoke(this, e);
    /// <summary>Raises <see cref="Opened"/>.</summary>
    protected virtual void OnOpened() => Opened?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="Closed"/>.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(NavigationDrawer);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _focusSurface = e.NameScope.Find<Control>("PART_Drawer");
        _drawer = e.NameScope.Find<Border>("PART_Drawer");
        _pageSurface = e.NameScope.Find<Control>("PART_ContentPresenter");
        _scrimSurface = e.NameScope.Find<Border>("PART_Scrim");
        _drawerContent = e.NameScope.Find<Avalonia.Controls.Presenters.ContentPresenter>("PART_DrawerContent");

        if (e.NameScope.Find<Border>("PART_Scrim") is { } scrim)
        {
            scrim.PointerPressed += (_, args) =>
            {
                if (IsDismissable)
                {
                    Close();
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
            Close();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsOpenProperty || change.Property == DrawerWidthProperty || change.Property == PlacementProperty || change.Property == ModeProperty || change.Property == DrawerHeightProperty || change.Property == RailSizeProperty || change.Property == RailContentProperty || change.Property == BoundsProperty || change.Property == DrawerProperty)
        {
            if (change.Property == IsOpenProperty && !ApproveOpenState()) return;
            ApplyOpenState();
            if (change.Property == IsOpenProperty)
            {
                _openCommand.RaiseCanExecuteChanged();
                _closeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    private bool ApproveOpenState()
    {
        if (_changingOpen || IsOpen == _knownOpen) return true;
        var args = new CancelEventArgs();
        if (IsOpen) OnOpening(args); else OnClosing(args);
        if (args.Cancel)
        {
            _changingOpen = true;
            SetCurrentValue(IsOpenProperty, _knownOpen);
            _changingOpen = false;
            return false;
        }

        _knownOpen = IsOpen;
        if (IsOpen) BeginModalFocus(); else EndModalFocus();
        if (IsOpen) OnOpened(); else OnClosed();
        return true;
    }

    private void ApplyOpenState()
    {
        PseudoClasses.Set(":open", IsOpen);

        UpdateDrawerLayout();
    }
}

/// <summary>Arguments for an index-based selection commit.</summary>
public sealed class IndexSelectionChangedEventArgs(int previousIndex, int index) : EventArgs
{
    /// <summary>The previous index.</summary>
    public int PreviousIndex { get; } = previousIndex;
    /// <summary>The committed index.</summary>
    public int Index { get; } = index;
}

/// <summary>A strip of tabs above the content of whichever is selected. Swipe the content to move between them.</summary>
[PseudoClasses(":pills", ":enclosed")]
public partial class Tabs : TabControl
{
    /// <summary>Defines the <see cref="CanSelectIndex"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanSelectIndexProperty =
        AvaloniaProperty.Register<Tabs, Func<int, bool>?>(nameof(CanSelectIndex));

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<TabsVariant> VariantProperty =
        AvaloniaProperty.Register<Tabs, TabsVariant>(nameof(Variant), inherits: true);

    /// <summary>Where the strip is, handed down to each tab so it can draw its bar or pill on the right side.</summary>
    internal static readonly StyledProperty<Avalonia.Controls.Dock> StripPlacementProperty =
        AvaloniaProperty.Register<Tabs, Avalonia.Controls.Dock>("StripPlacement", Avalonia.Controls.Dock.Top, inherits: true);

    private static readonly IDisposable PlacementHook =
        TabStripPlacementProperty.Changed.AddClassHandler<Tabs>((tabs, change) => tabs.SetCurrentValue(StripPlacementProperty, change.GetNewValue<Avalonia.Controls.Dock>()));

    private static readonly IDisposable VariantHook =
        VariantProperty.Changed.AddClassHandler<Tabs>((tabs, _) =>
        {
            tabs.PseudoClasses.Set(":pills", tabs.Variant == TabsVariant.Pills);
            tabs.PseudoClasses.Set(":enclosed", tabs.Variant == TabsVariant.Enclosed);
        });

    private int _lastSelectedIndex = -1;

    /// <summary>The look of the strip and the selected tab: a line, pills, or an enclosed track.</summary>
    public TabsVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Creates a <see cref="Tabs"/>.</summary>
    public Tabs()
    {
        AddHandler(Avalonia.Input.InputElement.KeyDownEvent, OnHeaderKeyDown, RoutingStrategies.Tunnel);
        _ = new SwipeWatcher(this, direction => SelectIndex(SelectedIndex + direction));
        SelectionChanged += (_, _) =>
        {
            RevealSelectedHeader();
            if (SelectedIndex == _lastSelectedIndex) return;
            var previous = _lastSelectedIndex;
            _lastSelectedIndex = SelectedIndex;
            OnSelectionCommitted(new IndexSelectionChangedEventArgs(previous, SelectedIndex));
        };
    }

    /// <summary>Optional composable policy for imperative and swipe selection.</summary>
    public Func<int, bool>? CanSelectIndex
    {
        get => GetValue(CanSelectIndexProperty);
        set => SetValue(CanSelectIndexProperty, value);
    }

    /// <summary>Raised after the selected tab changes.</summary>
    public event EventHandler<IndexSelectionChangedEventArgs>? SelectionCommitted;

    /// <summary>Selects a tab by index. Returns false for an invalid or rejected index.</summary>
    public bool SelectIndex(int index)
    {
        if (!IsEffectivelyEnabled || index < 0 || index >= ItemCount || CanSelectIndex?.Invoke(index) == false) return false;
        SetCurrentValue(SelectedIndexProperty, index);
        return SelectedIndex == index;
    }

    /// <summary>Selects the next tab without moving beyond the end.</summary>
    public bool SelectNext() => SelectIndex(SelectedIndex + 1);

    /// <summary>Selects the previous tab without moving beyond the start.</summary>
    public bool SelectPrevious() => SelectIndex(SelectedIndex - 1);

    /// <summary>Raises <see cref="SelectionCommitted"/>.</summary>
    protected virtual void OnSelectionCommitted(IndexSelectionChangedEventArgs e) => SelectionCommitted?.Invoke(this, e);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Tabs);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new Tab();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<Tab>(item, out recycleKey);
}

/// <summary>One tab of a <see cref="Tabs"/>: a header in the strip and the content it selects.</summary>
[PseudoClasses(":pills", ":enclosed", ":strip-left", ":strip-right", ":strip-bottom")]
public class Tab : TabItem
{
    /// <summary>Defines the variant the tab draws itself in. It comes from the <see cref="Tabs"/> that holds it.</summary>
    public static readonly StyledProperty<TabsVariant> VariantProperty = Tabs.VariantProperty.AddOwner<Tab>();

    private static readonly StyledProperty<Avalonia.Controls.Dock> StripPlacementProperty = Tabs.StripPlacementProperty.AddOwner<Tab>();

    /// <summary>Creates a tab.</summary>
    public Tab() => UpdateStyleClasses();

    /// <summary>The variant of the tabs that hold this one, unless set here.</summary>
    public TabsVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Tab);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty || change.Property == StripPlacementProperty) UpdateStyleClasses();
    }

    private void UpdateStyleClasses()
    {
        var placement = GetValue(StripPlacementProperty);
        PseudoClasses.Set(":pills", Variant == TabsVariant.Pills);
        PseudoClasses.Set(":enclosed", Variant == TabsVariant.Enclosed);
        PseudoClasses.Set(":strip-left", placement == Avalonia.Controls.Dock.Left);
        PseudoClasses.Set(":strip-right", placement == Avalonia.Controls.Dock.Right);
        PseudoClasses.Set(":strip-bottom", placement == Avalonia.Controls.Dock.Bottom);
    }
}

/// <summary>Full-width pages shown one at a time, moved between by swiping, with dots underneath.</summary>
/// <remarks>Derives from <see cref="Avalonia.Controls.Carousel"/>, so items, selection and the transition are the framework's.</remarks>
public partial class Carousel : Avalonia.Controls.Carousel
{
    /// <summary>Defines the <see cref="ShowIndicator"/> property.</summary>
    public static readonly StyledProperty<bool> ShowIndicatorProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(ShowIndicator), true);

    /// <summary>Defines the <see cref="IsLooping"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoopingProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(IsLooping));

    /// <summary>Defines the <see cref="CanSelectIndex"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanSelectIndexProperty =
        AvaloniaProperty.Register<Carousel, Func<int, bool>?>(nameof(CanSelectIndex));

    private int _lastSelectedIndex = -1;

    /// <summary>Creates a <see cref="Carousel"/>.</summary>
    public Carousel()
    {
        _ = new SwipeWatcher(this, direction =>
        {
            if (direction > 0) MoveNext(); else MovePrevious();
        });
        SelectionChanged += (_, _) =>
        {
            if (SelectedIndex == _lastSelectedIndex) return;
            var previous = _lastSelectedIndex;
            _lastSelectedIndex = SelectedIndex;
            OnPageChanged(new IndexSelectionChangedEventArgs(previous, SelectedIndex));
        };
    }

    /// <summary>Whether the row of dots is shown.</summary>
    public bool ShowIndicator
    {
        get => GetValue(ShowIndicatorProperty);
        set => SetValue(ShowIndicatorProperty, value);
    }

    /// <summary>Whether next/previous navigation wraps at either end.</summary>
    public bool IsLooping
    {
        get => GetValue(IsLoopingProperty);
        set => SetValue(IsLoopingProperty, value);
    }

    /// <summary>Optional composable policy for imperative and swipe page selection.</summary>
    public Func<int, bool>? CanSelectIndex
    {
        get => GetValue(CanSelectIndexProperty);
        set => SetValue(CanSelectIndexProperty, value);
    }

    /// <summary>Raised after the current page changes.</summary>
    public event EventHandler<IndexSelectionChangedEventArgs>? PageChanged;

    /// <summary>Moves to a page by index. Returns false for an invalid or rejected index.</summary>
    public bool MoveTo(int index)
    {
        if (!IsEffectivelyEnabled || index < 0 || index >= ItemCount || CanSelectIndex?.Invoke(index) == false) return false;
        SetCurrentValue(SelectedIndexProperty, index);
        return SelectedIndex == index;
    }

    /// <summary>Moves forward, wrapping when <see cref="IsLooping"/> is true.</summary>
    public bool MoveNext()
    {
        var next = SelectedIndex + 1;
        if (next >= ItemCount && IsLooping) next = 0;
        return MoveTo(next);
    }

    /// <summary>Moves backward, wrapping when <see cref="IsLooping"/> is true.</summary>
    public bool MovePrevious()
    {
        var previous = SelectedIndex - 1;
        if (previous < 0 && IsLooping) previous = ItemCount - 1;
        return MoveTo(previous);
    }

    /// <summary>Raises <see cref="PageChanged"/>.</summary>
    protected virtual void OnPageChanged(IndexSelectionChangedEventArgs e) => PageChanged?.Invoke(this, e);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Carousel);
}

/// <summary>A row of dots, one per page, with the current one marked. Pressing a dot selects its page.</summary>
public partial class PageIndicator : Control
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

    /// <summary>Defines the <see cref="CanSelectIndex"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanSelectIndexProperty =
        AvaloniaProperty.Register<PageIndicator, Func<int, bool>?>(nameof(CanSelectIndex));

    /// <summary>Breathing room around the dots, which is also what makes them pressable.</summary>
    /// <summary>Creates a focusable page indicator.</summary>
    public PageIndicator() => Focusable = true;
    private const double Inset = 10;

    static PageIndicator()
    {
        AffectsRender<PageIndicator>(ModeProperty, CountProperty, SelectedIndexProperty, DotSizeProperty, SpacingProperty);
        AffectsMeasure<PageIndicator>(ModeProperty, SelectedIndexProperty, CountProperty, DotSizeProperty, SpacingProperty);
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

    /// <summary>Composable policy for pointer and imperative selection.</summary>
    public Func<int, bool>? CanSelectIndex
    {
        get => GetValue(CanSelectIndexProperty);
        set => SetValue(CanSelectIndexProperty, value);
    }

    /// <summary>Raised after a page dot is selected through the control.</summary>
    public event EventHandler<IndexSelectionChangedEventArgs>? SelectionCommitted;

    /// <summary>Selects an index through the policy.</summary>
    public bool SelectIndex(int index)
    {
        if (!IsEffectivelyEnabled || index < 0 || index >= Count || CanSelectIndex?.Invoke(index) == false || index == SelectedIndex) return false;
        var previous = SelectedIndex;
        SetCurrentValue(SelectedIndexProperty, index);
        OnSelectionCommitted(new IndexSelectionChangedEventArgs(previous, SelectedIndex));
        return true;
    }

    /// <summary>Raises <see cref="SelectionCommitted"/>.</summary>
    protected virtual void OnSelectionCommitted(IndexSelectionChangedEventArgs e) => SelectionCommitted?.Invoke(this, e);

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        // Painted across the whole bounds so the gaps between dots take a press too.
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));

        if (DrawAlternative(context)) return;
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
        Mode == PageIndicatorMode.Text ? new Size(IndicatorText().Width + Inset * 2, IndicatorText().Height + Inset * 2) : Mode == PageIndicatorMode.Progress ? new Size(140, 24) : new(Count * DotSize + Math.Max(0, Count - 1) * Spacing + Inset * 2, DotSize + Inset * 2);

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (Count == 0)
        {
            return;
        }

        if (Mode == PageIndicatorMode.Text) return;
        if (Mode == PageIndicatorMode.Progress) { e.Handled = SelectIndex(Math.Clamp((int)((e.GetPosition(this).X - Inset) / Math.Max(1, Bounds.Width - Inset * 2) * Count), 0, Count - 1)); return; }
        var index = (int)Math.Floor((e.GetPosition(this).X - Origin + Spacing / 2) / (DotSize + Spacing));
        e.Handled = SelectIndex(Math.Clamp(index, 0, Count - 1));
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
