using System;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Stands in for the action strip so the slot can be null when it is switched off.</summary>
public sealed class CardActionsMarker
{
    public static CardActionsMarker Instance { get; } = new();
}

/// <summary>Drives the Card page playground.</summary>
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

    [ObservableProperty]
    private int _clickCount;

    public CardVariant[] Variants { get; } = Enum.GetValues<CardVariant>();

    public CardActionsAlignment[] Alignments { get; } = Enum.GetValues<CardActionsAlignment>();

    public int[] Elevations { get; } = [0, 1, 2, 3, 4];

    public string? Icon => ShowIcon ? "◆" : null;

    /// <summary>
    /// Null when the footer is off, rather than a hidden control. The card decides whether to draw
    /// its footer divider from whether the slot is set, so a hidden-but-present footer would leave
    /// a divider hanging over nothing.
    /// </summary>
    public object? FooterContent => ShowFooter ? "Source: finance warehouse" : null;

    /// <summary>Marker object; the page has a data template that renders it as the action strip.</summary>
    public object? ActionsContent => ShowActions ? CardActionsMarker.Instance : null;

    /// <summary>Feedback for the clickable demo, so activation is visible without a debugger.</summary>
    public string ClickStatus => ClickCount == 0
        ? "Not activated yet"
        : $"Activated {ClickCount} time{(ClickCount == 1 ? string.Empty : "s")}";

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

            if (ActionsAlignment != CardActionsAlignment.End && ShowActions)
            {
                snippet.Attr("ActionsAlignment", ActionsAlignment, CardActionsAlignment.End);
            }

            snippet.Child("<TextBlock Text=\"Revenue is up 12% on the previous quarter.\" TextWrapping=\"Wrap\" />");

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

    partial void OnClickCountChanged(int value) => OnPropertyChanged(nameof(ClickStatus));
}
