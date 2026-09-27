using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// One figure per section of the Card and Dropdown documentation pages.
/// </summary>
/// <remarks>
/// Each is both the section's reference image and the poster its interactive example sits behind,
/// so the still frame and the live one are painted by the same controls.
/// </remarks>
public class SectionSnapshots
{
    private static readonly string[] Environments = ["Development", "Staging", "Production"];

    // ---------------------------------------------------------------- Card

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Card_surfaces(string theme)
    {
        SnapshotHarness.CaptureFigure($"card-surfaces-{theme.ToLowerInvariant()}", theme, 820, 200, Row(
            Card(CardVariant.Elevated, "Elevated", "Raised, with a shadow"),
            Card(CardVariant.Outlined, "Outlined", "Flat, with a hairline"),
            Card(CardVariant.Filled, "Filled", "Tinted, no border")));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Card_structure(string theme)
    {
        var full = Card(CardVariant.Elevated, "Quarterly report", "Updated 2 minutes ago");
        full.Icon = "◆";
        full.Footer = new TextBlock { Text = "Source: finance warehouse", FontSize = 12 };
        full.Actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children =
            {
                new KitButton { Content = "Dismiss", Variant = ButtonVariant.Text, Size = ControlSize.Small },
                new KitButton { Content = "Open", Size = ControlSize.Small },
            },
        };

        var bare = Card(CardVariant.Outlined, null, null);
        bare.Content = new TextBlock { Text = "Every slot is optional, and the layout closes up around what is left.", TextWrapping = TextWrapping.Wrap };

        SnapshotHarness.CaptureFigure($"card-structure-{theme.ToLowerInvariant()}", theme, 545, 265, Row(full, bare));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Card_media(string theme)
    {
        SnapshotHarness.CaptureFigure($"card-media-{theme.ToLowerInvariant()}", theme, 620, 270, Row(
            WithMedia(CardMediaPlacement.Top, 90),
            WithMedia(CardMediaPlacement.Left, 90)));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Card_interaction(string theme)
    {
        var clickable = Card(CardVariant.Elevated, "Deployment", "Tap anywhere on the surface");
        clickable.IsClickable = true;

        var selected = Card(CardVariant.Outlined, "Staging", "Selected");
        selected.IsSelectable = true;
        selected.IsSelected = true;

        SnapshotHarness.CaptureFigure($"card-interaction-{theme.ToLowerInvariant()}", theme, 580, 205,
            Row(clickable, selected));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Card_expanding(string theme)
    {
        var collapsed = Card(CardVariant.Elevated, "Quarterly report", "Collapsed");
        collapsed.IsExpandable = true;
        collapsed.ExpandedContent = new TextBlock { Text = "Growth came mostly from renewals.", TextWrapping = TextWrapping.Wrap };

        var expanded = Card(CardVariant.Elevated, "Quarterly report", "Expanded");
        expanded.IsExpandable = true;
        expanded.IsExpanded = true;
        expanded.ExpandedContent = new TextBlock { Text = "Growth came mostly from renewals.", TextWrapping = TextWrapping.Wrap };

        SnapshotHarness.CaptureFigure($"card-expanding-{theme.ToLowerInvariant()}", theme, 580, 235,
            Row(collapsed, expanded));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Card_states(string theme)
    {
        var loading = Card(CardVariant.Elevated, "Results", "First load");
        loading.IsLoading = true;

        var busy = Card(CardVariant.Elevated, "Results", "Refreshing");
        busy.IsBusy = true;
        busy.BusyContent = "Refreshing";

        var empty = Card(CardVariant.Outlined, "Results", "Nothing matched");
        empty.Content = null;
        empty.EmptyContent = new TextBlock { Text = "No data for this period.", HorizontalAlignment = HorizontalAlignment.Center };

        SnapshotHarness.CaptureFigure($"card-states-section-{theme.ToLowerInvariant()}", theme, 820, 215,
            Row(loading, busy, empty));
    }

    // ------------------------------------------------------------ Dropdown

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Dropdown_field(string theme)
    {
        SnapshotHarness.CaptureFigure($"dropdown-field-{theme.ToLowerInvariant()}", theme, 640, 195, Row(
            Field(d =>
            {
                d.Label = "Outlined";
                d.HelperText = "The default treatment.";
            }),
            Field(d =>
            {
                d.Label = "Filled";
                d.Variant = FieldVariant.Filled;
                d.HelperText = "Tinted, no outline until focus.";
            }),
            Field(d =>
            {
                d.Label = "With an icon";
                d.Icon = "◆";
                d.SelectedIndex = 1;
                d.HelperText = "Leading adornment.";
            })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Dropdown_validation(string theme)
    {
        SnapshotHarness.CaptureFigure($"dropdown-validation-{theme.ToLowerInvariant()}", theme, 460, 175, Row(
            Field(d =>
            {
                d.Label = "Helper text";
                d.HelperText = "Applies to the next deployment.";
            }),
            Field(d =>
            {
                d.Label = "Error text";
                d.HelperText = "Applies to the next deployment.";
                d.ErrorText = "Pick an environment first.";
            })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Dropdown_states(string theme)
    {
        SnapshotHarness.CaptureFigure($"dropdown-states-{theme.ToLowerInvariant()}", theme, 640, 175, Row(
            Field(d =>
            {
                d.Label = "Clearable";
                d.SelectedIndex = 1;
                d.IsClearable = true;
                d.HelperText = "Clear button while something is picked.";
            }),
            Field(d =>
            {
                d.Label = "Loading";
                d.IsLoading = true;
                d.HelperText = "Ring in place of the chevron.";
            }),
            Field(d =>
            {
                d.Label = "Disabled";
                d.SelectedIndex = 0;
                d.IsEnabled = false;
                d.HelperText = "Yours to control, not IsLoading's.";
            })));
    }

    // ------------------------------------------------------------- helpers

    private static Card Card(CardVariant variant, string? title, string? subtitle) => new()
    {
        Width = 240,
        VerticalAlignment = VerticalAlignment.Top,
        Variant = variant,
        Title = title,
        Subtitle = subtitle,
        Content = new TextBlock
        {
            Text = "Revenue is up 12% on the previous quarter.",
            TextWrapping = TextWrapping.Wrap,
        },
    };

    private static Card WithMedia(CardMediaPlacement placement, double size)
    {
        var card = Card(CardVariant.Elevated, "Sales by region", placement.ToString());
        card.Width = 260;
        card.MediaPlacement = placement;
        card.MediaSize = size;
        card.Media = new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#6659E0"), 0),
                    new GradientStop(Color.Parse("#3FB89F"), 1),
                },
            },
        };

        return card;
    }

    private static Dropdown Field(Action<Dropdown> configure)
    {
        var dropdown = new Dropdown
        {
            Width = 190,
            ItemsSource = Environments,
            PlaceholderText = "Choose one",
        };

        configure(dropdown);
        return dropdown;
    }

    private static StackPanel Row(params Control[] items)
    {
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 16,
            Margin = new Thickness(24),
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        return panel;
    }
}
