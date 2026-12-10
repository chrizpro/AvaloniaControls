using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A composition surface with an observable collection and optional external source.</summary>
public abstract class CompositionItemsControl : UserControl
{
    /// <summary>Identifies the ItemsSource property.</summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty = AvaloniaProperty.Register<CompositionItemsControl, IEnumerable?>(nameof(ItemsSource));
    /// <summary>Identifies the ItemTemplate property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty = AvaloniaProperty.Register<CompositionItemsControl, IDataTemplate?>(nameof(ItemTemplate));
    /// <summary>Provides items source.</summary>
    public IEnumerable? ItemsSource { get => GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    /// <summary>Provides item template.</summary>
    public IDataTemplate? ItemTemplate { get => GetValue(ItemTemplateProperty); set => SetValue(ItemTemplateProperty, value); }
    /// <summary>Provides items.</summary>
    public ObservableCollection<object> Items { get; } = [];
    /// <summary>Provides source items.</summary>
    protected IReadOnlyList<object> SourceItems => ItemsSource?.Cast<object>().ToArray() ?? Items.ToArray();
    private INotifyCollectionChanged? _observedSource;
    /// <summary>Provides composition items control.</summary>
    protected CompositionItemsControl()
    {
        Items.CollectionChanged += (_, _) => OnItemsChanged();
        AttachedToVisualTree += (_, _) => ObserveSource();
        DetachedFromVisualTree += (_, _) => { if (_observedSource is not null) _observedSource.CollectionChanged -= SourceChanged; _observedSource = null; };
    }
    /// <summary>Provides on items changed.</summary>
    protected abstract void OnItemsChanged();
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ItemsSourceProperty) ObserveSource(); }
    private void ObserveSource()
    {
        if (_observedSource is not null) _observedSource.CollectionChanged -= SourceChanged;
        _observedSource = ItemsSource as INotifyCollectionChanged;
        if (_observedSource is not null) _observedSource.CollectionChanged += SourceChanged;
        OnItemsChanged();
    }
    private void SourceChanged(object? sender, NotifyCollectionChangedEventArgs e) => OnItemsChanged();
}

/// <summary>An overlapping group of avatars with a visible overflow count.</summary>
public class AvatarGroup : CompositionItemsControl
{
    /// <summary>Identifies the MaxVisible property.</summary>
    public static readonly StyledProperty<int> MaxVisibleProperty = AvaloniaProperty.Register<AvatarGroup, int>(nameof(MaxVisible), 4, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Identifies the Overlap property.</summary>
    public static readonly StyledProperty<double> OverlapProperty = AvaloniaProperty.Register<AvatarGroup, double>(nameof(Overlap), 10, coerce: (_, value) => Math.Max(0, value));
    /// <summary>Identifies the TotalCount property.</summary>
    public static readonly StyledProperty<int?> TotalCountProperty = AvaloniaProperty.Register<AvatarGroup, int?>(nameof(TotalCount));
    /// <summary>Provides max visible.</summary>
    public int MaxVisible { get => GetValue(MaxVisibleProperty); set => SetValue(MaxVisibleProperty, value); }
    /// <summary>Provides overlap.</summary>
    public double Overlap { get => GetValue(OverlapProperty); set => SetValue(OverlapProperty, value); }
    /// <summary>Provides total count.</summary>
    public int? TotalCount { get => GetValue(TotalCountProperty); set => SetValue(TotalCountProperty, value); }
    /// <summary>Provides surplus formatter.</summary>
    public Func<int, object>? SurplusFormatter { get; set; }
    private readonly StackPanel _avatars = new() { Orientation = Avalonia.Layout.Orientation.Horizontal };
    /// <summary>Provides avatar group.</summary>
    public AvatarGroup()
    {
        Content = _avatars;
    }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ItemsSourceProperty || change.Property == MaxVisibleProperty || change.Property == OverlapProperty || change.Property == TotalCountProperty || change.Property == ItemTemplateProperty) Rebuild(); }
    private void Rebuild()
    {
        _avatars.Children.Clear(); var visible = SourceItems.Take(MaxVisible).ToArray();
        foreach (var item in visible)
        {
            var avatar = item as Control ?? ItemTemplate?.Build(item) ?? new Avatar { Content = item };
            avatar.Margin = new Thickness(_avatars.Children.Count > 0 ? -Overlap : 0, 0, 0, 0); _avatars.Children.Add(avatar);
        }
        var surplus = Math.Max(SourceItems.Count, TotalCount ?? 0) - visible.Length;
        if (surplus > 0)
        {
            var avatar = new Avatar { Content = SurplusFormatter?.Invoke(surplus) ?? $"+{surplus}", Margin = new Thickness(-Overlap, 0, 0, 0) };
            Avalonia.Automation.AutomationProperties.SetName(avatar, $"{surplus} more people"); _avatars.Children.Add(avatar);
        }
    }
    /// <summary>Provides on items changed.</summary>
    protected override void OnItemsChanged() => Rebuild();
}

