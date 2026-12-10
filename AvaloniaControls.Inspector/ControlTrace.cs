using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.Diagnostics;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

/// <summary>Records observations at a window and on one realized control.</summary>
internal sealed class ControlTrace : IDisposable
{
    private const int Capacity = 96;
    private const int PageSize = 16;
    private static readonly RoutedEvent[] InputEvents =
    [
        InputElement.PointerPressedEvent, InputElement.PointerReleasedEvent,
        InputElement.KeyDownEvent, InputElement.GotFocusEvent, InputElement.LostFocusEvent, Button.ClickEvent
    ];

    private readonly Control _window;
    private readonly InspectorActivityJournal _journal;
    private Control? _target;
    private readonly string _path;
    private readonly VisualReference _control;
    private readonly HashSet<AvaloniaProperty> _properties;
    private readonly IReadOnlyList<AvaloniaProperty> _bindingProperties;
    private readonly Dictionary<AvaloniaProperty, LiveControlInspection.BindingEvidence?> _bindings = new();
    private readonly State[] _baseline;
    private readonly Queue<Entry> _entries = new(Capacity);
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly DateTimeOffset _startedAt = DateTimeOffset.UtcNow;
    private readonly TimeSpan _duration;
    private readonly string? _condition;
    private readonly bool _pauseDebugger;
    private readonly AvaloniaProperty? _conditionProperty;
    private bool _conditionTriggered;
    private State[]? _final;
    private readonly DispatcherTimer _timer;
    private readonly ConditionalWeakTable<RoutedEventArgs, InputId> _inputIds = new();
    private long _sequence;
    private long _inputSequence;
    private string? _stopReason;
    private DateTimeOffset? _endedAt;

    private sealed record VisualReference(string Type, string? Name);
    private sealed record Entry(long Sequence, double ElapsedMs, string Kind, object Evidence, string? CorrelationId);
    private sealed record Difference(string Property, State? Before, State? After);
    private sealed record InputId(long Number);
    private sealed record Value(bool HasValue, string? Type, object? Scalar);
    private sealed record State(string Property, Value? Value, LiveControlInspection.BindingEvidence? Binding);

    public Guid Id { get; } = Guid.NewGuid();
    public bool IsRecording => _target != null;

    public ControlTrace(Control window, Control target, string path, IReadOnlyList<AvaloniaProperty> properties, InspectorActivityJournal journal, TimeSpan duration, string? condition = null, bool pauseDebugger = false, AvaloniaProperty? conditionProperty = null)
    {
        _window = window;
        _journal = journal;
        _target = target;
        _path = path;
        _control = Identify(target);
        _duration = duration;
        _condition = condition;
        _pauseDebugger = pauseDebugger;
        _conditionProperty = conditionProperty;
        _bindingProperties = properties;
        _properties = new(properties)
        {
            InputElement.IsEffectivelyEnabledProperty, InputElement.IsHitTestVisibleProperty,
            InputElement.IsFocusedProperty, Visual.OpacityProperty, StyledElement.DataContextProperty
        };

        foreach (var property in _bindingProperties)
            _bindings[property] = LiveControlInspection.ReadBinding(target, property);
        _baseline = ReadState(target);

        target.PropertyChanged += OnPropertyChanged;
        target.DetachedFromVisualTree += OnTargetDetached;
        target.AddHandler(InputElement.PointerCaptureLostEvent, OnCaptureLost, RoutingStrategies.Direct, handledEventsToo: true);
        foreach (var routedEvent in InputEvents)
        {
            window.AddHandler(routedEvent, OnTunnel, RoutingStrategies.Tunnel, handledEventsToo: true);
            window.AddHandler(routedEvent, OnBubble, RoutingStrategies.Bubble, handledEventsToo: true);
        }

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += OnTick;
        _timer.Start();
        _journal.Recorded += OnActivity;
    }

    public object Read(long afterSequence)
    {
        SampleBindings();
        var firstSequence = _entries.TryPeek(out var first) ? first.Sequence : _sequence + 1;
        var entries = _entries.Where(entry => entry.Sequence > afterSequence).Take(PageSize).ToArray();
        var nextSequence = entries.Length == 0 ? Math.Min(afterSequence, _sequence) : entries[^1].Sequence;
        return new
        {
            status = "ok",
            traceId = Id,
            recording = IsRecording,
            startedAt = _startedAt,
            endedAt = _endedAt,
            stopReason = _stopReason,
            control = new { _control.Type, _control.Name, path = _path },
            baseline = _baseline,
            nextSequence,
            hasMore = nextSequence < _sequence,
            droppedEntries = firstSequence - 1,
            gap = afterSequence < firstSequence - 1,
            entries
        };
    }

