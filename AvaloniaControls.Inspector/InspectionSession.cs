using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Diagnostics;
using Avalonia.LogicalTree;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

public enum InspectionTree { Logical, Visual }

public enum ControlPresence { All, Active, Inactive }

public sealed record ControlNode(Control Control, IReadOnlyList<ControlNode> Children)
{
    public string Label => Control.GetType().Name + (string.IsNullOrEmpty(Control.Name) ? "" : $" #{Control.Name}");
    public override string ToString() => Label;
}

public sealed record InspectedProperty(AvaloniaProperty Property, object? Value, bool IsLocal)
{
    public string Name => Property.Name;
    public bool CanEdit => !Property.IsReadOnly && ValueConversion.Supports(Property.PropertyType);
    public BindingPriority Priority { get; init; }
    public bool IsCurrentValueOverride { get; init; }
    public string Source => DescribeSource(Property, Priority);
    internal static string DescribeSource(AvaloniaProperty property, BindingPriority priority) =>
        property.IsDirect ? "Direct property" : DescribePriority(priority);
    internal static string DescribePriority(BindingPriority priority) => priority switch
    {
        BindingPriority.Animation => "Animation",
        BindingPriority.LocalValue => "Local value",
        BindingPriority.StyleTrigger => "Style trigger",
        BindingPriority.Template => "Template",
        BindingPriority.Style => "Style",
        BindingPriority.Inherited => "Inherited",
        BindingPriority.Unset => "Default",
        _ => priority.ToString()
    };
    public string Details => $"{Property.OwnerType.Name} · {Property.PropertyType.Name} · {Source}"
        + (IsCurrentValueOverride ? " · current value overridden" : "");
    public override string ToString() => $"{Name}: {InspectionSession.Format(Value)}  [{Details}]";
}

public sealed record StateValue(string Name, string Value)
{
    internal object? Context { get; init; }
    internal PropertyInfo? Property { get; init; }
    public bool CanEdit => Context != null && Property?.SetMethod is { IsPublic: true } setter
        && !setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit))
        && ValueConversion.Supports(Property.PropertyType);
    /// <summary>The member's current value, kept so an object or collection can be opened.</summary>
    internal object? Raw { get; init; }
    public string Details => Property == null
        ? (CanInspect ? $"{Raw!.GetType().Name} · Open to see its members" : "")
        : $"{Property.PropertyType.Name} · {(CanEdit ? "Editable" : "Read-only")}{(CanInspect ? " · Open to see its members" : "")}";
    /// <summary>The value is an object or collection whose members can be listed.</summary>
    public bool CanInspect => Raw is { } value && !InspectionSession.IsLeaf(value.GetType());
}
public sealed record InspectionChange(DateTimeOffset Time, string Source, string Property, string Value)
{
    public string? PreviousValue { get; init; }
    public bool? Handled { get; init; }
    public bool IsPinned { get; init; }
    /// <summary>The value came from an animation or transition; consecutive frames share this entry.</summary>
    public bool IsAnimation { get; init; }
    public string? Category { get; init; }
    public InspectionSnapshot? Snapshot { get; init; }
    public override string ToString() => Handled is { } handled
        ? $"{Time:HH:mm:ss.fff}  {Property}{(Value.Length > 0 ? " " + Value : "")} · {Source}{(handled ? " · handled" : "")}"
        : $"{Time:HH:mm:ss.fff}  {(IsPinned ? "Pinned · " : "")}{Source}.{Property}"
            + (PreviousValue is { } previous ? $"  {previous} → {Value}" : $" = {Value}");
}

public sealed record SnapshotValue(string Name, string Value)
{
    public override string ToString() => $"{Name}: {Value}";
}

public sealed record PropertySource(string Source, string Priority, string Value, bool Active, bool Wins)
{
    public override string ToString() =>
        $"{(Wins ? "Effective" : Active ? "Overridden" : "Inactive")} · {Source} · {Priority} = {Value}";
}

/// <summary>A style or control theme that targets the selected control.</summary>
public sealed record AppliedStyle(string Selector, bool Active, string Priority, IReadOnlyList<string> Properties)
{
    public override string ToString() => $"{(Active ? "Active" : "Inactive")} · {Selector} · {string.Join(", ", Properties)}";
}