/// <summary>A badge anchored to any child; empty badges can be rendered as dots.</summary>
public class BadgeDecorator : UserControl
{
    /// <summary>Identifies the ChildContent property.</summary>
    public static readonly StyledProperty<object?> ChildContentProperty = AvaloniaProperty.Register<BadgeDecorator, object?>(nameof(ChildContent));
    /// <summary>Identifies the BadgeContent property.</summary>
    public static readonly StyledProperty<object?> BadgeContentProperty = AvaloniaProperty.Register<BadgeDecorator, object?>(nameof(BadgeContent));
    /// <summary>Identifies the IsBadgeVisible property.</summary>
    public static readonly StyledProperty<bool> IsBadgeVisibleProperty = AvaloniaProperty.Register<BadgeDecorator, bool>(nameof(IsBadgeVisible), true);
    /// <summary>Identifies the BadgeHorizontalAlignment property.</summary>
    public static readonly StyledProperty<Avalonia.Layout.HorizontalAlignment> BadgeHorizontalAlignmentProperty = AvaloniaProperty.Register<BadgeDecorator, Avalonia.Layout.HorizontalAlignment>(nameof(BadgeHorizontalAlignment), Avalonia.Layout.HorizontalAlignment.Right);
    /// <summary>Identifies the BadgeVerticalAlignment property.</summary>
    public static readonly StyledProperty<Avalonia.Layout.VerticalAlignment> BadgeVerticalAlignmentProperty = AvaloniaProperty.Register<BadgeDecorator, Avalonia.Layout.VerticalAlignment>(nameof(BadgeVerticalAlignment), Avalonia.Layout.VerticalAlignment.Top);
    /// <summary>Provides child content.</summary>
    public object? ChildContent { get => GetValue(ChildContentProperty); set => SetValue(ChildContentProperty, value); }
    /// <summary>Provides badge content.</summary>
    public object? BadgeContent { get => GetValue(BadgeContentProperty); set => SetValue(BadgeContentProperty, value); }
    /// <summary>Provides is badge visible.</summary>
    public bool IsBadgeVisible { get => GetValue(IsBadgeVisibleProperty); set => SetValue(IsBadgeVisibleProperty, value); }
    /// <summary>Provides badge horizontal alignment.</summary>
    public Avalonia.Layout.HorizontalAlignment BadgeHorizontalAlignment { get => GetValue(BadgeHorizontalAlignmentProperty); set => SetValue(BadgeHorizontalAlignmentProperty, value); }
    /// <summary>Provides badge vertical alignment.</summary>
    public Avalonia.Layout.VerticalAlignment BadgeVerticalAlignment { get => GetValue(BadgeVerticalAlignmentProperty); set => SetValue(BadgeVerticalAlignmentProperty, value); }
    private readonly ContentControl _child = new();
    private readonly Badge _badge = new() { MinWidth = 10, MinHeight = 10, IsHitTestVisible = false };
    /// <summary>Provides badge decorator.</summary>
    public BadgeDecorator() { var panel = new Panel(); panel.Children.Add(_child); panel.Children.Add(_badge); Content = panel; Update(); }
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); Update(); }
    private void Update() { _child.Content = ChildContent; _badge.Content = BadgeContent; _badge.IsVisible = IsBadgeVisible; _badge.HorizontalAlignment = BadgeHorizontalAlignment; _badge.VerticalAlignment = BadgeVerticalAlignment; }
}

/// <summary>A set of adjacent buttons sharing size and visual treatment.</summary>
public class ButtonGroup : CompositionItemsControl
{
    /// <summary>Identifies the Size property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<ButtonGroup, ControlSize>(nameof(Size), ControlSize.Medium);
    /// <summary>Identifies the Variant property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty = AvaloniaProperty.Register<ButtonGroup, ButtonVariant>(nameof(Variant), ButtonVariant.Outlined);
    /// <summary>Identifies the Orientation property.</summary>
    public static readonly StyledProperty<Avalonia.Layout.Orientation> OrientationProperty = AvaloniaProperty.Register<ButtonGroup, Avalonia.Layout.Orientation>(nameof(Orientation));
    /// <summary>Provides size.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>Provides variant.</summary>
    public ButtonVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    /// <summary>Provides orientation.</summary>
    public Avalonia.Layout.Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    private readonly StackPanel _buttons = new();
    /// <summary>Provides button group.</summary>
    public ButtonGroup() => Content = _buttons;
    /// <summary>Provides on property changed.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ItemsSourceProperty || change.Property == SizeProperty || change.Property == VariantProperty || change.Property == OrientationProperty) Rebuild(); }
    private void Rebuild()
    {
        _buttons.Children.Clear(); _buttons.Orientation = Orientation;
        foreach (var item in SourceItems)
        {
            var button = item as Button ?? new Button { Content = item };
            button.SetCurrentValue(Button.SizeProperty, Size); button.SetCurrentValue(Button.VariantProperty, Variant);
            button.CornerRadius = new CornerRadius(0); _buttons.Children.Add(button);
        }
        if (_buttons.Children.OfType<Button>().ToArray() is { Length: > 0 } buttons)
        {
            buttons[0].CornerRadius = Orientation == Avalonia.Layout.Orientation.Horizontal ? new CornerRadius(6, 0, 0, 6) : new CornerRadius(6, 6, 0, 0);
            buttons[^1].CornerRadius = buttons.Length == 1 ? new CornerRadius(6) : Orientation == Avalonia.Layout.Orientation.Horizontal ? new CornerRadius(0, 6, 6, 0) : new CornerRadius(0, 0, 6, 6);
        }
    }
    /// <summary>Provides on items changed.</summary>
    protected override void OnItemsChanged() => Rebuild();
}
