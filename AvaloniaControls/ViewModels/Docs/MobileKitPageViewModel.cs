using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.ViewModels.Docs;

public enum MobileKitExample
{
    All, NavigationStack, NavigationDrawer, Tabs, Pager, ActionSheet, SectionedList,
    Chip, SegmentedControl, Stepper, PinField, DateField, ToastHost,
}

public partial class MobileKitPageViewModel : ViewModelBase
{
    public MobileKitPageViewModel(MobileKitExample example = MobileKitExample.All)
    {
        Example = example;

        // A focused example opens on the state its figure is about.
        _isDrawerOpen = example == MobileKitExample.NavigationDrawer;
    }

    public MobileKitExample Example { get; }
    public bool ShowAll => Example == MobileKitExample.All;
    public bool ShowNavigationStack => ShowAll || Example == MobileKitExample.NavigationStack;
    public bool ShowNavigationDrawer => ShowAll || Example == MobileKitExample.NavigationDrawer;
    public bool ShowTabs => ShowAll || Example == MobileKitExample.Tabs;
    public bool ShowPager => ShowAll || Example == MobileKitExample.Pager;
    public bool ShowActionSheet => ShowAll || Example == MobileKitExample.ActionSheet;
    public bool ShowSectionedList => ShowAll || Example == MobileKitExample.SectionedList;
    public bool ShowChip => ShowAll || Example == MobileKitExample.Chip;
    public bool ShowSegmentedControl => ShowAll || Example == MobileKitExample.SegmentedControl;
    public bool ShowStepper => ShowAll || Example == MobileKitExample.Stepper;
    public bool ShowPinField => ShowAll || Example == MobileKitExample.PinField;
    public bool ShowDateField => ShowAll || Example == MobileKitExample.DateField;
    public bool ShowToastHost => ShowAll || Example == MobileKitExample.ToastHost;

    public string Heading => Example switch
    {
        MobileKitExample.NavigationStack => "Navigation stack", MobileKitExample.NavigationDrawer => "Navigation drawer",
        MobileKitExample.Tabs => "Tabs", MobileKitExample.Pager => "Pager",
        MobileKitExample.ActionSheet => "Action sheet", MobileKitExample.SectionedList => "Sectioned list",
        MobileKitExample.Chip => "Chip", MobileKitExample.SegmentedControl => "Segmented control",
        MobileKitExample.Stepper => "Stepper", MobileKitExample.PinField => "PIN field",
        MobileKitExample.DateField => "Date and time fields", MobileKitExample.ToastHost => "Toast host",
        _ => "App structure and inputs",
    };

    public string[] Ranges { get; } = ["Day", "Week", "Month"];

    [ObservableProperty] private bool _isDrawerOpen;
    [ObservableProperty] private bool _isActionSheetOpen;
    [ObservableProperty] private string _lastAction = "Nothing chosen yet.";
    [ObservableProperty] private string _range = "Week";
    [ObservableProperty] private double _guests = 2;
    [ObservableProperty] private string _code = "4821";
    [ObservableProperty] private bool _isCodeMasked;
    [ObservableProperty] private DateTimeOffset? _due = new DateTimeOffset(2026, 3, 14, 0, 0, 0, TimeSpan.Zero);
    [ObservableProperty] private TimeSpan? _reminder = new TimeSpan(9, 30, 0);
    [ObservableProperty] private bool _filterUnread = true;
    [ObservableProperty] private bool _filterStarred;
    [ObservableProperty] private bool _isLoadingMore;
    [ObservableProperty] private ChipVariant _chipVariant;
    [ObservableProperty] private ControlSize _chipSize = ControlSize.Medium;
    [ObservableProperty] private bool _chipClickable = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(ChipRemoveIcon))] private bool _chipCustomRemoveIcon;
    public ChipVariant[] ChipVariants { get; } = Enum.GetValues<ChipVariant>();
    public ControlSize[] ChipSizes { get; } = Enum.GetValues<ControlSize>();
    public string ChipRemoveIcon => ChipCustomRemoveIcon ? "−" : "×";
}
