using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    private static DataGrid GridWithProgress()
    {
        var rows = new[]
        {
            new TaskRow("Design review", 100, 4), new TaskRow("Build the importer", 64, 3),
            new TaskRow("Write the docs", 35, 2), new TaskRow("Ship the beta", 8, 1),
        };
        var grid = new DataGrid { ItemsSource = rows, Width = 640, HorizontalAlignment = HorizontalAlignment.Left };
        grid.Columns.Add(new DataGridColumn { Header = "Task", ValueSelector = row => ((TaskRow)row).Name, Flex = 2 });
        grid.Columns.Add(new DataGridProgressColumn { Header = "Done", ValueSelector = row => ((TaskRow)row).Percent, Flex = 2 });
        grid.Columns.Add(new DataGridProgressColumn { Header = "Level", ValueSelector = row => ((TaskRow)row).Level * 25, Variant = ProgressVariant.Segmented, ShowValue = false, SegmentCount = 4, Width = 120 });
        return grid;
    }

    private sealed record TaskRow(string Name, double Percent, int Level);

    /// <summary>A raised surface to group rows on, as a real screen would.</summary>
    private static Border Surface(Control content, double width = double.NaN)
    {
        var border = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(6), Width = width, HorizontalAlignment = HorizontalAlignment.Left, Child = content };
        Token(border, Border.BackgroundProperty, "KitBrushSurfaceRaised");
        return border;
    }

    private static T Tokened<T>(T control, AvaloniaProperty property, string key) where T : StyledElement
    {
        Token(control, property, key);
        return control;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Feedback(string theme)
    {
        Figure("alert-severities", theme, 720, () => Column(12,
            new Alert { Severity = AlertSeverity.Info, Title = "Update available", Content = "A newer version is ready to install." },
            new Alert { Severity = AlertSeverity.Success, Title = "Backup complete", Content = "All 1,284 files were copied." },
            new Alert { Severity = AlertSeverity.Warning, Title = "Storage nearly full", Content = "Free space before uploading more files." },
            new Alert { Severity = AlertSeverity.Error, Title = "Sync failed", Content = "Check the connection and try again." }));

        Figure("alert-forms", theme, 720, () => Column(12,
            Example("Closable", new Alert { Severity = AlertSeverity.Info, Title = "New sign-in", Content = "Your account was used on a new device.", IsClosable = true }),
            Example("Message only", new Alert { Severity = AlertSeverity.Warning, Content = "This project is read-only until the migration finishes." })));

        Figure("avatar", theme, 720, () => Column(
            Example("Sizes", Row(16,
                new Avatar { Initials = "AL", Size = ControlSize.Small },
                new Avatar { Initials = "AL" },
                new Avatar { Initials = "AL", Size = ControlSize.Large })),
            Example("Shapes", Row(16,
                new Avatar { Initials = "CW" },
                new Avatar { Initials = "CW", Shape = AvatarShape.Square })),
            Example("Status", Row(16,
                new Avatar { Initials = "MA", Status = AvatarStatus.Success },
                new Avatar { Initials = "AN", Status = AvatarStatus.Warning },
                new Avatar { Initials = "ZO", Status = AvatarStatus.Danger },
                new Avatar { Initials = "BE" }))));

        Figure("rating", theme, 720, () => Column(
            Example("Sizes", Row(
                new Rating { Value = 4, Size = ControlSize.Small },
                new Rating { Value = 4 },
                new Rating { Value = 4, Size = ControlSize.Large })),
            Example("Out of ten", new Rating { Value = 7, Maximum = 10 }),
            Example("Read-only and disabled", Row(
                new Rating { Value = 3, IsReadOnly = true },
                new Rating { Value = 2, IsEnabled = false }))));

        Figure("badge", theme, 720, () => Column(
            Example("Counts, capped at MaxCount", Row(16,
                new Badge { Count = 3 },
                new Badge { Count = 42 },
                new Badge { Count = 250 },
                new Badge { Count = 12, MaxCount = 9 })),
            Example("Variants", Row(16,
                new Badge { Count = 5 },
                new Badge { Count = 5, Variant = BadgeVariant.Primary },
                new Badge { Count = 5, Variant = BadgeVariant.Neutral },
                new Badge { Count = 5, Variant = BadgeVariant.Success },
                new Badge { Count = 5, Variant = BadgeVariant.Warning })),
            Example("Dots and text", Row(16,
                new Badge { IsDot = true },
                new Badge { IsDot = true, Variant = BadgeVariant.Success },
                new Badge { Content = "New", Variant = BadgeVariant.Primary },
                new Badge { Content = "Beta", Variant = BadgeVariant.Neutral })),
            Example("Beside a label", Row(24,
                Row(8, Text("Inbox"), new Badge { Count = 12 }),
                Row(8, Text("Drafts"), new Badge { Count = 2, Variant = BadgeVariant.Neutral }),
                Row(8, Text("Online"), new Badge { IsDot = true, Variant = BadgeVariant.Success })))));

        Figure("divider", theme, 720, () => Columns(2,
            Example("Between groups", Column(14, Text("Account"), new Divider(), Text("Privacy"), new Divider(), Text("Notifications"))),
            Example("With a label", Column(14, Text("Sign in with a passkey"), new Divider { Label = "OR" }, Text("Use an email link"))),
            Example("Vertical", Row(16, Text("Edit"), new Divider { Orientation = Orientation.Vertical, Height = 20 }, Text("Share"), new Divider { Orientation = Orientation.Vertical, Height = 20 }, Text("Delete"))),
            Example("A date in a thread", Column(14, Text("See you at nine.", muted: true), new Divider { Label = "Tuesday" }, Text("Running ten minutes late.", muted: true)))));

        Figure("progress", theme, 720, () => Columns(2,
            Example("Determinate", Column(18, new Progress { Value = 25 }, new Progress { Value = 65 }, new Progress { Value = 100 })),
            Example("With a label and value", Column(18,
                new Progress { Label = "Uploading photos", ShowValue = true, Value = 42 },
                new Progress { Label = "Storage", ShowValue = true, Value = 91, MinHeight = 8 })),
            Example("In a status color", Tokened(new Progress { Value = 100 }, TemplatedControl.ForegroundProperty, "KitBrushSuccess")),
            Example("Thicker", new Progress { Value = 60, MinHeight = 10 })));

        Figure("progress-variants", theme, 720, () => Column(24,
            Example("Circular", Row(28,
                new Progress { Variant = ProgressVariant.Circular, Value = 25, Diameter = 28 },
                new Progress { Variant = ProgressVariant.Circular, Value = 65, Diameter = 48, ShowValue = true },
                new Progress { Variant = ProgressVariant.Circular, Value = 90, Diameter = 72, ShowValue = true, StrokeThickness = 8 },
                new Progress { Variant = ProgressVariant.Circular, Value = 65, Diameter = 56, ShowTrack = false })),
            Example("Gauge", Row(28,
                new Progress { Variant = ProgressVariant.Gauge, Value = 30, Diameter = 96, ShowValue = true },
                new Progress { Variant = ProgressVariant.Gauge, Value = 72, Diameter = 96, ShowValue = true },
                new Progress { Variant = ProgressVariant.Gauge, Value = 96, Diameter = 96, ShowValue = true })),
            Example("Segmented", Column(16,
                new Progress { Variant = ProgressVariant.Segmented, Value = 60, MinHeight = 8, Width = 320, HorizontalAlignment = HorizontalAlignment.Left },
                new Progress { Variant = ProgressVariant.Segmented, Value = 75, SegmentCount = 8, MinHeight = 8, Width = 320, HorizontalAlignment = HorizontalAlignment.Left, Label = "Step 6 of 8", ShowValue = true })),
            Example("Busy", Row(28,
                new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true, Diameter = 28 },
                new Progress { IsIndeterminate = true, Width = 200 }))));

        Figure("progress-in-controls", theme, 720, () => Column(24,
            Example("In a button", Row(16,
                new AvaloniaControls.Kit.Controls.Button { Content = "Saving", IsLoading = true },
                new AvaloniaControls.Kit.Controls.Button { Content = "Uploading", IsLoading = true, LoadingProgress = 40 },
                new AvaloniaControls.Kit.Controls.Button { Content = "Sending", IsLoading = true, LoadingProgress = 85, Variant = ButtonVariant.Outlined })),
            Example("In a grid", GridWithProgress())));

        Figure("snackbar", theme, 720, () => Column(16,
            Example("Message", new Alert { Presentation = AlertPresentation.Snackbar, Content = "Changes saved", HorizontalAlignment = HorizontalAlignment.Left }),
            Example("With a recovery action", new Alert { Presentation = AlertPresentation.Snackbar, Content = "Message archived", ActionText = "Undo", HorizontalAlignment = HorizontalAlignment.Left })));

        Figure("tooltip", theme, 720, () => Row(
            Example("A label for an icon", new Tooltip { Content = "Copy link" }),
            Example("A sentence", new Tooltip { Content = "Only admins can change billing.", MaxWidth = 220 }),
            Example("Rich content", new Tooltip { Content = Column(2, new TextBlock { Text = "Ctrl + K", FontWeight = Avalonia.Media.FontWeight.SemiBold }, new TextBlock { Text = "Insert a link" }) })));

        Figure("list-item", theme, 560, () => Surface(Column(0,
            new ListItem { Content = "Plain row" },
            new ListItem { Content = "Notifications", SupportingText = "Mentions, replies and reminders", LeadingContent = Text("✉", 18), TrailingContent = Text("›", 18) },
            new ListItem { Content = "Storage", SupportingText = "12.4 GB of 15 GB used", LeadingContent = Text("▤", 18), TrailingContent = Text("83%", muted: true) },
            new ListItem { Content = "Selected row", SupportingText = "IsSelected is two-way", LeadingContent = Text("✓", 18), IsSelected = true },
            new ListItem { Content = "Appearance", SupportingText = "Light, dark or follow the system", Value = "System" },
            new ListItem { Content = "Language", SupportingText = "Used across the app", Value = "English (UK)" }), 500));


        Figure("dialog", theme, 820, () => Row(
            Example("Dialog", new Panel
            {
                Width = 360, Height = 300,
                Children =
                {
                    Page("Projects", "Atlas", "Borealis", "Cinder"),
                    new Dialog
                    {
                        IsOpen = true, Title = "Rename project",
                        Content = Text("The name is shown to everyone in the workspace.", muted: true),
                        Footer = Row(8, new KitButton { Content = "Cancel", Variant = ButtonVariant.Text }, new KitButton { Content = "Rename" }),
                    },
                },
            }),
            Example("AlertDialog", new Panel
            {
                Width = 360, Height = 300,
                Children =
                {
                    Page("Projects", "Atlas", "Borealis", "Cinder"),
                    new AlertDialog
                    {
                        IsOpen = true, Title = "Delete Borealis?", IsDismissible = false,
                        Content = Text("Its 212 files go with it. This cannot be undone.", muted: true),
                        Footer = Row(8, new KitButton { Content = "Keep it", Variant = ButtonVariant.Text }, new KitButton { Content = "Delete", Variant = ButtonVariant.Danger }),
                    },
                },
            })));

        Figure("sheet-anatomy", theme, 420, () => Phone(new Panel
        {
            Children =
            {
                Page("Results", "Staging · 3 deployments", "Filtered by region and status"),
                new Sheet
                {
                    Title = "Filters", IsOpen = true,
                    Content = Column(10, Text("Region", bold: true), Text("Europe · North America", muted: true), Text("Status", bold: true), Text("Running, failed", muted: true)),
                },
            },
        }, 360, 520));
    }
}
