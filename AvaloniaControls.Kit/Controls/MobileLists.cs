using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A <see cref="Sheet"/> of actions that closes itself when one is chosen: the thumb-reachable
/// answer to a context menu.
/// </summary>
/// <remarks>
/// Fill it with <see cref="ActionSheetItem"/>s. It is a sheet in every other respect, so the scrim,
/// the drag to dismiss, Escape and the detents are inherited rather than redone.
/// </remarks>
public class ActionSheet : Sheet
{
    /// <summary>Creates an <see cref="ActionSheet"/>.</summary>
    public ActionSheet() =>
        AddHandler(Avalonia.Controls.Button.ClickEvent, OnItemClick, RoutingStrategies.Bubble, handledEventsToo: true);

    private void OnItemClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is ActionSheetItem { StaysOpen: false })
        {
            Close();
        }
    }
}

/// <summary>One action in an <see cref="ActionSheet"/>: a full-width, touch-height row.</summary>
[PseudoClasses(":destructive", ":has-icon")]
public class ActionSheetItem : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<ActionSheetItem, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="IsDestructive"/> property.</summary>
    public static readonly StyledProperty<bool> IsDestructiveProperty =
        AvaloniaProperty.Register<ActionSheetItem, bool>(nameof(IsDestructive));

    /// <summary>Defines the <see cref="StaysOpen"/> property.</summary>
    public static readonly StyledProperty<bool> StaysOpenProperty =
        AvaloniaProperty.Register<ActionSheetItem, bool>(nameof(StaysOpen));

    /// <summary>Content shown before the label.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Marks an action that deletes or cannot be undone.</summary>
    public bool IsDestructive
    {
        get => GetValue(IsDestructiveProperty);
        set => SetValue(IsDestructiveProperty, value);
    }

    /// <summary>Keeps the sheet open after this action runs.</summary>
    public bool StaysOpen
    {
        get => GetValue(StaysOpenProperty);
        set => SetValue(StaysOpenProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ActionSheetItem);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsDestructiveProperty || change.Property == IconProperty)
        {
            PseudoClasses.Set(":destructive", IsDestructive);
            PseudoClasses.Set(":has-icon", Icon is not null);
        }
    }
}

/// <summary>
/// A scrolling list of <see cref="ListSection"/>s that asks for more as its end comes into view and
/// says so when it has nothing to show.
/// </summary>
[TemplatePart("PART_ScrollViewer", typeof(ScrollViewer))]
[PseudoClasses(":loading-more")]
public class SectionedList : ItemsControl
{
    /// <summary>Defines the <see cref="LoadMoreCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> LoadMoreCommandProperty =
        AvaloniaProperty.Register<SectionedList, ICommand?>(nameof(LoadMoreCommand));

    /// <summary>Defines the <see cref="LoadMoreThreshold"/> property.</summary>
    public static readonly StyledProperty<double> LoadMoreThresholdProperty =
        AvaloniaProperty.Register<SectionedList, double>(nameof(LoadMoreThreshold), 120d, coerce: (_, v) => Math.Max(0, v));

    /// <summary>Defines the <see cref="IsLoadingMore"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoadingMoreProperty =
        AvaloniaProperty.Register<SectionedList, bool>(nameof(IsLoadingMore));

    /// <summary>Defines the <see cref="EmptyContent"/> property.</summary>
    public static readonly StyledProperty<object?> EmptyContentProperty =
        AvaloniaProperty.Register<SectionedList, object?>(nameof(EmptyContent));

    private ScrollViewer? _scroll;

    /// <summary>Raised alongside <see cref="LoadMoreCommand"/>.</summary>
    public event EventHandler? LoadMoreRequested;

    /// <summary>Run when the list is scrolled to within <see cref="LoadMoreThreshold"/> of its end.</summary>
    public ICommand? LoadMoreCommand
    {
        get => GetValue(LoadMoreCommandProperty);
        set => SetValue(LoadMoreCommandProperty, value);
    }

    /// <summary>How close to the end, in pixels, counts as reaching it.</summary>
    public double LoadMoreThreshold
    {
        get => GetValue(LoadMoreThresholdProperty);
        set => SetValue(LoadMoreThresholdProperty, value);
    }

    /// <summary>Shows a progress ring under the last section, and holds further requests until it clears.</summary>
    public bool IsLoadingMore
    {
        get => GetValue(IsLoadingMoreProperty);
        set => SetValue(IsLoadingMoreProperty, value);
    }

