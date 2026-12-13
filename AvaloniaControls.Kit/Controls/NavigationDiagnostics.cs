using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Publishes navigation outcomes for diagnostic tools when a listener is attached.</summary>
public static class NavigationDiagnostics
{
    private static readonly DiagnosticListener Listener = new("AvaloniaControls.Navigation");

    /// <summary>Reports the requested and resulting destination and an application-defined outcome.</summary>
    [UnconditionalSuppressMessage("Trimming", "IL2026",
        Justification = "Consumers cast the payload to its known ValueTuple type and access its fields without reflection.")]
    public static void Report(string source, string operation, string outcome, string? requested,
        string? destination, Control? origin = null, int? depth = null)
    {
        if (Listener.IsEnabled("Navigation"))
            Listener.Write("Navigation", (origin, source, operation, outcome, requested, destination, depth));
    }
}
