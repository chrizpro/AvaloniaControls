using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;

namespace AvaloniaControls.Kit.Controls;

/// <summary>What a <see cref="Timeline"/> shows.</summary>
public enum TimelineMode
{
    /// <summary>Things that happened, in order: a history with times, dots and details. The default.</summary>
    Events,

    /// <summary>Steps toward a goal: numbered markers, a current step, and the steps before it marked done.</summary>
    Stepper,
}

public partial class Timeline
{
    /// <summary>Defines the <see cref="Mode"/> property.</summary>
    public static readonly StyledProperty<TimelineMode> ModeProperty =
        AvaloniaProperty.Register<Timeline, TimelineMode>(nameof(Mode));

    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<Timeline, Orientation>(nameof(Orientation), Orientation.Vertical);

    /// <summary>Defines the <see cref="CurrentIndex"/> property.</summary>
    public static readonly StyledProperty<int> CurrentIndexProperty =
        AvaloniaProperty.Register<Timeline, int>(nameof(CurrentIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, coerce: (_, value) => Math.Max(-1, value));

    /// <summary>Defines the <see cref="IsInteractive"/> property.</summary>
    public static readonly StyledProperty<bool> IsInteractiveProperty =
        AvaloniaProperty.Register<Timeline, bool>(nameof(IsInteractive));

    /// <summary>Defines the <see cref="CanMoveTo"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanMoveToProperty =
        AvaloniaProperty.Register<Timeline, Func<int, bool>?>(nameof(CanMoveTo));

    private int _lastCurrent = 0;

    /// <summary>
    /// Events, the default, or Stepper. In stepper mode each entry is a numbered step: the ones before
    /// <see cref="CurrentIndex"/> are done, the one at it is current, and the rest are still to come.
    /// </summary>
    public TimelineMode Mode { get => GetValue(ModeProperty); set => SetValue(ModeProperty, value); }

    /// <summary>
    /// Lays the steps out down the page, the default, or across it. Only a stepper turns across; a history of events
    /// always runs down.
    /// </summary>
    public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

    /// <summary>
    /// The step the work has reached, counting from zero. Steps before it show as done and steps after it as upcoming.
    /// Minus one means none has started; a number past the last step means all are done. Binds two-way.
    /// </summary>
    public int CurrentIndex { get => GetValue(CurrentIndexProperty); set => SetValue(CurrentIndexProperty, value); }

    /// <summary>Lets people press a step to make it current. Off, the stepper only shows progress and the application moves it.</summary>
    public bool IsInteractive { get => GetValue(IsInteractiveProperty); set => SetValue(IsInteractiveProperty, value); }

    /// <summary>Optional policy for moving to a step by pressing it or by <see cref="MoveTo"/>, <see cref="Next"/> and <see cref="Back"/>.</summary>
    public Func<int, bool>? CanMoveTo { get => GetValue(CanMoveToProperty); set => SetValue(CanMoveToProperty, value); }

    /// <summary>Raised after <see cref="CurrentIndex"/> changes, with the old and new index.</summary>
    public event EventHandler<IndexSelectionChangedEventArgs>? CurrentChanged;

    /// <summary>True when <see cref="Next"/> can move on to another step.</summary>
    public bool CanGoNext => CurrentIndex < ItemCount - 1 && CanMoveTo?.Invoke(CurrentIndex + 1) != false;

    /// <summary>True when <see cref="Back"/> can move to the step before.</summary>
    public bool CanGoBack => CurrentIndex > 0 && CanMoveTo?.Invoke(CurrentIndex - 1) != false;

    /// <summary>Moves to a step by index. Returns false for an invalid index or one the policy refuses.</summary>
    public bool MoveTo(int index)
    {
        if (index < 0 || index >= ItemCount || index == CurrentIndex || CanMoveTo?.Invoke(index) == false) return false;
        SetCurrentValue(CurrentIndexProperty, index);
        return CurrentIndex == index;
    }

    /// <summary>Moves to the next step.</summary>
    public bool Next() => MoveTo(CurrentIndex + 1);

    /// <summary>Moves to the previous step.</summary>
    public bool Back() => MoveTo(CurrentIndex - 1);

    /// <summary>Marks every step done, by moving the current step past the last one.</summary>
    public void Complete() => SetCurrentValue(CurrentIndexProperty, ItemCount);

    /// <summary>Raises <see cref="CurrentChanged"/>.</summary>
    protected virtual void OnCurrentChanged(IndexSelectionChangedEventArgs e) => CurrentChanged?.Invoke(this, e);

    private void UpdateStepperProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ModeProperty || change.Property == OrientationProperty)
        {
            PseudoClasses.Set(":stepper", Mode == TimelineMode.Stepper);
            PseudoClasses.Set(":horizontal", Mode == TimelineMode.Stepper && Orientation == Orientation.Horizontal);
        }

