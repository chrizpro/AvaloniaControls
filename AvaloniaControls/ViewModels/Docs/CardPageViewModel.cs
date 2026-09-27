using System;
using Avalonia.Media;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Stands in for the action strip so the slot can be null when it is switched off.</summary>
public sealed class CardActionsMarker
{
    public static CardActionsMarker Instance { get; } = new();
}

/// <summary>Stands in for the media slot, rendered by a data template on the page.</summary>
public sealed class CardMediaMarker
{
    public static CardMediaMarker Instance { get; } = new();
}

/// <summary>Which slice of the Card surface an embedded example puts knobs on.</summary>
public enum CardExample
{
    /// <summary>Every property. The standalone playground uses this.</summary>
    All,

    /// <summary>Variant and the elevation ramp.</summary>
    Surfaces,

    /// <summary>Header, footer and the action strip.</summary>
    Structure,

    /// <summary>The media slot and where it docks.</summary>
    Media,

    /// <summary>Clickable and selectable, with a counter showing what actually activated.</summary>
    Interaction,

    /// <summary>The expandable region.</summary>
    Expanding,

    /// <summary>Loading, busy and empty — the three that look alike and mean different things.</summary>
    States,
}

/// <summary>Drives every Card example.</summary>
public partial class CardPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private CardVariant _variant = CardVariant.Elevated;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private int _elevation = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _title = "Quarterly report";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _subtitle = "Updated 2 minutes ago";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(Icon))]
    private bool _showIcon = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(ActionsContent))]
    private bool _showActions = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(FooterContent))]
    private bool _showFooter;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private CardActionsAlignment _actionsAlignment = CardActionsAlignment.End;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(MediaContent))]
    private bool _showMedia;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private CardMediaPlacement _mediaPlacement = CardMediaPlacement.Top;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _mediaSize = 120;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isClickable;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isSelectable;

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isExpandable = true;

    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isBusy;

    /// <summary>
    /// Whether the body has anything in it. Off is how <c>EmptyContent</c> is reached, which is a
    /// state you cannot demonstrate with a property of its own.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(BodyContent))]
    private bool _hasContent = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ActivationSummary))]
    private int _clickCount;

    /// <summary>Creates a view model showing the editors for one example.</summary>
    public CardPageViewModel(CardExample example = CardExample.All)
    {
        Example = example;

        // Each example opens on the state that makes its own point rather than on a neutral card
        // the reader then has to configure before anything happens.
        switch (example)
        {
            case CardExample.Surfaces:
            case CardExample.States:
                IsExpandable = false;
                ShowActions = false;
                break;

            case CardExample.Structure:
                IsExpandable = false;
                break;

            case CardExample.Media:
                ShowMedia = true;
                IsExpandable = false;
                ShowActions = false;
                break;

            case CardExample.Interaction:
                IsClickable = true;
                IsExpandable = false;
                ShowActions = false;
                break;

            case CardExample.Expanding:
                ShowActions = false;
                break;
        }
    }

    /// <summary>Which example this instance is driving.</summary>
    public CardExample Example { get; }

    public CardVariant[] Variants { get; } = Enum.GetValues<CardVariant>();

    public CardActionsAlignment[] Alignments { get; } = Enum.GetValues<CardActionsAlignment>();

    public CardMediaPlacement[] MediaPlacements { get; } = Enum.GetValues<CardMediaPlacement>();

    public int[] Elevations { get; } = [0, 1, 2, 3, 4];

    public double[] MediaSizes { get; } = [80, 120, 160];

    public string? Icon => ShowIcon ? "◆" : null;

    /// <summary>Null when the body is switched off, which is what reveals <c>EmptyContent</c>.</summary>
    public object? BodyContent => HasContent
        ? "Revenue is up 12% on the previous quarter."
        : null;

    /// <summary>
    /// Null when the footer is off, rather than a hidden control. The card decides whether to draw
    /// its footer divider from whether the slot is set, so a hidden-but-present footer would leave
    /// a divider hanging over nothing.
    /// </summary>
    public object? FooterContent => ShowFooter ? "Source: finance warehouse" : null;

    /// <summary>Marker object; the page has a data template that renders it as the action strip.</summary>
    public object? ActionsContent => ShowActions ? CardActionsMarker.Instance : null;

    /// <summary>Marker object; the page has a data template that renders it as an image.</summary>
    public object? MediaContent => ShowMedia ? CardMediaMarker.Instance : null;

    // One flag per editor group, so the view can show a focused set of rows without a converter.
    public bool ShowSurfaceRows => Example is CardExample.All or CardExample.Surfaces;

    public bool ShowStructureRows => Example is CardExample.All or CardExample.Structure;

    public bool ShowMediaRows => Example is CardExample.All or CardExample.Media;

    public bool ShowInteractionRows => Example is CardExample.All or CardExample.Interaction;

    public bool ShowExpandRows => Example is CardExample.All or CardExample.Expanding;

    public bool ShowStateRows => Example is CardExample.All or CardExample.States;

    /// <summary>Only the interaction example needs the counter; elsewhere it is noise.</summary>
    public bool ShowActivationCounter => Example == CardExample.Interaction;

    /// <summary>
    /// Evidence for the two rules that usually surprise people: a press on a button inside the card
    /// does not activate the card, and the expander chevron does not run its command either.
    /// </summary>
    public string ActivationSummary => ClickCount switch
    {
        0 => "The card has not been activated yet.",
        1 => "The card has been activated once.",
        _ => $"The card has been activated {ClickCount} times.",
    };

    public string Xaml
    {
        get
        {
            var snippet = new XamlSnippet("kit:Card")
                .Attr("Title", Title)
                .Attr("Subtitle", Subtitle)
                .Attr("Icon", ShowIcon ? "◆" : null)
                .Attr("Variant", Variant, CardVariant.Elevated)
                .Attr("Elevation", Elevation, 1)
                .Flag("IsClickable", IsClickable)
                .Flag("IsSelectable", IsSelectable)
                .Flag("IsExpandable", IsExpandable)
                .Flag("IsLoading", IsLoading)
                .Flag("IsBusy", IsBusy);

            if (ShowMedia)
            {
                snippet.Attr("MediaPlacement", MediaPlacement, CardMediaPlacement.Top);
                snippet.Attr("MediaSize", MediaSize.ToString("0"));
            }

            if (ActionsAlignment != CardActionsAlignment.End && ShowActions)
            {
                snippet.Attr("ActionsAlignment", ActionsAlignment, CardActionsAlignment.End);
            }

            if (ShowMedia)
            {
                snippet.Slot("Media", "<Image Source=\"{Binding Thumbnail}\" Stretch=\"UniformToFill\" />");
            }

            if (HasContent)
            {
                snippet.Child("<TextBlock Text=\"Revenue is up 12% on the previous quarter.\" TextWrapping=\"Wrap\" />");
            }
            else
            {
                snippet.Slot("EmptyContent", "<TextBlock Text=\"No data for this period.\" />");
            }

            if (IsExpandable)
            {
                snippet.Slot("ExpandedContent",
                    "<TextBlock Text=\"Growth came mostly from renewals.\" TextWrapping=\"Wrap\" />");
            }

            if (ShowFooter)
            {
                snippet.Slot("Footer", "<TextBlock Text=\"Source: finance warehouse\" FontSize=\"12\" />");
            }

            if (ShowActions)
            {
                snippet.Slot("Actions",
                    "<StackPanel Orientation=\"Horizontal\" Spacing=\"8\">",
                    "    <kit:Button Content=\"Dismiss\" Variant=\"Text\" Size=\"Small\" />",
                    "    <kit:Button Content=\"Open\" Size=\"Small\" />",
                    "</StackPanel>");
            }

            return snippet.ToString();
        }
    }

    /// <summary>A stand-in image for the media slot, so no asset has to ship with the app.</summary>
    public IBrush MediaBrush { get; } = new LinearGradientBrush
    {
        StartPoint = new Avalonia.RelativePoint(0, 0, Avalonia.RelativeUnit.Relative),
        EndPoint = new Avalonia.RelativePoint(1, 1, Avalonia.RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse("#6659E0"), 0),
            new GradientStop(Color.Parse("#3FB89F"), 1),
        },
    };

    /// <summary>Bound to the card's <c>Command</c> so the counter only moves when it really fires.</summary>
    [RelayCommand]
    private void RecordActivation() => ClickCount++;
}
