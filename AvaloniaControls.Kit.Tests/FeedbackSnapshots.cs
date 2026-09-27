using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Published visual coverage for rating, avatar and alert themes.</summary>
public class FeedbackSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Components(string theme)
    {
        SnapshotHarness.CaptureFigure($"feedback-components-{theme.ToLowerInvariant()}", theme, 620, 360,
            new StackPanel
            {
                Margin = new Thickness(24), Spacing = 18,
                Children =
                {
                    Group("Rating", new Rating { Value = 4 }, new Rating { Value = 3, Size = ControlSize.Large }, new Rating { Value = 2, IsReadOnly = true }),
                    Group("Avatar", new Avatar { Initials = "CW", Status = AvatarStatus.Success }, new Avatar { Initials = "AM", Shape = AvatarShape.Square, Status = AvatarStatus.Warning }, new Avatar { Initials = "JD", Size = ControlSize.Large, Status = AvatarStatus.Danger }),
                    new Alert { Severity = AlertSeverity.Info, Title = "Update available", Content = "A newer version is ready to install.", IsClosable = true },
                    new Alert { Severity = AlertSeverity.Warning, Title = "Storage nearly full", Content = "Free space before uploading more files." },
                },
            });
    }

    private static StackPanel Group(string caption, params Control[] controls)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, VerticalAlignment = VerticalAlignment.Center };
        foreach (var control in controls) row.Children.Add(control);
        return new StackPanel { Spacing = 8, Children = { new TextBlock { Text = caption, FontSize = 11, FontWeight = FontWeight.SemiBold, Opacity = 0.55 }, row } };
    }
}

