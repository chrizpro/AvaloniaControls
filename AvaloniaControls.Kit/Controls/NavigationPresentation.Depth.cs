using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides navigation presentation. depth.</summary>
public enum BottomNavigationLabelPolicy
{
    /// <summary>Always.</summary>
    Always,
    /// <summary>SelectedOnly.</summary>
    SelectedOnly,
    /// <summary>Never.</summary>
    Never,
}
/// <summary>Provides navigation presentation. depth.</summary>
public partial class BottomNavigation
{
    /// <summary>Identifies the LabelPolicy property.</summary>
    public static readonly StyledProperty<BottomNavigationLabelPolicy> LabelPolicyProperty = AvaloniaProperty.Register<BottomNavigation, BottomNavigationLabelPolicy>(nameof(LabelPolicy), inherits: true);
    /// <summary>Provides label policy.</summary>
    public BottomNavigationLabelPolicy LabelPolicy { get => GetValue(LabelPolicyProperty); set => SetValue(LabelPolicyProperty, value); }
}
/// <summary>Provides navigation presentation. depth.</summary>
public partial class BottomNavigationItem
{
    /// <summary>Identifies the LabelPolicy property.</summary>
    public static readonly StyledProperty<BottomNavigationLabelPolicy> LabelPolicyProperty = BottomNavigation.LabelPolicyProperty.AddOwner<BottomNavigationItem>();
    /// <summary>Provides label policy.</summary>
    public BottomNavigationLabelPolicy LabelPolicy { get => GetValue(LabelPolicyProperty); set => SetValue(LabelPolicyProperty, value); }
    private void UpdateLabelPolicy()
    {
        PseudoClasses.Set(":label-hidden", LabelPolicy == BottomNavigationLabelPolicy.Never || LabelPolicy == BottomNavigationLabelPolicy.SelectedOnly && !IsSelected);
        if (Label is { } label) Avalonia.Automation.AutomationProperties.SetName(this, label);
    }
}
/// <summary>Provides navigation presentation. depth.</summary>
public partial class TopAppBar
{
    /// <summary>Identifies the ScrollSource property.</summary>
    public static readonly StyledProperty<ScrollViewer?> ScrollSourceProperty = AvaloniaProperty.Register<TopAppBar, ScrollViewer?>(nameof(ScrollSource));
    /// <summary>Identifies the ElevateOnScroll property.</summary>
    public static readonly StyledProperty<bool> ElevateOnScrollProperty = AvaloniaProperty.Register<TopAppBar, bool>(nameof(ElevateOnScroll), true);
    /// <summary>Identifies the HideOnScroll property.</summary>
    public static readonly StyledProperty<bool> HideOnScrollProperty = AvaloniaProperty.Register<TopAppBar, bool>(nameof(HideOnScroll));
    /// <summary>Provides scroll source.</summary>
    public ScrollViewer? ScrollSource { get => GetValue(ScrollSourceProperty); set => SetValue(ScrollSourceProperty, value); }
    /// <summary>Provides elevate on scroll.</summary>
    public bool ElevateOnScroll { get => GetValue(ElevateOnScrollProperty); set => SetValue(ElevateOnScrollProperty, value); }
    /// <summary>Provides hide on scroll.</summary>
    public bool HideOnScroll { get => GetValue(HideOnScrollProperty); set => SetValue(HideOnScrollProperty, value); }
    private ScrollViewer? _observedScroll;
    private double _previousOffset;
    private void ObserveScrollSource()
    {
        if (_observedScroll is not null) _observedScroll.ScrollChanged -= SourceScrollChanged;
        _observedScroll = ScrollSource;
        if (_observedScroll is not null) { _previousOffset = _observedScroll.Offset.Y; _observedScroll.ScrollChanged += SourceScrollChanged; }
    }
    private void SourceScrollChanged(object? sender, ScrollChangedEventArgs args)
    {
        if (_observedScroll is not { } source) return;
        var offset = source.Offset.Y;
        if (ElevateOnScroll) SetCurrentValue(IsElevatedProperty, offset > 1);
        if (HideOnScroll && Math.Abs(offset - _previousOffset) > 2)
        { Opacity = offset > _previousOffset && offset > Bounds.Height ? 0 : 1; IsHitTestVisible = Opacity > 0; }
        _previousOffset = offset;
    }
    private void UpdateBarPresentation(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ScrollSourceProperty) ObserveScrollSource();
        if (change.Property == HideOnScrollProperty && !HideOnScroll) { Opacity = 1; IsHitTestVisible = true; }
    }
    /// <summary>Provides on attached to visual tree.</summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); ObserveScrollSource(); }
    /// <summary>Provides on detached from visual tree.</summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { if (_observedScroll is not null) _observedScroll.ScrollChanged -= SourceScrollChanged; _observedScroll = null; base.OnDetachedFromVisualTree(e); }
}
/// <summary>Provides navigation presentation. depth.</summary>
public partial class Steps
{
    private Grid? _stepLayout;
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    { base.OnApplyTemplate(e); _stepLayout = e.NameScope.Find<Grid>("PART_Layout"); UpdateStepLayout(); }
    private void UpdateStepLayout()
    { if (_stepLayout is not null) { _stepLayout.ColumnDefinitions = new ColumnDefinitions(IsVertical ? "Auto,*" : "*"); _stepLayout.RowDefinitions = new RowDefinitions(IsVertical ? "*" : "Auto,*"); } }
    /// <summary>Identifies the IsVertical property.</summary>
    public static readonly StyledProperty<bool> IsVerticalProperty = AvaloniaProperty.Register<Steps, bool>(nameof(IsVertical), inherits: true);
    /// <summary>Provides is vertical.</summary>
    public bool IsVertical { get => GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }
}
/// <summary>Provides navigation presentation. depth.</summary>
public partial class StepItem
{
    private Grid? _stepItemLayout;
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    { base.OnApplyTemplate(e); _stepItemLayout = e.NameScope.Find<Grid>("PART_StepLayout"); UpdateStepItemLayout(); }
    private void UpdateStepItemLayout()
    { if (_stepItemLayout is not null) { _stepItemLayout.ColumnDefinitions = new ColumnDefinitions(IsVertical ? "30,*" : "Auto,Auto,*"); _stepItemLayout.RowDefinitions = new RowDefinitions(IsVertical ? "Auto,*" : "*"); } }
    /// <summary>Identifies the IsVertical property.</summary>
    public static readonly StyledProperty<bool> IsVerticalProperty = Steps.IsVerticalProperty.AddOwner<StepItem>();
    /// <summary>Provides is vertical.</summary>
    public bool IsVertical { get => GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }
}
