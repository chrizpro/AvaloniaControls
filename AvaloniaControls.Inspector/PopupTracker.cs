using System.Collections.Concurrent;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

/// <summary>
/// Finds open popups, flyouts, context menus and tooltips that belong to a window. Desktop popups live in their own
/// top-level windows, and flyout content is not a logical child of its owner, so neither is reachable by walking the
/// window's trees.
/// </summary>
internal static class PopupTracker
{
    private static readonly List<WeakReference<Popup>> Opened = new();
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> FlyoutProperties = new();
    // Avalonia keeps a flyout's popup and a context menu's popup in non-public members.
    private static readonly PropertyInfo? FlyoutPopup =
        typeof(PopupFlyoutBase).GetProperty("Popup", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
    private static readonly FieldInfo? ContextMenuPopup =
        typeof(ContextMenu).GetField("_popup", BindingFlags.Instance | BindingFlags.NonPublic);
    private static IDisposable? _subscription;

    /// <summary>Starts recording popups as they open. Safe to call repeatedly.</summary>
    public static void Start()
    {
        _subscription ??= Popup.IsOpenProperty.Changed.Subscribe(new Observer(args =>
        {
            if (args.Sender is not Popup popup) return;
            lock (Opened)
            {
                Opened.RemoveAll(reference => !reference.TryGetTarget(out var known) || !known.IsOpen || known == popup);
                if (popup.IsOpen) Opened.Add(new WeakReference<Popup>(popup));
            }
        }));
    }

    /// <summary>Open popups that belong to the window, including ones opened before the inspector started.</summary>
    public static IReadOnlyList<Popup> OpenFor(Control window)
    {
        var found = new List<Popup>();
        lock (Opened)
            foreach (var reference in Opened)
                if (reference.TryGetTarget(out var popup)) found.Add(popup);
        foreach (var visual in window.GetVisualDescendants())
        {
            if (visual is Popup popup) found.Add(popup);
            if (visual is Control control) found.AddRange(AttachedPopups(control));
        }
        return found.Where(popup => popup.IsOpen && BelongsTo(popup, window)).Distinct().ToArray();
    }

    private static IEnumerable<Popup> AttachedPopups(Control control)
    {
        if (control.ContextMenu is { IsOpen: true } menu && ContextMenuPopup?.GetValue(menu) is Popup menuPopup)
            yield return menuPopup;
        foreach (var flyout in Flyouts(control))
            if (flyout is PopupFlyoutBase { IsOpen: true } && FlyoutPopup?.GetValue(flyout) is Popup popup)
                yield return popup;
    }

    private static IEnumerable<FlyoutBase> Flyouts(Control control)
    {
        if (FlyoutBase.GetAttachedFlyout(control) is { } attached) yield return attached;
        if (control.ContextFlyout is { } context) yield return context;
        // Button.Flyout, SplitButton.Flyout and similar properties on custom controls.
        var properties = FlyoutProperties.GetOrAdd(control.GetType(), type => type
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => typeof(FlyoutBase).IsAssignableFrom(property.PropertyType) && property.GetIndexParameters().Length == 0 &&
                property.Name != nameof(Control.ContextFlyout))
            .ToArray());
        foreach (var property in properties)
        {
            FlyoutBase? flyout;
            try { flyout = property.GetValue(control) as FlyoutBase; }
            catch (TargetInvocationException) { continue; }
            if (flyout != null) yield return flyout;
        }
    }

    private static bool BelongsTo(Popup popup, Control window) =>
        ReferenceEquals(TopLevel.GetTopLevel(popup), window) ||
        popup.GetLogicalAncestors().Contains(window) ||
        popup.PlacementTarget is { } target && ReferenceEquals(TopLevel.GetTopLevel(target), window);

    /// <summary>The separate top-level window hosting a desktop popup, or null for an overlay popup inside the window.</summary>
    public static TopLevel? SeparateRoot(Popup popup, Control window) =>
        popup.Host is TopLevel root && !ReferenceEquals(root, window) ? root : null;

    private sealed class Observer(Action<AvaloniaPropertyChangedEventArgs<bool>> next) : IObserver<AvaloniaPropertyChangedEventArgs<bool>>
    {
        public void OnNext(AvaloniaPropertyChangedEventArgs<bool> value) => next(value);
        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }
}
