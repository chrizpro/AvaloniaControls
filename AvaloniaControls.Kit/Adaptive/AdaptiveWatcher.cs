using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Adaptive;

/// <summary>
/// Keeps one control's view of <see cref="Adaptive.FormFactor"/> and <see cref="Adaptive.InputMode"/>
/// current, and tells it when either changes.
/// </summary>
/// <remarks>
/// Composed into each control rather than inherited from, because the controls in this library
/// extend three different Avalonia base types and there is no common base to put this on.
/// </remarks>
internal sealed class AdaptiveWatcher(Control owner, Action changed)
{
    private TopLevel? _topLevel;

    /// <summary>The room available, as of the last <see cref="Refresh"/>.</summary>
    public FormFactor FormFactor { get; private set; } = FormFactor.Expanded;

    /// <summary>The input in use, as of the last <see cref="Refresh"/>.</summary>
    public InputMode InputMode { get; private set; } = InputMode.Pointer;

    /// <summary>True when hover is not a real affordance and targets need the touch floor.</summary>
    public bool IsTouch => InputMode == InputMode.Touch;

    /// <summary>Call from <c>OnAttachedToVisualTree</c>.</summary>
    public void Attach()
    {
        _topLevel = TopLevel.GetTopLevel(owner);

        if (_topLevel is not null)
        {
            _topLevel.PropertyChanged += OnTopLevelPropertyChanged;
        }

        Refresh();
    }

    /// <summary>Call from <c>OnDetachedFromVisualTree</c>.</summary>
    public void Detach()
    {
        if (_topLevel is not null)
        {
            _topLevel.PropertyChanged -= OnTopLevelPropertyChanged;
            _topLevel = null;
        }
    }

    /// <summary>
    /// True when either value moved. The input mode and the two overrides arrive as ordinary
    /// property changes on the owner because they are inherited attached properties, so the owner
    /// only has to forward those; the window width is what this class subscribes to.
    /// </summary>
    public static bool IsAdaptiveProperty(AvaloniaProperty property) =>
        property == KitAdaptive.FormFactorProperty ||
        property == KitAdaptive.InputModeProperty ||
        property == KitAdaptive.DetectedInputModeProperty;

    /// <summary>Recomputes, and raises the change callback only if something actually moved.</summary>
    public void Refresh()
    {
        var formFactor = KitAdaptive.ResolveFormFactor(owner);
        var inputMode = KitAdaptive.ResolveInputMode(owner);

        if (formFactor == FormFactor && inputMode == InputMode)
        {
            return;
        }

        FormFactor = formFactor;
        InputMode = inputMode;
        changed();
    }

    private void OnTopLevelPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TopLevel.ClientSizeProperty)
        {
            Refresh();
        }
    }
}
