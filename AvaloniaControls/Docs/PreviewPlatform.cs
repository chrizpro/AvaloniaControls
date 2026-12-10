using Avalonia.Controls;
using AvaloniaControls.Kit.Adaptive;

namespace AvaloniaControls.Docs;

/// <summary>
/// Applies the <c>?platform=</c> the host page asked for to the playground's root.
/// </summary>
/// <remarks>
/// <para>
/// This is the piece that makes the documentation site's device frame honest. The playground is a
/// WebAssembly build, so it reports its platform as the browser however narrow the frame around it
/// is; without an override, a 390px frame would show a cramped desktop layout and call it mobile.
/// </para>
/// <para>
/// Nothing here is a documentation-only shim. It sets the same two inherited attached properties a
/// real application would set, and every control below responds through the same code path it uses
/// on a phone.
/// </para>
/// </remarks>
public static class PreviewPlatform
{
    /// <summary>
    /// Forces the adaptive axis for <paramref name="root"/> and everything under it. Unrecognized
    /// values — including <c>desktop</c> and no value at all — leave both to be measured, which is
    /// what a real application does.
    /// </summary>
    public static void Apply(Control root, string? platform)
    {
        switch (platform?.Trim().ToLowerInvariant())
        {
            case "mobile":
                // Width is forced as well as input, so the full-screen link behaves the same as the
                // embedded frame rather than turning back into a desktop layout on a wide monitor.
                KitAdaptive.SetFormFactor(root, FormFactor.Compact);
                KitAdaptive.SetInputMode(root, InputMode.Touch);
                break;

            case "tablet":
                KitAdaptive.SetFormFactor(root, FormFactor.Medium);
                KitAdaptive.SetInputMode(root, InputMode.Touch);
                break;
        }
    }
}
