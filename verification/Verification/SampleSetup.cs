using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification;

// Shared consumer data, deliberately independent of the documentation app.
// Edit this file to change the baseline context for any generated component page.
public static class SampleSetup
{
    public static T Prepared<T>(T instance) where T : class { Initialize(instance); return instance; }
    public static void Initialize(object instance)
    {
        if (instance is Control control)
        {
            control.MinWidth = 100;
            control.HorizontalAlignment = HorizontalAlignment.Stretch;
            control.DataContext = new SampleRow("Alpha", 25, "Group A");
        }
        if (instance is HeaderedContentControl headered) headered.Header = "Sample header";
        if (instance is ContentControl content && instance is not UserControl) content.Content = "Sample content";
        if (instance is ItemsControl items)
        {
            if (instance is K.Tabs) { items.Items.Add(new K.Tab { Header = "First", Content = "First page" }); items.Items.Add(new K.Tab { Header = "Second", Content = "Second page" }); }
            else if (instance is K.Steps) { items.Items.Add(new K.StepItem { Header = "First", Content = "First step" }); items.Items.Add(new K.StepItem { Header = "Second", Content = "Second step" }); }
            else if (instance is K.Accordion) { items.Items.Add(new K.AccordionItem { Header = "First", Content = "Expanded content" }); items.Items.Add(new K.AccordionItem { Header = "Second", Content = "More content" }); }
            else if (instance is K.Timeline) { items.Items.Add(new K.TimelineItem { Header = "First", Content = "First event" }); items.Items.Add(new K.TimelineItem { Header = "Second", Content = "Second event" }); }
            else if (instance is K.BottomNavigation) { items.Items.Add(new K.BottomNavigationItem { Content = "Home" }); items.Items.Add(new K.BottomNavigationItem { Content = "Settings" }); }
            else if (instance is K.SegmentedControl) { items.Items.Add(new K.SegmentedControlItem { Content = "First" }); items.Items.Add(new K.SegmentedControlItem { Content = "Second" }); }
            else if (instance is K.Tree) { items.Items.Add(new K.TreeNode { Header = "Root", Items = { new K.TreeNode { Header = "Leaf" } } }); }
            else if (instance is K.SectionedList) { items.Items.Add(new K.ListSection { Header = "Group A", Items = { "Alpha", "Beta" } }); items.Items.Add(new K.ListSection { Header = "Group B", Items = { "Gamma" } }); }
            else if (instance is not K.ToastHost && items.ItemsSource is null) { items.Items.Add("Alpha"); items.Items.Add("Beta"); items.Items.Add("Gamma"); }
        }
        switch (instance)
        {
            case K.Button button: button.Content = "Click me"; button.Command = new SampleCommand("Button"); break;
            case K.AvatarGroup group: group.Items.Add("AB"); group.Items.Add("CD"); group.Items.Add("EF"); group.Items.Add("GH"); group.Items.Add("IJ"); break;
            case K.ButtonGroup group: group.Items.Add("First action"); group.Items.Add("Second action"); group.Items.Add("Third action"); break;
            case K.BadgeDecorator decorator: decorator.ChildContent = new K.Button { Content = "Inbox" }; decorator.BadgeContent = "3"; break;
            case K.NavigationStack navigation: navigation.Root = "Root page"; break;
            case K.PageIndicator indicator: indicator.Count = 5; break;
            case K.ChartLegend legend: legend.Chart = new K.BarChart { Series = new System.Collections.Generic.List<K.ChartSeries> { new() { Label = "First", Values = new double[] { 2, 8, 5 } }, new() { Label = "Second", Values = new double[] { 4, 3, 7 } } } }; break;
            case K.MenuFlyout menu: menu.Items.Add(new K.MenuItem { Header = "First action", Command = new SampleCommand("Menu") }); menu.Items.Add(new K.MenuItem { Header = "Second action" }); break;
            case K.TextField field: field.Label = "Editable field"; field.Text = "Sample text"; break;
            case K.OtpField otp: otp.Text = "1234"; break;
            case K.ChartBase chart:
                chart.Values = new double[] { 2, 8, 5, 11, 7 }; chart.Height = 240;
                if (chart is K.CategoryChartBase category) category.CategoryLabels = new[] { "Alpha", "Beta", "Gamma", "Delta", "Epsilon" };
                if (chart is K.BoxPlot boxes) boxes.Boxes = new[] { new K.BoxPlotItem(1, 3, 5, 7, 9), new K.BoxPlotItem(2, 4, 6, 8, 10) };
                if (chart is K.HeatMap heat) { heat.Rows = 2; heat.Columns = 2; heat.Cells = new[] { new K.HeatMapCell(0, 0, 1), new K.HeatMapCell(0, 1, 5), new K.HeatMapCell(1, 0, 9), new K.HeatMapCell(1, 1, 3) }; }
                if (chart is K.BubbleMap bubbles) bubbles.Points = new[] { new K.BubbleMapPoint(1, 2, 5), new K.BubbleMapPoint(3, 1, 9) };
                if (chart is K.ScatterPlot scatter) scatter.Points = new[] { new K.ChartPoint(1, 3), new K.ChartPoint(2, 8), new K.ChartPoint(3, 5) };
                break;
            case K.DataGrid grid:
                grid.ItemsSource = SampleData.Rows(); grid.Height = 280;
                grid.Columns.Add(new K.DataGridColumn { Header = "Name", Binding = new Binding("Name") });
                grid.Columns.Add(new K.DataGridColumn { Header = "Amount", Binding = new Binding("Amount") });
                break;
            case K.Compare compare: compare.First = SampleData.Pane("Before", Brushes.LightBlue); compare.Second = SampleData.Pane("After", Brushes.Coral); compare.Height = 200; break;
            case K.Splitter splitter: splitter.First = SampleData.Pane("First pane", Brushes.LightBlue); splitter.Second = SampleData.Pane("Second pane", Brushes.Coral); splitter.Height = 220; break;
            case K.MeterGroup meter: meter.Items.Add(new K.MeterItem("Used", 35, Brushes.Coral)); meter.Items.Add(new K.MeterItem("Free", 65, Brushes.LightBlue)); break;
            case K.Calendar calendar: calendar.DisplayDate = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero); calendar.Markers.Add(new K.CalendarMarker(calendar.DisplayDate.Value, Brushes.Coral, "Appointment")); break;
            case K.PickList pick: pick.SourceItems = new System.Collections.ArrayList { "Alpha", "Beta", "Gamma" }; pick.TargetItems = new System.Collections.ArrayList { "Delta" }; break;
            case K.CommandPalette palette: palette.Commands.Add(new K.CommandEntry("open", "Open file", new SampleCommand("Open"))); palette.Commands.Add(new K.CommandEntry("save", "Save file", new SampleCommand("Save"))); break;
            case K.HierarchicalTree tree: tree.Model = SampleData.Hierarchy(); break;
            case K.TreeSelect tree: tree.Model = SampleData.Hierarchy(); break;
            case K.TreeGrid tree: tree.Model = SampleData.Hierarchy(); break;
            case K.DataView data: data.Model = SampleData.CollectionModel(); break;
            case K.DataPaginator pager: pager.TotalCount = 40; pager.PageSize = 10; break;
            case K.Slider slider: slider.Minimum = 0; slider.Maximum = 100; slider.Value = 35; slider.Label = "Adjust value"; break;
            case K.Rating rating: rating.Value = 3; break;
            case K.Progress progress: progress.Value = 45; break;
            case K.Sparkline spark: spark.Values = new double[] { 2, 8, 5, 11, 7 }; spark.Height = 100; break;
            case K.RichTextEditor editor: editor.Text = "# Heading\n\n**Bold** and *italic*.\n\n- Alpha\n- Beta"; editor.Height = 240; break;
            case K.Avatar avatar: avatar.Initials = "AB"; break;
            case K.Form form:
                var emailField = new K.TextField { Name = "Email", Label = "Email", Text = "invalid" };
                global::AvaloniaControls.Kit.Validation.Validation.SetRule(emailField, "required|email");
                form.Content = new StackPanel { Spacing = 10, Children = { emailField, new K.ValidationSummary(), new K.Button { Content = "Submit", Command = form.SubmitCommand } } };
                break;
            case K.ActionSheet actionSheet: actionSheet.Title = "Choose action"; actionSheet.Content = new StackPanel { Children = { new K.ActionSheetItem { Content = "First action" }, new K.ActionSheetItem { Content = "Second action" } } }; break;
            case K.Sheet sheet: sheet.Title = "Sample sheet"; sheet.Content = new K.TextField { Label = "Inside sheet", Text = "Edit me" }; break;
            case K.Dialog dialog: dialog.Title = "Sample dialog"; dialog.Content = "Check focus trapping, dismissal, and sizing."; break;
            case K.Popover popover: popover.Content = new TextBlock { Text = "Popover content" }; break;
        }
    }
}

