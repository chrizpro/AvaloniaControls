using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

// Stop gestures before a child track, picker or selector handles them. Tab and copy still work,
// and application bindings can continue to update a display-only control.
internal static class ReadOnlyInput
{
    public static void Install(Control control, Func<bool> isReadOnly)
    {
        control.AddHandler(InputElement.PointerPressedEvent, (_, e) =>
        {
            if (!isReadOnly() || IsReadOnlyTextBox(e.Source)) return;
            control.Focus();
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
        control.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
        {
            if (isReadOnly()) e.Handled = true;
        }, RoutingStrategies.Tunnel);
        control.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            if (isReadOnly() && !IsReadOnlyTextBox(e.Source) && e.Key != Key.Tab &&
                !(e.Key == Key.C && (e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta))))
                e.Handled = true;
        }, RoutingStrategies.Tunnel);
        control.AddHandler(InputElement.TextInputEvent, (_, e) =>
        {
            if (isReadOnly()) e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    private static bool IsReadOnlyTextBox(object? source) => source is Visual visual &&
        visual.GetSelfAndVisualAncestors().OfType<TextBox>().Any(textBox => textBox.IsReadOnly);
}
