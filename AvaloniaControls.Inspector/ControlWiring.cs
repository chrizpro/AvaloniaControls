using System.Collections;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Diagnostics;
using Avalonia.Interactivity;

namespace AvaloniaControls.Inspector;

internal static class ControlWiring
{
    private const int HandlerLimit = 64;
    private const int CommandLimit = 16;

    // Avalonia 11's instance registrations are runtime metadata. Treat a missing
    // or changed layout as unavailable rather than reporting an empty subscription list.
    private static readonly FieldInfo? Registrations =
        typeof(Interactive).GetField("_eventHandlers", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly Type? Subscription = typeof(Interactive).GetNestedType("EventSubscription", BindingFlags.NonPublic);
    private static readonly PropertyInfo? Callback = Subscription?.GetProperty("Handler");
    private static readonly PropertyInfo? Routes = Subscription?.GetProperty("Routes");
    private static readonly PropertyInfo? ReceivesHandled = Subscription?.GetProperty("HandledEventsToo");

    internal sealed record Handler(string Event, string? DeclaringType, string Method, string Routes, bool HandledEventsToo,
        [property: JsonIgnore] MethodInfo SourceMethod);
    internal sealed record Command(string Property, string? CommandType, string Source, bool? HasCommand,
        bool ControlIsEffectivelyEnabled, LiveControlInspection.BindingEvidence? Binding);
    internal sealed record Snapshot(bool InstanceHandlersAvailable, Handler[] Handlers, Command[] Commands, bool Truncated);

    internal static Snapshot Inspect(Control control)
    {
        var (available, handlers) = ReadHandlers(control);
        var commands = ReadCommands(control).Take(CommandLimit + 1).ToArray();
        return new(available, handlers.Take(HandlerLimit).ToArray(), commands.Take(CommandLimit).ToArray(),
            handlers.Length > HandlerLimit || commands.Length > CommandLimit);
    }

    private static (bool Available, Handler[] Rows) ReadHandlers(Control control)
    {
        if (Registrations == null || Callback == null || Routes == null || ReceivesHandled == null)
            return (false, []);

        try
        {
            var store = Registrations.GetValue(control);
            if (store is null) return (true, []);
            if (store is not IDictionary registrations) return (false, []);

            var handlers = new List<Handler>();
            foreach (DictionaryEntry registration in registrations)
            {
                if (registration.Key is not RoutedEvent routed || registration.Value is not IEnumerable subscriptions)
                    return (false, []);
                foreach (var subscription in subscriptions)
                {
                    if (Callback.GetValue(subscription) is not Delegate handler ||
                        Routes.GetValue(subscription) is not RoutingStrategies routes ||
                        ReceivesHandled.GetValue(subscription) is not bool handledEventsToo)
                        return (false, []);

                    foreach (var callback in handler.GetInvocationList())
                    {
                        var method = callback.Method;
                        if (method.DeclaringType?.Assembly == typeof(ControlWiring).Assembly) continue;
                        handlers.Add(new($"{routed.OwnerType.Name}.{routed.Name}", method.DeclaringType?.FullName,
                            method.Name, (routed.RoutingStrategies & routes).ToString(), handledEventsToo, method));
                        if (handlers.Count > HandlerLimit) return (true, handlers.ToArray());
                    }
                }
            }
            return (true, handlers.ToArray());
        }
        catch (Exception error) when (error is MemberAccessException or ArgumentException or TargetInvocationException)
        {
            return (false, []);
        }
    }

    private static IEnumerable<Command> ReadCommands(Control control)
    {
        foreach (var property in AvaloniaPropertyRegistry.Instance.GetRegistered(control.GetType()).Distinct())
        {
            if (!typeof(ICommand).IsAssignableFrom(property.PropertyType)) continue;
            var binding = LiveControlInspection.ReadBinding(control, property);
            if (property.IsDirect)
            {
                yield return new(property.Name, null, "Direct property", null, control.IsEffectivelyEnabled, binding);
                continue;
            }

            var diagnostic = control.GetDiagnostic(property);
            var command = diagnostic.Value as ICommand;
            yield return new(property.Name, command?.GetType().FullName,
                InspectedProperty.DescribeSource(property, diagnostic.Priority), command != null, control.IsEffectivelyEnabled, binding);
        }
    }
}
