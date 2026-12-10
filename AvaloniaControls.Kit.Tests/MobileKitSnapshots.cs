using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class MobileKitSnapshots
{
    [AvaloniaTheory]
    [InlineData(MobileKitExample.NavigationStack, "navigation-stack", "Light")]
    [InlineData(MobileKitExample.NavigationStack, "navigation-stack", "Dark")]
    [InlineData(MobileKitExample.NavigationDrawer, "navigation-drawer", "Light")]
    [InlineData(MobileKitExample.NavigationDrawer, "navigation-drawer", "Dark")]
    [InlineData(MobileKitExample.Tabs, "tabs", "Light")]
    [InlineData(MobileKitExample.Tabs, "tabs", "Dark")]
    [InlineData(MobileKitExample.Carousel, "carousel", "Light")]
    [InlineData(MobileKitExample.Carousel, "carousel", "Dark")]
    [InlineData(MobileKitExample.ActionSheet, "action-sheet", "Light")]
    [InlineData(MobileKitExample.ActionSheet, "action-sheet", "Dark")]
    [InlineData(MobileKitExample.SectionedList, "sectioned-list", "Light")]
    [InlineData(MobileKitExample.SectionedList, "sectioned-list", "Dark")]
    [InlineData(MobileKitExample.ToastHost, "toast-host", "Light")]
    [InlineData(MobileKitExample.ToastHost, "toast-host", "Dark")]
    [InlineData(MobileKitExample.Chip, "chip", "Light")]
    [InlineData(MobileKitExample.Chip, "chip", "Dark")]
    [InlineData(MobileKitExample.SegmentedControl, "segmented-control", "Light")]
    [InlineData(MobileKitExample.SegmentedControl, "segmented-control", "Dark")]
    [InlineData(MobileKitExample.SlideToConfirm, "slide-to-confirm", "Light")]
    [InlineData(MobileKitExample.SlideToConfirm, "slide-to-confirm", "Dark")]
    [InlineData(MobileKitExample.NumericStepper, "numeric-field-stepper", "Light")]
    [InlineData(MobileKitExample.NumericStepper, "numeric-field-stepper", "Dark")]
    [InlineData(MobileKitExample.OtpField, "otp-field", "Light")]
    [InlineData(MobileKitExample.OtpField, "otp-field", "Dark")]
    [InlineData(MobileKitExample.DateTimeField, "date-time-field", "Light")]
    [InlineData(MobileKitExample.DateTimeField, "date-time-field", "Dark")]
    [InlineData(MobileKitExample.TimeField, "time-field", "Light")]
    [InlineData(MobileKitExample.TimeField, "time-field", "Dark")]
    public void Focused_mobile_kit_control(MobileKitExample example, string name, string theme)
    {
        var viewModel = new MobileKitPageViewModel(example);
        var view = new MobileKitPageView { DataContext = viewModel };

        // A plain element between the 2x layout transform and the UserControl: without it the
        // effective viewport comes out short and anything virtualized or scrolled is cut off.
        var host = new Panel { Children = { view } };

        SnapshotHarness.Capture($"{name}-{theme.ToLowerInvariant()}", theme, 390, 580, host, after: () =>
        {
            // Each figure shows its control doing the thing it is for, not waiting to be pressed.
            switch (example)
            {
                case MobileKitExample.ActionSheet:
                    viewModel.IsActionSheetOpen = true;
                    break;
                case MobileKitExample.ToastHost:
                    view.ShowSampleToasts();
                    break;
            }

            Dispatcher.UIThread.RunJobs();

            // Long enough for the sheet's rise to finish, then enough frames to draw it settled.
            Thread.Sleep(320);

            for (var pass = 0; pass < 3; pass++)
            {
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                Dispatcher.UIThread.RunJobs();
            }
        });
    }
}
