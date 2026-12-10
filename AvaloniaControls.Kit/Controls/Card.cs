using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// A surface that groups related content. Beyond the usual content slot it offers a header with
/// title/subtitle/icon, a media slot, a footer, an action strip, three surface variants with an
/// elevation ramp, optional click and selection behavior, an expandable region, and loading,
/// busy and empty states.
/// </summary>
/// <remarks>
/// Every slot is optional and the layout collapses cleanly around whatever is set, so the same
/// control covers a plain padded surface at one end and a media-and-actions tile at the other.
/// </remarks>
[TemplatePart("PART_ExpandHost", typeof(Border))]
[TemplatePart("PART_ExpandToggle", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":small", ":large", ":elevated", ":outlined", ":filled",
    ":elev-0", ":elev-1", ":elev-2", ":elev-3", ":elev-4",
    ":clickable", ":selectable", ":selected",
    ":expandable", ":expanded",
    ":loading", ":busy", ":empty",
    ":media-top", ":media-left", ":media-right", ":media-bottom",
    ":has-header", ":has-media", ":has-footer", ":has-actions", ":has-icon",
    ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public class Card : ContentControl
{
    // ---------------------------------------------------------------- surface

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<CardVariant> VariantProperty =
        AvaloniaProperty.Register<Card, CardVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<Card, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>How much room there is inside the card: tight for a dense list of cards, roomy for a hero. Medium is the default.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <summary>Defines the <see cref="Elevation"/> property.</summary>
    public static readonly StyledProperty<int> ElevationProperty =
        AvaloniaProperty.Register<Card, int>(nameof(Elevation), 1, coerce: CoerceElevation);

    // ---------------------------------------------------------------- header

    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Header));

    /// <summary>Defines the <see cref="HeaderTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<Card, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<Card, string?>(nameof(Title));

    /// <summary>Defines the <see cref="Subtitle"/> property.</summary>
    public static readonly StyledProperty<string?> SubtitleProperty =
        AvaloniaProperty.Register<Card, string?>(nameof(Subtitle));

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Icon));

    /// <summary>Defines the <see cref="IconTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<Card, IDataTemplate?>(nameof(IconTemplate));

    // ---------------------------------------------------------------- media / footer / actions

    /// <summary>Defines the <see cref="Media"/> property.</summary>
    public static readonly StyledProperty<object?> MediaProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Media));

    /// <summary>Defines the <see cref="MediaTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> MediaTemplateProperty =
        AvaloniaProperty.Register<Card, IDataTemplate?>(nameof(MediaTemplate));

    /// <summary>Defines the <see cref="MediaPlacement"/> property.</summary>
    public static readonly StyledProperty<CardMediaPlacement> MediaPlacementProperty =
        AvaloniaProperty.Register<Card, CardMediaPlacement>(nameof(MediaPlacement));

    /// <summary>Defines the <see cref="MediaSize"/> property.</summary>
    public static readonly StyledProperty<double> MediaSizeProperty =
        AvaloniaProperty.Register<Card, double>(nameof(MediaSize), double.NaN);

    /// <summary>Defines the <see cref="Footer"/> property.</summary>
    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Footer));

    /// <summary>Defines the <see cref="FooterTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> FooterTemplateProperty =
        AvaloniaProperty.Register<Card, IDataTemplate?>(nameof(FooterTemplate));

    /// <summary>Defines the <see cref="Actions"/> property.</summary>
    public static readonly StyledProperty<object?> ActionsProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Actions));

    /// <summary>Defines the <see cref="ActionsAlignment"/> property.</summary>
    public static readonly StyledProperty<CardActionsAlignment> ActionsAlignmentProperty =
        AvaloniaProperty.Register<Card, CardActionsAlignment>(nameof(ActionsAlignment), CardActionsAlignment.End);

    // ---------------------------------------------------------------- interaction

    /// <summary>Defines the <see cref="IsClickable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClickableProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsClickable));

    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<Card, ICommand?>(nameof(Command));

    /// <summary>Defines the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(CommandParameter));

    /// <summary>Defines the <see cref="IsSelectable"/> property.</summary>
    public static readonly StyledProperty<bool> IsSelectableProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsSelectable));

    /// <summary>Defines the <see cref="IsSelected"/> property.</summary>
    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsSelected), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Raised when a clickable card is activated by pointer, Enter or Space.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<Card, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    // ---------------------------------------------------------------- expansion

    /// <summary>Defines the <see cref="IsExpandable"/> property.</summary>
    public static readonly StyledProperty<bool> IsExpandableProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsExpandable));

    /// <summary>Defines the <see cref="IsExpanded"/> property.</summary>
    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsExpanded), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Defines the <see cref="ExpandedContent"/> property.</summary>
    public static readonly StyledProperty<object?> ExpandedContentProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(ExpandedContent));

    /// <summary>Defines the <see cref="ExpandedContentTemplate"/> property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ExpandedContentTemplateProperty =
        AvaloniaProperty.Register<Card, IDataTemplate?>(nameof(ExpandedContentTemplate));

    /// <summary>Raised after the expandable region has been opened.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ExpandedEvent =
        RoutedEvent.Register<Card, RoutedEventArgs>(nameof(Expanded), RoutingStrategies.Bubble);

    /// <summary>Raised after the expandable region has been closed.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> CollapsedEvent =
        RoutedEvent.Register<Card, RoutedEventArgs>(nameof(Collapsed), RoutingStrategies.Bubble);

    // ---------------------------------------------------------------- states

    /// <summary>Defines the <see cref="IsLoading"/> property.</summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsLoading));

    /// <summary>Defines the <see cref="IsBusy"/> property.</summary>
    public static readonly StyledProperty<bool> IsBusyProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsBusy));

    /// <summary>Defines the <see cref="BusyContent"/> property.</summary>
    public static readonly StyledProperty<object?> BusyContentProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(BusyContent));

    /// <summary>Defines the <see cref="EmptyContent"/> property.</summary>
    public static readonly StyledProperty<object?> EmptyContentProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(EmptyContent));

    private Border? _expandHost;
    private DispatcherTimer? _expandTimer;
    private bool _knownExpanded;
    private bool _changingExpanded;

    /// <summary>Surface treatment. Defaults to <see cref="CardVariant.Elevated"/>.</summary>
    public CardVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>
    /// Shadow depth from 0 (flat) to 4, coerced into that range. Only meaningful for
    /// <see cref="CardVariant.Elevated"/>; the other variants ignore it.
    /// </summary>
    public int Elevation
    {
        get => GetValue(ElevationProperty);
        set => SetValue(ElevationProperty, value);
    }

    /// <summary>
    /// Arbitrary header content. Takes the place of <see cref="Title"/>, <see cref="Subtitle"/>
    /// and <see cref="Icon"/> when set, for cases the shorthand does not cover.
    /// </summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Template used to render <see cref="Header"/>.</summary>
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    /// <summary>Primary header line.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Secondary header line, rendered muted beneath the title.</summary>
    public string? Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>Leading header adornment - a glyph, image or any control.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Template used to render <see cref="Icon"/>.</summary>
    public IDataTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    /// <summary>
    /// Media content - typically an <see cref="Image"/>. Bleeds to the card edges rather than
    /// sitting inside the padding.
    /// </summary>
    public object? Media
    {
        get => GetValue(MediaProperty);
        set => SetValue(MediaProperty, value);
    }

    /// <summary>Template used to render <see cref="Media"/>.</summary>
    public IDataTemplate? MediaTemplate
    {
        get => GetValue(MediaTemplateProperty);
        set => SetValue(MediaTemplateProperty, value);
    }

    /// <summary>Where the media sits relative to the body. Defaults to <see cref="CardMediaPlacement.Top"/>.</summary>
    public CardMediaPlacement MediaPlacement
    {
        get => GetValue(MediaPlacementProperty);
        set => SetValue(MediaPlacementProperty, value);
    }

    /// <summary>
    /// Height of top/bottom media, or width of left/right media. Leave unset to let the media size
    /// itself.
    /// </summary>
    public double MediaSize
    {
        get => GetValue(MediaSizeProperty);
        set => SetValue(MediaSizeProperty, value);
    }

    /// <summary>Content below the body, separated by a divider.</summary>
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>Template used to render <see cref="Footer"/>.</summary>
    public IDataTemplate? FooterTemplate
    {
        get => GetValue(FooterTemplateProperty);
        set => SetValue(FooterTemplateProperty, value);
    }

    /// <summary>
    /// The action strip at the bottom of the card. Usually a horizontal
    /// <see cref="StackPanel"/> of buttons.
    /// </summary>
    public object? Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }

    /// <summary>Horizontal arrangement of <see cref="Actions"/>. Defaults to <see cref="CardActionsAlignment.End"/>.</summary>
    public CardActionsAlignment ActionsAlignment
    {
        get => GetValue(ActionsAlignmentProperty);
        set => SetValue(ActionsAlignmentProperty, value);
    }

    /// <summary>
    /// Makes the whole card activatable: it takes focus, responds to hover, and raises
    /// <see cref="Click"/> and runs <see cref="Command"/> on pointer, Enter or Space. A card that
    /// is not clickable is not a tab stop and shows no interactive affordance.
    /// </summary>
    public bool IsClickable
    {
        get => GetValue(IsClickableProperty);
        set => SetValue(IsClickableProperty, value);
    }

    /// <summary>Command run when a clickable card is activated.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Parameter passed to <see cref="Command"/>.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// Makes the card selectable. Activating it toggles <see cref="IsSelected"/>, which draws a
    /// selection ring. Combine with <see cref="IsClickable"/> for a card that both selects and
    /// runs a command.
    /// </summary>
    public bool IsSelectable
    {
        get => GetValue(IsSelectableProperty);
        set => SetValue(IsSelectableProperty, value);
    }

    /// <summary>Whether the card is currently selected. Two-way by default.</summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>Shows a chevron in the header that opens and closes <see cref="ExpandedContent"/>.</summary>
    public bool IsExpandable
    {
        get => GetValue(IsExpandableProperty);
        set => SetValue(IsExpandableProperty, value);
    }

    /// <summary>Whether the expandable region is open. Two-way by default.</summary>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>Content revealed when the card is expanded.</summary>
    public object? ExpandedContent
    {
        get => GetValue(ExpandedContentProperty);
        set => SetValue(ExpandedContentProperty, value);
    }

    /// <summary>Template used to render <see cref="ExpandedContent"/>.</summary>
    public IDataTemplate? ExpandedContentTemplate
    {
        get => GetValue(ExpandedContentTemplateProperty);
        set => SetValue(ExpandedContentTemplateProperty, value);
    }

    /// <summary>
    /// Replaces the card's own slots with shimmering placeholders shaped like them. Use this for a
    /// first load, where there is no content to show yet.
    /// </summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>
    /// Dims the card and puts a progress ring over it while leaving the content in place. Use this
    /// for a refresh, where the stale content is still worth showing. Interaction is blocked while
    /// it is set.
    /// </summary>
    public bool IsBusy
    {
        get => GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>Optional message shown beside the progress ring while <see cref="IsBusy"/> is set.</summary>
    public object? BusyContent
    {
        get => GetValue(BusyContentProperty);
        set => SetValue(BusyContentProperty, value);
    }

    /// <summary>
    /// Shown in place of the body when <see cref="ContentControl.Content"/> is null and the card is
    /// not loading.
    /// </summary>
    public object? EmptyContent
    {
        get => GetValue(EmptyContentProperty);
        set => SetValue(EmptyContentProperty, value);
    }

    /// <summary>Raised when a clickable card is activated.</summary>
    public event EventHandler<RoutedEventArgs>? Click
    {
        add => AddHandler(ClickEvent, value);
        remove => RemoveHandler(ClickEvent, value);
    }

    /// <summary>Raised after the expandable region has been opened.</summary>
    public event EventHandler<RoutedEventArgs>? Expanded
    {
        add => AddHandler(ExpandedEvent, value);
        remove => RemoveHandler(ExpandedEvent, value);
    }

    /// <summary>Raised after the expandable region has been closed.</summary>
    public event EventHandler<RoutedEventArgs>? Collapsed
    {
        add => AddHandler(CollapsedEvent, value);
        remove => RemoveHandler(CollapsedEvent, value);
    }

    /// <summary>Raised before the expandable region opens. Set Cancel to reject the transition.</summary>
    public event EventHandler<CancelEventArgs>? Expanding;

    /// <summary>Raised before the expandable region closes. Set Cancel to reject the transition.</summary>
    public event EventHandler<CancelEventArgs>? Collapsing;

    /// <summary>Tracks window width and input modality so the template can respond to both.</summary>
    private readonly AdaptiveWatcher _adaptive;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Card);

    /// <summary>Creates a <see cref="Card"/>.</summary>
    public Card()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        UpdatePseudoClasses();
        UpdateFocusability();
    }

    /// <summary>Activates the card exactly as pointer or keyboard input would.</summary>
    public bool Activate()
    {
        if (!IsInteractive) return false;

        if (IsSelectable) SetCurrentValue(IsSelectedProperty, !IsSelected);
        if (IsClickable)
        {
            OnActivated();
            if (Command?.CanExecute(CommandParameter) == true) Command.Execute(CommandParameter);
        }

        return true;
    }

    /// <summary>Opens the expandable region.</summary>
    public bool Expand() { if (!IsExpandable || IsExpanded) return false; SetCurrentValue(IsExpandedProperty, true); return IsExpanded; }

    /// <summary>Closes the expandable region.</summary>
    public bool Collapse() { if (!IsExpanded) return false; SetCurrentValue(IsExpandedProperty, false); return !IsExpanded; }

    /// <summary>Toggles the expandable region.</summary>
    public bool ToggleExpansion() => IsExpanded ? Collapse() : Expand();

    /// <summary>Raises the clickable card event. Override to add reusable activation behavior.</summary>
    protected virtual void OnActivated() => RaiseEvent(new RoutedEventArgs(ClickEvent));

    /// <summary>Raises <see cref="Expanding"/>.</summary>
    protected virtual void OnExpanding(CancelEventArgs e) => Expanding?.Invoke(this, e);

    /// <summary>Raises <see cref="Collapsing"/>.</summary>
    protected virtual void OnCollapsing(CancelEventArgs e) => Collapsing?.Invoke(this, e);

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _expandHost = e.NameScope.Find<Border>("PART_ExpandHost");
        ApplyExpandState(animate: false);

        if (e.NameScope.Find<Avalonia.Controls.Button>("PART_ExpandToggle") is { } toggle)
        {
            // Handle the event on the toggle itself so it never reaches the card's own activation
            // handling - otherwise a card that is both clickable and expandable would run its
            // command every time someone opened the chevron.
            toggle.Click += (_, args) =>
            {
                ToggleExpansion();
                args.Handled = true;
            };
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (e.Handled || e.InitialPressMouseButton != MouseButton.Left)
        {
            return;
        }

        // Only activate if the press landed on the card rather than on something inside it - a
        // button in the action strip must not also trip the card.
        if (e.Source is Visual source && IsOwnSurface(source))
        {
            Activate();
            e.Handled = IsInteractive;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Source rather than IsFocused: a key press that bubbled up from a focused child - a button
        // in the action strip, a text box in the body - must not activate the card as well.
        if (!e.Handled && IsInteractive && (e.Key == Key.Enter || e.Key == Key.Space) &&
            ReferenceEquals(e.Source, this))
        {
            Activate();
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == VariantProperty ||
            change.Property == ElevationProperty ||
            change.Property == IsClickableProperty ||
            change.Property == IsSelectableProperty ||
            change.Property == IsSelectedProperty ||
            change.Property == IsExpandableProperty ||
            change.Property == IsLoadingProperty ||
            change.Property == IsBusyProperty ||
            change.Property == MediaPlacementProperty ||
            change.Property == HeaderProperty ||
            change.Property == TitleProperty ||
            change.Property == SubtitleProperty ||
            change.Property == IconProperty ||
            change.Property == MediaProperty ||
            change.Property == FooterProperty ||
            change.Property == ActionsProperty ||
            change.Property == ContentProperty ||
            change.Property == SizeProperty)
        {
            UpdatePseudoClasses();
        }

        if (change.Property == IsClickableProperty || change.Property == IsSelectableProperty)
        {
            UpdateFocusability();
        }

        if (change.Property == IsExpandedProperty)
        {
            if (!ApproveExpandedState()) return;
            PseudoClasses.Set(":expanded", IsExpanded);
            ApplyExpandState(animate: true);
            RaiseEvent(new RoutedEventArgs(IsExpanded ? ExpandedEvent : CollapsedEvent));
        }
    }

    private bool IsInteractive => (IsClickable || IsSelectable) && IsEffectivelyEnabled && !IsBusy;

    /// <summary>
    /// Whether a visual belongs to the card's own chrome rather than to content someone placed in a
    /// slot. Walks up from the event source until it reaches either the card or a control that is
    /// interactive in its own right.
    /// </summary>
    private bool IsOwnSurface(Visual source)
    {
        for (var v = source; v is not null && v != this; v = v.GetVisualParent())
        {
            if (v is Avalonia.Controls.Button or TextBox or RangeBase or ToggleButton or
                SelectingItemsControl or ComboBox)
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateFocusability()
    {
        var interactive = IsClickable || IsSelectable;
        Focusable = interactive;
        IsTabStop = interactive;
    }

    private bool ApproveExpandedState()
    {
        if (_changingExpanded || IsExpanded == _knownExpanded) return true;
        var args = new CancelEventArgs();
        if (IsExpanded) OnExpanding(args); else OnCollapsing(args);
        if (args.Cancel)
        {
            _changingExpanded = true;
            SetCurrentValue(IsExpandedProperty, _knownExpanded);
            _changingExpanded = false;
            return false;
        }

        _knownExpanded = IsExpanded;
        return true;
    }

    /// <summary>
    /// Drives the height transition on the expandable region. The host border keeps an explicit
    /// height only while the transition runs; it is released back to auto afterwards so the region
    /// keeps tracking its content if that content later changes size.
    /// </summary>
    private void ApplyExpandState(bool animate)
    {
        if (_expandHost is null)
        {
            return;
        }

        _expandTimer?.Stop();
        _expandTimer = null;

        if (!animate)
        {
            _expandHost.IsVisible = IsExpanded;
            _expandHost.Height = double.NaN;
            return;
        }

        var duration = TimeSpan.FromMilliseconds(200);

        if (IsExpanded)
        {
            _expandHost.IsVisible = true;
            _expandHost.Height = 0;
            _expandHost.Measure(new Size(_expandHost.Bounds.Width > 0 ? _expandHost.Bounds.Width : double.PositiveInfinity,
                double.PositiveInfinity));
            var target = _expandHost.DesiredSize.Height;

            // Set the target on the next layout pass, so the transition has a start value to run from.
            Dispatcher.UIThread.Post(() => _expandHost.Height = target, DispatcherPriority.Render);
            RunAfter(duration, () => _expandHost.Height = double.NaN);
        }
        else
        {
            _expandHost.Height = _expandHost.Bounds.Height;
            Dispatcher.UIThread.Post(() => _expandHost.Height = 0, DispatcherPriority.Render);
            RunAfter(duration, () =>
            {
                _expandHost.IsVisible = false;
                _expandHost.Height = double.NaN;
            });
        }
    }

    private void RunAfter(TimeSpan delay, Action action)
    {
        var timer = new DispatcherTimer { Interval = delay };
        _expandTimer = timer;
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            if (ReferenceEquals(_expandTimer, timer))
            {
                _expandTimer = null;
                action();
            }
        };
        timer.Start();
    }

    private void UpdatePseudoClasses()
    {

        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);

        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
        PseudoClasses.Set(":elevated", Variant == CardVariant.Elevated);
        PseudoClasses.Set(":outlined", Variant == CardVariant.Outlined);
        PseudoClasses.Set(":filled", Variant == CardVariant.Filled);

        for (var i = 0; i <= 4; i++)
        {
            PseudoClasses.Set($":elev-{i}", Variant == CardVariant.Elevated && Elevation == i);
        }

        PseudoClasses.Set(":clickable", IsClickable);
        PseudoClasses.Set(":selectable", IsSelectable);
        PseudoClasses.Set(":selected", IsSelected);
        PseudoClasses.Set(":expandable", IsExpandable);
        PseudoClasses.Set(":loading", IsLoading);
        PseudoClasses.Set(":busy", IsBusy);

        PseudoClasses.Set(":media-top", MediaPlacement == CardMediaPlacement.Top);
        PseudoClasses.Set(":media-left", MediaPlacement == CardMediaPlacement.Left);
        PseudoClasses.Set(":media-right", MediaPlacement == CardMediaPlacement.Right);
        PseudoClasses.Set(":media-bottom", MediaPlacement == CardMediaPlacement.Bottom);

        PseudoClasses.Set(":has-icon", Icon is not null);
        PseudoClasses.Set(":has-header", Header is not null || Title is not null || Subtitle is not null || Icon is not null);
        PseudoClasses.Set(":has-media", Media is not null);
        PseudoClasses.Set(":has-footer", Footer is not null);
        PseudoClasses.Set(":has-actions", Actions is not null);
        PseudoClasses.Set(":empty", Content is null && !IsLoading);
    }

    private static int CoerceElevation(AvaloniaObject _, int value) => Math.Clamp(value, 0, 4);
}