public sealed record InspectionSnapshot(string Control, string? DataContext,
    IReadOnlyList<SnapshotValue> Properties, IReadOnlyList<SnapshotValue> State)
{
    public IReadOnlyList<SnapshotValue> Watches { get; init; } = Array.Empty<SnapshotValue>();
}

/// <summary>A UI-thread inspection session. Observes only the selected control and its DataContext.</summary>
public sealed class InspectionSession : IDisposable
{
    private readonly Control _root;
    private readonly Stack<Action> _undo = new();
    private readonly Dictionary<string, bool> _forced = new(StringComparer.Ordinal);
    private readonly ObservableCollection<InspectionWatch> _watchRows = new();
    private readonly List<WatchSubscription> _watches = new();
    private const int WatchLimit = 32;
    private sealed record WatchSubscription(object Target, object Property, Func<string> Read,
        InspectionWatch Row, Action Detach, bool Poll);
    private INotifyPropertyChanged? _state;
    private INotifyPropertyChanged? _nestedState;
    private readonly List<(string Name, object Value)> _statePath = new();
    private bool _capturing;
    private bool _disposed;
    public Control? Selected { get; private set; }
    public ObservableCollection<InspectionChange> Changes { get; } = new();
    public ReadOnlyObservableCollection<InspectionWatch> Watches { get; }
    public int TimelineCapacity { get; }
    public bool IsRecording { get; set; } = true;
    public bool CanUndo => _undo.Count > 0;
    public event EventHandler? Changed;

