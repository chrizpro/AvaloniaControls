using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Carries the breadcrumb that was pressed.</summary>
public sealed class BreadcrumbEventArgs(object? item, int index) : EventArgs
{
    /// <summary>The item behind the crumb.</summary>
    public object? Item { get; } = item;

    /// <summary>Its position, from the root.</summary>
    public int Index { get; } = index;
}

/// <summary>
/// The path from the root to the current page, each step a link back to it. The last crumb is the
/// current page and is not a link.
/// </summary>
/// <remarks>
/// A long path collapses its middle to <c>…</c> once it has more than <see cref="MaxItems"/>
/// crumbs, keeping the root and the most recent; pressing the ellipsis shows the rest.
/// </remarks>
public partial class Breadcrumb : ItemsControl
{
    /// <summary>Defines the <see cref="SeparatorTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> SeparatorTemplateProperty = AvaloniaProperty.Register<Breadcrumb, Avalonia.Controls.Templates.IDataTemplate?>(nameof(SeparatorTemplate), null, inherits: true);
    /// <summary>Template used to render the separator.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? SeparatorTemplate { get => GetValue(SeparatorTemplateProperty); set => SetValue(SeparatorTemplateProperty, value); }

    /// <summary>Defines the <see cref="CollapsedLabel"/> property.</summary>
    public static readonly StyledProperty<string> CollapsedLabelProperty = AvaloniaProperty.Register<Breadcrumb, string>(nameof(CollapsedLabel), "…", inherits: true);
    /// <summary>Label of the collapsed-middle expansion affordance.</summary>
    public string CollapsedLabel { get => GetValue(CollapsedLabelProperty); set => SetValue(CollapsedLabelProperty, value); }

    /// <summary>Defines the <see cref="Separator"/> property.</summary>
    public static readonly StyledProperty<object?> SeparatorProperty =
        AvaloniaProperty.Register<Breadcrumb, object?>(nameof(Separator), "/");

    /// <summary>Defines the <see cref="MaxItems"/> property.</summary>
    public static readonly StyledProperty<int> MaxItemsProperty =
        AvaloniaProperty.Register<Breadcrumb, int>(nameof(MaxItems), coerce: (_, v) => v <= 0 ? 0 : Math.Max(2, v));

    /// <summary>Defines the <see cref="IsExpanded"/> property.</summary>
    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<Breadcrumb, bool>(nameof(IsExpanded), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<Breadcrumb, ICommand?>(nameof(Command));

    /// <summary>Creates a <see cref="Breadcrumb"/>.</summary>
    public Breadcrumb()
    {
        AddHandler(Avalonia.Controls.Button.ClickEvent, OnCrumbClick, RoutingStrategies.Bubble);
        Items.CollectionChanged += (_, _) => SyncAll();
    }

    /// <summary>Raised when a crumb other than the current page is pressed.</summary>
    public event EventHandler<BreadcrumbEventArgs>? ItemInvoked;

    /// <summary>What sits between crumbs. A slash by default; a chevron (<c>›</c>) is the other common choice.</summary>
    public object? Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }

    /// <summary>How many crumbs show before the middle collapses. Zero, the default, never collapses.</summary>
    public int MaxItems
    {
        get => GetValue(MaxItemsProperty);
        set => SetValue(MaxItemsProperty, value);
    }

