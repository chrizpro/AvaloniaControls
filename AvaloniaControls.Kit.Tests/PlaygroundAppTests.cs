using Avalonia.Headless.XUnit;
using AvaloniaControls.ViewModels;
using AvaloniaControls.Views;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The embedded playground app: routing from the URL, and every playground actually rendering.
/// </summary>
public class PlaygroundAppTests
{
    [AvaloniaTheory]
    [InlineData("button", "Button")]
    [InlineData("avatar-options", "Avatar options")]
    [InlineData("badge-options", "Badge options")]
    [InlineData("alert-options", "Alert options")]
    [InlineData("divider-options", "Divider options")]
    [InlineData("progress-options", "Progress options")]
    [InlineData("skeleton-options", "Skeleton options")]
    [InlineData("rating-options", "Rating options")]
    [InlineData("tooltip-options", "Tooltip options")]
    [InlineData("list-item-options", "ListItem options")]
    [InlineData("empty-state-options", "EmptyState options")]
    [InlineData("timeline-options", "Timeline options")]
    [InlineData("breadcrumb-options", "Breadcrumb options")]
    [InlineData("steps-options", "Steps options")]
    [InlineData("button-feedback", "Button elevation and feedback")]
    [InlineData("dialog", "Dialog")]
    [InlineData("checkbox", "Checkbox")]
    [InlineData("radio-button", "Radio button")]
    [InlineData("rating", "Rating")]
    [InlineData("avatar", "Avatar")]
    [InlineData("alert", "Alert")]
    [InlineData("forms", "Form controls")]
    [InlineData("feedback", "Lists and feedback")]
    [InlineData("mobile", "Mobile components")]
    [InlineData("graphs", "Graphs")]
    [InlineData("top-app-bar", "Top app bar")]
    [InlineData("bar-chart", "Bar chart")]
    [InlineData("radar-chart", "Radar chart")]
    [InlineData("pickers", "Dial, knob and color")]
    [InlineData("knob", "Knob")]
    [InlineData("accordion", "Accordion")]
    [InlineData("accordion-item", "Accordion item")]
    [InlineData("list", "List")]
    [InlineData("sparkline", "Sparkline")]
    [InlineData("empty-state", "Empty state")]
    [InlineData("page-indicator", "Page indicator")]
    [InlineData("more", "Menus, paths and collections")]
    [InlineData("validation", "Validation")]
    [InlineData("pick-list", "Pick list")]
    [InlineData("color-picker", "Color picker")]
    [InlineData("mobile-kit", "App structure and inputs")]
    [InlineData("navigation-stack", "Navigation stack")]
    [InlineData("otp-field", "OTP field")]
    [InlineData("data-grid", "Data grid")]
    [InlineData("data-grid-paging", "Data grid paging")]
    [InlineData("card", "Card")]
    [InlineData("dropdown", "Dropdown")]
    [InlineData("DROPDOWN", "Dropdown")]
    [InlineData("compare", "Compare")]
    [InlineData("meter-group", "Meter group")]
    [InlineData("splitter", "Splitter")]
    [InlineData("calendar", "Calendar")]
    public void Route_opens_the_matching_control(string route, string expected)
    {
        var viewModel = new MainViewModel();
        viewModel.Navigate(route);

        Assert.Equal(expected, viewModel.Current!.Title);
    }

    [AvaloniaFact]
    public void An_unknown_route_falls_back_rather_than_throwing()
    {
        // The route comes from a URL, so anyone can mistype it.
        var viewModel = new MainViewModel();
        viewModel.Navigate("nonsense");

        Assert.Equal("Button", viewModel.Current!.Title);
    }

    [AvaloniaTheory]
    [InlineData("button", "Light")]
    [InlineData("button-feedback", "Light")]
    [InlineData("dialog", "Light")]
    [InlineData("dialog", "Dark")]
    [InlineData("checkbox", "Light")]
    [InlineData("radio-button", "Dark")]
    [InlineData("rating", "Light")]
    [InlineData("avatar", "Light")]
    [InlineData("alert", "Dark")]
    [InlineData("forms", "Light")]
    [InlineData("feedback", "Dark")]
    [InlineData("mobile", "Light")]
    [InlineData("graphs", "Light")]
    [InlineData("pickers", "Light")]
    [InlineData("more", "Light")]
    [InlineData("validation", "Light")]
    [InlineData("validation", "Dark")]
    [InlineData("more", "Dark")]
    [InlineData("pickers", "Dark")]
    [InlineData("mobile-kit", "Light")]
    [InlineData("mobile-kit", "Dark")]
    [InlineData("data-grid", "Light")]
    [InlineData("data-grid", "Dark")]
    [InlineData("card", "Light")]
    [InlineData("card", "Dark")]
    [InlineData("dropdown", "Light")]
    [InlineData("compare", "Light")]
    [InlineData("meter-group", "Dark")]
    [InlineData("splitter", "Light")]
    [InlineData("calendar", "Light")]
    public void Playground_renders(string route, string theme)
    {
        var viewModel = new MainViewModel();
        viewModel.Navigate(route);
        viewModel.ApplyTheme(theme == "Dark");

        SnapshotHarness.Capture(
            $"playground-{route}-{theme.ToLowerInvariant()}",
            theme,
            1000,
            620,
            new MainView { DataContext = viewModel });
    }

    // How the controls and the preview share the frame at the width of a documentation column and at a phone's.
    [AvaloniaTheory]
    [InlineData("rating", 690)]
    [InlineData("calendar", 690)]
    [InlineData("compare", 690)]
    [InlineData("data-grid", 690)]
    [InlineData("rating", 380)]
    [InlineData("slide-to-confirm", 690)]
    [InlineData("input-depth", 690)]
    [InlineData("splitter", 690)]
    [InlineData("hierarchy-examples", 390)]
    [InlineData("record-editing", 690)]
    [InlineData("record-editing", 390)]
    [InlineData("command-palette-examples", 690)]
    [InlineData("command-palette-examples", 390)]
    [InlineData("grid-filters", 690)]
    [InlineData("data-view-examples", 690)]
    [InlineData("empty-state-options", 690)]
    [InlineData("data-grid", 380)]
    public void Playground_layout_adapts_to_width(string route, int width)
    {
        var viewModel = new MainViewModel();
        viewModel.Navigate(route);

        SnapshotHarness.Capture($"playground-layout-{route}-{width}", "Light", width, 760, new MainView { DataContext = viewModel });
    }
}
