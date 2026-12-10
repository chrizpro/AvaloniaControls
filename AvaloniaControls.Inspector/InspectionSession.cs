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
        property.IsDirect ? "Direct property" : priority switch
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
    public string Details => Property == null ? "" : $"{Property.PropertyType.Name} · {(CanEdit ? "Editable" : "Read-only")}";
}
public sealed record InspectionChange(DateTimeOffset Time, string Source, string Property, string Value)
{
    public string? PreviousValue { get; init; }
    public bool? Handled { get; init; }
    public bool IsPinned { get; init; }
    public string? Category { get; init; }
    public InspectionSnapshot? Snapshot { get; init; }
    public override string ToString() => Handled is { } handled
        ? $"{Time:HH:mm:ss.fff}  {Property} · {Source}{(handled ? " · handled" : "")}"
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
    private readonly ObservableCollection<InspectionWatch> _watchRows = new();
    private readonly List<WatchSubscription> _watches = new();
    private const int WatchLimit = 32;
    private sealed record WatchSubscription(object Target, object Property, Func<string> Read,
        InspectionWatch Row, Action Detach, bool Poll);
    private INotifyPropertyChanged? _state;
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

    public ControlNode GetTree(InspectionTree tree, string? search, ControlPresence presence)
    {
        Verify();
        ControlNode Build(Control control)
        {
            IEnumerable<Control> children = tree == InspectionTree.Visual
                ? control.GetVisualChildren().OfType<Control>()
                : control.GetLogicalChildren().OfType<Control>();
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
        DetachControl();
        DetachState();
        Selected = control;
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

    public IReadOnlyList<StateValue> GetState()
    {
        Verify();
        if (Selected?.DataContext is not { } context) return Array.Empty<StateValue>();
        return context.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetMethod?.IsPublic == true && p.GetIndexParameters().Length == 0).OrderBy(p => p.Name)
            .Select(p => ReadState(context, p)).ToArray();
    }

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
            !ReferenceEquals(Selected?.DataContext, context))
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
            !ReferenceEquals(Selected?.DataContext, context)) return null;
        if (FindWatch(context, property) is { } existing) return existing.Row;
        if (_watches.Count >= WatchLimit) return null;
        Func<string> read = () => Snapshot(property.Name, () => property.GetValue(context)).Value;
        var row = new InspectionWatch($"{Label(Selected!)} / {context.GetType().Name}", property.Name, read());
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
        if (e.Property == StyledElement.DataContextProperty) { DetachState(); AttachState(); }
        if (IsRecording && !_capturing && (Selected == null || FindWatch(Selected, e.Property) == null))
            Record(Selected?.GetType().Name ?? "Control", e.Property.Name, Format(e.NewValue), Format(e.OldValue));
        Changed?.Invoke(this, EventArgs.Empty);
    }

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
    internal void RecordRoutedEvent(string name, Control? origin, bool handled)
    {
        Verify();
        if (!IsRecording || _capturing) return;
        var source = origin == null ? "Window" : Label(origin);
        Record(source, name, "", handled: handled, fallbackControl: origin);
    }

    internal void RecordActivity(InspectorActivity activity)
    {
        Verify();
        if (!IsRecording || activity is { RequestId: not null, Outcome: "Pending" }) return;
        while (Changes.Count >= TimelineCapacity) Changes.RemoveAt(0);
        Changes.Add(new(activity.Time, activity.Source, activity.Operation, activity.Summary) { Category = activity.Category });
    }

    private void Record(string source, string property, string? value, string? previous = null,
        bool? handled = null, Control? fallbackControl = null, bool pinned = false)
    {
        var time = DateTimeOffset.Now;
        var snapshot = Capture(Selected ?? fallbackControl);
        value ??= snapshot?.State.FirstOrDefault(row => row.Name == property)?.Value ?? "changed";
        while (Changes.Count >= TimelineCapacity) Changes.RemoveAt(0);
        Changes.Add(new(time, source, property, value)
        {
            PreviousValue = previous, Handled = handled, Snapshot = snapshot, IsPinned = pinned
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
        try { return new StateValue(property.Name, Format(property.GetValue(context))) { Context = context, Property = property }; }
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
        DetachControl();
        DetachState();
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
    public static bool Supports(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type == typeof(string) || type == typeof(bool) || type.IsEnum
            || type == typeof(double) || type == typeof(float) || type == typeof(decimal)
            || type == typeof(int) || type == typeof(long) || type == typeof(short)
            || type == typeof(byte) || type == typeof(uint) || type == typeof(ulong);
    }
    public static object? Parse(string text, Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (text == "null" && (underlying != null || type == typeof(string))) return null;
        type = underlying ?? type;
        if (type == typeof(string)) return text;
        if (type.IsEnum)
        {
            var value = Enum.Parse(type, text, true);
            if (!Enum.IsDefined(type, value)) throw new FormatException("Choose a named enum value.");
            return value;
        }
        return Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
    }
}