    /// <summary>Whether a collapsed path has been expanded. Set by pressing the ellipsis.</summary>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>Run with the pressed crumb's item as its parameter.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Breadcrumb);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new BreadcrumbItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<BreadcrumbItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        Sync(container, index);
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        SyncAll();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MaxItemsProperty || change.Property == IsExpandedProperty ||
            change.Property == SeparatorProperty || change.Property == ItemsSourceProperty || change.Property == ItemsBeforeCollapseProperty || change.Property == ItemsAfterCollapseProperty || change.Property == ExpandLabelProperty)
        {
            SyncAll();
        }
    }

    /// <summary>Which crumbs a path of <paramref name="count"/> shows, and which one stands for the hidden middle.</summary>
    /// <returns>The index of the ellipsis crumb, and the first index shown after it; both -1 when nothing collapses.</returns>
    public static (int Ellipsis, int TailStart) Collapse(int count, int maxItems, bool expanded)
    {
        if (expanded || maxItems <= 0 || count <= maxItems)
        {
            return (-1, -1);
        }

        return (1, count - (maxItems - 1));
    }

    private void SyncAll()
    {
        foreach (var container in GetRealizedContainers())
        {
            Sync(container, IndexFromContainer(container));
        }
    }

    private void Sync(Control container, int index)
    {
        if (container is not BreadcrumbItem crumb || index < 0)
        {
            return;
        }

        var (ellipsis, tailStart) = CollapsePath();
        if (index == ellipsis) Avalonia.Automation.AutomationProperties.SetName(crumb, ExpandLabel);
        crumb.Sync(
            first: index == 0,
            current: index == ItemCount - 1,
            ellipsis: index == ellipsis,
            hidden: ellipsis >= 0 && index > ellipsis && index < tailStart,
            separator: Separator);
    }

    private void OnCrumbClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not BreadcrumbItem crumb)
        {
            return;
        }

        e.Handled = true;

        if (crumb.IsEllipsis)
        {
            SetCurrentValue(IsExpandedProperty, true);
            return;
        }

        if (crumb.IsCurrent)
        {
            return;
        }

        var index = IndexFromContainer(crumb);
        var item = index >= 0 && index < ItemCount ? Items[index] : null;

        if (Command?.CanExecute(item) == true)
        {
            Command.Execute(item);
        }

        ItemInvoked?.Invoke(this, new BreadcrumbEventArgs(item, index));
    }
}

/// <summary>One crumb of a <see cref="Breadcrumb"/>.</summary>
[PseudoClasses(":first", ":current", ":ellipsis", ":collapsed")]
public class BreadcrumbItem : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="SeparatorTemplate"/> property.</summary>
    public static readonly StyledProperty<Avalonia.Controls.Templates.IDataTemplate?> SeparatorTemplateProperty = Breadcrumb.SeparatorTemplateProperty.AddOwner<BreadcrumbItem>();
    /// <summary>Template for the separator, inherited from the breadcrumb.</summary>
    public Avalonia.Controls.Templates.IDataTemplate? SeparatorTemplate { get => GetValue(SeparatorTemplateProperty); set => SetValue(SeparatorTemplateProperty, value); }
    /// <summary>Defines the <see cref="CollapsedLabel"/> property.</summary>
    public static readonly StyledProperty<string> CollapsedLabelProperty = Breadcrumb.CollapsedLabelProperty.AddOwner<BreadcrumbItem>();
    /// <summary>Expansion label inherited from the breadcrumb.</summary>
    public string CollapsedLabel { get => GetValue(CollapsedLabelProperty); set => SetValue(CollapsedLabelProperty, value); }
    /// <summary>Defines the <see cref="Separator"/> property.</summary>
    public static readonly StyledProperty<object?> SeparatorProperty =
        AvaloniaProperty.Register<BreadcrumbItem, object?>(nameof(Separator), "/");

    /// <summary>What is drawn before this crumb. Set by the breadcrumb.</summary>
    public object? Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }

    /// <summary>Whether this crumb is the current page.</summary>
    public bool IsCurrent { get; private set; }

    /// <summary>Whether this crumb stands in for the collapsed middle of the path.</summary>
    public bool IsEllipsis { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(BreadcrumbItem);

    internal void Sync(bool first, bool current, bool ellipsis, bool hidden, object? separator)
    {
        IsCurrent = current;
        IsEllipsis = ellipsis;
        Separator = separator;
        PseudoClasses.Set(":first", first);
        PseudoClasses.Set(":current", current);
        PseudoClasses.Set(":ellipsis", ellipsis);
        PseudoClasses.Set(":collapsed", hidden);

        // The current page is where you are, not somewhere to go.
        Focusable = !current;
    }
}

/// <summary>
/// A task in numbered steps — a checkout, an onboarding, a form too long for one screen — with the
/// progress through them drawn as a row of markers above the current step's content.
/// </summary>
/// <remarks>
/// Derives from <see cref="TabControl"/>: a step is a tab with a different header, so items,
/// selection and the content host are the framework's. What is new is the order. With
/// <see cref="IsLinear"/> a step cannot be reached before the one in front of it. Named
/// <c>Steps</c> to keep it apart from the plus-and-minus buttons of <see cref="NumericField"/>.
/// </remarks>
[PseudoClasses(":first-step", ":last-step")]
public partial class Steps : TabControl
{
    /// <summary>Defines the <see cref="CanMoveTo"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanMoveToProperty = AvaloniaProperty.Register<Steps, Func<int, bool>?>(nameof(CanMoveTo), null);
    /// <summary>Composable policy for Next, Back, and direct step selection.</summary>
    public Func<int, bool>? CanMoveTo { get => GetValue(CanMoveToProperty); set => SetValue(CanMoveToProperty, value); }

