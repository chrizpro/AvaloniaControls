using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public enum MobileExample { All, TopAppBar, BottomNavigation, FloatingActionButton, SwipeActionRow, PullToRefresh }

public partial class MobilePageViewModel : ViewModelBase
{
    public MobilePageViewModel(MobileExample example = MobileExample.All) => Example = example;

    public MobileExample Example { get; }
    public bool ShowAll => Example == MobileExample.All;
    public bool ShowTopAppBar => Example == MobileExample.TopAppBar;
    public bool ShowBottomNavigation => Example == MobileExample.BottomNavigation;
    public bool ShowFloatingActionButton => Example == MobileExample.FloatingActionButton;
    public bool ShowSwipeActionRow => Example == MobileExample.SwipeActionRow;
    public bool ShowPullToRefresh => Example == MobileExample.PullToRefresh;
    public string Heading => ShowAll ? "Mobile screen primitives" : Example switch
    {
        MobileExample.TopAppBar => "Top app bar", MobileExample.BottomNavigation => "Bottom navigation",
        MobileExample.FloatingActionButton => "Floating action button", MobileExample.SwipeActionRow => "Swipe action row",
        _ => "Pull to refresh",
    };

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isAppBarElevated = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isFabExtended = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private int _selectedDestination;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private SwipeRevealSide _revealSide = SwipeRevealSide.Trailing;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isRefreshing;

    public SwipeRevealSide[] RevealSides { get; } = Enum.GetValues<SwipeRevealSide>();

    public string Xaml => Example switch
    {
        MobileExample.TopAppBar => $"""<kit:TopAppBar IsElevated="{IsAppBarElevated}">Inbox</kit:TopAppBar>""",
        MobileExample.BottomNavigation => $"""
            <kit:BottomNavigation SelectedIndex="{SelectedDestination}">
                <kit:BottomNavigationItem Icon="⌂" Label="Home" />
                <kit:BottomNavigationItem Icon="✉" Label="Inbox" Badge="3" />
            </kit:BottomNavigation>
            """,
        MobileExample.FloatingActionButton => $"""<kit:FloatingActionButton Icon="＋" Content="Compose" IsExtended="{IsFabExtended}" />""",
        MobileExample.SwipeActionRow => $"""<kit:SwipeActionRow RevealSide="{RevealSide}">Swipe this message</kit:SwipeActionRow>""",
        MobileExample.PullToRefresh => $"""<kit:PullToRefresh IsRefreshing="{IsRefreshing}">…</kit:PullToRefresh>""",
        _ => "<!-- Select a mobile component to see its focused XAML. -->",
    };
}
