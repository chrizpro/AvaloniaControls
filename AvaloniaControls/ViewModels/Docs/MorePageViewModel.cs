using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia;

namespace AvaloniaControls.ViewModels.Docs;

public enum MoreExample { All, Accordion, EmptyState, ExpansionPanel, List, PageIndicator, ProgressRing, Sparkline, SplitButton, ContextMenu, SpeedDial, Breadcrumb, Steps, Timeline, Tree, PickList, FileUpload, Skeleton }

public partial class MorePageViewModel : ViewModelBase
{
    public MorePageViewModel(MoreExample example = MoreExample.All) => Example = example;

    public MoreExample Example { get; }
    public bool ShowAll => Example == MoreExample.All;
    public bool ShowAccordion => ShowAll || Example == MoreExample.Accordion;
    public bool ShowEmptyState => ShowAll || Example == MoreExample.EmptyState;
    public bool ShowExpansionPanel => ShowAll || Example == MoreExample.ExpansionPanel;
    public bool ShowList => ShowAll || Example == MoreExample.List;
    public bool ShowPageIndicator => ShowAll || Example == MoreExample.PageIndicator;
    public bool ShowProgressRing => ShowAll || Example == MoreExample.ProgressRing;
    public bool ShowSparkline => ShowAll || Example == MoreExample.Sparkline;
    public bool ShowSplitButton => ShowAll || Example == MoreExample.SplitButton;
    public bool ShowContextMenu => ShowAll || Example == MoreExample.ContextMenu;
    public bool ShowSpeedDial => ShowAll || Example == MoreExample.SpeedDial;
    public bool ShowBreadcrumb => ShowAll || Example == MoreExample.Breadcrumb;
    public bool ShowSteps => ShowAll || Example == MoreExample.Steps;
    public bool ShowTimeline => ShowAll || Example == MoreExample.Timeline;
    public bool ShowTree => ShowAll || Example == MoreExample.Tree;
    public bool ShowPickList => ShowAll || Example == MoreExample.PickList;
    public bool ShowFileUpload => ShowAll || Example == MoreExample.FileUpload;
    public bool ShowSkeleton => ShowAll || Example == MoreExample.Skeleton;

    public string Heading => Example switch
    {
        MoreExample.Accordion => "Accordion", MoreExample.ExpansionPanel => "Expansion panel",
        MoreExample.EmptyState => "Empty state", MoreExample.List => "List",
        MoreExample.PageIndicator => "Page indicator", MoreExample.ProgressRing => "Progress ring",
        MoreExample.Sparkline => "Sparkline",
        MoreExample.SplitButton => "Split button", MoreExample.ContextMenu => "Context menu",
        MoreExample.SpeedDial => "Speed dial", MoreExample.Breadcrumb => "Breadcrumb",
        MoreExample.Steps => "Steps", MoreExample.Timeline => "Timeline", MoreExample.Tree => "Tree",
        MoreExample.PickList => "Pick list", MoreExample.FileUpload => "File upload",
        MoreExample.Skeleton => "Skeleton", _ => "Menus, paths and collections",
    };

    public string[] Path { get; } = ["Home", "Workspaces", "Design", "Projects", "Atlas", "Icons", "Arrows"];

    public double[] WeeklyOrders { get; } = [12, 18, 16, 25, 21, 29, 35, 31, 39, 44];
    public double[] WeeklyRevenue { get; } = [8, 12, 10, 16, 15, 19, 24, 21, 29, 34];

    public ObservableCollection<string> AvailableColumns { get; } = ["Customer", "Region", "Placed", "Discount", "Channel"];
    public ObservableCollection<string> ChosenColumns { get; } = ["Order", "Total", "Status"];

    [ObservableProperty] private string _lastAction = "Nothing chosen yet.";
    [ObservableProperty] private bool _isLoading = true;
    [ObservableProperty] private int _pageIndex = 1;
    [ObservableProperty] private bool _allowMultiple;
    [ObservableProperty] private double _accordionSpacing = 8;
    [ObservableProperty] private int _expandedIndex = 0;
    [ObservableProperty] private bool _panelIsExpanded = true;
    [ObservableProperty] private bool _panelHeaderEnabled = true;
    [ObservableProperty] private bool _panelShowDivider = true;
    [ObservableProperty] private bool _panelShowIndicator = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(PanelHeaderPadding)), NotifyPropertyChangedFor(nameof(PanelContentPadding))]
    private bool _panelCompact;
    public Thickness PanelHeaderPadding => PanelCompact ? new(12, 6) : new(16, 12);
    public Thickness PanelContentPadding => PanelCompact ? new(12, 4, 12, 8) : new(16, 4, 16, 16);
    [ObservableProperty] private bool _listDense;
    [ObservableProperty] private bool _listDisableGutters;
    [ObservableProperty] private bool _listShowDividers = true;
}