    /// <summary>Defines the <see cref="IsLinear"/> property.</summary>
    public static readonly StyledProperty<bool> IsLinearProperty =
        AvaloniaProperty.Register<Steps, bool>(nameof(IsLinear), true);

    /// <summary>Defines the <see cref="CanGoBack"/> property.</summary>
    public static readonly DirectProperty<Steps, bool> CanGoBackProperty =
        AvaloniaProperty.RegisterDirect<Steps, bool>(nameof(CanGoBack), o => o.CanGoBack);

    /// <summary>Defines the <see cref="CanGoNext"/> property.</summary>
    public static readonly DirectProperty<Steps, bool> CanGoNextProperty =
        AvaloniaProperty.RegisterDirect<Steps, bool>(nameof(CanGoNext), o => o.CanGoNext);

    /// <summary>Defines the <see cref="FurthestIndex"/> property.</summary>
    public static readonly DirectProperty<Steps, int> FurthestIndexProperty =
        AvaloniaProperty.RegisterDirect<Steps, int>(nameof(FurthestIndex), o => o.FurthestIndex);

    private readonly DelegateCommand _next;
    private readonly DelegateCommand _back;
    private bool _canGoBack;
    private bool _canGoNext;
    private int _furthest;
    private bool _moving;
    private bool _rejecting;

    /// <summary>Checks the composed navigation policy. Override for reusable validation.</summary>
    protected virtual bool OnCanMoveTo(int index) => CanMoveTo?.Invoke(index) != false;

    /// <summary>Refreshes command availability after external validation state changes.</summary>
    public void RefreshNavigation() => Sync();

    /// <summary>Creates a <see cref="Steps"/>.</summary>
    public Steps()
    {
        _next = new DelegateCommand(() => Next(), () => CanGoNext && IsEffectivelyEnabled && OnCanMoveTo(SelectedIndex + 1));
        _back = new DelegateCommand(() => Back(), () => CanGoBack && IsEffectivelyEnabled && OnCanMoveTo(SelectedIndex - 1));
        Items.CollectionChanged += (_, _) => Sync();
    }

    /// <summary>
    /// Whether steps are taken in order. A step ahead of the furthest one reached cannot be selected
    /// by pressing its marker; <see cref="Next"/> is the way forward. Steps already reached can be
    /// revisited.
    /// </summary>
    public bool IsLinear
    {
        get => GetValue(IsLinearProperty);
        set => SetValue(IsLinearProperty, value);
    }

    /// <summary>Whether there is a step before the current one.</summary>
    public bool CanGoBack
    {
        get => _canGoBack;
        private set => SetAndRaise(CanGoBackProperty, ref _canGoBack, value);
    }

    /// <summary>Whether there is a step after the current one.</summary>
    public bool CanGoNext
    {
        get => _canGoNext;
        private set => SetAndRaise(CanGoNextProperty, ref _canGoNext, value);
    }

    /// <summary>The furthest step reached so far. Steps before it show as complete.</summary>
    public int FurthestIndex
    {
        get => _furthest;
        private set => SetAndRaise(FurthestIndexProperty, ref _furthest, value);
    }

    /// <summary>Moves to the next step. Bind a Continue button to it.</summary>
    public ICommand NextCommand => _next;

    /// <summary>Moves to the previous step.</summary>
    public ICommand BackCommand => _back;

    /// <summary>Moves to the next step, if there is one.</summary>
    public bool Next()
    {
        if (!CanGoNext || !IsEffectivelyEnabled)
        {
            return false;
        }

        var previous = SelectedIndex;
        _moving = true;
        try { SetCurrentValue(SelectedIndexProperty, previous + 1); }
        finally { _moving = false; }
        return SelectedIndex != previous;
    }

    /// <summary>Moves to the previous step, if there is one.</summary>
    public bool Back()
    {
        if (!CanGoBack || !IsEffectivelyEnabled)
        {
            return false;
        }

        var previous = SelectedIndex;
        SetCurrentValue(SelectedIndexProperty, previous - 1);
        return SelectedIndex != previous;
    }

