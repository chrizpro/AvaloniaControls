using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.ViewModels.Docs;

public enum MobileKitExample
{
    All, NavigationStack, NavigationDrawer, Tabs, Carousel, ActionSheet, SectionedList,
    Chip, SegmentedControl, NumericStepper, SlideToConfirm, OtpField, DateTimeField, TimeField, ToastHost,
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
    public bool ShowCarousel => ShowAll || Example == MobileKitExample.Carousel;
    public bool ShowActionSheet => ShowAll || Example == MobileKitExample.ActionSheet;
    public bool ShowSectionedList => ShowAll || Example == MobileKitExample.SectionedList;
    public bool ShowChip => ShowAll || Example == MobileKitExample.Chip;
    public bool ShowSegmentedControl => ShowAll || Example == MobileKitExample.SegmentedControl;
    public TimeSpan SlideHold => TimeSpan.FromMilliseconds(SlideHoldMilliseconds);
    public void RecordPayment() => SlideStatus = $"Paid at {DateTime.Now:t}.";
    public bool ShowSlideToConfirm => ShowAll || Example == MobileKitExample.SlideToConfirm;
    public bool ShowNumericStepper => ShowAll || Example == MobileKitExample.NumericStepper;
    public bool ShowOtpField => ShowAll || Example == MobileKitExample.OtpField;
    public bool ShowDateField => ShowAll || Example == MobileKitExample.DateTimeField;
    public bool ShowTimeField => ShowAll || Example == MobileKitExample.TimeField;
    public bool ShowToastHost => ShowAll || Example == MobileKitExample.ToastHost;

    public string Heading => Example switch
    {
        MobileKitExample.NavigationStack => "Navigation stack", MobileKitExample.NavigationDrawer => "Navigation drawer",
        MobileKitExample.Tabs => "Tabs", MobileKitExample.Carousel => "Carousel",
        MobileKitExample.ActionSheet => "Action sheet", MobileKitExample.SectionedList => "Sectioned list",
        MobileKitExample.Chip => "Chip", MobileKitExample.SegmentedControl => "Segmented control",
        MobileKitExample.NumericStepper => "Numeric field with step buttons", MobileKitExample.SlideToConfirm => "Slide to confirm", MobileKitExample.OtpField => "OTP field",
        MobileKitExample.DateTimeField => "Date and time field", MobileKitExample.TimeField => "Time field", MobileKitExample.ToastHost => "Toast host",
        _ => "App structure and inputs",
    };

    public string[] Ranges { get; } = ["Day", "Week", "Month"];

    [ObservableProperty] private bool _isDrawerOpen;
    [ObservableProperty] private bool _isActionSheetOpen;
    [ObservableProperty] private string _lastAction = "Nothing chosen yet.";
    [ObservableProperty] private string _range = "Week";
    [ObservableProperty] private string _slideStatus = "Not paid yet.";
    [ObservableProperty] private int _slideHoldMilliseconds = 600;
    [ObservableProperty] private bool _carouselArrows = true;
    [ObservableProperty] private bool _carouselAutoPlay;
    [ObservableProperty] private double _guests = 2;
    [ObservableProperty] private double _quantity = 2.5;
    [ObservableProperty] private string _code = "4821";
    [ObservableProperty] private bool _isCodeMasked;
    [ObservableProperty] private DateTimeOffset? _due = new DateTimeOffset(2026, 3, 16, 9, 30, 0, TimeSpan.Zero);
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
    [ObservableProperty] private bool _datesReadOnly;
    [ObservableProperty] private bool _datesUseCalendar = true;
    [ObservableProperty] private bool _datesIncludeTime = true;
    public DateTimeOffset EarliestDate => new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    public DateTimeOffset LatestDate => new(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);
    public Func<DateTimeOffset, bool> WeekendUnavailable { get; } = date => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
