using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Kit.Controls;

internal sealed class ModalFocus
{
    private Control? _owner;
    private IInputElement? _previous;
    private Func<Control?>? _scope;
    private Func<bool>? _trap;
    private int _generation;

    public void Open(Control owner, Func<Control?> scope, Func<Control?> initial, Func<bool> trap)
    {
        if (_owner is not null) return;
        _owner = owner;
        _previous = TopLevel.GetTopLevel(owner)?.FocusManager?.GetFocusedElement();
        _scope = scope;
        _trap = trap;
        owner.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
        var generation = ++_generation;
        Dispatcher.UIThread.Post(() =>
        {
            if (_owner != owner || generation != _generation) return;
            var surface = scope();
            if (surface is null) return;
            var target = initial();
            if (target is null || !surface.GetSelfAndVisualDescendants().Contains(target) || !CanFocus(target))
                target = Candidates(surface).FirstOrDefault();
            if (target?.Focus() != true) owner.Focus();
        }, DispatcherPriority.Loaded);
    }

    public void Close(Control? final, bool restore)
    {
        if (_owner is null) return;
        _owner.RemoveHandler(InputElement.KeyDownEvent, OnKeyDown);
        _owner = null;
        _generation++;
        if (restore)
        {
            if (final is not null && CanFocus(final)) final.Focus();
            else if (_previous is Control previous && CanFocus(previous)) previous.Focus();
        }
        _previous = null;
        _scope = null;
        _trap = null;
    }

    private static bool CanFocus(Control control) => control.Focusable && control.IsEffectivelyEnabled && control.IsEffectivelyVisible;
    private static IEnumerable<Control> Candidates(Control surface) => surface.GetSelfAndVisualDescendants().OfType<Control>()
        .Where(CanFocus).Where(control => KeyboardNavigation.GetTabIndex(control) >= 0).OrderBy(KeyboardNavigation.GetTabIndex);

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Tab || _trap?.Invoke() != true || _scope?.Invoke() is not { } surface) return;
        var candidates = Candidates(surface).ToList();
        if (candidates.Count > 0)
        {
            var focused = TopLevel.GetTopLevel(surface)?.FocusManager?.GetFocusedElement();
            var current = candidates.FindIndex(candidate => ReferenceEquals(candidate, focused));
            var reverse = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            var next = current < 0 ? (reverse ? candidates.Count - 1 : 0)
                : (current + (reverse ? -1 : 1) + candidates.Count) % candidates.Count;
            candidates[next].Focus(NavigationMethod.Tab, e.KeyModifiers);
        }
        e.Handled = true;
    }
}
