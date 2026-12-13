using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Review-only render (the published figure is drawn by <see cref="DocsFigures"/>). One visual poster per Phase 2 component for individual documentation pages.</summary>
public class PhaseTwoSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Individual_components(string theme)
    {
        Capture(theme, "list-item", new ListItem { LeadingContent = "●", Content = "Notifications", SupportingText = "Manage notification preferences.", TrailingContent = "›" });
        Capture(theme, "settings-row", new ListItem { Content = "Appearance", SupportingText = "Use your device preference.", Value = "System" });
        Capture(theme, "divider", new StackPanel { Spacing = 16, Children = { new TextBlock { Text = "Account" }, new Divider(), new TextBlock { Text = "Privacy" } } });
        Capture(theme, "badge", new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 12, Children = { new Badge { Content = "3" }, new Badge { IsDot = true } } });
        Capture(theme, "linear-progress", new Progress { Value = 65 });
        Capture(theme, "snackbar", new Alert { Presentation = AlertPresentation.Snackbar, Content = "Message archived", ActionText = "Undo" });
        Capture(theme, "tooltip", new Tooltip { Content = "Helpful context" });
    }

    private static void Capture(string theme, string name, Control control) => SnapshotHarness.Capture($"{name}-{theme.ToLowerInvariant()}", theme, 520, 160, new Border { Padding = new Thickness(24), Child = control });
}

