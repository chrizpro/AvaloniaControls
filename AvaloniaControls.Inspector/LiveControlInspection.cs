using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Diagnostics;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

internal sealed class LiveControlInspection(Control window, InspectorOptions options, InspectorActivityJournal journal) : IDisposable
{
    private const int ScanLimit = 20_000;
    private const int MatchLimit = 12;
    private const int AncestorLimit = 32;
    private readonly SourceNavigator _source = new(options);

    private ControlTrace? _trace;
    private readonly Queue<ControlTrace> _archived = new();

    internal sealed record Request(string? Selector, string? Path, string? Property,
        string? Operation, Guid? TraceId, long AfterSequence = 0, int DurationSeconds = 30, Guid? OtherTraceId = null, string? Condition = null,
        string? ResourceKey = null, double? X = null, double? Y = null);

    private sealed record Node(string Path, string? Name, string Type);
    private sealed record Ancestor(string Path, string? Name, string Type, bool? IsEnabled, bool? IsEffectivelyEnabled,
        bool IsVisible, bool IsEffectivelyVisible);
    private sealed record Finding(string Code, string Message, string? Property = null);
    internal sealed record BindingEvidence(string ExpressionType, string? Description, string? ErrorType,
        string? SourceMemberType, bool? HasFallback, bool? IsFallbackInEffect, string? FailurePoint, string? ExceptionType,
        string? Mode = null, string? ConverterType = null, bool? ValidationEnabled = null, string? SourceObjectType = null);
    private sealed record PropertyEvidence(string Name, string Source, bool IsCurrentValueOverride,
        object? ScalarValue, bool? HasValue, string? ValueType, BindingEvidence? Binding, PropertySource[] ValueSources, object? Asset = null);