    /// <summary>Returns to the first step and forgets how far the task had got.</summary>
    public void Reset()
    {
        SetCurrentValue(SelectedIndexProperty, 0);
        if (SelectedIndex == 0) FurthestIndex = 0;
        Sync();
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Steps);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new StepItem();

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<StepItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        Sync();

        // Containers are prepared one by one as they are realized, before the rest are indexed, so
        // this one is given its own index rather than looked up.
        (container as StepItem)?.Sync(index, ItemCount, SelectedIndex, FurthestIndex, IsLinear);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsVerticalProperty) { PseudoClasses.Set(":vertical", IsVertical); UpdateStepLayout(); }
        if (change.Property == SelectedIndexProperty)
        {
            if (_rejecting) return;
            var index = change.GetNewValue<int>();

            // Pressing a marker past the furthest step reached is refused in a linear task: the step
            // in between has not been done.
            if ((IsLinear && !_moving && index > FurthestIndex) || (index >= 0 && !OnCanMoveTo(index)))
            {
                _rejecting = true;
                try { SetCurrentValue(SelectedIndexProperty, change.GetOldValue<int>()); }
                finally { _rejecting = false; }
                return;
            }

            if (index > FurthestIndex)
            {
                FurthestIndex = index;
            }

            Sync();
        }
        else if (change.Property == IsLinearProperty || change.Property == CanMoveToProperty || change.Property == IsEnabledProperty)
        {
            Sync();
        }
    }

    private void Sync()
    {
        CanGoBack = IsEffectivelyEnabled && SelectedIndex > 0 && OnCanMoveTo(SelectedIndex - 1);
        CanGoNext = IsEffectivelyEnabled && SelectedIndex >= 0 && SelectedIndex < ItemCount - 1 && OnCanMoveTo(SelectedIndex + 1);
        PseudoClasses.Set(":first-step", SelectedIndex <= 0);
        PseudoClasses.Set(":last-step", SelectedIndex == ItemCount - 1);
        _next.RaiseCanExecuteChanged();
        _back.RaiseCanExecuteChanged();

        foreach (var container in GetRealizedContainers())
        {
            var index = IndexFromContainer(container);
            (container as StepItem)?.Sync(index, ItemCount, SelectedIndex, FurthestIndex, IsLinear);
        }
    }
}

/// <summary>One step of a <see cref="Steps"/>: a numbered marker, a title and a line of description.</summary>
[PseudoClasses(":complete", ":current", ":upcoming", ":locked", ":last", ":error")]
public partial class StepItem : TabItem
{
    /// <summary>Defines the <see cref="Description"/> property.</summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<StepItem, string?>(nameof(Description));

    /// <summary>Defines the <see cref="HasError"/> property.</summary>
    public static readonly StyledProperty<bool> HasErrorProperty =
        AvaloniaProperty.Register<StepItem, bool>(nameof(HasError));

    /// <summary>Defines the <see cref="Number"/> property.</summary>
    public static readonly DirectProperty<StepItem, string> NumberProperty =
        AvaloniaProperty.RegisterDirect<StepItem, string>(nameof(Number), o => o.Number);

    private string _number = "1";

    /// <summary>A line under the title: what the step asks for.</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>Marks a step whose input was rejected, so it can be found and fixed.</summary>
    public bool HasError
    {
        get => GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    /// <summary>The step's position, from one, as the marker shows it.</summary>
    public string Number
    {
        get => _number;
        private set => SetAndRaise(NumberProperty, ref _number, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(StepItem);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsVerticalProperty) { PseudoClasses.Set(":vertical", IsVertical); UpdateStepItemLayout(); }
        if (change.Property == IsCompleteProperty || change.Property == IsOptionalProperty || change.Property == IsSkippedProperty) UpdateExplicitState();
        if (change.Property == HasErrorProperty)
        {
            PseudoClasses.Set(":error", HasError);
        }
    }

    internal void Sync(int index, int count, int selected, int furthest, bool linear)
    {
        Number = (index + 1).ToString(System.Globalization.CultureInfo.CurrentCulture);
        PseudoClasses.Set(":current", index == selected);
        _implicitComplete = index != selected && index < furthest;
        UpdateExplicitState();
        PseudoClasses.Set(":upcoming", index > selected && index >= furthest);
        PseudoClasses.Set(":locked", linear && index > furthest);
        PseudoClasses.Set(":last", index == count - 1);
    }
}



