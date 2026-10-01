using System;
using AvaloniaControls.Docs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.ViewModels.Docs;

public enum FeedbackControl
{
    ListItem,
    SettingsRow,
    Badge,
    LinearProgress,
    Snackbar,
    Tooltip,
}

/// <summary>
/// Drives the list-and-feedback workbench. Every preview property and the displayed XAML read from
/// the same state, so the example cannot silently drift away from the code a reader copies.
/// </summary>
public partial class FeedbackPageViewModel : ViewModelBase
{
    public FeedbackPageViewModel(FeedbackControl control = FeedbackControl.ListItem) => Control = control;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(IsListItem))]
    [NotifyPropertyChangedFor(nameof(IsSettingsRow))]
    [NotifyPropertyChangedFor(nameof(IsBadge))]
    [NotifyPropertyChangedFor(nameof(IsProgress))]
    [NotifyPropertyChangedFor(nameof(IsSnackbar))]
    [NotifyPropertyChangedFor(nameof(IsTooltip))]
    [NotifyPropertyChangedFor(nameof(ShowsRowProperties))]
    private FeedbackControl _control = FeedbackControl.ListItem;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _content = "Notifications";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _supportingText = "Manage alerts and notification preferences.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _leadingContent = "●";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _trailingContent = "›";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _settingsValue = "System";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isSelected;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isDot;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private double _progressValue = 65;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isIndeterminate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isOpen = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _actionText = "Undo";

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml)), NotifyPropertyChangedFor(nameof(AutoHideDuration))]
    private double _autoHideSeconds;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _pauseOnPointerOver = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _pauseOnFocus = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _closeOnEscape = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _snackbarFullWidth;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _dismissOnAction = true;
    public TimeSpan AutoHideDuration => TimeSpan.FromSeconds(AutoHideSeconds);
    [RelayCommand] private void ReopenSnackbar(Snackbar? snackbar) => snackbar?.Open();

    public FeedbackControl[] Controls { get; } = Enum.GetValues<FeedbackControl>();

    public bool IsListItem => Control == FeedbackControl.ListItem;
    public bool IsSettingsRow => Control == FeedbackControl.SettingsRow;
    public bool IsBadge => Control == FeedbackControl.Badge;
    public bool IsProgress => Control == FeedbackControl.LinearProgress;
    public bool IsSnackbar => Control == FeedbackControl.Snackbar;
    public bool IsTooltip => Control == FeedbackControl.Tooltip;
    public bool ShowsRowProperties => IsListItem || IsSettingsRow;

    partial void OnControlChanged(FeedbackControl value)
    {
        Content = value switch
        {
            FeedbackControl.SettingsRow => "Appearance",
            FeedbackControl.Badge => "3",
            FeedbackControl.Snackbar => "Message archived",
            FeedbackControl.Tooltip => "Helpful context",
            _ => "Notifications",
        };
    }

    public string Xaml => Control switch
    {
        FeedbackControl.ListItem => new XamlSnippet("kit:ListItem")
            .Attr("LeadingContent", LeadingContent)
            .Attr("SupportingText", SupportingText)
            .Attr("TrailingContent", TrailingContent)
            .Flag("IsSelected", IsSelected)
            .Child(Content)
            .ToString(),
        FeedbackControl.SettingsRow => new XamlSnippet("kit:SettingsRow")
            .Attr("LeadingContent", LeadingContent)
            .Attr("SupportingText", SupportingText)
            .Attr("Value", SettingsValue)
            .Flag("IsSelected", IsSelected)
            .Child(Content)
            .ToString(),
        FeedbackControl.Badge => new XamlSnippet("kit:Badge")
            .Flag("IsDot", IsDot)
            .Child(IsDot ? [] : [Content])
            .ToString(),
        FeedbackControl.LinearProgress => new XamlSnippet("kit:LinearProgress")
            .Attr("Value", ProgressValue, 0d)
            .Flag("IsIndeterminate", IsIndeterminate)
            .ToString(),
        FeedbackControl.Snackbar => new XamlSnippet("kit:Snackbar")
            .Flag("IsOpen", IsOpen)
            .Attr("ActionText", ActionText)
            .Attr("AutoHideDuration", AutoHideDuration, TimeSpan.Zero)
            .Attr("PauseOnPointerOver", PauseOnPointerOver, true)
            .Attr("PauseOnFocus", PauseOnFocus, true)
            .Attr("CloseOnEscape", CloseOnEscape, true)
            .Attr("DismissOnAction", DismissOnAction, true)
            .Flag("IsFullWidth", SnackbarFullWidth)
            .Child(Content)
            .ToString(),
        FeedbackControl.Tooltip => new XamlSnippet("kit:Tooltip")
            .Child(Content)
            .ToString(),
        _ => string.Empty,
    };
}
