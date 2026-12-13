using System.Collections;
using System.Reflection;
using Avalonia;
using Avalonia.Data;
using Avalonia.Diagnostics;

namespace AvaloniaControls.Inspector;

internal static class StyleFrameReader
{
    // Avalonia 11 exposes these diagnostics at runtime, but omits them from its
    // public reference assembly. Keep the dependency optional across versions.
    private static readonly Assembly Assembly = typeof(AvaloniaObject).Assembly;
    private static readonly PropertyInfo? Frames =
        Assembly.GetType("Avalonia.Diagnostics.ValueStoreDiagnostic")?.GetProperty("AppliedFrames");
    private static readonly Type? Frame = Assembly.GetType("Avalonia.Diagnostics.IValueFrameDiagnostic");
    private static readonly PropertyInfo? FrameSource = Frame?.GetProperty("Source");
    private static readonly PropertyInfo? FrameType = Frame?.GetProperty("Type");
    private static readonly PropertyInfo? FrameActive = Frame?.GetProperty("IsActive");
    private static readonly PropertyInfo? FramePriority = Frame?.GetProperty("Priority");
    private static readonly PropertyInfo? FrameValues = Frame?.GetProperty("Values");
    private static readonly Type? Entry = Assembly.GetType("Avalonia.Diagnostics.ValueEntryDiagnostic");
    private static readonly PropertyInfo? EntryProperty = Entry?.GetProperty("Property");
    private static readonly PropertyInfo? EntryValue = Entry?.GetProperty("Value");

    internal sealed record Value(object? Source, string Type, bool Active, BindingPriority Priority, object? Candidate);

    internal sealed record AppliedFrame(object? Source, string Type, bool Active, BindingPriority Priority, IReadOnlyList<string> Properties);

    /// <summary>Every style and theme frame applied to the target, with the properties each one sets.</summary>
    public static IReadOnlyList<AppliedFrame> ReadFrames(AvaloniaObject target)
    {
        try
        {
            if (Frames?.GetValue(target.GetValueStoreDiagnostic()) is not IEnumerable frames || EntryProperty == null)
                return Array.Empty<AppliedFrame>();
            var result = new List<AppliedFrame>();
            foreach (var frame in frames)
            {
                if (FrameActive?.GetValue(frame) is not bool active ||
                    FramePriority?.GetValue(frame) is not BindingPriority priority) continue;
                var names = FrameValues?.GetValue(frame) is IEnumerable entries
                    ? entries.Cast<object>().Select(entry => (EntryProperty.GetValue(entry) as AvaloniaProperty)?.Name)
                        .OfType<string>().Distinct().ToArray()
                    : Array.Empty<string>();
                result.Add(new(FrameSource?.GetValue(frame), FrameType?.GetValue(frame)?.ToString() ?? "Value", active, priority, names));
            }
            return result;
        }
        catch (Exception error) when (error is TargetInvocationException or MemberAccessException or ArgumentException)
        {
            return Array.Empty<AppliedFrame>();
        }
    }

    public static IReadOnlyList<Value> Read(AvaloniaObject target, AvaloniaProperty property)
    {
        try
        {
            if (Frames?.GetValue(target.GetValueStoreDiagnostic()) is not IEnumerable frames ||
                EntryProperty == null || EntryValue == null) return Array.Empty<Value>();
            var values = new List<Value>();
            foreach (var frame in frames)
            {
                if (FrameActive?.GetValue(frame) is not bool active ||
                    FramePriority?.GetValue(frame) is not BindingPriority priority ||
                    FrameValues?.GetValue(frame) is not IEnumerable entries) continue;
                foreach (var entry in entries)
                {
                    if (!Equals(EntryProperty.GetValue(entry), property)) continue;
                    values.Add(new(FrameSource?.GetValue(frame), FrameType?.GetValue(frame)?.ToString() ?? "Value",
                        active, priority, EntryValue.GetValue(entry)));
                }
            }
            return values;
        }
        catch (Exception error) when (error is TargetInvocationException or MemberAccessException or ArgumentException)
        {
            return Array.Empty<Value>();
        }
    }
}
