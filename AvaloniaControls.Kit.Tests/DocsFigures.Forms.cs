using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadioButton = AvaloniaControls.Kit.Controls.RadioButton;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Checkbox(string theme)
    {
        Figure("checkbox-states", theme, 720, () => Row(
            new KitCheckBox { Content = "Unchecked" },
            new KitCheckBox { Content = "Checked", IsChecked = true },
            new KitCheckBox { Content = "Mixed", IsThreeState = true, IsChecked = null },
            new KitCheckBox { Content = "Disabled", IsEnabled = false },
            new KitCheckBox { Content = "Disabled, checked", IsChecked = true, IsEnabled = false }));

        Figure("checkbox-sizing", theme, 720, () => Row(
            Example("Small", new KitCheckBox { Content = "Remember me", IsChecked = true, Size = ControlSize.Small }),
            Example("Medium", new KitCheckBox { Content = "Remember me", IsChecked = true }),
            Example("Large", new KitCheckBox { Content = "Remember me", IsChecked = true, Size = ControlSize.Large })));

        Figure("checkbox-group", theme, 720, () => Example("Notify me about", Column(10,
            new KitCheckBox { Content = "Mentions", IsChecked = true },
            new KitCheckBox { Content = "Replies to my comments", IsChecked = true },
            new KitCheckBox { Content = "New followers" },
            new KitCheckBox { Content = "Product news" })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Radio_button(string theme)
    {
        Figure("radio-button-states", theme, 720, () => Row(
            new KitRadioButton { Content = "Standard", GroupName = "s1" },
            new KitRadioButton { Content = "Selected", IsChecked = true, GroupName = "s2" },
            new KitRadioButton { Content = "Disabled", IsEnabled = false, GroupName = "s3" },
            new KitRadioButton { Content = "Disabled, selected", IsChecked = true, IsEnabled = false, GroupName = "s4" }));

        Figure("radio-button-sizing", theme, 720, () => Row(
            Example("Small", new KitRadioButton { Content = "Monthly", IsChecked = true, Size = ControlSize.Small, GroupName = "z1" }),
            Example("Medium", new KitRadioButton { Content = "Monthly", IsChecked = true, GroupName = "z2" }),
            Example("Large", new KitRadioButton { Content = "Monthly", IsChecked = true, Size = ControlSize.Large, GroupName = "z3" })));

        Figure("radio-button-group", theme, 720, () => Example("Billing period", Column(10,
            new KitRadioButton { Content = "Monthly", GroupName = "billing" },
            new KitRadioButton { Content = "Yearly — two months free", IsChecked = true, GroupName = "billing" },
            new KitRadioButton { Content = "Lifetime", GroupName = "billing" })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Text_fields(string theme)
    {
        Figure("text-field-variants", theme, 760, () => Columns(2,
            Example("Outlined", new TextField { Label = "Name", Text = "Ada Lovelace", HelperText = "Shown to your team" }),
            Example("Filled", new TextField { Label = "Name", Text = "Ada Lovelace", HelperText = "Shown to your team", Variant = FieldVariant.Filled }),
            Example("Clearable, with a watermark", new TextField { Label = "Project", Watermark = "e.g. Borealis", IsClearable = true }),
            Example("Clearable, with text", new TextField { Label = "Project", Text = "Borealis", IsClearable = true })));

        Figure("text-field-validation", theme, 760, () => Columns(2,
            Example("Error replaces the helper text", new TextField { Label = "Email", Text = "ada@", HelperText = "We never share it", ErrorText = "Enter a complete email address." }),
            Example("Disabled", new TextField { Label = "Workspace", Text = "analytical-engine", IsEnabled = false })));

        Figure("text-field-sizes", theme, 760, () => Columns(3,
            Example("Small", new TextField { Text = "Small", Size = ControlSize.Small }),
            Example("Medium", new TextField { Text = "Medium" }),
            Example("Large", new TextField { Text = "Large", Size = ControlSize.Large })));

        Figure("text-area", theme, 760, () => Columns(2,
            Example("With text", new TextArea { Label = "Release notes", Text = "Notify me when the deployment is complete.\nInclude the build number." }),
            Example("Filled, with a watermark", new TextArea { Label = "Feedback", Watermark = "What could be better?", Variant = FieldVariant.Filled }),
            Example("Error", new TextArea { Label = "Description", Text = "Too short", ErrorText = "Write at least 20 characters." }),
            Example("Disabled", new TextArea { Label = "Archived note", Text = "This note belongs to a closed project.", IsEnabled = false })));

        Figure("password-field", theme, 760, () => Columns(2,
            Example("Hidden", new TextField { IsPassword = true, Label = "Password", Text = "correct horse battery" }),
            Example("Revealed", new TextField { IsPassword = true, Label = "Password", Text = "correct horse battery", IsPasswordRevealed = true }),
            Example("Error", new TextField { IsPassword = true, Label = "Confirm password", Text = "correct horse", ErrorText = "The passwords do not match." }),
            Example("Filled", new TextField { IsPassword = true, Label = "Password", Watermark = "At least 12 characters", Variant = FieldVariant.Filled })));

        Figure("search-bar", theme, 760, () => Columns(2,
            Example("Empty", new SearchBar { Watermark = "Search projects" }),
            Example("With a query, clearable", new SearchBar { Text = "Avalonia", IsClearable = true }),
            Example("Small, in a toolbar", new SearchBar { Watermark = "Filter", Size = ControlSize.Small }),
            Example("Large, on a phone", new SearchBar { Watermark = "Search messages", Size = ControlSize.Large })));

        Figure("numeric-field", theme, 760, () => Columns(2,
            Example("Bounded quantity", new NumericField { Label = "Quantity", Value = 2, Minimum = 1, Maximum = 10, HelperText = "Between 1 and 10" }),
            Example("Formatted", new NumericField { Label = "Budget", Maximum = 100000, Value = 1250, FormatString = "N0", HelperText = "In whole euros" }),
            Example("Decimal", new NumericField { Label = "Tax rate", Value = 20.5, FormatString = "0.0", Variant = FieldVariant.Filled }),
            Example("Error", new NumericField { Label = "Seats", Maximum = 50, Value = 0, ErrorText = "At least one seat is required." })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Switch_figures(string theme)
    {
        Figure("switch-states", theme, 720, () => Row(
            Example("Off", new Switch()),
            Example("On", new Switch { IsChecked = true }),
            Example("Disabled", new Switch { IsEnabled = false }),
            Example("Disabled, on", new Switch { IsChecked = true, IsEnabled = false })));

        Figure("switch-sizes", theme, 720, () => Row(
            Example("Small", new Switch { IsChecked = true, Size = ControlSize.Small }),
            Example("Medium", new Switch { IsChecked = true }),
            Example("Large", new Switch { IsChecked = true, Size = ControlSize.Large })));

        Figure("switch-labeled", theme, 420, () => Column(16,
            new Switch { Content = "Notifications", IsChecked = true, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch },
            new Switch { Content = "Sync over mobile data", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch },
            new Switch { Content = "Dark mode", IsChecked = true, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch }));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Segmented_control_variants(string theme)
    {
        Figure("segmented-control-outlined", theme, 720, () => Row(
            Example("One of a set", new SegmentedControl
            {
                Variant = SegmentedControlVariant.Outlined, ItemsSource = new[] { "Grid", "List", "Board" }, SelectedIndex = 0,
                Width = 300,
            }),
            Example("Several at once", new SegmentedControl
            {
                Variant = SegmentedControlVariant.Outlined, SelectionMode = SelectionMode.Multiple | SelectionMode.Toggle, Width = 180,
                Items =
                {
                    new SegmentedControlItem { Content = "B", FontWeight = FontWeight.Bold, IsSelected = true },
                    new SegmentedControlItem { Content = "I", FontStyle = FontStyle.Italic, IsSelected = true },
                    new SegmentedControlItem { Content = "U" },
                },
            }),
            Example("Disabled", new SegmentedControl
            {
                Variant = SegmentedControlVariant.Outlined, ItemsSource = new[] { "On", "Off" }, SelectedIndex = 0, IsEnabled = false, Width = 140,
            })));

        Figure("segmented-control-sizes", theme, 720, () => Column(
            Example("Small", new SegmentedControl { Size = ControlSize.Small, ItemsSource = new[] { "Day", "Week", "Month" }, SelectedIndex = 0, Width = 260, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left }),
            Example("Medium", new SegmentedControl { ItemsSource = new[] { "Day", "Week", "Month" }, SelectedIndex = 0, Width = 260, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left }),
            Example("Large", new SegmentedControl { Size = ControlSize.Large, ItemsSource = new[] { "Day", "Week", "Month" }, SelectedIndex = 0, Width = 260, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Mobile_inputs(string theme)
    {
        Figure("chip", theme, 720, () => Column(
            Example("Filter chips toggle", Row(8,
                new Chip { Content = "Unread", IsChecked = true },
                new Chip { Content = "Starred", Icon = "☆", IsChecked = true },
                new Chip { Content = "Attachments" },
                new Chip { Content = "Disabled", IsEnabled = false })),
            Example("Input chips can be removed", Row(8,
                new Chip { Content = "mara@example.com", IsSelectable = false, IsRemovable = true },
                new Chip { Content = "anton@example.com", IsSelectable = false, IsRemovable = true },
                new Chip { Content = "Design", Icon = "#", IsSelectable = false, IsRemovable = true }))));

        Figure("segmented-control", theme, 720, () => Column(
            Example("Two segments", new SegmentedControl { ItemsSource = new[] { "Map", "List" }, SelectedIndex = 0, Width = 240, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left }),
            Example("A time range", new SegmentedControl { ItemsSource = new[] { "Day", "Week", "Month", "Year" }, SelectedIndex = 1, Width = 420, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left }),
            Example("Disabled", new SegmentedControl { ItemsSource = new[] { "°C", "°F" }, SelectedIndex = 0, IsEnabled = false, Width = 160, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left })));

        Figure("numeric-field-stepper", theme, 720, () => Row(
            Example("Guests, 1 to 8", new NumericField { ShowStepButtons = true, IsTextEditable = false, Minimum = 1, Maximum = 8, Value = 2, FormatString = "0", Width = 150 }),
            Example("At the minimum", new NumericField { ShowStepButtons = true, IsTextEditable = false, Minimum = 1, Maximum = 8, Value = 1, FormatString = "0", Width = 150 }),
            Example("Half steps, typed", new NumericField { ShowStepButtons = true, Maximum = 5, Step = 0.5, Value = 2.5, FormatString = "0.0", Width = 150 }),
            Example("Disabled", new NumericField { ShowStepButtons = true, IsTextEditable = false, Maximum = 10, Value = 4, FormatString = "0", IsEnabled = false, Width = 150 })));

        Figure("otp-field", theme, 720, () => Columns(2,
            Example("Part-way through a six-digit code", new OtpField { Length = 6, Text = "482" }),
            Example("Masked PIN", new OtpField { Length = 4, Text = "1234", IsMasked = true }),
            Example("Complete", new OtpField { Length = 6, Text = "482193" }),
            Example("Rejected", new OtpField { Length = 6, Text = "482190", HasError = true })));

        Figure("date-time-field", theme, 720, () => Columns(2,
            Example("Date only", new DateTimeField { Label = "Due date", HelperText = "Opens day, month and year wheels.", SelectedDate = new DateTimeOffset(2026, 3, 14, 0, 0, 0, TimeSpan.Zero) }),
            Example("Empty, with an error", new DateTimeField { Label = "Start date", ErrorText = "Choose a start date." }),
            Example("With the time", new DateTimeField { Label = "Appointment", IncludeTime = true, MinuteIncrement = 15, SelectedDate = new DateTimeOffset(2026, 3, 14, 9, 30, 0, TimeSpan.Zero) }),
            Example("With the time, 24-hour", new DateTimeField { Label = "Departure", IncludeTime = true, Is24Hour = true, SelectedDate = new DateTimeOffset(2026, 3, 14, 17, 45, 0, TimeSpan.Zero) })));

        Figure("time-field", theme, 720, () => Columns(2,
            Example("12-hour", new TimeField { Label = "Reminder", SelectedTime = new TimeSpan(9, 30, 0), MinuteIncrement = 5 }),
            Example("24-hour", new TimeField { Label = "Departure", SelectedTime = new TimeSpan(17, 45, 0), Is24Hour = true }),
            Example("Empty, with an error", new TimeField { Label = "Pickup", ErrorText = "Choose a pickup time." }),
            Example("With helper text", new TimeField { Label = "Reminder", SelectedTime = new TimeSpan(8, 0, 0), HelperText = "We remind you before it starts." })));

        Figure("dial", theme, 760, () => Column(
            Example("Sizes", Row(
                new Dial { Label = "Small", Maximum = 100, Value = 40, Size = ControlSize.Small },
                new Dial { Label = "Medium", Maximum = 100, Value = 62 },
                new Dial { Label = "Large", Maximum = 100, Value = 80, FormatString = "{0:0}%", Size = ControlSize.Large })),
            Example("Needle, ticks and a full circle", Row(
                new Dial { Label = "Heating", Minimum = 10, Maximum = 30, TickFrequency = 2, IsSnapToTickEnabled = true, Value = 21, FormatString = "{0:0}°", Size = ControlSize.Large },
                new Dial { Label = "Bearing", Maximum = 360, StartAngle = 0, SweepAngle = 360, TickFrequency = 45, Value = 135, FormatString = "{0:0}°", Size = ControlSize.Large },
                new Dial { Label = "Disabled", Maximum = 10, Value = 4, IsEnabled = false, Size = ControlSize.Large }))));

        Figure("knob", theme, 760, () => Column(
            Example("Sizes", Row(
                new Knob { Label = "Small", Maximum = 100, Value = 40, Size = ControlSize.Small },
                new Knob { Label = "Medium", Maximum = 100, Value = 62 },
                new Knob { Label = "Large", Maximum = 100, Value = 80, FormatString = "{0:0}%", Size = ControlSize.Large })),
            Example("Raised face and indicator", Row(
                new Knob { Label = "Volume", Maximum = 100, Value = 70, Size = ControlSize.Large },
                new Knob { Label = "Heating", Minimum = 10, Maximum = 30, TickFrequency = 2, Value = 21, FormatString = "{0:0}°", Size = ControlSize.Large },
                new Knob { Label = "Disabled", Maximum = 10, Value = 4, IsEnabled = false, Size = ControlSize.Large }))));

        Figure("color-picker", theme, 820, () => Row(
            Example("Default", new ColorPicker { Color = Color.FromRgb(0x1E, 0x88, 0xE5), Width = 240 }),
            Example("With opacity", new ColorPicker { Color = Color.FromArgb(0xB0, 0x8E, 0x24, 0xAA), IsAlphaEnabled = true, ShowPalette = false, Width = 240 }),
            Example("Swatches only", new ColorPicker { Color = Color.FromRgb(0x43, 0xA0, 0x47), ShowSpectrum = false, ShowHex = false, Width = 240 })));

        Figure("color-field", theme, 720, () => Columns(2,
            Example("With helper text", new ColorField { Label = "Accent", HelperText = "Used for buttons and links.", Color = Color.FromRgb(0x1E, 0x88, 0xE5) }),
            Example("With opacity", new ColorField { Label = "Overlay", Color = Color.FromArgb(0x80, 0x16, 0x16, 0x1D), IsAlphaEnabled = true }),
            Example("Error", new ColorField { Label = "Border", ErrorText = "Too close to the page color.", Color = Color.FromRgb(0xFA, 0xFA, 0xFC) }),
            Example("Disabled", new ColorField { Label = "Theme color", Color = Color.FromRgb(0x5B, 0x4B, 0xD6), IsEnabled = false })));
    }
}
