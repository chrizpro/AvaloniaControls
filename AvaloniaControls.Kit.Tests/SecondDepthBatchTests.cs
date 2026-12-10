using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitList = AvaloniaControls.Kit.Controls.List;

namespace AvaloniaControls.Kit.Tests;

public class SecondDepthBatchTests
{
    [AvaloniaFact]
    public void Chip_can_disable_activation_without_disabling_removal()
    {
        var chip = new Chip { IsClickable = false, IsRemovable = true, IsSelectable = true };
        var removed = 0;
        chip.Removed += (_, _) => removed++;
        Assert.False(chip.Invoke());
        Assert.False(chip.IsChecked);
        Assert.True(chip.RequestRemove());
        Assert.Equal(1, removed);
        chip.IsClickable = true;
        Assert.True(chip.Invoke());
        Assert.True(chip.IsChecked);
    }

    [AvaloniaFact]
    public void Panel_cancellation_preserves_state_and_committed_events()
    {
        var panel = new AccordionItem();
        var expanded = 0;
        panel.Expanded += (_, _) => expanded++;
        panel.Expanding += (_, e) => e.Cancel = true;
        panel.Expand();
        Assert.False(panel.IsExpanded);
        Assert.Equal(0, expanded);
    }

    [AvaloniaFact]
    public void Accordion_rejects_second_panel_when_first_refuses_to_collapse()
    {
        var first = new AccordionItem { IsExpanded = true };
        var second = new AccordionItem();
        first.Collapsing += (_, e) => e.Cancel = true;
        var accordion = new Accordion { Items = { first, second } };
        var window = new Window { Content = accordion };
        window.Show();
        try
        {
            accordion.ExpandedIndex = 1;
            Assert.True(first.IsExpanded);
            Assert.False(second.IsExpanded);
            Assert.Equal(0, accordion.ExpandedIndex);
            accordion.AllowMultiple = true;
            accordion.Expand(1);
            Assert.True(second.IsExpanded);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void List_density_inherits_but_local_row_settings_win()
    {
        var inherited = new ListItem { Content = "Inherited" };
        var local = new ListItem { Content = "Local", IsDense = false };
        var list = new KitList { IsDense = true, DisableGutters = true, Items = { inherited, local } };
        var window = new Window { Content = list };
        window.Show();
        try
        {
            Assert.True(inherited.IsDense);
            Assert.True(inherited.DisableGutters);
            Assert.False(local.IsDense);
            list.IsDense = false;
            Assert.False(inherited.IsDense);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Snackbar_timeout_can_pause_resume_and_report_its_reason()
    {
        var snackbar = new Alert { Presentation = AlertPresentation.Snackbar, IsOpen = false, AutoHideDuration = TimeSpan.FromMilliseconds(100), PauseOnFocus = false };
        var window = new Window { Content = snackbar };
        window.Show();
        try
        {
            snackbar.Open();
            snackbar.PauseAutoHide();
            Pump(180);
            Assert.True(snackbar.IsOpen);
            snackbar.ResumeAutoHide();
            Pump(250);
            Assert.False(snackbar.IsOpen);
            Assert.Equal(AlertCloseReason.Timeout, snackbar.LastCloseReason);
            snackbar.Open();
            Assert.True(snackbar.InvokeAction());
            Assert.Equal(AlertCloseReason.Action, snackbar.LastCloseReason);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Canceled_snackbar_timeout_does_not_retry_continuously()
    {
        var snackbar = new Alert { Presentation = AlertPresentation.Snackbar, IsOpen = false, AutoHideDuration = TimeSpan.FromMilliseconds(60), PauseOnFocus = false };
        var closing = 0;
        snackbar.Closing += (_, e) => { closing++; e.Cancel = true; Assert.Equal(AlertCloseReason.Timeout, ((AlertClosingEventArgs)e).Reason); };
        var window = new Window { Content = snackbar };
        window.Show();
        try
        {
            snackbar.Open();
            Pump(240);
            Assert.True(snackbar.IsOpen);
            Assert.Equal(1, closing);
        }
        finally { window.Close(); }
    }

    private static void Pump(int milliseconds)
    {
        using var cancellation = new CancellationTokenSource(milliseconds);
        Dispatcher.UIThread.MainLoop(cancellation.Token);
        Dispatcher.UIThread.RunJobs();
    }
}