    /// <summary>Shown when the list has no sections. An <see cref="EmptyState"/> is the intended content.</summary>
    public object? EmptyContent
    {
        get => GetValue(EmptyContentProperty);
        set => SetValue(EmptyContentProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SectionedList);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_scroll is not null) _scroll.ScrollChanged -= OnScrollChanged;
        base.OnApplyTemplate(e);
        _scroll = e.NameScope.Find<ScrollViewer>("PART_ScrollViewer");
        if (_scroll is not null) _scroll.ScrollChanged += OnScrollChanged;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsLoadingMoreProperty)
        {
            PseudoClasses.Set(":loading-more", IsLoadingMore);
        }
    }

    private void OnScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (_scroll is null || IsLoadingMore || ItemCount == 0)
        {
            return;
        }

        // Content that does not fill the viewport has no end to scroll to, so it never asks.
        var remaining = _scroll.Extent.Height - _scroll.Viewport.Height - _scroll.Offset.Y;

        if (_scroll.Extent.Height <= _scroll.Viewport.Height || remaining > LoadMoreThreshold)
        {
            return;
        }

        if (LoadMoreCommand?.CanExecute(null) == true)
        {
            LoadMoreCommand.Execute(null);
        }

        LoadMoreRequested?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>A captioned group of rows on one raised surface, as settings and contact lists are built.</summary>
public class ListSection : HeaderedItemsControl
{
    /// <summary>Defines the <see cref="Footer"/> property.</summary>
    public static readonly StyledProperty<string?> FooterProperty =
        AvaloniaProperty.Register<ListSection, string?>(nameof(Footer));

    /// <summary>Explanatory text under the group.</summary>
    public string? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ListSection);
}

/// <summary>What a screen shows in place of content it does not have: an icon, a title, a line of explanation and a way forward.</summary>
[PseudoClasses(":has-icon", ":has-description", ":has-action")]
public class EmptyState : ContentControl
{
    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<EmptyState, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<EmptyState, string?>(nameof(Title));

    /// <summary>Defines the <see cref="Description"/> property.</summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<EmptyState, string?>(nameof(Description));

    /// <summary>Creates an <see cref="EmptyState"/>.</summary>
    public EmptyState() => UpdatePseudoClasses();

    /// <summary>A glyph or image above the title.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>What is missing, in a few words.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Why, and what to do about it.</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(EmptyState);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty || change.Property == DescriptionProperty || change.Property == ContentProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":has-icon", Icon is not null);
        PseudoClasses.Set(":has-description", !string.IsNullOrWhiteSpace(Description));
        PseudoClasses.Set(":has-action", Content is not null);
    }
}

/// <summary>
/// Where toasts appear. Put one last in the root panel of a screen and call <see cref="Show"/>; it
/// queues what does not fit and dismisses each after its time.
/// </summary>
/// <remarks>
/// <see cref="Snackbar"/> is one message whose open state you own. This is the other half: many
/// messages, from anywhere, none of which the caller has to close.
/// </remarks>
public class ToastHost : ItemsControl
{
    /// <summary>Defines the <see cref="MaxVisible"/> property.</summary>
    public static readonly StyledProperty<int> MaxVisibleProperty =
        AvaloniaProperty.Register<ToastHost, int>(nameof(MaxVisible), 3, coerce: (_, v) => Math.Max(1, v));

    /// <summary>Defines the <see cref="Duration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<ToastHost, TimeSpan>(nameof(Duration), TimeSpan.FromSeconds(4));

    private readonly Queue<ToastItem> _pending = new();
    private readonly Dictionary<ToastItem, DispatcherTimer> _timers = [];

    /// <summary>How many toasts show at once. The rest wait their turn.</summary>
    public int MaxVisible
    {
        get => GetValue(MaxVisibleProperty);
        set => SetValue(MaxVisibleProperty, value);
    }

    /// <summary>How long a toast stays when <see cref="Show"/> is not given a duration.</summary>
    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    /// <summary>How many toasts are waiting for room.</summary>
    public int PendingCount => _pending.Count;

