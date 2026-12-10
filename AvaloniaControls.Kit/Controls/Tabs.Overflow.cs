using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides tabs. overflow.</summary>
public enum OverflowButtonVisibility
{
    /// <summary>Auto.</summary>
    Auto,
    /// <summary>Always.</summary>
    Always,
    /// <summary>Never.</summary>
    Never,
}
/// <summary>Provides tabs. overflow.</summary>
public partial class Tabs
{
    /// <summary>Identifies the ScrollButtons property.</summary>
    public static readonly StyledProperty<OverflowButtonVisibility> ScrollButtonsProperty = AvaloniaProperty.Register<Tabs, OverflowButtonVisibility>(nameof(ScrollButtons));
    /// <summary>Identifies the ShowHeaderScrollbar property.</summary>
    public static readonly StyledProperty<bool> ShowHeaderScrollbarProperty = AvaloniaProperty.Register<Tabs, bool>(nameof(ShowHeaderScrollbar));
    /// <summary>Provides scroll buttons.</summary>
    public OverflowButtonVisibility ScrollButtons { get => GetValue(ScrollButtonsProperty); set => SetValue(ScrollButtonsProperty, value); }
    /// <summary>Provides show header scrollbar.</summary>
    public bool ShowHeaderScrollbar { get => GetValue(ShowHeaderScrollbarProperty); set => SetValue(ShowHeaderScrollbarProperty, value); }
    private ScrollViewer? _headerScroll;
    private Avalonia.Controls.Button? _scrollPrevious, _scrollNext;

    /// <summary>Provides on apply template.</summary>
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_headerScroll is not null) _headerScroll.ScrollChanged -= HeaderScrollChanged;
        if (_scrollPrevious is not null) _scrollPrevious.Click -= ScrollPrevious;
        if (_scrollNext is not null) _scrollNext.Click -= ScrollNext;
        base.OnApplyTemplate(e);
        _headerScroll = e.NameScope.Find<ScrollViewer>("PART_HeaderScroll");
        _scrollPrevious = e.NameScope.Find<Avalonia.Controls.Button>("PART_ScrollPrevious");
        _scrollNext = e.NameScope.Find<Avalonia.Controls.Button>("PART_ScrollNext");
        if (_headerScroll is not null) _headerScroll.ScrollChanged += HeaderScrollChanged;
        if (_scrollPrevious is not null) _scrollPrevious.Click += ScrollPrevious;
        if (_scrollNext is not null) _scrollNext.Click += ScrollNext;
        UpdateHeaderOverflow();
    }
    private void HeaderScrollChanged(object? sender, ScrollChangedEventArgs e) => UpdateHeaderOverflow();
    private void ScrollPrevious(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => ScrollHeaders(-1);
    private void ScrollNext(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => ScrollHeaders(1);
    /// <summary>Provides scroll headers.</summary>
    public void ScrollHeaders(int direction)
    {
        if (_headerScroll is null) return;
        var vertical = TabStripPlacement is Dock.Left or Dock.Right;
        var delta = direction * Math.Max(40, (vertical ? _headerScroll.Viewport.Height : _headerScroll.Viewport.Width) * 0.75);
        _headerScroll.Offset += vertical ? new Vector(0, delta) : new Vector(delta, 0);
    }
    private void UpdateHeaderOverflow()
    {
        if (_headerScroll is null) return;
        var vertical = TabStripPlacement is Dock.Left or Dock.Right;
        _headerScroll.HorizontalScrollBarVisibility = !vertical && !IsFitted ? (ShowHeaderScrollbar ? ScrollBarVisibility.Auto : ScrollBarVisibility.Hidden) : ScrollBarVisibility.Disabled;
        _headerScroll.VerticalScrollBarVisibility = vertical ? (ShowHeaderScrollbar ? ScrollBarVisibility.Auto : ScrollBarVisibility.Hidden) : ScrollBarVisibility.Disabled;
        var extent = vertical ? _headerScroll.Extent.Height : _headerScroll.Extent.Width;
        var viewport = vertical ? _headerScroll.Viewport.Height : _headerScroll.Viewport.Width;
        var offset = vertical ? _headerScroll.Offset.Y : _headerScroll.Offset.X;
        PseudoClasses.Set(":header-overflow", ScrollButtons == OverflowButtonVisibility.Always || ScrollButtons == OverflowButtonVisibility.Auto && extent > viewport + 1);
        if (_scrollPrevious is not null) _scrollPrevious.IsEnabled = offset > 0;
        if (_scrollNext is not null) _scrollNext.IsEnabled = offset + viewport < extent - 1;
    }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsFittedProperty || change.Property == ScrollButtonsProperty || change.Property == ShowHeaderScrollbarProperty || change.Property == TabStripPlacementProperty) UpdateHeaderOverflow();
    }
    /// <summary>Provides reveal selected header.</summary>
    public void RevealSelectedHeader() => Dispatcher.UIThread.Post(() => ContainerFromIndex(SelectedIndex)?.BringIntoView(), DispatcherPriority.Loaded);
}
