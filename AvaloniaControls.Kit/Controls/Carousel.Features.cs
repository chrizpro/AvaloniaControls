using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

[TemplatePart("PART_Previous", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_Next", typeof(Avalonia.Controls.Button))]
[TemplatePart("PART_PlayPause", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":arrows", ":autoplay", ":paused")]
public partial class Carousel
{
    /// <summary>Defines the <see cref="ShowArrows"/> property.</summary>
    public static readonly StyledProperty<bool> ShowArrowsProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(ShowArrows));

    /// <summary>Defines the <see cref="AutoPlay"/> property.</summary>
    public static readonly StyledProperty<bool> AutoPlayProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(AutoPlay));

    /// <summary>Defines the <see cref="AutoPlayInterval"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> AutoPlayIntervalProperty =
        AvaloniaProperty.Register<Carousel, TimeSpan>(nameof(AutoPlayInterval), TimeSpan.FromSeconds(5), validate: value => value >= TimeSpan.FromMilliseconds(200));

    /// <summary>Defines the <see cref="IsPaused"/> property.</summary>
    public static readonly StyledProperty<bool> IsPausedProperty =
        AvaloniaProperty.Register<Carousel, bool>(nameof(IsPaused), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    private readonly DispatcherTimer _autoPlayTimer = new();
    private Avalonia.Controls.Button? _previousButton;
    private Avalonia.Controls.Button? _nextButton;
    private Avalonia.Controls.Button? _playPauseButton;
    private bool _pointerDown;

    /// <summary>
    /// Shows previous and next buttons over the pages. Swiping and the dots keep working either way;
    /// the arrows are for pointer and keyboard users who expect a visible control.
    /// </summary>
    public bool ShowArrows { get => GetValue(ShowArrowsProperty); set => SetValue(ShowArrowsProperty, value); }

    /// <summary>
    /// Moves to the next page on a timer, wrapping from the last page to the first. It waits while the
    /// pointer is over the carousel, focus is inside it, or a finger is down, and it does not run at
    /// all when <c>KitPreferences.ReduceMotion</c> is set.
    /// </summary>
    public bool AutoPlay { get => GetValue(AutoPlayProperty); set => SetValue(AutoPlayProperty, value); }

    /// <summary>Time each page is shown during <see cref="AutoPlay"/>. At least 200 milliseconds.</summary>
    public TimeSpan AutoPlayInterval { get => GetValue(AutoPlayIntervalProperty); set => SetValue(AutoPlayIntervalProperty, value); }

    /// <summary>
    /// Holds <see cref="AutoPlay"/> still. The pause button in the template toggles it, which keeps an
    /// automatically moving carousel stoppable by the people it would otherwise distract.
    /// </summary>
    public bool IsPaused { get => GetValue(IsPausedProperty); set => SetValue(IsPausedProperty, value); }

    /// <summary>True while the timer is actually advancing pages.</summary>
    public bool IsPlaying => _autoPlayTimer.IsEnabled;

    /// <summary>Advances one page for an autoplay tick, wrapping at the end.</summary>
    /// <returns>Whether the page changed.</returns>
    public bool AdvanceAutoPlay()
    {
        if (ItemCount < 2) return false;
        return MoveTo((SelectedIndex + 1) % ItemCount);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_previousButton is not null) _previousButton.Click -= OnPreviousClick;
        if (_nextButton is not null) _nextButton.Click -= OnNextClick;
        if (_playPauseButton is not null) _playPauseButton.Click -= OnPlayPauseClick;

        base.OnApplyTemplate(e);
        _previousButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_Previous");
        _nextButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_Next");
        _playPauseButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_PlayPause");

        if (_previousButton is not null) _previousButton.Click += OnPreviousClick;
        if (_nextButton is not null) _nextButton.Click += OnNextClick;
        if (_playPauseButton is not null) _playPauseButton.Click += OnPlayPauseClick;
        UpdateAutoPlay();
        UpdateArrowButtons();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _autoPlayTimer.Tick += OnAutoPlayTick;
        AddHandler(PointerPressedEvent, OnPointerPressedForAutoPlay, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, OnPointerReleasedForAutoPlay, RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, OnPointerReleasedForAutoPlay, RoutingStrategies.Bubble, handledEventsToo: true);
        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _autoPlayTimer.Stop();
        _autoPlayTimer.Tick -= OnAutoPlayTick;
        RemoveHandler(PointerPressedEvent, OnPointerPressedForAutoPlay);
        RemoveHandler(PointerReleasedEvent, OnPointerReleasedForAutoPlay);
        RemoveHandler(PointerCaptureLostEvent, OnPointerReleasedForAutoPlay);
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == AutoPlayProperty || change.Property == AutoPlayIntervalProperty || change.Property == IsPausedProperty ||
            change.Property == IsPointerOverProperty || change.Property == IsKeyboardFocusWithinProperty || change.Property == IsEnabledProperty ||
            change.Property == KitPreferences.ReduceMotionProperty || change.Property == ItemCountProperty)
        {
            UpdateAutoPlay();
        }
        else if (change.Property == SelectedIndexProperty)
        {
            // A page the user chose should stay for a full interval, not be taken away mid-read.
            if (_autoPlayTimer.IsEnabled) { _autoPlayTimer.Stop(); _autoPlayTimer.Start(); }
            UpdateArrowButtons();
        }

        if (change.Property == ShowArrowsProperty) PseudoClasses.Set(":arrows", ShowArrows);
        if (change.Property == IsLoopingProperty || change.Property == ItemCountProperty) UpdateArrowButtons();
    }

    private void OnPreviousClick(object? sender, RoutedEventArgs e) { MovePrevious(); e.Handled = true; }

    private void OnNextClick(object? sender, RoutedEventArgs e) { MoveNext(); e.Handled = true; }

    private void OnPlayPauseClick(object? sender, RoutedEventArgs e) { SetCurrentValue(IsPausedProperty, !IsPaused); e.Handled = true; }

    private void OnAutoPlayTick(object? sender, EventArgs e) => AdvanceAutoPlay();

    private void OnPointerPressedForAutoPlay(object? sender, PointerPressedEventArgs e) { _pointerDown = true; UpdateAutoPlay(); }

    private void OnPointerReleasedForAutoPlay(object? sender, RoutedEventArgs e) { _pointerDown = false; UpdateAutoPlay(); }

    private void UpdateAutoPlay()
    {
        PseudoClasses.Set(":autoplay", AutoPlay);
        PseudoClasses.Set(":paused", IsPaused);

        var shouldRun = AutoPlay && !IsPaused && !_pointerDown && !IsPointerOver && !IsKeyboardFocusWithin &&
                        IsEffectivelyEnabled && ItemCount > 1 && this.IsAttachedToVisualTree() && !KitPreferences.GetReduceMotion(this);

        if (shouldRun)
        {
            _autoPlayTimer.Interval = AutoPlayInterval;
            if (!_autoPlayTimer.IsEnabled) _autoPlayTimer.Start();
        }
        else
        {
            _autoPlayTimer.Stop();
        }

        RaisePropertyChanged(IsPlayingProperty, !shouldRun, shouldRun);
        if (_playPauseButton is not null) _playPauseButton.Content = IsPaused ? "▶" : "⏸";
    }

    private void UpdateArrowButtons()
    {
        if (_previousButton is not null) _previousButton.IsEnabled = IsLooping ? ItemCount > 1 : SelectedIndex > 0;
        if (_nextButton is not null) _nextButton.IsEnabled = IsLooping ? ItemCount > 1 : SelectedIndex < ItemCount - 1;
    }

    /// <summary>Defines the <see cref="IsPlaying"/> property.</summary>
    public static readonly DirectProperty<Carousel, bool> IsPlayingProperty =
        AvaloniaProperty.RegisterDirect<Carousel, bool>(nameof(IsPlaying), o => o.IsPlaying);
}
