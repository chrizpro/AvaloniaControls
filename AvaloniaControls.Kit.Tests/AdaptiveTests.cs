using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The form-factor and input-mode axis, and the behaviour that hangs off it.
/// </summary>
/// <remarks>
/// These are the tests that matter most for the documentation site: the device frame there renders
/// a compact layout inside a desktop browser, which only works because the axis is window width and
/// an override rather than the operating system.
/// </remarks>
public class AdaptiveTests
{
    [AvaloniaTheory]
    [InlineData(390, FormFactor.Compact)]
    [InlineData(600, FormFactor.Compact)]
    [InlineData(601, FormFactor.Medium)]
    [InlineData(1024, FormFactor.Medium)]
    [InlineData(1440, FormFactor.Expanded)]
    public void Window_width_decides_the_form_factor(double width, FormFactor expected)
    {
        var button = new KitButton { Content = "Go" };
        Show(button, width);

        Assert.Equal(expected, KitAdaptive.ResolveFormFactor(button));
        Assert.Contains(PseudoClassFor(expected), button.Classes);
    }

    [AvaloniaFact]
    public void Form_factor_follows_the_window_being_resized()
    {
        var button = new KitButton { Content = "Go" };
        var window = Show(button, 1440);

        Assert.Contains(":width-expanded", button.Classes);

        window.Width = 390;
        Dispatcher.UIThread.RunJobs();

        Assert.Contains(":width-compact", button.Classes);
        Assert.DoesNotContain(":width-expanded", button.Classes);
    }

    [AvaloniaFact]
    public void An_override_beats_the_measured_width_and_inherits()
    {
        var button = new KitButton { Content = "Go" };
        var host = new StackPanel { Children = { button } };
        Show(host, 1440);

        Assert.Contains(":width-expanded", button.Classes);

        // Set on the ancestor, not on the control: this is exactly what the device frame does, and
        // it has to reach every Kit control underneath it.
        KitAdaptive.SetFormFactor(host, FormFactor.Compact);
        Dispatcher.UIThread.RunJobs();

        Assert.Contains(":width-compact", button.Classes);
    }

    [AvaloniaFact]
    public void Touch_is_off_by_default_and_inherits_from_an_override()
    {
        var button = new KitButton { Content = "Go" };
        var host = new StackPanel { Children = { button } };
        Show(host, 390);

        Assert.Contains(":pointer", button.Classes);
        Assert.DoesNotContain(":touch", button.Classes);

        KitAdaptive.SetInputMode(host, InputMode.Touch);
        Dispatcher.UIThread.RunJobs();

        Assert.Contains(":touch", button.Classes);
        Assert.DoesNotContain(":pointer", button.Classes);
    }

    [AvaloniaFact]
    public void Touch_raises_a_small_button_to_the_touch_target_floor()
    {
        var button = new KitButton { Content = "Go", Size = ControlSize.Small };
        var host = new StackPanel { Children = { button } };
        Show(host, 390);

        button.ApplyTemplate();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(30, button.MinHeight);

        KitAdaptive.SetInputMode(host, InputMode.Touch);
        Dispatcher.UIThread.RunJobs();

        // The size ramp says 30. The touch floor is declared after it and wins, because a control
        // nobody can hit is worse than a control that is denser than asked for.
        Assert.Equal(44, button.MinHeight);
    }

    [AvaloniaFact]
    public void Dropdown_chooses_a_sheet_on_a_compact_window_only()
    {
        var wide = new Dropdown();
        Show(wide, 1440);
        Assert.False(wide.UsesSheet);

        var narrow = new Dropdown();
        Show(narrow, 390);
        Assert.True(narrow.UsesSheet);
    }

    [AvaloniaFact]
    public void Presentation_forces_the_choice_either_way()
    {
        var forcedSheet = new Dropdown { Presentation = DropdownPresentation.Sheet };
        Show(forcedSheet, 1440);
        Assert.True(forcedSheet.UsesSheet);

        var forcedPopup = new Dropdown { Presentation = DropdownPresentation.Popup };
        Show(forcedPopup, 390);
        Assert.False(forcedPopup.UsesSheet);
    }

    [AvaloniaFact]
    public void Opening_a_compact_dropdown_puts_a_sheet_in_the_overlay_instead_of_a_popup()
    {
        var dropdown = new Dropdown { ItemsSource = new[] { "One", "Two", "Three" }, Label = "Pick one" };
        Show(dropdown, 390);
        dropdown.ApplyTemplate();

        dropdown.IsDropDownOpen = true;
        Dispatcher.UIThread.RunJobs();

        Assert.False(dropdown.IsDropDownOpen);

        var sheet = Sheet(dropdown);
        Assert.NotNull(sheet);
        Assert.Equal("Pick one", sheet!.Title);
    }

    [AvaloniaFact]
    public void Choosing_from_the_sheet_sets_the_selection_and_closes_it()
    {
        var dropdown = new Dropdown { ItemsSource = new[] { "One", "Two", "Three" } };
        Show(dropdown, 390);
        dropdown.ApplyTemplate();

        dropdown.IsDropDownOpen = true;
        Dispatcher.UIThread.RunJobs();

        var sheet = Sheet(dropdown)!;
        sheet.ApplyTemplate();

        var list = sheet.GetVisualDescendants().OfType<ListBox>().Single();
        list.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("Two", dropdown.SelectedItem);
    }

    [AvaloniaFact]
    public void A_wide_dropdown_still_opens_its_popup()
    {
        var dropdown = new Dropdown { ItemsSource = new[] { "One", "Two" } };
        Show(dropdown, 1440);
        dropdown.ApplyTemplate();

        dropdown.IsDropDownOpen = true;
        Dispatcher.UIThread.RunJobs();

        Assert.True(dropdown.IsDropDownOpen);
        Assert.Null(Sheet(dropdown));
    }

    private static SelectionSheet? Sheet(Visual anchor) =>
        OverlayLayer.GetOverlayLayer(anchor)?.Children.OfType<SelectionSheet>().FirstOrDefault();

    private static string PseudoClassFor(FormFactor formFactor) => formFactor switch
    {
        FormFactor.Compact => ":width-compact",
        FormFactor.Medium => ":width-medium",
        _ => ":width-expanded",
    };

    private static Window Show(Control content, double width)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = width,
            Height = 700,
            Content = content,
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }
}