    public InspectionSession(Control root, int timelineCapacity = 300)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentNullException.ThrowIfNull(root);
        if (timelineCapacity < 1) throw new ArgumentOutOfRangeException(nameof(timelineCapacity));
        _root = root;
        TimelineCapacity = timelineCapacity;
        Watches = new(_watchRows);
    }

    public ControlNode GetTree(InspectionTree tree = InspectionTree.Logical, string? search = null) =>
        GetTree(tree, search, ControlPresence.All);

    /// <summary>Open popups to include: flyouts under their owner in the logical tree, separate popup windows in the visual tree.</summary>
    internal Func<IEnumerable<Avalonia.Controls.Primitives.Popup>>? Popups { get; set; }

    private Dictionary<Control, List<Control>> PopupChildren(InspectionTree tree)
    {
        var extras = new Dictionary<Control, List<Control>>();
        void Add(Control owner, Control child)
        {
            if (!extras.TryGetValue(owner, out var list)) extras[owner] = list = new();
            if (!list.Contains(child)) list.Add(child);
        }
        foreach (var popup in Popups?.Invoke() ?? [])
        {
            if (tree == InspectionTree.Logical)
            {
                // A flyout's popup names its owner as logical parent, but the owner does not list it as a child.
                var owner = popup.GetLogicalParent() as Control ?? _root;
                if (!owner.GetLogicalChildren().Contains(popup)) Add(owner, popup);
            }
            else if (PopupTracker.SeparateRoot(popup, _root) is Control root) Add(_root, root);
        }
        return extras;
    }

    public ControlNode GetTree(InspectionTree tree, string? search, ControlPresence presence)
    {
        Verify();
        var extras = PopupChildren(tree);
        ControlNode Build(Control control)
        {
            // The inspector's own highlight lives in the app's adorner layer; it is not part of the app.
            IEnumerable<Control> children = tree == InspectionTree.Visual
                ? control.GetVisualChildren().OfType<Control>().Where(child => child is not LayoutAdorner)
                : control.GetLogicalChildren().OfType<Control>();
            if (extras.TryGetValue(control, out var popups)) children = children.Concat(popups).Distinct();
            var nodes = children.Select(Build).ToArray();
            return new(control, presence == ControlPresence.All && string.IsNullOrWhiteSpace(search)
                ? nodes : nodes.Where(Matches).ToArray());
        }
        bool Matches(ControlNode node)
        {
            if (node.Children.Count > 0) return true;
            var active = node.Control.IsAttachedToVisualTree() && node.Control.IsEffectivelyVisible;
            return (presence == ControlPresence.All || active == (presence == ControlPresence.Active)) &&
                (string.IsNullOrWhiteSpace(search) || node.Label.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        return Build(_root);
    }

    public void Select(Control? control)
    {
        Verify();
        ReleaseForcedStates();
        DetachControl();
        DetachState();
        Selected = control;
        ResetStatePath();
        if (control != null)
        {
            control.PropertyChanged += OnControlChanged;
            control.Classes.CollectionChanged += OnClassesChanged;
            AttachState();
        }
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public IReadOnlyList<InspectedProperty> GetProperties()
    {
        Verify();
        if (Selected is not { } control) return Array.Empty<InspectedProperty>();
        return AvaloniaPropertyRegistry.Instance.GetRegistered(control.GetType())
            .Concat(AvaloniaPropertyRegistry.Instance.GetRegisteredAttached(control.GetType()))
            .Distinct().OrderBy(p => p.Name)
            .Select(p =>
            {
                var diagnostic = control.GetDiagnostic(p);
                return new InspectedProperty(p, control.GetValue(p), diagnostic.Priority == BindingPriority.LocalValue)
                {
                    Priority = diagnostic.Priority,
                    IsCurrentValueOverride = diagnostic.IsOverriddenCurrentValue
                };
            }).ToArray();
    }

    private const int ItemLimit = 200;

    /// <summary>Members of the DataContext, or of the nested object or collection opened with <see cref="InspectState"/>.</summary>
    public IReadOnlyList<StateValue> GetState()
    {
        Verify();
        if (CurrentState is not { } context) return Array.Empty<StateValue>();
        if (_statePath.Count > 0 && context is System.Collections.IEnumerable items and not string)
            return ReadItems(items);
        return context.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetMethod?.IsPublic == true && p.GetIndexParameters().Length == 0).OrderBy(p => p.Name)
            .Select(p => ReadState(context, p)).ToArray();
    }

    private static StateValue[] ReadItems(System.Collections.IEnumerable items)
    {
        var rows = new List<StateValue>();
        try
        {
            foreach (var item in items)
            {
                if (rows.Count == ItemLimit)
                {
                    rows.Add(new StateValue("…", $"Showing the first {ItemLimit} items"));
                    break;
                }
                rows.Add(new StateValue($"[{rows.Count}]", Format(item)) { Context = items, Raw = item });
            }
        }
        catch (Exception error) when (error is InvalidOperationException or NotSupportedException)
        {
            rows.Add(new StateValue("…", $"<enumeration failed: {error.Message}>"));
        }
        return rows.ToArray();
    }

    /// <summary>The object whose members <see cref="GetState"/> lists.</summary>
    private object? CurrentState => _statePath.Count > 0 ? _statePath[^1].Value : Selected?.DataContext;

    /// <summary>Type of the DataContext followed by each opened member name, e.g. Order › Customer.</summary>
    public IReadOnlyList<string> StatePath => Selected?.DataContext is { } root
        ? [root.GetType().Name, .. _statePath.Select(step => step.Name)]
        : [];

    /// <summary>Opens a nested object or collection so its members are listed. Edits and pins then apply to it.</summary>
    public bool InspectState(StateValue state)
    {
        Verify();
        if (!state.CanInspect || !ReferenceEquals(state.Context, CurrentState)) return false;
        _statePath.Add((state.Name, state.Raw!));
        AttachNestedState();
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <summary>Returns to the object that contains the one currently listed.</summary>
    public void StateBack()
    {
        Verify();
        if (_statePath.Count == 0) return;
        _statePath.RemoveAt(_statePath.Count - 1);
        AttachNestedState();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void ResetStatePath()
    {
        _statePath.Clear();
        AttachNestedState();
    }

    private void AttachNestedState()
    {
        if (_nestedState != null) _nestedState.PropertyChanged -= OnNestedStateChanged;
        _nestedState = _statePath.Count > 0 ? CurrentState as INotifyPropertyChanged : null;
        if (_nestedState != null) _nestedState.PropertyChanged += OnNestedStateChanged;
    }

    private void OnNestedStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        void Update()
        {
            if (!_disposed && ReferenceEquals(sender, _nestedState)) Changed?.Invoke(this, EventArgs.Empty);
        }
        if (Dispatcher.UIThread.CheckAccess()) Update(); else Dispatcher.UIThread.Post(Update);
    }

    internal static bool IsLeaf(Type type) =>
        ValueConversion.Supports(type) || type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) ||
        type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(Guid) || type == typeof(Uri) ||
        typeof(Type).IsAssignableFrom(type) || typeof(Delegate).IsAssignableFrom(type) || type == typeof(IntPtr);

    public IReadOnlyList<PropertySource> ExplainProperty(AvaloniaProperty property)
    {
        Verify();
        return Selected is { } control ? ExplainProperty(control, property) : Array.Empty<PropertySource>();
    }

    internal static IReadOnlyList<PropertySource> ExplainProperty(Control control, AvaloniaProperty property)
    {
        var effective = control.GetDiagnostic(property);
        var priority = InspectedProperty.DescribeSource(property, effective.Priority);
        var rows = new List<PropertySource>();
        var foundWinner = false;
        // Avalonia evaluates the style frames from last to first within a priority.
        foreach (var frame in StyleFrameReader.Read(control, property).Reverse())
        {
            var source = frame.Source switch
            {
                Style { Selector: { } selector } => selector.ToString(),
                ControlTheme { TargetType: { } type } => $"{type.Name} theme",
                string label => label,
                _ => frame.Type
            };
            var wins = !foundWinner && !effective.IsOverriddenCurrentValue && frame.Active &&
                effective.Priority == frame.Priority && Equals(frame.Candidate, effective.Value);
            foundWinner |= wins;
            rows.Add(new(source, InspectedProperty.DescribeSource(property, frame.Priority),
                Format(frame.Candidate), frame.Active, wins));
        }
        if (!foundWinner)
        {
            var source = effective.IsOverriddenCurrentValue ? "Current value override" : priority;
            rows.Insert(0, new(source, priority, Format(control.GetValue(property)), true, true));
        }
        return rows.OrderByDescending(row => row.Wins).ThenByDescending(row => row.Active).ToArray();
    }

    /// <summary>Styles and control themes that target the selected control, most specific last as Avalonia applies them.</summary>
    public IReadOnlyList<AppliedStyle> GetAppliedStyles()
    {
        Verify();
        if (Selected is not { } control) return Array.Empty<AppliedStyle>();
        return StyleFrameReader.ReadFrames(control)
            .Where(frame => frame.Source is StyleBase)
            .Select(frame => new AppliedStyle(DescribeStyle(frame.Source, frame.Type),
                frame.Active, InspectedProperty.DescribePriority(frame.Priority), frame.Properties))
            .ToArray();
    }

    private static string DescribeStyle(object? source, string fallback) => source switch
    {
        Style { Selector: { } selector } => selector.ToString(),
        ControlTheme { TargetType: { } type } => $"{type.Name} theme",
        _ => fallback
    };

    /// <summary>Pseudoclasses that the inspector has forced on the selected control.</summary>
    public IReadOnlyCollection<string> ForcedStates => _forced.Keys;

    /// <summary>
    /// Forces a pseudoclass such as :pointerover on the selected control so its styles can be inspected.
    /// The control's own input handling can still change it; releasing restores what was there before.
    /// </summary>
    public void SetForcedState(string pseudoClass, bool on)
    {
        Verify();
        if (Selected is not { } control || !pseudoClass.StartsWith(':')) return;
        var classes = (IPseudoClasses)control.Classes;
        if (on)
        {
            if (_forced.ContainsKey(pseudoClass)) return;
            _forced[pseudoClass] = control.Classes.Contains(pseudoClass);
            classes.Set(pseudoClass, true);
        }
        else if (_forced.Remove(pseudoClass, out var had)) classes.Set(pseudoClass, had);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void ReleaseForcedStates()
    {
        if (Selected is { } control)
            foreach (var (pseudoClass, had) in _forced) ((IPseudoClasses)control.Classes).Set(pseudoClass, had);
        _forced.Clear();
    }

    public bool TryEdit(AvaloniaProperty property, string text, out string? error)
    {
        Verify();
        error = null;
        if (Selected is not { } control) { error = "Select a control first."; return false; }
        if (property.IsReadOnly || !ValueConversion.Supports(property.PropertyType))
        { error = "This property is read-only in the inspector."; return false; }
        try
        {
            var value = ValueConversion.Parse(text, property.PropertyType);
            var previous = control.GetValue(property);
            // SetCurrentValue preserves an existing binding or style value source.
            control.SetCurrentValue(property, value);
            _undo.Push(() => control.SetCurrentValue(property, previous));
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException or InvalidOperationException)
        { error = ex.Message; return false; }
    }

    public bool TryEditState(StateValue state, string text, out string? error)
    {
        Verify();
        error = null;
        if (!state.CanEdit || state.Property is not { } property || state.Context is not { } context ||
            !ReferenceEquals(CurrentState, context))
        {
            error = "Select a writable property on the current DataContext.";
            return false;
        }

        try
        {
            var value = ValueConversion.Parse(text, property.PropertyType);
            var previous = property.GetValue(context);
            property.SetValue(context, value);
            _undo.Push(() => property.SetValue(context, previous));
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }
        catch (Exception ex) when (ex is TargetInvocationException or ArgumentException or FormatException or OverflowException)
        {
            error = ex.GetBaseException().Message;
            return false;
        }
    }

    public void Undo() => TryUndo(out _);

    public bool TryUndo(out string? error)
    {
        Verify();
        error = null;
        if (!_undo.TryPeek(out var edit)) return false;
        try
        {
            edit();
            _undo.Pop();
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }
        catch (Exception ex) when (ex is TargetInvocationException or ArgumentException or InvalidOperationException)
        {
            error = ex.GetBaseException().Message;
            return false;
        }
    }

    public void ClearTimeline() { Verify(); Changes.Clear(); }

    public InspectionWatch? PinProperty(AvaloniaProperty property)
    {
        Verify();
        if (Selected is not { } control) return null;
        if (FindWatch(control, property) is { } existing) return existing.Row;
        if (_watches.Count >= WatchLimit) return null;
        Func<string> read = () => Snapshot(property.Name, () => control.GetValue(property)).Value;
        var row = new InspectionWatch(Label(control), property.Name, read());
        void OnChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
        {
            if (args.Property == property) UpdateWatch(row);
        }
        control.PropertyChanged += OnChanged;
        return AddWatch(new(control, property, read, row, () => control.PropertyChanged -= OnChanged, false));
    }

    public InspectionWatch? PinState(StateValue state)
    {
        Verify();
        if (state.Property is not { } property || state.Context is not { } context ||
            !ReferenceEquals(CurrentState, context)) return null;
        if (FindWatch(context, property) is { } existing) return existing.Row;
        if (_watches.Count >= WatchLimit) return null;
        Func<string> read = () => Snapshot(property.Name, () => property.GetValue(context)).Value;
        var row = new InspectionWatch($"{Label(Selected!)} / {string.Join(" › ", StatePath)}", property.Name, read());
        var notifying = context as INotifyPropertyChanged;
        void OnChanged(object? sender, PropertyChangedEventArgs args)
        {
            if (!string.IsNullOrEmpty(args.PropertyName) && args.PropertyName != property.Name) return;
            if (Dispatcher.UIThread.CheckAccess()) UpdateWatch(row);
            else Dispatcher.UIThread.Post(() => UpdateWatch(row));
        }
        if (notifying != null) notifying.PropertyChanged += OnChanged;
        return AddWatch(new(context, property, read, row, () =>
        {
            if (notifying != null) notifying.PropertyChanged -= OnChanged;
        }, notifying == null));
    }

    public void Unpin(InspectionWatch row)
    {
        Verify();
        var watch = _watches.Find(item => ReferenceEquals(item.Row, row));
        if (watch == null) return;
        watch.Detach();
        _watches.Remove(watch);
        _watchRows.Remove(row);
    }

    public void RefreshWatches()
    {
        Verify();
        foreach (var watch in _watches.Where(watch => watch.Poll).ToArray()) UpdateWatch(watch.Row);
    }

    private InspectionWatch AddWatch(WatchSubscription watch)
    {
        _watches.Add(watch);
        _watchRows.Add(watch.Row);
        return watch.Row;
    }

    private WatchSubscription? FindWatch(object target, object property) =>
        _watches.Find(watch => ReferenceEquals(watch.Target, target) && Equals(watch.Property, property));

    private void UpdateWatch(InspectionWatch row)
    {
        if (_disposed || _capturing || _watches.Find(watch => ReferenceEquals(watch.Row, row)) is not { } watch) return;
        string value;
        _capturing = true;
        try { value = watch.Read(); }
        finally { _capturing = false; }
        if (row.Update(value) && IsRecording)
            Record(row.Source, row.Property, row.Value, row.PreviousValue, pinned: true);
    }

    private void OnClassesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        Changed?.Invoke(this, EventArgs.Empty);

    private void DetachControl()
    {
        if (Selected is not { } control) return;
        control.PropertyChanged -= OnControlChanged;
        control.Classes.CollectionChanged -= OnClassesChanged;
    }

    private void OnControlChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == StyledElement.DataContextProperty) { DetachState(); ResetStatePath(); AttachState(); }
        if (IsRecording && !_capturing && (Selected == null || FindWatch(Selected, e.Property) == null))
        {
            var source = Selected?.GetType().Name ?? "Control";
            if (e.Priority == BindingPriority.Animation) RecordAnimationFrame(source, e, Selected);
            else Record(source, e.Property.Name, Format(e.NewValue), Format(e.OldValue));
        }
        Changed?.Invoke(this, EventArgs.Empty);
    }

    // ---- Animations anywhere in the window -------------------------------------------------------

    private readonly HashSet<Control> _animationSources = new();

    /// <summary>
    /// Listens for animation and transition frames on these controls (normally the whole visual tree),
    /// so the timeline shows motion anywhere in the app, not only on the selected control.
    /// </summary>
    internal void TrackAnimations(IEnumerable<Control> controls)
    {
        Verify();
        var current = controls.Where(control => control is not LayoutAdorner).ToHashSet();
        foreach (var gone in _animationSources.Where(control => !current.Contains(control)).ToArray())
        {
            gone.PropertyChanged -= OnAnyControlChanged;
            _animationSources.Remove(gone);
        }
        foreach (var control in current)
            if (_animationSources.Add(control)) control.PropertyChanged += OnAnyControlChanged;
    }

    private void OnAnyControlChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        // The selected control is already recorded by OnControlChanged.
        if (e.Priority != BindingPriority.Animation || sender is not Control control || ReferenceEquals(control, Selected)) return;
        if (!IsRecording || _capturing) return;
        RecordAnimationFrame(Label(control), e, control);
    }

    /// <summary>
    /// An animation or transition changes a value every frame; keep one entry that spans the run.
    /// Several animations can interleave, so look back a little for the same control and property.
    /// </summary>
    private void RecordAnimationFrame(string source, AvaloniaPropertyChangedEventArgs e, Control? control)
    {
        var now = DateTimeOffset.Now;
        for (var i = Changes.Count - 1; i >= Math.Max(0, Changes.Count - 30); i--)
            if (Changes[i] is { IsAnimation: true } run && run.Source == source && run.Property == e.Property.Name &&
                now - run.Time < TimeSpan.FromSeconds(1))
            {
                Changes[i] = run with { Time = now, Value = FormatFrame(e.NewValue) };
                return;
            }
        Record(source, e.Property.Name, FormatFrame(e.NewValue), FormatFrame(e.OldValue), fallbackControl: control, animation: true);
    }

    // Interpolation leaves values such as 0.19999999999999996; frames are for reading, not editing.
    private static string FormatFrame(object? value) => value switch
    {
        double number => Math.Round(number, 4).ToString(CultureInfo.InvariantCulture),
        float number => Math.Round(number, 4).ToString(CultureInfo.InvariantCulture),
        _ => Format(value)
    };

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        void Update()
        {
            if (_disposed || !ReferenceEquals(sender, _state)) return;
            if (IsRecording && !_capturing && !_watches.Any(watch => ReferenceEquals(watch.Target, sender) &&
                watch.Row.Property == e.PropertyName))
                Record(sender?.GetType().Name ?? "State", e.PropertyName ?? "*", null);
            Changed?.Invoke(this, EventArgs.Empty);
        }
        if (Dispatcher.UIThread.CheckAccess()) Update(); else Dispatcher.UIThread.Post(Update);
    }

    private void AttachState()
    {
        _state = Selected?.DataContext as INotifyPropertyChanged;
        if (_state != null) _state.PropertyChanged += OnStateChanged;
    }
    private void DetachState()
    {
        if (_state != null) _state.PropertyChanged -= OnStateChanged;
        _state = null;
    }
    internal void RecordRoutedEvent(string name, Control? origin, bool handled, string detail = "")
    {
        Verify();
        if (!IsRecording || _capturing) return;
        var source = origin == null ? "Window" : Label(origin);
        Record(source, name, detail, handled: handled, fallbackControl: origin);
    }

    internal void RecordActivity(InspectorActivity activity)
    {
        Verify();
        if (!IsRecording || activity is { RequestId: not null, Outcome: "Pending" }) return;
        while (Changes.Count >= TimelineCapacity) Changes.RemoveAt(0);
        // Journal entries are UTC for MCP consumers; the timeline shows every entry on the local clock.
        Changes.Add(new(activity.Time.ToLocalTime(), activity.Source, activity.Operation, activity.Summary) { Category = activity.Category });
    }

    private void Record(string source, string property, string? value, string? previous = null,
        bool? handled = null, Control? fallbackControl = null, bool pinned = false, bool animation = false)
    {
        var time = DateTimeOffset.Now;
        var snapshot = Capture(Selected ?? fallbackControl);
        value ??= snapshot?.State.FirstOrDefault(row => row.Name == property)?.Value ?? "changed";
        while (Changes.Count >= TimelineCapacity) Changes.RemoveAt(0);
        Changes.Add(new(time, source, property, value)
        {
            PreviousValue = previous, Handled = handled, Snapshot = snapshot, IsPinned = pinned, IsAnimation = animation
        });
    }

    private InspectionSnapshot? Capture(Control? control)
    {
        if (control == null && _watches.Count == 0) return null;
        _capturing = true;
        try
        {
            var snapshot = control == null
                ? new InspectionSnapshot("Pinned values", null, Array.Empty<SnapshotValue>(), Array.Empty<SnapshotValue>())
                : CaptureValues(control);
            return snapshot with { Watches = Array.AsReadOnly(_watches.Select(watch =>
                new SnapshotValue($"{watch.Row.Source}.{watch.Row.Property}", watch.Read())).ToArray()) };
        }
        finally { _capturing = false; }
    }

    private static InspectionSnapshot CaptureValues(Control control)
    {
        var properties = AvaloniaPropertyRegistry.Instance.GetRegistered(control.GetType())
            .Concat(AvaloniaPropertyRegistry.Instance.GetRegisteredAttached(control.GetType()))
            .Where(property => ValueConversion.Supports(property.PropertyType))
            .Distinct().OrderBy(property => property.Name)
            .Take(128).Select(property => Snapshot(property.Name, () => control.GetValue(property))).ToArray();
        var context = control.DataContext;
        var state = context?.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.GetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0 &&
                ValueConversion.Supports(property.PropertyType))
            .OrderBy(property => property.Name)
            .Take(64).Select(property => Snapshot(property.Name, () => property.GetValue(context))).ToArray();
        return new(Label(control), context?.GetType().Name, Array.AsReadOnly(properties),
            Array.AsReadOnly(state ?? Array.Empty<SnapshotValue>()));
    }

    private static SnapshotValue Snapshot(string name, Func<object?> read)
    {
        try { return new(name, Format(read())); }
        catch (Exception ex) { return new(name, $"<getter failed: {ex.GetBaseException().Message}>"); }
    }
    private static string Label(Control control) => new ControlNode(control, Array.Empty<ControlNode>()).Label;
    private static StateValue ReadState(object context, PropertyInfo property)
    {
        try
        {
            var value = property.GetValue(context);
            return new StateValue(property.Name, Format(value)) { Context = context, Property = property, Raw = value };
        }
        catch (Exception ex) { return new StateValue(property.Name, $"<getter failed: {ex.GetBaseException().Message}>") { Property = property }; }
    }
    public static string Format(object? value)
    {
        if (value == null) return "null";
        try
        {
            var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            return text.Length > 500 ? text[..500] + "…" : text;
        }
        catch { return "<value could not be displayed>"; }
    }
    private void Verify() { Dispatcher.UIThread.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this); }
    public void Dispose()
    {
        Dispatcher.UIThread.VerifyAccess();
        if (_disposed) return;
        ReleaseForcedStates();
        _statePath.Clear();
        AttachNestedState();
        DetachControl();
        DetachState();
        TrackAnimations([]);
        Selected = null;
        foreach (var watch in _watches) watch.Detach();
        _watches.Clear();
        _watchRows.Clear();
        _undo.Clear();
        Changes.Clear();
        Changed = null;
        _disposed = true;
    }
}

