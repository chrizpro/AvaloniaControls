using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides navigation drawer. depth.</summary>
public enum NavigationDrawerMode
{
    /// <summary>Overlay.</summary>
    Overlay,
    /// <summary>Persistent.</summary>
    Persistent,
    /// <summary>Permanent.</summary>
    Permanent,
    /// <summary>Rail.</summary>
    Rail,
}
/// <summary>Provides navigation drawer. depth.</summary>
public partial class NavigationDrawer
{
    /// <summary>Identifies the Placement property.</summary>
    public static readonly StyledProperty<Dock> PlacementProperty = AvaloniaProperty.Register<NavigationDrawer, Dock>(nameof(Placement), Dock.Left);
    /// <summary>Identifies the Mode property.</summary>
    public static readonly StyledProperty<NavigationDrawerMode> ModeProperty = AvaloniaProperty.Register<NavigationDrawer, NavigationDrawerMode>(nameof(Mode));
    /// <summary>Identifies the DrawerHeight property.</summary>
    public static readonly StyledProperty<double> DrawerHeightProperty = AvaloniaProperty.Register<NavigationDrawer, double>(nameof(DrawerHeight), 280, coerce: (_, value) => Math.Max(80, value));
    /// <summary>Identifies the RailSize property.</summary>
    public static readonly StyledProperty<double> RailSizeProperty = AvaloniaProperty.Register<NavigationDrawer, double>(nameof(RailSize), 64, coerce: (_, value) => Math.Max(0, value));
    /// <summary>Identifies the RailContent property.</summary>
    public static readonly StyledProperty<object?> RailContentProperty = AvaloniaProperty.Register<NavigationDrawer, object?>(nameof(RailContent));
    /// <summary>Provides placement.</summary>
    public Dock Placement { get => GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }
    /// <summary>Provides mode.</summary>
    public NavigationDrawerMode Mode { get => GetValue(ModeProperty); set => SetValue(ModeProperty, value); }
    /// <summary>Provides drawer height.</summary>
    public double DrawerHeight { get => GetValue(DrawerHeightProperty); set => SetValue(DrawerHeightProperty, value); }
    /// <summary>Provides rail size.</summary>
    public double RailSize { get => GetValue(RailSizeProperty); set => SetValue(RailSizeProperty, value); }
    /// <summary>Provides rail content.</summary>
    public object? RailContent { get => GetValue(RailContentProperty); set => SetValue(RailContentProperty, value); }
    /// <summary>Provides responsive breakpoint.</summary>
    public double? ResponsiveBreakpoint { get; set; }
    /// <summary>Provides enable swipe.</summary>
    public bool EnableSwipe { get; set; }
    private Control? _pageSurface;
    private Border? _scrimSurface;
    private Avalonia.Controls.Presenters.ContentPresenter? _drawerContent;
    private Point? _swipeStart;
    private NavigationDrawerMode EffectiveMode => ResponsiveBreakpoint is { } breakpoint && Bounds.Width < breakpoint ? NavigationDrawerMode.Overlay : Mode;
    private void InitializeDrawerDepth()
    {
        PointerPressed += (_, e) => { if (EnableSwipe && IsEffectivelyEnabled) _swipeStart = e.GetPosition(this); };
        PointerReleased += (_, e) =>
        {
            if (_swipeStart is not { } start) return; _swipeStart = null;
            var end = e.GetPosition(this);
            var nearEdge = Placement switch { Dock.Left => start.X < 24, Dock.Right => start.X > Bounds.Width - 24, Dock.Top => start.Y < 24, _ => start.Y > Bounds.Height - 24 };
            var distance = Placement switch { Dock.Left => end.X - start.X, Dock.Right => start.X - end.X, Dock.Top => end.Y - start.Y, _ => start.Y - end.Y };
            if (!IsOpen && nearEdge && distance > 48) { Open(); e.Handled = true; }
            else if (IsOpen && IsDismissable && distance < -48) { Close(); e.Handled = true; }
        };
    }
    private void UpdateDrawerLayout()
    {
        if (_drawer is null) return;
        var mode = EffectiveMode; var open = IsOpen || mode == NavigationDrawerMode.Permanent;
        if (mode == NavigationDrawerMode.Overlay && IsOpen) BeginModalFocus();
        else _modalFocus.Close(null, false);
        var rail = mode == NavigationDrawerMode.Rail && !open;
        var horizontal = Placement is Dock.Left or Dock.Right;
        var dimension = rail ? RailSize : horizontal ? DrawerWidth : DrawerHeight;
        _drawer.Width = horizontal ? dimension : double.NaN; _drawer.Height = horizontal ? double.NaN : dimension;
        _drawer.HorizontalAlignment = horizontal ? Placement == Dock.Left ? HorizontalAlignment.Left : HorizontalAlignment.Right : HorizontalAlignment.Stretch;
        _drawer.VerticalAlignment = horizontal ? VerticalAlignment.Stretch : Placement == Dock.Top ? VerticalAlignment.Top : VerticalAlignment.Bottom;
        var offset = open || rail ? 0 : dimension + 32;
        if (Placement is Dock.Left or Dock.Top) offset = -offset;
        _drawer.RenderTransform = TransformOperations.Parse($"translate{(horizontal ? "X" : "Y")}({offset.ToString(System.Globalization.CultureInfo.InvariantCulture)}px)");
        if (_scrimSurface is not null) { _scrimSurface.IsVisible = mode == NavigationDrawerMode.Overlay; _scrimSurface.IsHitTestVisible = mode == NavigationDrawerMode.Overlay && open; }
        if (_pageSurface is not null)
        {
            var inset = mode != NavigationDrawerMode.Overlay && (open || rail) ? dimension : 0;
            _pageSurface.Margin = Placement switch { Dock.Left => new(inset, 0, 0, 0), Dock.Right => new(0, 0, inset, 0), Dock.Top => new(0, inset, 0, 0), _ => new(0, 0, 0, inset) };
        }
        if (_drawerContent is not null) _drawerContent.SetCurrentValue(Avalonia.Controls.Presenters.ContentPresenter.ContentProperty, rail ? RailContent : Drawer);
    }
}