    public object Export() => new
    {
        status = "ok", traceId = Id, control = _control, path = _path, startedAt = _startedAt, endedAt = _endedAt,
        stopReason = _stopReason, droppedEntries = _sequence - _entries.Count, baseline = _baseline,
        final = _final, eventCounts = CountEvents(), eventOrder = _entries.Select(TraceComparisonKey).ToArray(), entries = _entries.ToArray()
    };

    public object Compare(ControlTrace after)
    {
        var beforeValues = (_final ?? _baseline).GroupBy(state => state.Property).ToDictionary(group => group.Key, group => group.First());
        var afterValues = (after._final ?? after._baseline).GroupBy(state => state.Property).ToDictionary(group => group.Key, group => group.First());
        var stateChanges = beforeValues.Keys.Union(afterValues.Keys).Order().Select(name =>
            new Difference(name, beforeValues.GetValueOrDefault(name), afterValues.GetValueOrDefault(name)))
            .Where(change => change.Before != change.After).ToArray();
        var beforeCounts = CountEvents();
        var afterCounts = after.CountEvents();
        var eventChanges = beforeCounts.Keys.Union(afterCounts.Keys).Select(key =>
            new { key, before = beforeCounts.GetValueOrDefault(key), after = afterCounts.GetValueOrDefault(key) })
            .Where(change => change.before != change.after).OrderBy(change => change.key).ToArray();

        return new
        {
            status = "ok", beforeTraceId = Id, afterTraceId = after.Id, beforeControl = _control, afterControl = after._control,
            beforeDropped = _sequence - _entries.Count, afterDropped = after._sequence - after._entries.Count,
            stateChanges, eventChanges,
            firstOrderDifference = FirstOrderDifference(_entries.Select(TraceComparisonKey).ToArray(),
                after._entries.Select(TraceComparisonKey).ToArray()),
            correlation = "Input IDs and request IDs join observations within their own kind. Correlation IDs come from an active System.Diagnostics.Activity. Order alone does not establish causality."
        };
    }

    private static object? FirstOrderDifference(string[] before, string[] after)
    {
        for (var index = 0; index < Math.Max(before.Length, after.Length); index++)
        {
            var previous = index < before.Length ? before[index] : null;
            var current = index < after.Length ? after[index] : null;
            if (previous != current) return new { index, before = previous, after = current };
        }
        return null;
    }

    private Dictionary<string, int> CountEvents() => _entries.GroupBy(TraceComparisonKey)
        .ToDictionary(group => group.Key, group => group.Count());

    private static string TraceComparisonKey(Entry entry)
    {
        // Match across recordings without transient IDs, timestamps, elapsed times, or visual sequence IDs.
        var evidence = System.Text.Json.JsonSerializer.SerializeToElement(entry.Evidence);
        string? Field(string name) => evidence.TryGetProperty(name, out var value) && value.ValueKind is
            System.Text.Json.JsonValueKind.String or System.Text.Json.JsonValueKind.Number or System.Text.Json.JsonValueKind.True or System.Text.Json.JsonValueKind.False
            ? value.ToString() : null;
        return string.Join(" | ", new[] { entry.Kind, Field("event"), Field("phase"), Field("Handled"),
            Field("property"), Field("Source"), Field("Operation"), Field("Outcome"), Field("StatusCode"),
            entry.Kind == "navigation" ? Field("Detail") : null }.OfType<string>());
    }

    private State[] ReadState(Control target) => _properties.Select(property =>
        new State(property.Name, ReadInitialValue(target, property), _bindings.GetValueOrDefault(property))).ToArray();

    private void HitCondition(string property, object? evidence)
    {
        if (_conditionTriggered) return;
        _conditionTriggered = true;
        var source = _target == null ? null : XamlSourceInfo.GetXamlSourceInfo(_target);
        var frames = new StackTrace(skipFrames: 1, fNeedFileInfo: true).GetFrames()
            .Take(12).Select(frame => new
            {
                method = Truncate(frame.GetMethod()?.Name, 128),
                file = Truncate(frame.GetFileName(), 512),
                line = frame.GetFileLineNumber()
            }).ToArray();
        Add("breakpoint", new
        {
            condition = _condition, property, evidence, frames,
            xaml = source?.SourceUri is { } uri ? new { uri = uri.ToString(), line = source.LineNumber, column = source.LinePosition } : null
        });
        Dispatcher.UIThread.Post(() =>
        {
            if (!IsRecording) return;
            Stop("condition_hit");
            if (_pauseDebugger && Debugger.IsAttached) Debugger.Break();
        }, DispatcherPriority.Background);
    }

    private void OnTick(object? sender, EventArgs args)
    {
        if (_clock.Elapsed >= _duration) Stop("duration_elapsed");
        else SampleBindings();
    }

