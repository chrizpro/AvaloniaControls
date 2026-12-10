using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton2 = AvaloniaControls.Kit.Controls.Button;
using KitCalendar = AvaloniaControls.Kit.Controls.Calendar;
using KitSlider = AvaloniaControls.Kit.Controls.Slider;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadio = AvaloniaControls.Kit.Controls.RadioButton;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    /// <summary>A drawn landscape, dull or vivid, standing in for a photo so the comparison has something to compare.</summary>
    private static Control Scene(bool vivid)
    {
        var sky = vivid
            ? new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative), GradientStops = { new GradientStop(Color.Parse("#2B6FD6"), 0), new GradientStop(Color.Parse("#FFC27A"), 1) } }
            : new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative), GradientStops = { new GradientStop(Color.Parse("#8A8F98"), 0), new GradientStop(Color.Parse("#B9BDC4"), 1) } };
        var hill = vivid ? Color.Parse("#2F9E5B") : Color.Parse("#7C8178");
        var sun = vivid ? Color.Parse("#FFD84D") : Color.Parse("#C9CBD0");

        return new Panel
        {
            Background = sky,
            Children =
            {
                new Ellipse { Width = 54, Height = 54, Fill = new SolidColorBrush(sun), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 30, 50, 0) },
                new Ellipse { Width = 520, Height = 260, Fill = new SolidColorBrush(hill), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(-140, 0, 0, -150) },
                new Ellipse { Width = 460, Height = 220, Fill = new SolidColorBrush(vivid ? Color.Parse("#23814A") : Color.Parse("#696E66")), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, -160, -130) },
            },
        };
    }

    private static Control Mini(string text, string color) => new Border
    {
        Background = new SolidColorBrush(Color.Parse(color)), Padding = new Thickness(12, 8), CornerRadius = new CornerRadius(8),
        Child = new TextBlock { Text = text, Foreground = Brushes.White, FontWeight = FontWeight.SemiBold },
    };

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Compare_and_meter_figures(string theme)
    {
        Figure("compare", theme, 720, () => Column(
            Example("Before and after, with labels", new Compare { First = Scene(false), Second = Scene(true), FirstLabel = "Before", SecondLabel = "After", Position = 0.4, Width = 440, Height = 220, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("Stacked, with a plain line", new Compare { First = Scene(false), Second = Scene(true), Orientation = Orientation.Vertical, ShowHandle = false, Position = 0.55, Width = 440, Height = 180, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("Any content", new Compare
            {
                Width = 440, Height = 120, Position = 0.5, HorizontalAlignment = HorizontalAlignment.Left, FirstLabel = "Free", SecondLabel = "Pro",
                First = new Border { Padding = new Thickness(20, 46, 20, 20), Child = Column(8, Text("Free plan", 18), Text("3 projects")) },
                Second = new Border { Padding = new Thickness(20, 46, 20, 20), Background = new SolidColorBrush(Color.Parse("#2B6FD6")), Child = Column(8, new TextBlock { Text = "Pro plan", FontSize = 18, Foreground = Brushes.White }, new TextBlock { Text = "Unlimited projects", Foreground = Brushes.White }) },
            })));

        Figure("meter-group", theme, 720, () => Column(
            Example("Storage by kind", new MeterGroup
            {
                Width = 440, ValueSuffix = " GB", Maximum = 128, HorizontalAlignment = HorizontalAlignment.Left,
                Items = { new MeterItem("Apps", 34), new MeterItem("Photos", 28), new MeterItem("Music", 12), new MeterItem("System", 18) },
            }),
            Example("Legend above, thicker bar", new MeterGroup
            {
                Width = 440, Thickness = 18, LegendPlacement = MeterLegendPlacement.Top, ValueSuffix = "%", HorizontalAlignment = HorizontalAlignment.Left,
                Items = { new MeterItem("Done", 45), new MeterItem("In review", 20), new MeterItem("Blocked", 10) },
            }),
            Example("Beside a vertical bar", new MeterGroup
            {
                Orientation = Orientation.Vertical, LegendPlacement = MeterLegendPlacement.End, Height = 150, ShowValues = false, HorizontalAlignment = HorizontalAlignment.Left,
                Items = { new MeterItem("Rent", 40), new MeterItem("Food", 25), new MeterItem("Travel", 15) },
            })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Splitter_and_calendar_figures(string theme)
    {
        Figure("splitter", theme, 720, () => Column(
            Example("Sidebar and content", Frame(new Splitter
            {
                Height = 150, Width = 520, FirstSize = 150, IsCollapsible = true,
                First = Pane("Sidebar", "Inbox · Sent · Drafts"),
                Second = Pane("Content", "The selected message appears here."),
            })),
            Example("Stacked, with three panes", Frame(new Splitter
            {
                Height = 210, Width = 520, Orientation = Orientation.Vertical, FirstSize = 90,
                First = Pane("Editor", "Write code here."),
                Second = new Splitter
                {
                    FirstSize = 220,
                    First = Pane("Preview", "A live preview."),
                    Second = Pane("Console", "Output and errors."),
                },
            }))));

        Figure("calendar", theme, 720, () =>
        {
            var march = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
            var single = new KitCalendar { DisplayDate = march, FirstDayOfWeek = DayOfWeek.Sunday, SelectedDate = new DateTimeOffset(2026, 3, 17, 0, 0, 0, TimeSpan.Zero) };
            single.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 5, 0, 0, 0, TimeSpan.Zero)));
            single.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 12, 0, 0, 0, TimeSpan.Zero)));
            single.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 12, 0, 0, 0, TimeSpan.Zero), Brushes.Orange));
            single.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 17, 0, 0, 0, TimeSpan.Zero)));
            single.Markers.Add(new CalendarMarker(new DateTimeOffset(2026, 3, 26, 0, 0, 0, TimeSpan.Zero)));

            var range = new KitCalendar
            {
                DisplayDate = march, FirstDayOfWeek = DayOfWeek.Monday, SelectionMode = DateSelectionMode.Range, ShowWeekNumbers = true,
                RangeStart = new DateTimeOffset(2026, 3, 10, 0, 0, 0, TimeSpan.Zero), RangeEnd = new DateTimeOffset(2026, 3, 18, 0, 0, 0, TimeSpan.Zero),
            };

            var limited = new KitCalendar
            {
                DisplayDate = march, FirstDayOfWeek = DayOfWeek.Sunday, Minimum = new DateTimeOffset(2026, 3, 9, 0, 0, 0, TimeSpan.Zero),
                DateFilter = date => date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday), ShowTodayButton = true,
                SelectedDate = new DateTimeOffset(2026, 3, 11, 0, 0, 0, TimeSpan.Zero),
            };

            return Column(
                Example("One day, with markers", single),
                Row(
                    Example("A range, with week numbers", range),
                    Example("Weekdays only, from March 9", limited)));
        });
    }

    private static Control Pane(string title, string body) => new Border
    {
        Padding = new Thickness(14), Child = Column(4, new TextBlock { Text = title, FontWeight = FontWeight.SemiBold }, new TextBlock { Text = body, Opacity = 0.7, TextWrapping = TextWrapping.Wrap }),
    };

    private static Control Frame(Control content)
    {
        var frame = new Border
        {
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), ClipToBounds = true, HorizontalAlignment = HorizontalAlignment.Left,
            Child = content,
        };
        Token(frame, Border.BorderBrushProperty, "KitBrushOutline");
        return frame;
    }

    private sealed record Task1(string Name, string Due, int Budget);

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Data_view_figure(string theme)
    {
        Figure("data-view", theme, 720, () =>
        {
            var items = Enumerable.Range(1, 8).Select(index => new Task1("Project " + index, $"Due Oct {index + 1}", index * 45)).ToArray();

            Control Build(DataViewLayout layout, double height)
            {
                var model = new DataCollectionModel { PageSize = 8, ItemKeySelector = item => ((Task1)item).Name, ItemsSource = items };
                var view = new DataView
                {
                    Model = model, Layout = layout, Height = height, Width = 560, HorizontalAlignment = HorizontalAlignment.Left,
                    ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<Task1>((task, _) => new Border
                    {
                        Padding = new Thickness(12, 8), Margin = new Thickness(4), MinWidth = 170,
                        Child = Column(2, new TextBlock { Text = task?.Name, FontWeight = FontWeight.SemiBold }, Text($"{task?.Due} · budget {task?.Budget}", 12, muted: true)),
                    }),
                };
                return view;
            }

            return Column(
                Example("A list", Build(DataViewLayout.List, 300)),
                Example("Cards that wrap", Build(DataViewLayout.Tiles, 300)));
        });
    }

    private sealed class FigurePerson(string name, int age)
    {
        public string Name { get; set; } = name;
        public int Age { get; set; } = age;
    }

    private static HierarchyModel Departments()
    {
        var model = new HierarchyModel { SelectionMode = HierarchySelectionMode.Subtree };
        var engineering = new HierarchyNode("engineering", "Engineering", 800);
        engineering.Children.Add(new("platform", "Platform", 360));
        engineering.Children.Add(new("apps", "Applications", 440));
        var design = new HierarchyNode("design", "Design", 500);
        design.Children.Add(new("research", "Research", 220));
        design.Children.Add(new("visual", "Visual design", 280));
        model.Roots.Add(engineering);
        model.Roots.Add(design);
        model.Roots.Add(new HierarchyNode("archive", "Archive", 120));
        model.ExpandedKeys.Add(engineering.Key);
        return model;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Hierarchy_and_workflow_figures(string theme)
    {
        Figure("tree-grid", theme, 720, () =>
        {
            var grid = new TreeGrid { Model = Departments(), Height = 250, Width = 560, HorizontalAlignment = HorizontalAlignment.Left };
            grid.Columns.Add(new() { Key = "budget", Header = "Budget", Width = 140, ValueSelector = item => ((HierarchyNode)item).Data });
            return Column(Example("Rows follow the hierarchy; the budget column is a normal grid column", grid));
        });

        Figure("tree-select", theme, 720, () =>
        {
            var chosen = Departments();
            chosen.Select(chosen.Roots[1], true);
            var open = Departments();
            open.Select(open.Roots[0], true);

            var popup = new Border
            {
                Width = 360, Height = 340, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), ClipToBounds = true,
                HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(8),
                Child = new HierarchicalTree { Model = open },
            };
            Token(popup, Border.BorderBrushProperty, "KitBrushOutline");
            Token(popup, Border.BackgroundProperty, "KitBrushSurfaceRaised");

            return Column(
                Example("The field, with a branch chosen", new TreeSelect { Model = chosen, Placeholder = "Choose departments", Width = 360, HorizontalAlignment = HorizontalAlignment.Left }),
                Example("Opened: a searchable tree. Ticking a parent includes everything under it", popup));
        });

        Figure("record-editor", theme, 720, () =>
        {
            var session = new EditSession<FigurePerson>(new("Morgan", 32), person => new(person.Name, person.Age));
            var editor = new RecordEditor
            {
                Session = session, Width = 420, HorizontalAlignment = HorizontalAlignment.Left,
                EditorTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<FigurePerson>((draft, _) =>
                {
                    var fields = new StackPanel { Spacing = 8 };
                    fields.Children.Add(new TextField { Label = "Name", Text = draft?.Name });
                    fields.Children.Add(new NumericField { Label = "Age", Value = draft?.Age ?? 0, Minimum = 0, Maximum = 130 });
                    return fields;
                }),
            };
            return Column(Example("A draft of the whole record, with Save and Cancel", editor));
        });

        Figure("command-palette", theme, 720, () =>
        {
            var palette = new CommandPalette { Width = 440, HorizontalAlignment = HorizontalAlignment.Left };
            palette.Commands.Add(new("projects", "Open projects", Group: "Navigate", Keywords: "workspace work", ExecuteAsync: (_, _) => System.Threading.Tasks.Task.CompletedTask));
            palette.Commands.Add(new("cafe", "Café preferences", Group: "Navigate", Keywords: "settings coffee", ExecuteAsync: (_, _) => System.Threading.Tasks.Task.CompletedTask));
            palette.Commands.Add(new("export", "Export project records", Group: "Actions", Keywords: "download csv", ExecuteAsync: (_, _) => System.Threading.Tasks.Task.CompletedTask));
            return Column(Example("Grouped commands, searched by label or keyword", palette));
        });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Flushed_field_figures(string theme)
    {
        Figure("text-field-flushed", theme, 720, () =>
        {
            Control Field(string label, Action<TextField>? set = null)
            {
                var field = new TextField { Variant = FieldVariant.Flushed, Label = label, Width = 300, HorizontalAlignment = HorizontalAlignment.Left };
                set?.Invoke(field);
                return field;
            }

            return Columns(2,
                Example("Empty", Field("Name", f => f.Watermark = "Your name")),
                Example("With a value", Field("Name", f => f.Text = "Ada Lovelace")),
                Example("Helper text", Field("Email", f => { f.Text = "ada@example.com"; f.HelperText = "We never share it."; })),
                Example("Error", Field("Email", f => { f.Text = "ada@"; f.ErrorText = "Enter a full address."; })),
                Example("Password", Field("Password", f => { f.IsPassword = true; f.Text = "correct horse battery"; })),
                Example("A dropdown", new Dropdown { Variant = FieldVariant.Flushed, Label = "Country", ItemsSource = new[] { "Norway", "Sweden", "Denmark" }, SelectedIndex = 0, Width = 300, HorizontalAlignment = HorizontalAlignment.Left }));
        });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Toggle_appearance_figures(string theme)
    {
        Figure("checkbox-appearance", theme, 720, () =>
        {
            Control Boxes(Appearance appearance) => Row(28,
                new KitCheckBox { Content = "Off", Appearance = appearance },
                new KitCheckBox { Content = "On", Appearance = appearance, IsChecked = true },
                new KitCheckBox { Content = "Some", Appearance = appearance, IsThreeState = true, IsChecked = null },
                new KitCheckBox { Content = "Disabled", Appearance = appearance, IsChecked = true, IsEnabled = false });

            Control Radios(Appearance appearance) => Row(28,
                new KitRadio { Content = "Off", Appearance = appearance, GroupName = "g" + appearance },
                new KitRadio { Content = "On", Appearance = appearance, IsChecked = true, GroupName = "g" + appearance },
                new KitRadio { Content = "Disabled", Appearance = appearance, IsChecked = true, IsEnabled = false, GroupName = "d" + appearance });

            return Column(
                Example("Solid, the default", Column(12, Boxes(Appearance.Solid), Radios(Appearance.Solid))),
                Example("Subtle", Column(12, Boxes(Appearance.Subtle), Radios(Appearance.Subtle))),
                Example("Outline", Column(12, Boxes(Appearance.Outline), Radios(Appearance.Outline))));
        });

        Figure("switch-raised", theme, 520, () => Column(
            Example("Flat and raised", Row(40,
                new Switch { IsChecked = true },
                new Switch { IsChecked = true, IsRaised = true },
                new Switch { IsRaised = true }))));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Field_variant_figures(string theme)
    {
        Figure("field-variants", theme, 720, () =>
        {
            Control Otp(FieldVariant variant, string text) => new OtpField { Variant = variant, Text = text, HorizontalAlignment = HorizontalAlignment.Left };
            Control Auto(FieldVariant variant) => new Autocomplete { Variant = variant, Placeholder = "Search people", Width = 300, HorizontalAlignment = HorizontalAlignment.Left, ItemsSource = new[] { "Alex", "Morgan" } };
            return Column(
                Example("OtpField: outlined, filled and flushed", Column(14, Otp(FieldVariant.Outlined, "482"), Otp(FieldVariant.Filled, "482"), Otp(FieldVariant.Flushed, "482"))),
                Example("Autocomplete: outlined, filled and flushed", Column(14, Auto(FieldVariant.Outlined), Auto(FieldVariant.Filled), Auto(FieldVariant.Flushed))));
        });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Tabs_variant_figures(string theme)
    {
        Figure("tabs-variants", theme, 720, () =>
        {
            Control Sample(TabsVariant variant, Avalonia.Controls.Dock placement = Avalonia.Controls.Dock.Top, double width = 420, double height = 150)
            {
                var tabs = new Tabs { Variant = variant, TabStripPlacement = placement, Width = width, Height = height, HorizontalAlignment = HorizontalAlignment.Left, IsFitted = false };
                foreach (var name in new[] { "Overview", "Activity", "Settings" })
                {
                    tabs.Items.Add(new Tab { Header = name, Content = new TextBlock { Text = name + " content", Margin = new Thickness(12) } });
                }

                tabs.SelectedIndex = 1;
                return tabs;
            }

            return Column(
                Example("Line, the default", Sample(TabsVariant.Line)),
                Example("Pills", Sample(TabsVariant.Pills)),
                Example("Enclosed", Sample(TabsVariant.Enclosed)),
                Example("Strip on the left", Sample(TabsVariant.Line, Avalonia.Controls.Dock.Left, 360, 150)));
        });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Alert_appearance_figures(string theme)
    {
        Figure("alert-appearance", theme, 720, () =>
        {
            Control Row3(Appearance appearance) => Column(10,
                new Alert { Severity = AlertSeverity.Info, Appearance = appearance, Title = "Heads up", Content = "Your trial ends in three days.", Width = 520, HorizontalAlignment = HorizontalAlignment.Left },
                new Alert { Severity = AlertSeverity.Success, Appearance = appearance, Content = "Changes saved.", Width = 520, HorizontalAlignment = HorizontalAlignment.Left },
                new Alert { Severity = AlertSeverity.Warning, Appearance = appearance, Content = "Storage is nearly full.", Width = 520, HorizontalAlignment = HorizontalAlignment.Left },
                new Alert { Severity = AlertSeverity.Error, Appearance = appearance, Content = "The upload failed.", Width = 520, HorizontalAlignment = HorizontalAlignment.Left },
                new Alert { Severity = AlertSeverity.Neutral, Appearance = appearance, Content = "Maintenance is planned for Sunday.", Width = 520, HorizontalAlignment = HorizontalAlignment.Left });

            return Column(
                Example("Subtle, the default", Row3(Appearance.Subtle)),
                Example("Solid", Row3(Appearance.Solid)),
                Example("Outline", Row3(Appearance.Outline)),
                Example("Loading", new Alert { Severity = AlertSeverity.Info, IsLoading = true, Title = "Importing", Content = "Reading 1,204 rows.", Width = 520, HorizontalAlignment = HorizontalAlignment.Left }));
        });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Slider_origin_figures(string theme)
    {
        Figure("slider-origin", theme, 720, () => Column(
            Example("From the start, the default", new KitSlider { Minimum = -10, Maximum = 10, Value = 4, Label = "Balance", ShowValue = true, Width = 360, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("From the center: left of it and right of it", Column(8,
                new KitSlider { Minimum = -10, Maximum = 10, Value = -6, Origin = SliderOrigin.Center, Label = "Balance", ShowValue = true, Width = 360, HorizontalAlignment = HorizontalAlignment.Left },
                new KitSlider { Minimum = -10, Maximum = 10, Value = 4, Origin = SliderOrigin.Center, Label = "Balance", ShowValue = true, Width = 360, HorizontalAlignment = HorizontalAlignment.Left })),
            Example("From the end", new KitSlider { Minimum = 0, Maximum = 100, Value = 70, Origin = SliderOrigin.End, Label = "Reserve", ShowValue = true, Width = 360, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("Vertical, from the center", new KitSlider { Minimum = -10, Maximum = 10, Value = 5, Origin = SliderOrigin.Center, Orientation = Orientation.Vertical, Height = 140, HorizontalAlignment = HorizontalAlignment.Left })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Badge_and_chip_appearance_figures(string theme)
    {
        Figure("badge-appearance", theme, 720, () =>
        {
            Control Badges(Appearance appearance) => Row(14,
                new Badge { Count = 12, Variant = BadgeVariant.Danger, Appearance = appearance },
                new Badge { Count = 3, Variant = BadgeVariant.Primary, Appearance = appearance },
                new Badge { Content = "New", Variant = BadgeVariant.Success, Appearance = appearance },
                new Badge { Content = "Pending", Variant = BadgeVariant.Warning, Appearance = appearance },
                new Badge { Count = 99, Variant = BadgeVariant.Neutral, Appearance = appearance });

            Control Chips() => Row(10,
                new Chip { Content = "Outlined", Variant = ChipVariant.Outlined },
                new Chip { Content = "Filled", Variant = ChipVariant.Filled },
                new Chip { Content = "Tonal", Variant = ChipVariant.Tonal },
                new Chip { Content = "Solid", Variant = ChipVariant.Solid },
                new Chip { Content = "Removable", Variant = ChipVariant.Tonal, IsRemovable = true });

            return Column(
                Example("Badge, solid: the default", Badges(Appearance.Solid)),
                Example("Badge, subtle", Badges(Appearance.Subtle)),
                Example("Badge, outline", Badges(Appearance.Outline)),
                Example("Chip variants", Chips()));
        });
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Extra_option_figures(string theme)
    {
        Figure("avatar-colors", theme, 720, () =>
        {
            var people = new[] { ("Ada Lovelace", "AL"), ("Grace Hopper", "GH"), ("Alan Turing", "AT"), ("Linus Torvalds", "LT"), ("Margaret Hamilton", "MH"), ("Dennis Ritchie", "DR"), ("Barbara Liskov", "BL"), ("Ken Thompson", "KT") };
            return Column(
                Example("AutoColor: a color from each person", Row(10, people.Select(person => (Control)new Avatar { Initials = person.Item2, ColorSeed = person.Item1, AutoColor = true }).ToArray())),
                Example("Diameter: any size", Row(14,
                    new Avatar { Initials = "AL", Diameter = 24 },
                    new Avatar { Initials = "AL", Diameter = 38 },
                    new Avatar { Initials = "AL", Diameter = 56 },
                    new Avatar { Initials = "AL", Diameter = 80, AutoColor = true },
                    new Avatar { Initials = "AL", Diameter = 112, Shape = AvatarShape.Square })));
        });

        Figure("button-loading", theme, 720, () => Column(
            Example("Loading text, with the spinner before or after it", Row(16,
                new KitButton2 { Content = "Save", LoadingText = "Saving…", IsLoading = true },
                new KitButton2 { Content = "Save", LoadingText = "Saving…", IsLoading = true, LoadingPlacement = IconPlacement.Right, Variant = ButtonVariant.Outlined },
                new KitButton2 { Content = "Send", IsLoading = true, Variant = ButtonVariant.Tonal }))));

        Figure("progress-shapes", theme, 720, () => Column(
            Example("Shape and stripes", Column(14,
                new Progress { Value = 65, Width = 360, HorizontalAlignment = HorizontalAlignment.Left, MinHeight = 12 },
                new Progress { Value = 65, Width = 360, HorizontalAlignment = HorizontalAlignment.Left, MinHeight = 12, Shape = ProgressShape.Rounded },
                new Progress { Value = 65, Width = 360, HorizontalAlignment = HorizontalAlignment.Left, MinHeight = 12, Shape = ProgressShape.Square },
                new Progress { Value = 65, Width = 360, HorizontalAlignment = HorizontalAlignment.Left, MinHeight = 14, IsStriped = true },
                new Progress { Value = 65, Width = 360, HorizontalAlignment = HorizontalAlignment.Left, MinHeight = 14, IsStriped = true, Shape = ProgressShape.Square }))));

        Figure("card-sizes", theme, 720, () =>
        {
            Control Sample(ControlSize size) => new Card { Size = size, Title = size + " card", Content = "The room inside follows Size.", Width = 220, VerticalAlignment = VerticalAlignment.Top };
            return Column(Example("Small, medium and large", Row(16, Sample(ControlSize.Small), Sample(ControlSize.Medium), Sample(ControlSize.Large))));
        });

        Figure("accordion-variants", theme, 720, () =>
        {
            Control Sample(AccordionVariant variant)
            {
                var accordion = new Accordion { Variant = variant, Width = 320, ItemSpacing = variant == AccordionVariant.Plain ? 0 : 8, HorizontalAlignment = HorizontalAlignment.Left };
                accordion.Items.Add(new AccordionItem { Header = "Shipping", Content = new TextBlock { Text = "Two to four days." }, IsExpanded = true });
                accordion.Items.Add(new AccordionItem { Header = "Returns", Content = new TextBlock { Text = "Within 30 days." } });
                return accordion;
            }

            return Column(Row(28,
                Example("Outlined", Sample(AccordionVariant.Outlined)),
                Example("Plain", Sample(AccordionVariant.Plain)),
                Example("Filled", Sample(AccordionVariant.Filled))));
        });

        Figure("text-field-extras", theme, 720, () => Columns(2,
            Example("Character count", new TextField { Label = "Bio", ShowCharacterCount = true, MaxLength = 80, Text = "Writes compilers.", Width = 300, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("Over the limit", new TextField { Label = "Tweet", ShowCharacterCount = true, MaxLength = 20, Text = "Exactly twenty chars", Width = 300, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("Mask: a phone number", new TextField { Label = "Phone", Mask = "(000) 000-0000", Text = "5551234567", Width = 300, HorizontalAlignment = HorizontalAlignment.Left }),
            Example("Mask: a card number", new TextField { Label = "Card", Mask = "0000 0000 0000 0000", Text = "4242424242424242", Width = 300, HorizontalAlignment = HorizontalAlignment.Left })));
    }
}