        if (change.Property == CurrentIndexProperty)
        {
            var previous = _lastCurrent;
            _lastCurrent = CurrentIndex;
            OnCurrentChanged(new IndexSelectionChangedEventArgs(previous, CurrentIndex));
        }

        if (change.Property == ModeProperty || change.Property == OrientationProperty || change.Property == CurrentIndexProperty || change.Property == IsInteractiveProperty)
        {
            SyncAll();
        }
    }
}

[PseudoClasses(":stepper", ":horizontal", ":completed", ":current", ":upcoming", ":error", ":interactive")]
public partial class TimelineItem
{
    /// <summary>Defines the <see cref="HasError"/> property.</summary>
    public static readonly StyledProperty<bool> HasErrorProperty =
        AvaloniaProperty.Register<TimelineItem, bool>(nameof(HasError));

    /// <summary>Defines the <see cref="StepText"/> property.</summary>
    public static readonly DirectProperty<TimelineItem, string> StepTextProperty =
        AvaloniaProperty.RegisterDirect<TimelineItem, string>(nameof(StepText), o => o.StepText);

    /// <summary>Defines the <see cref="BodyMargin"/> property.</summary>
    public static readonly DirectProperty<TimelineItem, Thickness> BodyMarginProperty =
        AvaloniaProperty.RegisterDirect<TimelineItem, Thickness>(nameof(BodyMargin), o => o.BodyMargin);

    private Thickness _bodyMargin = new(12, 0, 0, 26);
    private string _stepText = "";
    private int _stepIndex = -1;
    private bool _stepInteractive;

    /// <summary>Marks a step whose work was rejected, so it can be found and fixed. Shows in the danger color in a stepper.</summary>
    public bool HasError { get => GetValue(HasErrorProperty); set => SetValue(HasErrorProperty, value); }

    /// <summary>What the marker shows in a stepper when there is no custom <see cref="Marker"/>: the step number, a check once done, or an exclamation mark for an error.</summary>
    public string StepText { get => _stepText; private set => SetAndRaise(StepTextProperty, ref _stepText, value); }

    /// <summary>
    /// The space around the title and details: a gap beside the marker column and the entry spacing below.
    /// A template binding rather than a converter, so the styles for left, last and horizontal entries can replace it.
    /// </summary>
    public Thickness BodyMargin { get => _bodyMargin; private set => SetAndRaise(BodyMarginProperty, ref _bodyMargin, value); }

    internal void RefreshBodyMargin() => BodyMargin = new Thickness(12, 0, 0, ItemSpacing);

    internal void SyncStep(int index, int current, Timeline timeline)
    {
        RefreshBodyMargin();
        var stepper = timeline.Mode == TimelineMode.Stepper;
        _stepIndex = index;
        _stepInteractive = stepper && timeline.IsInteractive;

        PseudoClasses.Set(":stepper", stepper);
        PseudoClasses.Set(":horizontal", stepper && timeline.Orientation == Orientation.Horizontal);
        PseudoClasses.Set(":interactive", _stepInteractive);
        PseudoClasses.Set(":error", stepper && HasError);
        PseudoClasses.Set(":completed", stepper && !HasError && index < current);
        PseudoClasses.Set(":current", stepper && !HasError && index == current);
        PseudoClasses.Set(":upcoming", stepper && !HasError && index > current);

        StepText = !stepper ? "" : HasError ? "!" : index < current ? "✓" : (index + 1).ToString(System.Globalization.CultureInfo.CurrentCulture);
        UpdateTimelineLayout(stepper && timeline.Orientation == Orientation.Horizontal);
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_stepInteractive || e.InitialPressMouseButton != MouseButton.Left) return;
        if ((Parent as Timeline ?? this.FindLogicalAncestorOfType<Timeline>()) is { } timeline && timeline.MoveTo(_stepIndex)) e.Handled = true;
    }
}
