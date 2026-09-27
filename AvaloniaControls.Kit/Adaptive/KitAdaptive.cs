using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaControls.Kit.Adaptive;

/// <summary>
/// The axis every adaptive control in this library switches on: how wide the window is, and what
/// the person is driving it with.
/// </summary>
/// <remarks>
/// <para>
/// Neither value is derived from the operating system, and that is the point. A control that asks
/// "am I on Android?" is wrong on a Windows tablet, wrong in a snapped window, wrong in a small
/// browser frame, and — because a WebAssembly build reports its platform as the browser — wrong in
/// this library's own documentation playground. Asking "how much room do I have, and is there a
/// mouse?" is right in all four.
/// </para>
/// <para>
/// Both values can be forced. <see cref="FormFactorProperty"/> and <see cref="InputModeProperty"/>
/// are inherited attached properties, so setting one on a window or a panel applies it to every Kit
/// control beneath it — which is how the documentation site renders a real mobile layout inside a
/// device frame on a desktop browser.
/// </para>
/// </remarks>
public static class KitAdaptive
{
    /// <summary>
    /// Forces the form factor for a subtree, overriding the measured window width. Inherited.
    /// </summary>
    public static readonly AttachedProperty<FormFactor?> FormFactorProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, FormFactor?>(
            "FormFactor", typeof(KitAdaptive), inherits: true);

    /// <summary>
    /// Forces the input mode for a subtree, overriding what the last pointer event reported.
    /// Inherited.
    /// </summary>
    public static readonly AttachedProperty<InputMode?> InputModeProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, InputMode?>(
            "InputMode", typeof(KitAdaptive), inherits: true);

    /// <summary>
    /// What the last pointer event on this window reported. Written on the <see cref="TopLevel"/>
    /// and inherited down to every control in it, so a control gets change notification for free.
    /// </summary>
    internal static readonly AttachedProperty<InputMode> DetectedInputModeProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, InputMode>(
            "DetectedInputMode", typeof(KitAdaptive), InputMode.Pointer, inherits: true);

    static KitAdaptive()
    {
        // One handler per window, registered on the class rather than per control, tunnelling so it
        // sees the event before anything can mark it handled. handledEventsToo covers the rest:
        // knowing what the input was must not depend on who consumed it.
        InputElement.PointerPressedEvent.AddClassHandler<TopLevel>(
            (top, e) => Detect(top, e.Pointer.Type),
            RoutingStrategies.Tunnel,
            handledEventsToo: true);

        // A mouse move with no button down cannot come from a finger, so it is the signal that the
        // person has put the touchscreen down and picked the mouse back up. Touch is not inferred
        // from movement, only from a press, because a stray move must not undo a real tap.
        InputElement.PointerMovedEvent.AddClassHandler<TopLevel>(
            (top, e) =>
            {
                if (e.Pointer.Type != PointerType.Touch)
                {
                    Detect(top, e.Pointer.Type);
                }
            },
            RoutingStrategies.Tunnel,
            handledEventsToo: true);
    }

    /// <summary>
    /// Widest window still treated as <see cref="FormFactor.Compact"/>, in device-independent
    /// pixels. Set it before the first control is created; changing it later does not re-notify.
    /// </summary>
    public static double CompactMaxWidth { get; set; } = 600;

    /// <summary>
    /// Widest window still treated as <see cref="FormFactor.Medium"/>, in device-independent pixels.
    /// </summary>
    public static double MediumMaxWidth { get; set; } = 1024;

    /// <summary>Reads the <see cref="FormFactorProperty"/> override. Null means "measure instead".</summary>
    public static FormFactor? GetFormFactor(StyledElement element) => element.GetValue(FormFactorProperty);

    /// <summary>Forces the form factor for <paramref name="element"/> and everything beneath it.</summary>
    public static void SetFormFactor(StyledElement element, FormFactor? value) =>
        element.SetValue(FormFactorProperty, value);

    /// <summary>Reads the <see cref="InputModeProperty"/> override. Null means "detect instead".</summary>
    public static InputMode? GetInputMode(StyledElement element) => element.GetValue(InputModeProperty);

    /// <summary>Forces the input mode for <paramref name="element"/> and everything beneath it.</summary>
    public static void SetInputMode(StyledElement element, InputMode? value) =>
        element.SetValue(InputModeProperty, value);

    /// <summary>Classifies a window width against the breakpoints.</summary>
    public static FormFactor FromWidth(double width) =>
        width <= CompactMaxWidth ? FormFactor.Compact :
        width <= MediumMaxWidth ? FormFactor.Medium :
        FormFactor.Expanded;

    /// <summary>
    /// The form factor in force for <paramref name="element"/>: the nearest override if there is
    /// one, otherwise the width of the window it is in.
    /// </summary>
    public static FormFactor ResolveFormFactor(StyledElement element)
    {
        if (element.GetValue(FormFactorProperty) is { } forced)
        {
            return forced;
        }

        // Before a control is in a window there is nothing to measure, and Expanded is the safer
        // guess: it is the layout that does not surprise anyone on a desktop, and the value is
        // corrected the moment the control attaches.
        return element is Visual visual && TopLevel.GetTopLevel(visual) is { } top
            ? FromWidth(top.ClientSize.Width)
            : FormFactor.Expanded;
    }

    /// <summary>
    /// The input mode in force for <paramref name="element"/>: the nearest override if there is
    /// one, otherwise what the last pointer event on its window reported.
    /// </summary>
    public static InputMode ResolveInputMode(StyledElement element) =>
        element.GetValue(InputModeProperty) ?? element.GetValue(DetectedInputModeProperty);

    private static void Detect(TopLevel top, PointerType pointer) =>
        top.SetValue(DetectedInputModeProperty, pointer == PointerType.Touch ? InputMode.Touch : InputMode.Pointer);
}