internal static class ValueConversion
{
    // Avalonia value types and brushes that have an invariant text form, keyed by property type.
    private static readonly Dictionary<Type, Func<string, object?>> Structured = new()
    {
        [typeof(Thickness)] = text => Thickness.Parse(text),
        [typeof(CornerRadius)] = text => CornerRadius.Parse(text),
        [typeof(Avalonia.Media.Color)] = text => Avalonia.Media.Color.Parse(text),
        [typeof(Avalonia.Media.IBrush)] = text => Avalonia.Media.Brush.Parse(text),
        [typeof(Avalonia.Media.ISolidColorBrush)] = text => Avalonia.Media.Brush.Parse(text),
        [typeof(Avalonia.Media.SolidColorBrush)] = text => new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse(text)),
        [typeof(GridLength)] = text => GridLength.Parse(text),
        [typeof(Size)] = text => Size.Parse(text),
        [typeof(Point)] = text => Point.Parse(text),
        [typeof(Vector)] = text => Vector.Parse(text),
        [typeof(Rect)] = text => Rect.Parse(text),
        [typeof(RelativePoint)] = text => RelativePoint.Parse(text),
        [typeof(Avalonia.Media.FontFamily)] = text => Avalonia.Media.FontFamily.Parse(text),
        [typeof(TimeSpan)] = text => TimeSpan.Parse(text, CultureInfo.InvariantCulture)
    };

    public static bool Supports(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type == typeof(string) || type == typeof(bool) || type.IsEnum
            || type == typeof(double) || type == typeof(float) || type == typeof(decimal)
            || type == typeof(int) || type == typeof(long) || type == typeof(short)
            || type == typeof(byte) || type == typeof(uint) || type == typeof(ulong)
            || Structured.ContainsKey(type);
    }

    public static object? Parse(string text, Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (text == "null" && (underlying != null || !type.IsValueType)) return null;
        type = underlying ?? type;
        if (type == typeof(string)) return text;
        if (type.IsEnum)
        {
            var value = Enum.Parse(type, text, true);
            if (!IsNamedValue(type, value)) throw new FormatException("Choose a named enum value.");
            return value;
        }
        if (Structured.TryGetValue(type, out var parse))
        {
            try { return parse(text.Trim()); }
            catch (Exception error) when (error is not (FormatException or ArgumentException))
            { throw new FormatException($"'{text}' is not a valid {type.Name}.", error); }
        }
        return Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
    }

    // A [Flags] value is valid when it is a combination of declared members.
    private static bool IsNamedValue(Type type, object value)
    {
        if (Enum.IsDefined(type, value)) return true;
        if (!type.IsDefined(typeof(FlagsAttribute), false)) return false;
        var bits = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
        var declared = Enum.GetValues(type).Cast<object>()
            .Aggregate(0UL, (all, member) => all | Convert.ToUInt64(member, CultureInfo.InvariantCulture));
        return (bits & ~declared) == 0;
    }
}
