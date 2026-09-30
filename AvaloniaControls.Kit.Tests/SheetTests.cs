using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Behaviour of the sheet, including the drag that dismisses it.</summary>
public class SheetTests
{
    [AvaloniaFact]
    public void A_closed_sheet_is_not_in_the_way()
    {
        var sheet = new Sheet { Content = new TextBlock { Text = "Filters" } };
        Show(sheet);

        Assert.False(sheet.IsVisible);
        Assert.DoesNotContain(":open", sheet.Classes);
    }

    [AvaloniaFact]
    public void Opening_shows_the_sheet_and_raises_Opened()
    {
        var opened = 0;
        var sheet = new Sheet { Content = new TextBlock { Text = "Filters" } };
        sheet.Opened += (_, _) => opened++;

        Show(sheet);
        sheet.IsOpen = true;
        Settle();

        Assert.True(sheet.IsVisible);
        Assert.Contains(":open", sheet.Classes);
        Assert.Equal(1, opened);
    }

    [AvaloniaFact]
    public void Closing_runs_the_slide_out_before_it_disappears()
    {
        var closed = 0;
        var sheet = new Sheet { Content = new TextBlock { Text = "Filters" } };
        sheet.Closed += (_, _) => closed++;

        Show(sheet);
        sheet.IsOpen = true;
        Settle();

        sheet.IsOpen = false;
        Dispatcher.UIThread.RunJobs();

        // Still on screen for the animation, but no longer presenting itself as open.
        Assert.True(sheet.IsVisible);
        Assert.DoesNotContain(":open", sheet.Classes);
        Assert.Equal(0, closed);

        Settle();

        Assert.False(sheet.IsVisible);
        Assert.Equal(1, closed);
    }

    [AvaloniaFact]
    public void Escape_closes_a_dismissable_sheet_and_not_a_locked_one()
    {
        var sheet = new Sheet { Content = new TextBlock { Text = "Filters" } };
        Show(sheet);
        sheet.IsOpen = true;
        Settle();

        sheet.IsDismissable = false;
        sheet.RaiseEvent(new KeyEventArgs
        {
            RoutedEvent = InputElement.KeyDownEvent,
            Key = Key.Escape,
        });

        Assert.True(sheet.IsOpen);

        sheet.IsDismissable = true;
        sheet.RaiseEvent(new KeyEventArgs
        {
            RoutedEvent = InputElement.KeyDownEvent,
            Key = Key.Escape,
        });

        Assert.False(sheet.IsOpen);
    }

    [AvaloniaFact]
    public void Close_ignores_IsDismissable_because_the_owner_is_asking()
    {
        var sheet = new Sheet { IsDismissable = false, Content = new TextBlock() };
        Show(sheet);
        sheet.IsOpen = true;
        Settle();

        sheet.Close();

        Assert.False(sheet.IsOpen);
    }

    [AvaloniaFact]
    public void Close_reports_its_reason_and_can_be_canceled()
    {
        var sheet = new Sheet { Content = new TextBlock() };
        Show(sheet);
        Assert.True(sheet.Open());
        Settle();

        sheet.Closing += (_, e) => e.Cancel = e.Reason == SheetCloseReason.EscapeKey;
        Assert.False(sheet.Close(SheetCloseReason.EscapeKey));
        Assert.True(sheet.IsOpen);

        SheetCloseReason? reason = null;
        sheet.ClosedDetailed += (_, e) => reason = e.Reason;
        Assert.True(sheet.Close(SheetCloseReason.Programmatic));
        Settle();
        Assert.Equal(SheetCloseReason.Programmatic, reason);
    }

    [AvaloniaTheory]
    [InlineData(SheetDetent.Half, 0.5)]
    [InlineData(SheetDetent.Large, 0.92)]
    public void A_detent_sizes_the_panel_against_the_space_it_has(SheetDetent detent, double fraction)
    {
        var sheet = new Sheet { Detent = detent, Content = new TextBlock { Text = "Filters" } };
        Show(sheet, height: 800);
        sheet.IsOpen = true;
        Settle();

        var panel = Part(sheet, "PART_Panel");
        Assert.Equal(sheet.Bounds.Height * fraction, panel.Bounds.Height, 1);
    }

    [AvaloniaFact]
    public void The_content_detent_lets_the_panel_size_itself()
    {
        var sheet = new Sheet { Content = new Border { Height = 120 } };
        Show(sheet, height: 800);
        sheet.IsOpen = true;
        Settle();

        var panel = Part(sheet, "PART_Panel");

        // Its own content plus the handle and padding — nowhere near the 800 it was offered.
        Assert.True(panel.Bounds.Height > 120, "The panel is shorter than its content.");
        Assert.True(panel.Bounds.Height < 300, $"The panel took {panel.Bounds.Height}, not its content height.");
    }

    /// <summary>
    /// The drag is what makes this a mobile control rather than a dialog that slides. A short drag
    /// has to spring back, or every scroll attempt near the handle would close the sheet.
    /// </summary>
    [AvaloniaFact]
    public void A_short_drag_springs_back_and_a_long_one_dismisses()
    {
        Assert.False(Drag(40), "A 40px drag closed the sheet.");
        Assert.True(Drag(400), "A 400px drag did not close the sheet.");
    }

    private static bool Drag(double distance)
    {
        var sheet = new Sheet { Content = new Border { Height = 300 } };
        var window = Show(sheet, height: 800);
        sheet.IsOpen = true;
        Settle();

        var handle = Part(sheet, "PART_Handle");
        var origin = handle.TranslatePoint(new Point(20, 10), window) ?? new Point(20, 10);

        window.MouseDown(origin, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Several steps rather than one: the tracker only starts a pan past its threshold, and a
        // single jump would skip straight past the point where it decides a drag has begun.
        for (var step = 1; step <= 4; step++)
        {
            window.MouseMove(origin + new Vector(0, distance * step / 4));
            Dispatcher.UIThread.RunJobs();
        }

        window.MouseUp(origin + new Vector(0, distance), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        return !sheet.IsOpen;
    }

    private static Control Part(Sheet sheet, string name) =>
        sheet.GetVisualDescendants().OfType<Control>().First(control => control.Name == name);

    /// <summary>Runs the dispatcher past the open and close animations.</summary>
    private static void Settle()
    {
        Dispatcher.UIThread.RunJobs();
        Thread.Sleep(320);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private static Window Show(Control content, double height = 600)
    {
        var window = new Window
        {
            SystemDecorations = SystemDecorations.None,
            Width = 390,
            Height = height,
            Content = new Panel { Children = { content } },
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.CaptureRenderedFrame();
        return window;
    }
}
