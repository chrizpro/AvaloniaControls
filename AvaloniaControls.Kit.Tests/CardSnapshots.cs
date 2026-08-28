using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Visual sweep of the <see cref="Card"/> slots and states.</summary>
public class CardSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Surfaces(string theme)
    {
        SnapshotHarness.CaptureFigure($"cards-surfaces-{theme.ToLowerInvariant()}", theme, 1000, 380, Grid(
            new Card
            {
                Title = "Elevated",
                Subtitle = "Variant=Elevated, Elevation=2",
                Variant = CardVariant.Elevated,
                Elevation = 2,
                Content = new TextBlock { Text = "A raised surface with a shadow.", TextWrapping = TextWrapping.Wrap },
            },
            new Card
            {
                Title = "Outlined",
                Subtitle = "Variant=Outlined",
                Variant = CardVariant.Outlined,
                Content = new TextBlock { Text = "A flat surface with a hairline border.", TextWrapping = TextWrapping.Wrap },
            },
            new Card
            {
                Title = "Filled",
                Subtitle = "Variant=Filled",
                Variant = CardVariant.Filled,
                Content = new TextBlock { Text = "A tinted surface, no border, no shadow.", TextWrapping = TextWrapping.Wrap },
            },
            new Card
            {
                Title = "With actions",
                Subtitle = "Icon, footer and an action strip",
                Icon = new TextBlock { Text = "◆", FontSize = 20 },
                Content = new TextBlock { Text = "Everything below the body is optional.", TextWrapping = TextWrapping.Wrap },
                Footer = new TextBlock { Text = "Updated 2 minutes ago", FontSize = 12 },
                Actions = Row(
                    new KitButton { Content = "Cancel", Variant = ButtonVariant.Text, Size = ControlSize.Small },
                    new KitButton { Content = "Save", Size = ControlSize.Small }),
            },
            new Card
            {
                Title = "Selected",
                Subtitle = "IsSelectable, IsSelected",
                IsSelectable = true,
                IsSelected = true,
                Variant = CardVariant.Outlined,
                Content = new TextBlock { Text = "Selection draws a ring and tints the fill.", TextWrapping = TextWrapping.Wrap },
            },
            new Card
            {
                Title = "Empty",
                IsSelectable = false,
                Variant = CardVariant.Outlined,
                EmptyContent = new TextBlock { Text = "Nothing here yet", FontSize = 13 },
            }));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void States(string theme)
    {
        var expandable = new Card
        {
            Title = "Expandable",
            Subtitle = "IsExpandable, IsExpanded",
            IsExpandable = true,
            IsExpanded = true,
            Content = new TextBlock { Text = "Always-visible body.", TextWrapping = TextWrapping.Wrap },
            ExpandedContent = new TextBlock { Text = "Revealed by the chevron.", TextWrapping = TextWrapping.Wrap },
        };

        SnapshotHarness.CaptureFigure($"cards-states-{theme.ToLowerInvariant()}", theme, 1000, 240, Grid(
            new Card { IsLoading = true, Title = "Loading" },
            new Card
            {
                Title = "Busy",
                Subtitle = "IsBusy over live content",
                IsBusy = true,
                BusyContent = "Refreshing",
                Content = new TextBlock { Text = "Stale content stays visible underneath.", TextWrapping = TextWrapping.Wrap },
            },
            expandable));
    }

    private static Control Grid(params Control[] cards)
    {
        var panel = new WrapPanel { ItemWidth = 300, Margin = new Thickness(24) };
        foreach (var card in cards)
        {
            card.Margin = new Thickness(8);
            card.Width = 284;
            panel.Children.Add(card);
        }

        return panel;
    }

    private static Control Row(params Control[] items)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        return panel;
    }
}
