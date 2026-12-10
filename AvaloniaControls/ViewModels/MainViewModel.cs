using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Styling;
using AvaloniaControls.ViewModels.Docs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels;

/// <summary>One thing the playground application can open on.</summary>
public sealed class PlaygroundEntry(string route, string title, Func<ViewModelBase> factory, bool isFocused = false)
{
    private ViewModelBase? _page;

    /// <summary>The value the host page passes as <c>?control=</c>.</summary>
    public string Route { get; } = route;

    public string Title { get; } = title;

    /// <summary>
    /// True for a single example embedded in a documentation section rather than a whole control's
    /// playground. A focused route drops the shell chrome: the page around it already says which
    /// control this is, and a picker inside a 600px block is furniture, not navigation.
    /// </summary>
    public bool IsFocused { get; } = isFocused;

    /// <summary>Built on first use: each page holds live controls, and only one is ever shown.</summary>
    public ViewModelBase Page => _page ??= factory();

    public override string ToString() => Title;
}

/// <summary>
/// Host for the playground application.
/// </summary>
/// <remarks>
/// This app is served standalone and also embedded, several times over, in the documentation site.
/// The prose, figures and API tables live in the static site; everything here is the part that has
/// to be a running Avalonia app, so the shell is deliberately thin.
/// </remarks>
public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private PlaygroundEntry? _current;

    [ObservableProperty]
    private bool _isDarkTheme;

    public MainViewModel()
    {
        Routes =
        [
            new PlaygroundEntry("button", "Button", () => new ButtonPageViewModel()),
            new PlaygroundEntry("checkbox", "Checkbox", () => new CheckBoxPageViewModel()),
            new PlaygroundEntry("radio-button", "Radio button", () => new RadioButtonPageViewModel()),
            new PlaygroundEntry("rating", "Rating", () => new RatingPageViewModel()),
            new PlaygroundEntry("compare", "Compare", () => new ComparePageViewModel()),
            new PlaygroundEntry("meter-group", "Meter group", () => new MeterGroupPageViewModel()),
            new PlaygroundEntry("splitter", "Splitter", () => new SplitterPageViewModel()),
            new PlaygroundEntry("calendar", "Calendar", () => new CalendarPageViewModel()),
            new PlaygroundEntry("avatar", "Avatar", () => new AvatarPageViewModel()),
            new PlaygroundEntry("alert", "Alert", () => new AlertPageViewModel()),
            new PlaygroundEntry("forms", "Form controls", () => new FormsPageViewModel()),
            new PlaygroundEntry("feedback", "Lists and feedback", () => new FeedbackPageViewModel()),
            new PlaygroundEntry("mobile", "Mobile components", () => new MobilePageViewModel()),
            new PlaygroundEntry("mobile-kit", "App structure and inputs", () => new MobileKitPageViewModel()),
            new PlaygroundEntry("graphs", "Graphs", () => new GraphsPageViewModel()),
            new PlaygroundEntry("data-grid", "Data grid", () => new DataGridPageViewModel()),
            new PlaygroundEntry("pickers", "Dial, knob and color", () => new PickersPageViewModel()),
            new PlaygroundEntry("more", "Menus, paths and collections", () => new MorePageViewModel()),
            new PlaygroundEntry("validation", "Validation", () => new ValidationPageViewModel()),
            new PlaygroundEntry("validation-form", "A validated form", () => new ValidationPageViewModel(ValidationExample.Form), isFocused: true),
            new PlaygroundEntry("validation-modes", "Interaction modes", () => new ValidationPageViewModel(ValidationExample.Modes), isFocused: true),
            new PlaygroundEntry("card", "Card", () => new CardPageViewModel()),
            new PlaygroundEntry("dropdown", "Dropdown", () => new DropdownPageViewModel()),
            new PlaygroundEntry("slider", "Slider", () => new SliderPageViewModel()),
            new PlaygroundEntry("grid-filters", "Typed grid filters", () => new DataWorkflowExamplesPageViewModel(DataWorkflowExamplesExample.Filters), isFocused: true),
            new PlaygroundEntry("hierarchy-examples", "Hierarchy selection and grid", () => new DataWorkflowExamplesPageViewModel(DataWorkflowExamplesExample.Hierarchy), isFocused: true),
            new PlaygroundEntry("data-view-examples", "Cards, lists and loading", () => new DataWorkflowExamplesPageViewModel(DataWorkflowExamplesExample.DataView), isFocused: true),
            new PlaygroundEntry("command-palette-examples", "Command palette", () => new DataWorkflowExamplesPageViewModel(DataWorkflowExamplesExample.Commands), isFocused: true),
            new PlaygroundEntry("record-editing", "Record and row editing", () => new DataWorkflowExamplesPageViewModel(DataWorkflowExamplesExample.Editing), isFocused: true),
            new PlaygroundEntry("input-depth", "Input depth", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Inputs), isFocused: true),
            new PlaygroundEntry("range-examples", "Ranges and date-time", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Ranges), isFocused: true),
            new PlaygroundEntry("autocomplete-examples", "Autocomplete and tags", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Selection), isFocused: true),
            new PlaygroundEntry("remote-grid", "Remote grid and editing", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Grid), isFocused: true),
            new PlaygroundEntry("tree-examples", "Tree checks and loading", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Tree), isFocused: true),
            new PlaygroundEntry("chart-interaction", "Chart interaction", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Charts), isFocused: true),
            new PlaygroundEntry("composition-examples", "Composition helpers", () => new AdvancedExamplesPageViewModel(AdvancedExamplesExample.Composition), isFocused: true),
            new PlaygroundEntry("sheet", "Sheet", () => new SheetPageViewModel()),
            new PlaygroundEntry("editor", "Rich text editor", () => new RichTextEditorPageViewModel()),

            // Focused examples, one per documentation section.
            new PlaygroundEntry("avatar-options", "Avatar options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Avatar), isFocused: true),
            new PlaygroundEntry("badge-options", "Badge options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Badge), isFocused: true),
            new PlaygroundEntry("alert-options", "Alert options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Alert), isFocused: true),
            new PlaygroundEntry("divider-options", "Divider options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Divider), isFocused: true),
            new PlaygroundEntry("progress-options", "Progress options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Progress), isFocused: true),
            new PlaygroundEntry("skeleton-options", "Skeleton options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Skeleton), isFocused: true),
            new PlaygroundEntry("rating-options", "Rating options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Rating), isFocused: true),
            new PlaygroundEntry("tooltip-options", "Tooltip options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Tooltip), isFocused: true),
            new PlaygroundEntry("list-item-options", "ListItem options", () => new ComponentOptionsViewModel(ComponentOptionsKind.ListItem), isFocused: true),
            new PlaygroundEntry("empty-state-options", "EmptyState options", () => new ComponentOptionsViewModel(ComponentOptionsKind.EmptyState), isFocused: true),
            new PlaygroundEntry("timeline-options", "Timeline options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Timeline), isFocused: true),
            new PlaygroundEntry("breadcrumb-options", "Breadcrumb options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Breadcrumb), isFocused: true),
            new PlaygroundEntry("steps-options", "Steps options", () => new ComponentOptionsViewModel(ComponentOptionsKind.Steps), isFocused: true),
            new PlaygroundEntry("button-emphasis", "Button emphasis",
                () => new ButtonPageViewModel(ButtonExample.Emphasis), isFocused: true),
            new PlaygroundEntry("button-feedback", "Button elevation and feedback",
                () => new ButtonPageViewModel(ButtonExample.Feedback), isFocused: true),
            new PlaygroundEntry("dialog", "Dialog", () => new DialogPageViewModel(), isFocused: true),
            new PlaygroundEntry("progress", "Progress", () => new FeedbackPageViewModel(FeedbackControl.Progress), isFocused: true),
            new PlaygroundEntry("alert-snackbar", "Alert as a snackbar", () => new FeedbackPageViewModel(FeedbackControl.Snackbar), isFocused: true),
            new PlaygroundEntry("button-sizing", "Button size and shape",
                () => new ButtonPageViewModel(ButtonExample.Sizing), isFocused: true),
            new PlaygroundEntry("button-icons", "Button icons",
                () => new ButtonPageViewModel(ButtonExample.Icons), isFocused: true),
            new PlaygroundEntry("button-states", "Button states",
                () => new ButtonPageViewModel(ButtonExample.States), isFocused: true),

            new PlaygroundEntry("checkbox-states", "Checkbox states",
                () => new CheckBoxPageViewModel(CheckBoxExample.States), isFocused: true),
            new PlaygroundEntry("checkbox-sizing", "Checkbox size",
                () => new CheckBoxPageViewModel(CheckBoxExample.Sizing), isFocused: true),

            new PlaygroundEntry("radio-button-states", "Radio button states",
                () => new RadioButtonPageViewModel(RadioButtonExample.States), isFocused: true),
            new PlaygroundEntry("radio-button-sizing", "Radio button size",
                () => new RadioButtonPageViewModel(RadioButtonExample.Sizing), isFocused: true),

            new PlaygroundEntry("card-surfaces", "Card surfaces",
                () => new CardPageViewModel(CardExample.Surfaces), isFocused: true),
            new PlaygroundEntry("card-structure", "Card structure",
                () => new CardPageViewModel(CardExample.Structure), isFocused: true),
            new PlaygroundEntry("card-media", "Card media",
                () => new CardPageViewModel(CardExample.Media), isFocused: true),
            new PlaygroundEntry("card-interaction", "Card interaction",
                () => new CardPageViewModel(CardExample.Interaction), isFocused: true),
            new PlaygroundEntry("card-expanding", "Card expanding",
                () => new CardPageViewModel(CardExample.Expanding), isFocused: true),
            new PlaygroundEntry("card-states", "Card states",
                () => new CardPageViewModel(CardExample.States), isFocused: true),

            new PlaygroundEntry("dropdown-field", "Dropdown field",
                () => new DropdownPageViewModel(DropdownExample.Field), isFocused: true),
            new PlaygroundEntry("dropdown-validation", "Dropdown validation",
                () => new DropdownPageViewModel(DropdownExample.Validation), isFocused: true),
            new PlaygroundEntry("dropdown-states", "Dropdown states",
                () => new DropdownPageViewModel(DropdownExample.States), isFocused: true),
            new PlaygroundEntry("dropdown-presentation", "Dropdown presentation",
                () => new DropdownPageViewModel(DropdownExample.Presentation), isFocused: true),

            new PlaygroundEntry("slider-anatomy", "Slider anatomy",
                () => new SliderPageViewModel(SliderExample.Anatomy), isFocused: true),
            new PlaygroundEntry("slider-sizing", "Slider sizing",
                () => new SliderPageViewModel(SliderExample.Sizing), isFocused: true),
            new PlaygroundEntry("slider-ticks", "Slider ticks",
                () => new SliderPageViewModel(SliderExample.Ticks), isFocused: true),
            new PlaygroundEntry("slider-orientation", "Slider orientation",
                () => new SliderPageViewModel(SliderExample.Orientation), isFocused: true),
            new PlaygroundEntry("slider-states", "Slider states",
                () => new SliderPageViewModel(SliderExample.States), isFocused: true),
            new PlaygroundEntry("slider-range", "Slider range",
                () => new SliderPageViewModel(SliderExample.Range), isFocused: true),

            new PlaygroundEntry("sheet-basics", "Sheet basics",
                () => new SheetPageViewModel(SheetExample.Basics), isFocused: true),
            new PlaygroundEntry("sheet-detents", "Sheet detents",
                () => new SheetPageViewModel(SheetExample.Detents), isFocused: true),

            new PlaygroundEntry("editor-editing", "Editor editing",
                () => new RichTextEditorPageViewModel(RichTextExample.Editing), isFocused: true),
            new PlaygroundEntry("editor-modes", "Editor modes",
                () => new RichTextEditorPageViewModel(RichTextExample.Modes), isFocused: true),
            new PlaygroundEntry("editor-tools", "Editor tools",
                () => new RichTextEditorPageViewModel(RichTextExample.Tools), isFocused: true),

            new PlaygroundEntry("text-field", "Text field", () => new FormsPageViewModel(FormExample.TextField), isFocused: true),
            new PlaygroundEntry("text-area", "Text area", () => new FormsPageViewModel(FormExample.TextArea), isFocused: true),
            new PlaygroundEntry("password-field", "Password field", () => new FormsPageViewModel(FormExample.Password), isFocused: true),
            new PlaygroundEntry("search-bar", "Search bar", () => new FormsPageViewModel(FormExample.SearchBar), isFocused: true),
            new PlaygroundEntry("numeric-field", "Numeric field", () => new FormsPageViewModel(FormExample.NumericField), isFocused: true),
            new PlaygroundEntry("switch", "Switch", () => new FormsPageViewModel(FormExample.Switch), isFocused: true),
            new PlaygroundEntry("list-feedback", "Lists and feedback workbench",
                () => new FeedbackPageViewModel(), isFocused: true),
            new PlaygroundEntry("top-app-bar", "Top app bar", () => new MobilePageViewModel(MobileExample.TopAppBar), isFocused: true),
            new PlaygroundEntry("bottom-navigation", "Bottom navigation", () => new MobilePageViewModel(MobileExample.BottomNavigation), isFocused: true),
            new PlaygroundEntry("floating-action-button", "Floating action button", () => new MobilePageViewModel(MobileExample.FloatingActionButton), isFocused: true),
            new PlaygroundEntry("swipe-action-row", "Swipe action row", () => new MobilePageViewModel(MobileExample.SwipeActionRow), isFocused: true),
            new PlaygroundEntry("pull-to-refresh", "Pull to refresh", () => new MobilePageViewModel(MobileExample.PullToRefresh), isFocused: true),
            new PlaygroundEntry("bar-chart", "Bar chart", () => new GraphsPageViewModel(GraphExample.Bar), isFocused: true),
            new PlaygroundEntry("box-plot", "Box plot", () => new GraphsPageViewModel(GraphExample.Box), isFocused: true),
            new PlaygroundEntry("bubble-map", "Bubble map", () => new GraphsPageViewModel(GraphExample.Bubble), isFocused: true),
            new PlaygroundEntry("heat-map", "Heat map", () => new GraphsPageViewModel(GraphExample.Heat), isFocused: true),
            new PlaygroundEntry("histogram", "Histogram", () => new GraphsPageViewModel(GraphExample.Histogram), isFocused: true),
            new PlaygroundEntry("line-chart", "Line chart", () => new GraphsPageViewModel(GraphExample.Line), isFocused: true),
            new PlaygroundEntry("pie-chart", "Pie chart", () => new GraphsPageViewModel(GraphExample.Pie), isFocused: true),
            new PlaygroundEntry("area-chart", "Area chart", () => new GraphsPageViewModel(GraphExample.Area), isFocused: true),
            new PlaygroundEntry("scatter-plot", "Scatter plot", () => new GraphsPageViewModel(GraphExample.Scatter), isFocused: true),
            new PlaygroundEntry("radar-chart", "Radar chart", () => new GraphsPageViewModel(GraphExample.Radar), isFocused: true),
            new PlaygroundEntry("sparkline", "Sparkline", () => new GraphsPageViewModel(GraphExample.Sparkline), isFocused: true),
            new PlaygroundEntry("navigation-stack", "Navigation stack", () => new MobileKitPageViewModel(MobileKitExample.NavigationStack), isFocused: true),
            new PlaygroundEntry("navigation-drawer", "Navigation drawer", () => new MobileKitPageViewModel(MobileKitExample.NavigationDrawer), isFocused: true),
            new PlaygroundEntry("tabs", "Tabs", () => new MobileKitPageViewModel(MobileKitExample.Tabs), isFocused: true),
            new PlaygroundEntry("carousel", "Carousel", () => new MobileKitPageViewModel(MobileKitExample.Carousel), isFocused: true),
            new PlaygroundEntry("action-sheet", "Action sheet", () => new MobileKitPageViewModel(MobileKitExample.ActionSheet), isFocused: true),
            new PlaygroundEntry("sectioned-list", "Sectioned list", () => new MobileKitPageViewModel(MobileKitExample.SectionedList), isFocused: true),
            new PlaygroundEntry("toast-host", "Toast host", () => new MobileKitPageViewModel(MobileKitExample.ToastHost), isFocused: true),
            new PlaygroundEntry("chip", "Chip", () => new MobileKitPageViewModel(MobileKitExample.Chip), isFocused: true),
            new PlaygroundEntry("segmented-control", "Segmented control", () => new MobileKitPageViewModel(MobileKitExample.SegmentedControl), isFocused: true),
            new PlaygroundEntry("slide-to-confirm", "Slide to confirm", () => new MobileKitPageViewModel(MobileKitExample.SlideToConfirm), isFocused: true),
            new PlaygroundEntry("numeric-field-stepper", "Numeric field with step buttons", () => new MobileKitPageViewModel(MobileKitExample.NumericStepper), isFocused: true),
            new PlaygroundEntry("otp-field", "OTP field", () => new MobileKitPageViewModel(MobileKitExample.OtpField), isFocused: true),
            new PlaygroundEntry("date-time-field", "Date and time field", () => new MobileKitPageViewModel(MobileKitExample.DateTimeField), isFocused: true),
            new PlaygroundEntry("time-field", "Time field", () => new MobileKitPageViewModel(MobileKitExample.TimeField), isFocused: true),
            new PlaygroundEntry("split-button", "Split button", () => new MorePageViewModel(MoreExample.SplitButton), isFocused: true),
            new PlaygroundEntry("context-menu", "Context menu", () => new MorePageViewModel(MoreExample.ContextMenu), isFocused: true),
            new PlaygroundEntry("speed-dial", "Speed dial", () => new MorePageViewModel(MoreExample.SpeedDial), isFocused: true),
            new PlaygroundEntry("breadcrumb", "Breadcrumb", () => new MorePageViewModel(MoreExample.Breadcrumb), isFocused: true),
            new PlaygroundEntry("steps", "Steps", () => new MorePageViewModel(MoreExample.Steps), isFocused: true),
            new PlaygroundEntry("timeline", "Timeline", () => new MorePageViewModel(MoreExample.Timeline), isFocused: true),
            new PlaygroundEntry("timeline-stepper", "Timeline as a stepper", () => new MorePageViewModel(MoreExample.TimelineStepper), isFocused: true),
            new PlaygroundEntry("tree", "Tree", () => new MorePageViewModel(MoreExample.Tree), isFocused: true),
            new PlaygroundEntry("pick-list", "Pick list", () => new MorePageViewModel(MoreExample.PickList), isFocused: true),
            new PlaygroundEntry("file-upload", "File upload", () => new MorePageViewModel(MoreExample.FileUpload), isFocused: true),
            new PlaygroundEntry("skeleton", "Skeleton", () => new MorePageViewModel(MoreExample.Skeleton), isFocused: true),
            new PlaygroundEntry("accordion", "Accordion", () => new MorePageViewModel(MoreExample.Accordion), isFocused: true),
            new PlaygroundEntry("accordion-item", "Accordion item", () => new MorePageViewModel(MoreExample.AccordionItem), isFocused: true),
            new PlaygroundEntry("list", "List", () => new MorePageViewModel(MoreExample.List), isFocused: true),
            new PlaygroundEntry("empty-state", "Empty state", () => new MorePageViewModel(MoreExample.EmptyState), isFocused: true),
            new PlaygroundEntry("page-indicator", "Page indicator", () => new MorePageViewModel(MoreExample.PageIndicator), isFocused: true),
            new PlaygroundEntry("dial", "Dial", () => new PickersPageViewModel(PickerExample.Dial), isFocused: true),
            new PlaygroundEntry("knob", "Knob", () => new PickersPageViewModel(PickerExample.Knob), isFocused: true),
            new PlaygroundEntry("color-picker", "Color picker", () => new PickersPageViewModel(PickerExample.ColorPicker), isFocused: true),
            new PlaygroundEntry("color-field", "Color field", () => new PickersPageViewModel(PickerExample.ColorField), isFocused: true),
            new PlaygroundEntry("data-grid-basics", "Data grid sorting and search", () => new DataGridPageViewModel(DataGridExample.Basics), isFocused: true),
            new PlaygroundEntry("data-grid-depth", "Data grid pinning and visibility", () => new DataGridDepthPageViewModel(DataGridDepthExample.Pinning), isFocused: true),
            new PlaygroundEntry("data-grid-pinning", "Data grid pinning and visibility", () => new DataGridDepthPageViewModel(DataGridDepthExample.Pinning), isFocused: true),
            new PlaygroundEntry("data-grid-headers", "Data grid header groups", () => new DataGridDepthPageViewModel(DataGridDepthExample.Headers), isFocused: true),
            new PlaygroundEntry("data-grid-details", "Data grid row details", () => new DataGridDepthPageViewModel(DataGridDepthExample.Details), isFocused: true),
            new PlaygroundEntry("data-grid-editing", "Data grid cell editing", () => new DataGridDepthPageViewModel(DataGridDepthExample.Editing), isFocused: true),
            new PlaygroundEntry("data-grid-controls", "Data grid selection controls", () => new DataGridDepthPageViewModel(DataGridDepthExample.Selection), isFocused: true),
            new PlaygroundEntry("data-grid-grouping", "Data grid row grouping and summaries", () => new DataGridDepthPageViewModel(DataGridDepthExample.Grouping), isFocused: true),
            new PlaygroundEntry("data-grid-columns", "Data grid columns", () => new DataGridPageViewModel(DataGridExample.Columns), isFocused: true),
            new PlaygroundEntry("data-grid-selection", "Data grid selection", () => new DataGridPageViewModel(DataGridExample.Selection), isFocused: true),
            new PlaygroundEntry("data-grid-paging", "Data grid paging", () => new DataGridPageViewModel(DataGridExample.Paging), isFocused: true),
        ];

        Current = Routes[0];
        _pickerSelection = Routes[0];
    }

    /// <summary>Every route the application answers to.</summary>
    public IReadOnlyList<PlaygroundEntry> Routes { get; }

    /// <summary>The subset offered by the control picker in the shell.</summary>
    public IReadOnlyList<PlaygroundEntry> Entries => Routes.Where(entry => !entry.IsFocused).ToList();

    public ViewModelBase? CurrentPage => Current?.Page;

    /// <summary>
    /// The code documented beside this example, for the pages whose markup does not follow their controls.
    /// A page built on <c>Playground</c> shows code that changes as its options do, so it has none here.
    /// </summary>
    public string? StaticCode => Current is { } entry && !HostsLiveCode(entry.Page) ? AvaloniaControls.Docs.ExampleCode.For(entry.Route) : null;

    /// <summary>The label for <see cref="StaticCode"/>: XAML when it is markup, C# when it is code.</summary>
    public string StaticCodeTitle => StaticCode?.TrimStart().StartsWith('<') == true ? "XAML" : "C#";

    private static bool HostsLiveCode(ViewModelBase page) => page is not
        (MorePageViewModel or MobileKitPageViewModel or PickersPageViewModel or ValidationPageViewModel
        or DataGridDepthPageViewModel or ComponentOptionsViewModel or AdvancedExamplesPageViewModel
        or DataWorkflowExamplesPageViewModel);

    /// <summary>Whether the shell chrome should be hidden because this is an embedded example.</summary>
    public bool IsFocused => Current?.IsFocused == true;

    /// <summary>
    /// What the picker shows. Kept apart from <see cref="Current"/> because a focused example is
    /// not in the picker's list, and a ComboBox handed a selection it cannot find writes null back
    /// over it.
    /// </summary>
    public PlaygroundEntry? PickerSelection
    {
        get => _pickerSelection;
        set
        {
            if (value is null || ReferenceEquals(value, _pickerSelection))
            {
                return;
            }

            _pickerSelection = value;
            OnPropertyChanged();
            Current = value;
        }
    }

    private PlaygroundEntry? _pickerSelection;

    /// <summary>
    /// Opens the application on a route. Unknown values fall back to the first entry rather than
    /// throwing: the route comes from a URL, which anyone can mistype.
    /// </summary>
    public void Navigate(string? route)
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            return;
        }

        var matched = Routes.FirstOrDefault(
            entry => string.Equals(entry.Route, route, StringComparison.OrdinalIgnoreCase));
        Current = matched ?? Routes[0];
        AvaloniaControls.Kit.Controls.NavigationDiagnostics.Report(nameof(MainViewModel), "Route",
            matched == null ? "Fallback" : "Completed", route, Current.Route);
    }

    /// <summary>Applies the theme the host page asked for, so the frame matches the site around it.</summary>
    public void ApplyTheme(bool dark)
    {
        IsDarkTheme = dark;
        SetApplicationTheme();
    }

    partial void OnCurrentChanged(PlaygroundEntry? value)
    {
        OnPropertyChanged(nameof(CurrentPage));
        OnPropertyChanged(nameof(IsFocused));
        OnPropertyChanged(nameof(StaticCode));
        OnPropertyChanged(nameof(StaticCodeTitle));

        if (value is { IsFocused: false } && !ReferenceEquals(value, _pickerSelection))
        {
            _pickerSelection = value;
            OnPropertyChanged(nameof(PickerSelection));
        }
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        SetApplicationTheme();
    }

    private void SetApplicationTheme()
    {
        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;
        }
    }
}
