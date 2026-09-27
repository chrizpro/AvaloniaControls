using System.Windows.Input;
#pragma warning disable CS1591 // Public surface is summarized per control; detailed API docs follow with the mobile documentation pass.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A mobile screen header with navigation, title, and action slots.</summary>
[PseudoClasses(":elevated", ":has-navigation", ":has-actions")]
public class TopAppBar : ContentControl
{
    public static readonly StyledProperty<object?> NavigationContentProperty = AvaloniaProperty.Register<TopAppBar, object?>(nameof(NavigationContent));
    public static readonly StyledProperty<object?> ActionsProperty = AvaloniaProperty.Register<TopAppBar, object?>(nameof(Actions));
    public static readonly StyledProperty<bool> IsElevatedProperty = AvaloniaProperty.Register<TopAppBar, bool>(nameof(IsElevated));
    public object? NavigationContent { get => GetValue(NavigationContentProperty); set => SetValue(NavigationContentProperty, value); }
    public object? Actions { get => GetValue(ActionsProperty); set => SetValue(ActionsProperty, value); }
    public bool IsElevated { get => GetValue(IsElevatedProperty); set => SetValue(IsElevatedProperty, value); }
    protected override Type StyleKeyOverride => typeof(TopAppBar);
    public TopAppBar() => UpdateStates();
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); UpdateStates(); }
    private void UpdateStates() { PseudoClasses.Set(":elevated", IsElevated); PseudoClasses.Set(":has-navigation", NavigationContent is not null); PseudoClasses.Set(":has-actions", Actions is not null); }
}

/// <summary>A thumb-reachable selector for three to five primary destinations.</summary>
public class BottomNavigation : ListBox
{
    protected override Type StyleKeyOverride => typeof(BottomNavigation);
}

/// <summary>One destination in a <see cref="BottomNavigation"/>.</summary>
[PseudoClasses(":has-badge")]
public class BottomNavigationItem : ListBoxItem
{
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<BottomNavigationItem, object?>(nameof(Icon));
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<BottomNavigationItem, string?>(nameof(Label));
    public static readonly StyledProperty<string?> BadgeProperty = AvaloniaProperty.Register<BottomNavigationItem, string?>(nameof(Badge));
    public object? Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    public string? Badge { get => GetValue(BadgeProperty); set => SetValue(BadgeProperty, value); }
    protected override Type StyleKeyOverride => typeof(BottomNavigationItem);
    public BottomNavigationItem() => UpdateStates();
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == BadgeProperty) UpdateStates(); }
    private void UpdateStates() => PseudoClasses.Set(":has-badge", !string.IsNullOrWhiteSpace(Badge));
}

/// <summary>A high-emphasis mobile action that can collapse to its icon.</summary>
[PseudoClasses(":extended")]
public class FloatingActionButton : Button
{
    public static readonly StyledProperty<bool> IsExtendedProperty = AvaloniaProperty.Register<FloatingActionButton, bool>(nameof(IsExtended), true);
    public bool IsExtended { get => GetValue(IsExtendedProperty); set => SetValue(IsExtendedProperty, value); }
    protected override Type StyleKeyOverride => typeof(FloatingActionButton);
    public FloatingActionButton() { Shape = ButtonShape.Pill; Size = ControlSize.Large; UpdateStates(); }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == IsExtendedProperty) UpdateStates(); }
    private void UpdateStates() => PseudoClasses.Set(":extended", IsExtended);
}

public enum SwipeRevealSide { None, Leading, Trailing }