    /// <summary>Shows a message, or queues it if <see cref="MaxVisible"/> are already up.</summary>
    /// <param name="message">The text, or any content.</param>
    /// <param name="severity">Which colour marks it.</param>
    /// <param name="duration">How long it stays. <see cref="TimeSpan.Zero"/> keeps it until dismissed.</param>
    /// <param name="actionText">Caption of an optional action, such as Undo.</param>
    /// <param name="action">Run when the action is pressed, after which the toast is dismissed.</param>
    /// <returns>The toast, for <see cref="Dismiss"/>.</returns>
    public ToastItem Show(
        object message,
        AlertSeverity severity = AlertSeverity.Info,
        TimeSpan? duration = null,
        string? actionText = null,
        Action? action = null)
    {
        var toast = new ToastItem
        {
            Content = message,
            Severity = severity,
            ActionText = actionText,
            Lifetime = duration ?? Duration,
        };

        toast.ActionInvoked += (_, _) =>
        {
            action?.Invoke();
            Dismiss(toast);
        };
        toast.CloseRequested += (_, _) => Dismiss(toast);

        if (Items.Count >= MaxVisible)
        {
            _pending.Enqueue(toast);
        }
        else
        {
            Present(toast);
        }

        return toast;
    }

    /// <summary>Removes a toast now, whether it is showing or still queued.</summary>
    public void Dismiss(ToastItem toast)
    {
        if (_timers.Remove(toast, out var timer))
        {
            timer.Stop();
        }

        if (!Items.Remove(toast))
        {
            // Still queued: rebuild the queue without it.
            var rest = _pending.Where(other => !ReferenceEquals(other, toast)).ToList();
            _pending.Clear();
            rest.ForEach(_pending.Enqueue);
            return;
        }

        while (Items.Count < MaxVisible && _pending.TryDequeue(out var next))
        {
            Present(next);
        }
    }

    /// <summary>Removes every toast, showing and queued.</summary>
    public void Clear()
    {
        _pending.Clear();

        foreach (var toast in Items.OfType<ToastItem>().ToList())
        {
            Dismiss(toast);
        }
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ToastHost);

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        // A running timer would otherwise keep a host alive that nobody can see.
        Clear();
    }

    private void Present(ToastItem toast)
    {
        Items.Add(toast);

        if (toast.Lifetime <= TimeSpan.Zero)
        {
            return;
        }

        var timer = new DispatcherTimer { Interval = toast.Lifetime };
        timer.Tick += (_, _) => Dismiss(toast);
        _timers[toast] = timer;
        timer.Start();
    }
}

/// <summary>One message in a <see cref="ToastHost"/>.</summary>
[TemplatePart("PART_ActionButton", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_CloseButton", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":info", ":success", ":warning", ":error", ":has-action")]
public class ToastItem : ContentControl
{
    /// <summary>Defines the <see cref="Severity"/> property.</summary>
    public static readonly StyledProperty<AlertSeverity> SeverityProperty =
        AvaloniaProperty.Register<ToastItem, AlertSeverity>(nameof(Severity));

    /// <summary>Defines the <see cref="ActionText"/> property.</summary>
    public static readonly StyledProperty<string?> ActionTextProperty =
        AvaloniaProperty.Register<ToastItem, string?>(nameof(ActionText));

    private Avalonia.Controls.Button? _action;
    private Avalonia.Controls.Button? _close;

    /// <summary>Creates a <see cref="ToastItem"/>.</summary>
    public ToastItem() => UpdatePseudoClasses();

    /// <summary>Raised when the action button is pressed.</summary>
    public event EventHandler? ActionInvoked;

    /// <summary>Raised when the close button is pressed.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Which colour marks the toast.</summary>
    public AlertSeverity Severity
    {
        get => GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Caption of the optional action.</summary>
    public string? ActionText
    {
        get => GetValue(ActionTextProperty);
        set => SetValue(ActionTextProperty, value);
    }

    /// <summary>How long the host keeps this toast up. Zero means until dismissed.</summary>
    public TimeSpan Lifetime { get; init; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ToastItem);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_action is not null) _action.Click -= OnActionClick;
        if (_close is not null) _close.Click -= OnCloseClick;

        base.OnApplyTemplate(e);
        _action = e.NameScope.Find<Avalonia.Controls.Button>("PART_ActionButton");
        _close = e.NameScope.Find<Avalonia.Controls.Button>("PART_CloseButton");

        if (_action is not null) _action.Click += OnActionClick;
        if (_close is not null) _close.Click += OnCloseClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SeverityProperty || change.Property == ActionTextProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void OnActionClick(object? sender, RoutedEventArgs e) => ActionInvoked?.Invoke(this, EventArgs.Empty);

    private void OnCloseClick(object? sender, RoutedEventArgs e) => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":info", Severity == AlertSeverity.Info);
        PseudoClasses.Set(":success", Severity == AlertSeverity.Success);
        PseudoClasses.Set(":warning", Severity == AlertSeverity.Warning);
        PseudoClasses.Set(":error", Severity == AlertSeverity.Error);
        PseudoClasses.Set(":has-action", !string.IsNullOrWhiteSpace(ActionText));
    }
}