    private void SampleBindings()
    {
        if (_target is not { } target) return;
        foreach (var property in _bindingProperties)
        {
            var current = LiveControlInspection.ReadBinding(target, property);
            var previous = _bindings[property];
            if (current == previous) continue;
            _bindings[property] = current;
            Add("binding_changed", new { property = property.Name, previous, current });
            if (_condition == "binding_error" && (_conditionProperty == null || _conditionProperty == property) &&
                current?.ErrorType is ("Error" or "DataValidationError"))
                HitCondition(property.Name, current);
        }
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
    {
        if (_properties.Contains(args.Property))
            Add("property_changed", new { property = args.Property.Name, previous = RenderValue(args.OldValue), current = RenderValue(args.NewValue) });
        if (_condition == "disabled" && args.Property == InputElement.IsEffectivelyEnabledProperty && args.NewValue is false)
            HitCondition(args.Property.Name, false);
    }

    private void OnTunnel(object? sender, RoutedEventArgs args) => ObserveInput(args, "window_tunnel");
    private void OnBubble(object? sender, RoutedEventArgs args) => ObserveInput(args, "window_bubble");
    private void OnCaptureLost(object? sender, RoutedEventArgs args) => ObserveInput(args, "target");

    private void ObserveInput(RoutedEventArgs args, string phase)
    {
        if (_target is not { } target || args.Source is not Visual source) return;
        var ancestors = source.GetVisualAncestors();
        var insideTarget = ReferenceEquals(source, target) || ancestors.Contains(target);
        // A sibling overlay can win hit testing within the selected control's geometric bounds.
        var withinTargetBounds = args is PointerEventArgs pointer &&
            new Rect(target.Bounds.Size).Contains(pointer.GetPosition(target));
        var id = _inputIds.TryGetValue(args, out var existing) ? existing : null;
        if (!insideTarget && !withinTargetBounds && id == null) return;

        id ??= _inputIds.GetValue(args, _ => new(++_inputSequence));
        if (phase != "window_tunnel") _inputIds.Remove(args);
        var captured = (args as PointerEventArgs)?.Pointer.Captured as Visual;
        Add("input", new
        {
            inputId = id.Number,
            @event = args.RoutedEvent?.Name,
            phase,
            args.Handled,
            source = Identify(source),
            sourceInsideTarget = insideTarget,
            pointerWithinTargetBounds = args is PointerEventArgs ? withinTargetBounds : (bool?)null,
            pointerCapturedBy = captured is null ? null : Identify(captured),
            sourceVisualAncestors = ancestors.Take(6).Select(Identify).ToArray()
        });
        if (phase == "window_bubble") SampleBindings();
    }

    private void OnActivity(InspectorActivity activity) =>
        Add(activity.Category.ToLowerInvariant(), new { activity.Time, activity.Source, activity.Operation, activity.Outcome, activity.Detail, activity.DurationMs, activity.RequestId, activity.StatusCode }, activity.CorrelationId);

    private void OnTargetDetached(object? sender, VisualTreeAttachmentEventArgs args) =>
        Dispatcher.UIThread.Post(() => Stop("target_detached"), DispatcherPriority.Background);

    private void Add(string kind, object evidence, string? correlationId = null)
    {
        if (_entries.Count == Capacity) _entries.Dequeue();
        _entries.Enqueue(new(++_sequence, Math.Round(_clock.Elapsed.TotalMilliseconds, 2), kind, evidence, correlationId ?? Activity.Current?.Id));
    }

    private static VisualReference Identify(Visual visual)
    {
        var type = visual.GetType();
        return new(Truncate(type.FullName ?? type.Name, 128)!, Truncate((visual as Control)?.Name, 80));
    }

    private static string? Truncate(string? text, int max) => text != null && text.Length > max ? text[..max] : text;

    private static Value RenderValue(object? value)
    {
        var scalar = LiveControlInspection.SafeScalar(value);
        return new(value != null && value != AvaloniaProperty.UnsetValue,
            Truncate(value?.GetType().FullName, 128), scalar is string text ? Truncate(text, 128) : scalar);
    }

    private static Value? ReadInitialValue(Control control, AvaloniaProperty property) =>
        !property.IsDirect || property == InputElement.IsEffectivelyEnabledProperty || property == InputElement.IsFocusedProperty
            ? RenderValue(control.GetValue(property)) : null;

    public void Stop(string reason)
    {
        if (_target is not { } target) return;
        SampleBindings();
        _final = ReadState(target);
        _stopReason = reason;
        _endedAt = DateTimeOffset.UtcNow;
        _target = null;
        _journal.Recorded -= OnActivity;
        _timer.Stop();
        _timer.Tick -= OnTick;
        target.PropertyChanged -= OnPropertyChanged;
        target.DetachedFromVisualTree -= OnTargetDetached;
        target.RemoveHandler(InputElement.PointerCaptureLostEvent, OnCaptureLost);
        foreach (var routedEvent in InputEvents)
        {
            _window.RemoveHandler(routedEvent, OnTunnel);
            _window.RemoveHandler(routedEvent, OnBubble);
        }
    }

    public void Dispose() => Stop("disposed");
}