/// <summary>A mobile row that exposes contextual actions from either edge.</summary>
[PseudoClasses(":leading", ":trailing")]
public class SwipeActionRow : ContentControl
{
    public static readonly StyledProperty<object?> LeadingActionsProperty = AvaloniaProperty.Register<SwipeActionRow, object?>(nameof(LeadingActions));
    public static readonly StyledProperty<object?> TrailingActionsProperty = AvaloniaProperty.Register<SwipeActionRow, object?>(nameof(TrailingActions));
    public static readonly StyledProperty<SwipeRevealSide> RevealSideProperty = AvaloniaProperty.Register<SwipeActionRow, SwipeRevealSide>(nameof(RevealSide), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    public object? LeadingActions { get => GetValue(LeadingActionsProperty); set => SetValue(LeadingActionsProperty, value); }
    public object? TrailingActions { get => GetValue(TrailingActionsProperty); set => SetValue(TrailingActionsProperty, value); }
    public SwipeRevealSide RevealSide { get => GetValue(RevealSideProperty); set => SetValue(RevealSideProperty, value); }
    private Point? _start;
    private bool _swiping;
    protected override Type StyleKeyOverride => typeof(SwipeActionRow);
    public SwipeActionRow() => UpdateStates();
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == RevealSideProperty) UpdateStates(); }
    protected override void OnPointerPressed(PointerPressedEventArgs e) { base.OnPointerPressed(e); _start = e.GetPosition(this); _swiping = false; }
    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (_start is not { } start) return; var delta = e.GetPosition(this) - start; if (!_swiping && Math.Abs(delta.X) > 12 && Math.Abs(delta.X) > Math.Abs(delta.Y)) { _swiping = true; e.Pointer.Capture(this); } if (_swiping) { RevealSide = delta.X > 0 ? SwipeRevealSide.Leading : SwipeRevealSide.Trailing; e.Handled = true; } }
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); if (_swiping) e.Handled = true; _start = null; _swiping = false; if (e.Pointer.Captured == this) e.Pointer.Capture(null); }
    private void UpdateStates() { PseudoClasses.Set(":leading", RevealSide == SwipeRevealSide.Leading); PseudoClasses.Set(":trailing", RevealSide == SwipeRevealSide.Trailing); }
}

/// <summary>A touch surface that converts a downward pull into a refresh command.</summary>
[PseudoClasses(":pulling", ":refreshing")]
public class PullToRefresh : ContentControl
{
    public static readonly StyledProperty<bool> IsRefreshingProperty = AvaloniaProperty.Register<PullToRefresh, bool>(nameof(IsRefreshing), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    public static readonly StyledProperty<double> ThresholdProperty = AvaloniaProperty.Register<PullToRefresh, double>(nameof(Threshold), 72d);
    public static readonly StyledProperty<double> PullProgressProperty = AvaloniaProperty.Register<PullToRefresh, double>(nameof(PullProgress));
    public static readonly StyledProperty<ICommand?> RefreshCommandProperty = AvaloniaProperty.Register<PullToRefresh, ICommand?>(nameof(RefreshCommand));
    private Point? _start;
    private bool _pulling;
    public bool IsRefreshing { get => GetValue(IsRefreshingProperty); set => SetValue(IsRefreshingProperty, value); }
    public double Threshold { get => GetValue(ThresholdProperty); set => SetValue(ThresholdProperty, value); }
    public double PullProgress { get => GetValue(PullProgressProperty); private set => SetValue(PullProgressProperty, value); }
    public ICommand? RefreshCommand { get => GetValue(RefreshCommandProperty); set => SetValue(RefreshCommandProperty, value); }
    protected override Type StyleKeyOverride => typeof(PullToRefresh);
    protected override void OnPointerPressed(PointerPressedEventArgs e) { base.OnPointerPressed(e); if (!IsRefreshing) { _start = e.GetPosition(this); _pulling = false; } }
    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (_start is not { } start) return; var delta = e.GetPosition(this) - start; if (!_pulling && delta.Y > 12 && delta.Y > Math.Abs(delta.X)) { _pulling = true; e.Pointer.Capture(this); } if (_pulling) { PullProgress = Math.Clamp(delta.Y / Math.Max(1, Threshold), 0, 1); e.Handled = true; } }
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); if (_pulling && PullProgress >= 1) RequestRefresh(); if (_pulling) e.Handled = true; _start = null; _pulling = false; PullProgress = 0; if (e.Pointer.Captured == this) e.Pointer.Capture(null); }
    public void RequestRefresh() { if (IsRefreshing || RefreshCommand?.CanExecute(null) == false) return; IsRefreshing = true; RefreshCommand?.Execute(null); }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); PseudoClasses.Set(":pulling", PullProgress > 0); PseudoClasses.Set(":refreshing", IsRefreshing); }
}

#pragma warning restore CS1591