    // Avalonia 11 publishes the active expression but keeps its descriptive members in runtime-only types.
    private static readonly Type? UntypedBinding = typeof(AvaloniaObject).Assembly.GetType("Avalonia.Data.Core.UntypedBindingExpressionBase");
    private static readonly Type? PathBinding = typeof(AvaloniaObject).Assembly.GetType("Avalonia.Data.Core.BindingExpression");
    private static readonly PropertyInfo? Description = UntypedBinding?.GetProperty("Description");
    private static readonly PropertyInfo? BindingError = UntypedBinding?.GetProperty("ErrorType");
    private static readonly PropertyInfo? IsRunning = UntypedBinding?.GetProperty("IsRunning");
    private static readonly PropertyInfo? BindingPriorityProperty = UntypedBinding?.GetProperty("Priority");
    private static readonly MethodInfo? ReadBindingValue = UntypedBinding?.GetMethod("GetValue", Type.EmptyTypes);
    private static readonly FieldInfo? ErrorDetail = UntypedBinding?.GetField("_error", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly PropertyInfo? ErrorException = ErrorDetail?.FieldType.GetProperty("Exception");
    private static readonly PropertyInfo? SourceMemberType = PathBinding?.GetProperty("SourceType");
    private static readonly PropertyInfo? FallbackValue = PathBinding?.GetProperty("FallbackValue");
    private static readonly PropertyInfo? Converter = PathBinding?.GetProperty("Converter");
    private static readonly PropertyInfo? BindingMode = typeof(BindingExpressionBase).GetProperty("Mode", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly FieldInfo? ResolvedBindingMode = PathBinding?.GetField("_mode", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly PropertyInfo? Validation = UntypedBinding?.GetProperty("IsDataValidationEnabled");
    private static readonly PropertyInfo? Leaf = PathBinding?.GetProperty("LeafNode");

    public object Process(Request request) => request.Operation switch
    {
        null or "inspect" => WithControl(request, (target, node) => Describe(target, node, request.Property)),
        "start_trace" => WithControl(request, (target, node) => StartTrace(request, target, node)),
        "read_trace" => ReadTrace(request, stop: false),
        "stop_trace" => ReadTrace(request, stop: true),
        "export_trace" => ExportTrace(request.TraceId),
        "compare_trace" => CompareTraces(request.TraceId, request.OtherTraceId),
        "resource" => WithControl(request, (target, _) => AdvancedInspection.Resource(target, request.ResourceKey)),
        "hit_test" => WithControl(request, (target, _) => AdvancedInspection.HitTest(target, request.X, request.Y)),
        "context" => WithControl(request, (target, _) => AdvancedInspection.Context(target, options)),
        "activity" => new { status = "ok", entries = journal.Entries.TakeLast(25).ToArray() },
        _ => Error("invalid_request", "The Inspector does not support this operation.")
    };

    internal object StartSelectedTrace(Control target, string? property, string? condition) =>
        StartTrace(new Request(null, null, property, null, null, Condition: condition), target,
            new Node("selected", target.Name, target.GetType().FullName ?? target.GetType().Name));

    private object StartTrace(Request request, Control target, Node node)
    {
        if (request.DurationSeconds is < 5 or > 120)
            return Error("invalid_request", "Trace duration must be between 5 and 120 seconds.");
        if (_trace is { IsRecording: true })
            return new { status = "trace_active", message = "Stop the active trace before starting another one.", traceId = _trace.Id };

        var (properties, note) = GetProperties(target, request.Property);
        if (note != null) return Error("unknown_property", note);
        if (request.Condition is not (null or "disabled" or "binding_error"))
            return Error("invalid_request", "Use disabled or binding_error as the trace condition.");
        if (_trace != null)
        {
            if (_archived.Count == 3) _archived.Dequeue();
            _archived.Enqueue(_trace);
        }
        var conditionProperty = request.Property is { Length: > 0 } property
            ? properties.FirstOrDefault(candidate => MatchesProperty(candidate, property)) : null;
        _trace = new ControlTrace(TopLevel.GetTopLevel(window) ?? window, target, node.Path, properties, journal,
            TimeSpan.FromSeconds(request.DurationSeconds), request.Condition, options.PauseDebuggerOnBreakpoint, conditionProperty);
        return _trace.Read(0);
    }

    private object ReadTrace(Request request, bool stop)
    {
        if (request.AfterSequence < 0)
            return Error("invalid_request", "The sequence cursor must be nonnegative.");
        var trace = FindTrace(request.TraceId);
        if (trace == null) return MissingTrace();
        if (stop) trace.Stop("requested");
        return trace.Read(request.AfterSequence);
    }

    private ControlTrace? FindTrace(Guid? id) => _trace?.Id == id ? _trace : _archived.FirstOrDefault(trace => trace.Id == id);
    private static object MissingTrace() => Error("trace_not_found", "The trace is unavailable. The Inspector keeps the four most recent recordings.");
    internal object ExportTrace(Guid? id) => FindTrace(id)?.Export() ?? MissingTrace();
    internal object CompareTraces(Guid? beforeId, Guid? afterId)
    {
        var before = FindTrace(beforeId);
        var after = FindTrace(afterId);
        if (before == null || after == null) return MissingTrace();
        if (before.IsRecording || after.IsRecording) return Error("trace_active", "Stop both recordings before comparing them.");
        return before.Compare(after);
    }

    public void Dispose()
    {
        _trace?.Dispose();
        _archived.Clear();
    }

    private object WithControl(Request request, Func<Control, Node, object> act)
    {
        var selector = request.Selector?.Trim();
        if (string.IsNullOrEmpty(selector) || selector == "#" || selector.Length > 200 ||
            request.Path?.Length > 512 || request.Property?.Length > 128)
            return Error("invalid_request", "A control name or type of 1 to 200 characters is required. Path and property names must be at most 512 and 128 characters.");

        var matches = new List<(Control Control, Node Node)>();
        var scanned = 0;
        var truncated = false;
        var indices = new List<int>();
        foreach (var visual in Enumerate(window, indices))
        {
            if (++scanned > ScanLimit)
            {
                truncated = true;
                break;
            }
            if (visual is not Control control || !Matches(control, selector)) continue;
            var path = indices.Count == 0 ? "0" : "0/" + string.Join('/', indices);
            if (request.Path is not null && path != request.Path) continue;
            if (matches.Count == MatchLimit)
            {
                truncated = true;
                break;
            }
            matches.Add((control, new(path, control.Name, control.GetType().FullName ?? control.GetType().Name)));
            if (request.Path is not null) break;
        }

        if (matches.Count == 0)
            return Error(truncated ? "search_limit" : "control_not_found", truncated
                ? "The visual-tree search reached its limit. Try a more specific control name or path."
                : "No matching control is currently realized in the inspected window. Navigate to the relevant view and retry.");
        if (matches.Count > 1 || truncated)
            return new { status = "ambiguous", message = "Use a candidate path with the same selector to select one control.",
                candidates = matches.Select(match => match.Node).ToArray(), truncated };

        var (target, node) = matches[0];
        return act(target, node);
    }

    private static bool MatchesProperty(AvaloniaProperty property, string requested) =>
        property.Name.Equals(requested, StringComparison.OrdinalIgnoreCase) ||
        $"{property.OwnerType.Name}.{property.Name}".Equals(requested, StringComparison.OrdinalIgnoreCase) ||
        $"{property.OwnerType.FullName}.{property.Name}".Equals(requested, StringComparison.OrdinalIgnoreCase);

    private static (List<AvaloniaProperty> Properties, string? Note) GetProperties(Control target, string? requestedProperty)
    {
        var properties = new List<AvaloniaProperty> { InputElement.IsEnabledProperty, Visual.IsVisibleProperty };
        if (target is Button) properties.Add(Button.CommandProperty);
        string? propertyNote = null;
        if (!string.IsNullOrWhiteSpace(requestedProperty))
        {
            var registry = AvaloniaPropertyRegistry.Instance;
            var names = registry.GetRegistered(target.GetType()).Where(property => MatchesProperty(property, requestedProperty)).Distinct().ToArray();
            if (names.Length == 0)
                names = registry.GetRegisteredAttached(target.GetType()).Where(property => MatchesProperty(property, requestedProperty)).Distinct().ToArray();
            if (names.Length == 1 && !properties.Contains(names[0])) properties.Add(names[0]);
            if (names.Length == 0) propertyNote = "The requested property is not registered on this control.";
            if (names.Length > 1) propertyNote = "The requested property is ambiguous. Use OwnerType.PropertyName.";
        }

        return (properties, propertyNote);
    }

    internal static object InspectSelectedProperties(Control target, string? requestedProperty)
    {
        var (properties, note) = GetProperties(target, requestedProperty);
        return new { status = "ok", propertyNote = note, properties = properties.Select(property => ReadProperty(target, property)).ToArray() };
    }

    private object Describe(Control target, Node node, string? requestedProperty)
    {
        var (properties, propertyNote) = GetProperties(target, requestedProperty);
        var evidence = properties.Select(property => ReadProperty(target, property)).ToArray();
        var parent = target.GetVisualAncestors().OfType<InputElement>().FirstOrDefault();
        var ancestorPath = node.Path;
        var ancestors = target.GetVisualAncestors().Take(AncestorLimit + 1).Select(visual =>
        {
            var separator = ancestorPath.LastIndexOf('/');
            ancestorPath = separator < 0 ? "" : ancestorPath[..separator];
            return new Ancestor(ancestorPath, (visual as Control)?.Name, visual.GetType().FullName ?? visual.GetType().Name,
                (visual as InputElement)?.IsEnabled, (visual as InputElement)?.IsEffectivelyEnabled,
                visual.IsVisible, visual.IsEffectivelyVisible);
        }).ToArray();
        var findings = new List<Finding>();
        if (!target.IsEnabled) findings.Add(new("is_enabled_false", "The control's IsEnabled value is false.", "IsEnabled"));
        if (parent?.IsEffectivelyEnabled == false)
            findings.Add(new("ancestor_disabled", "The visual parent is effectively disabled. Inspect the ancestor chain for the first disabled control."));
        if (!target.IsVisible)
            findings.Add(new("is_visible_false", "The control's IsVisible value is false.", "IsVisible"));
        else if (!target.IsEffectivelyVisible)
            findings.Add(new("ancestor_hidden", "The control is visible locally and hidden in the visual tree.", "IsVisible"));

        foreach (var property in evidence)
            if (property.Binding?.ErrorType is "Error" or "DataValidationError")
                findings.Add(new("binding_error", $"Avalonia reports a live {property.Binding.ErrorType} state for {property.Name}.", property.Name));

        if (!target.IsEffectivelyEnabled && target.IsEnabled && parent?.IsEffectivelyEnabled != false)
        {
            var usesButtonGate = target.GetType().GetProperty("IsEnabledCore", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.DeclaringType == typeof(Button);
            if (usesButtonGate && target is Button button)
            {
                var command = evidence.Single(property => property.Name == "Command");
                var message = command.Binding?.ErrorType == "Error"
                    ? "The button is gated by a failing Command binding."
                    : button.Command != null
                        ? "The button's existing command gate is closed. Check CanExecute and CanExecuteChanged."
                        : "The button's command gate is closed. The runtime has no command instance or binding error available.";
                findings.Add(new("button_command_gate", message, "Command"));
            }
            else
                findings.Add(new("control_disabled", "The control is effectively disabled by its own enabled-state logic. Inspect the control implementation."));
        }

        var xaml = _source.Resolve(target, SourceTarget.XamlDeclaration);
        return new
        {
            status = "ok",
            capturedAt = DateTimeOffset.UtcNow,
            processId = Environment.ProcessId,
            control = node,
            target.IsEffectivelyEnabled,
            target.IsEffectivelyVisible,
            bounds = FiniteBounds(target.Bounds),
            dataContextType = target.DataContext?.GetType().FullName,
            xaml,
            controlSource = xaml.Location is null ? _source.Resolve(target, SourceTarget.ControlClass) : null,
            dataContextSource = target.DataContext is null ? null : _source.Resolve(target, SourceTarget.DataContextClass),
            properties = evidence,
            wiring = ControlWiring.Inspect(target),
            propertyNote,
            ancestors = ancestors.Take(AncestorLimit).ToArray(),
            ancestorsTruncated = ancestors.Length > AncestorLimit,
            findings
        };
    }

    private static object FiniteBounds(Rect r) => new { x = Finite(r.X), y = Finite(r.Y), width = Finite(r.Width), height = Finite(r.Height) };
    private static double? Finite(double value) => double.IsFinite(value) ? value : null;

    private static PropertyEvidence ReadProperty(Control target, AvaloniaProperty property)
    {
        var binding = BindingOperations.GetBindingExpressionBase(target, property);
        // Direct properties can call arbitrary application getters.
        if (property.IsDirect)
            return new(property.Name, "Direct property", false, null, null, null, DescribeBinding(binding, null), []);

        var diagnostic = target.GetDiagnostic(property);
        var value = target.GetValue(property);
        var bindingEvidence = DescribeBinding(binding, diagnostic.IsOverriddenCurrentValue ? null : diagnostic.Priority);
        var scalar = SafeScalar(value);
        var frames = property.PropertyType == typeof(bool)
            ? InspectionSession.ExplainProperty(target, property).Take(12).ToArray()
            : Array.Empty<PropertySource>();
        return new(property.Name, InspectedProperty.DescribeSource(property, diagnostic.Priority),
            diagnostic.IsOverriddenCurrentValue, scalar, value != null && value != AvaloniaProperty.UnsetValue,
            value?.GetType().FullName, bindingEvidence, frames, AdvancedInspection.Asset(value));
    }

    internal static object? SafeScalar(object? value) => value switch
    {
        bool or byte or sbyte or short or ushort or int or uint or long or ulong or decimal => value,
        double number => Finite(number),
        float number => Finite(number),
        Enum member => member.ToString(),
        _ => null
    };

    internal static BindingEvidence? ReadBinding(Control target, AvaloniaProperty property)
    {
        var expression = BindingOperations.GetBindingExpressionBase(target, property);
        if (expression is null || property.IsDirect) return DescribeBinding(expression, null);
        var diagnostic = target.GetDiagnostic(property);
        return DescribeBinding(expression, diagnostic.IsOverriddenCurrentValue ? null : diagnostic.Priority);
    }

    private static BindingEvidence? DescribeBinding(BindingExpressionBase? binding, BindingPriority? effectivePriority)
    {
        if (binding is null) return null;
        var expressionType = binding.GetType().Name;
        if (UntypedBinding?.IsInstanceOfType(binding) != true) return new(expressionType, null, null, null, null, null, null, null);
        try
        {
            var pathBinding = PathBinding?.IsInstanceOfType(binding) == true;
            var details = ErrorDetail?.GetValue(binding);
            var exception = details is null ? null : ErrorException?.GetValue(details) as Exception;
            bool? hasFallback = pathBinding && FallbackValue != null
                ? FallbackValue.GetValue(binding) != AvaloniaProperty.UnsetValue : null;
            var errorType = BindingError?.GetValue(binding)?.ToString();
            // A running binding without an error delivers its source value, not the fallback.
            bool? isFallbackInEffect = hasFallback == false ||
                (errorType == "None" && exception is null && IsRunning?.GetValue(binding) is true) ? false : null;
            // An error in the binding chain produces UnsetValue before fallback conversion.
            // Other error kinds and higher priority values leave the fallback state unknown.
            if (hasFallback == true && exception is BindingChainException &&
                effectivePriority is { } priority && BindingPriorityProperty?.GetValue(binding) is BindingPriority sourcePriority &&
                priority == sourcePriority && IsRunning?.GetValue(binding) is true && ReadBindingValue != null)
                isFallbackInEffect = ReadBindingValue.Invoke(binding, null) != AvaloniaProperty.UnsetValue;
            var leaf = pathBinding ? Leaf?.GetValue(binding) : null;
            var source = leaf?.GetType().GetProperty("Source", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(leaf);
            return new(expressionType,
                LimitText(Description?.GetValue(binding) as string),
                errorType,
                pathBinding ? (SourceMemberType?.GetValue(binding) as Type)?.FullName : null,
                hasFallback,
                isFallbackInEffect,
                LimitText((exception as BindingChainException)?.ExpressionErrorPoint),
                exception?.GetType().FullName,
                ((pathBinding ? ResolvedBindingMode?.GetValue(binding) : null) ?? BindingMode?.GetValue(binding))?.ToString(),
                pathBinding ? Converter?.GetValue(binding)?.GetType().FullName : null,
                Validation?.GetValue(binding) as bool?,
                source == AvaloniaProperty.UnsetValue ? null : source?.GetType().FullName);
        }
        catch (TargetInvocationException)
        {
            return new(expressionType, null, null, null, null, null, null, null);
        }
    }

    private static string? LimitText(string? value) => value is { Length: > 512 } ? value[..512] : value;

    private static bool Matches(Control control, string selector)
    {
        var name = selector.StartsWith('#') ? selector[1..] : selector;
        return string.Equals(control.Name, name, StringComparison.OrdinalIgnoreCase)
            || (!selector.StartsWith('#') && (control.GetType().Name.Equals(selector, StringComparison.OrdinalIgnoreCase)
                || string.Equals(control.GetType().FullName, selector, StringComparison.OrdinalIgnoreCase)));
    }

    private static IEnumerable<Visual> Enumerate(Visual root, List<int> indices)
    {
        yield return root;
        // Iterative DFS keeps memory proportional to depth, including for wide virtualized lists.
        var stack = new Stack<IEnumerator<Visual>>();
        stack.Push(root.GetVisualChildren().GetEnumerator());
        indices.Add(-1);
        try
        {
            while (stack.TryPeek(out var iterator))
            {
                if (iterator.MoveNext())
                {
                    indices[^1]++;
                    yield return iterator.Current;
                    stack.Push(iterator.Current.GetVisualChildren().GetEnumerator());
                    indices.Add(-1);
                }
                else
                {
                    stack.Pop().Dispose();
                    indices.RemoveAt(indices.Count - 1);
                }
            }
        }
        finally
        {
            foreach (var iterator in stack) iterator.Dispose();
        }
    }

    internal static object Error(string status, string message) => new { status, message };
}
