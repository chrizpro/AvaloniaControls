using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Primitives;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;
using KControl = AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Kit.Tests;

public class ThirdDepthBatchTests
{
    [AvaloniaFact]
    public void Avatar_custom_fallback_uses_its_template()
    {
        var avatar = new KControl.Avatar { Initials = "AM", FallbackContent = "User", FallbackContentTemplate = LabelTemplate };
        WithWindow(avatar, () =>
        {
            Assert.True(Part<ContentPresenter>(avatar, "PART_Fallback").IsVisible);
            Assert.False(Part<ContentPresenter>(avatar, "PART_Initials").IsVisible);
            avatar.ImageStretch = Stretch.Uniform;
            Assert.Equal(Stretch.Uniform, Part<Image>(avatar, "PART_Image").Stretch);
            avatar.FallbackContent = null;
            Assert.True(Part<ContentPresenter>(avatar, "PART_Initials").IsVisible);
        });
    }

    [AvaloniaFact]
    public void Badge_formatter_and_visibility_do_not_change_count()
    {
        var badge = new KControl.Badge { Count = 120, CountFormatter = count => $"{count} unread" };
        WithWindow(badge, () =>
        {
            Assert.Equal("120 unread", badge.Content);
            badge.IsInvisible = true;
            Assert.False(badge.IsVisible);
            Assert.Equal(120, badge.Count);
            badge.IsInvisible = false;
            badge.CountFormatter = null;
            Assert.Equal("99+", badge.Content);
            Assert.True(badge.IsVisible);
        });
    }

    [AvaloniaFact]
    public void Alert_custom_icon_and_action_are_independent_of_dismissal()
    {
        var alert = new KControl.Alert { Severity = KControl.AlertSeverity.Warning, Icon = "Custom", ActionContent = "Review" };
        WithWindow(alert, () =>
        {
            Assert.True(Part<ContentPresenter>(alert, "PART_CustomIcon").IsVisible);
            Assert.False(Part<TextBlock>(alert, "PART_InfoIcon").IsVisible);
            Assert.False(Part<TextBlock>(alert, "PART_WarningIcon").IsVisible);
            Assert.True(Part<ContentPresenter>(alert, "PART_Action").IsVisible);
            alert.ShowIcon = false;
            Assert.False(Part<ContentPresenter>(alert, "PART_CustomIcon").IsVisible);
            Assert.True(alert.IsOpen);
        });
    }

    [AvaloniaFact]
    public void Divider_thickness_and_label_alignment_update_the_template()
    {
        var divider = new KControl.Divider { Label = "OR", LineThickness = 3, LabelAlignment = HorizontalAlignment.Left };
        WithWindow(divider, () =>
        {
            Assert.Equal(new GridLength(0), Part<Grid>(divider, "PART_LabelGrid").ColumnDefinitions[0].Width);
            divider.LabelAlignment = HorizontalAlignment.Right;
            Assert.Equal(new GridLength(0), Part<Grid>(divider, "PART_LabelGrid").ColumnDefinitions[2].Width);
            divider.Label = null;
            divider.Orientation = Orientation.Vertical;
            Assert.Equal(3, divider.Width);
            Assert.True(double.IsNaN(divider.Height));
        });
    }

    [AvaloniaFact]
    public void A_single_choice_autocomplete_shows_the_label_of_an_assigned_item()
    {
        var field = new KControl.Autocomplete { ItemsSource = new[] { "Alex", "Morgan" } };

        field.SelectedItem = "Morgan";
        Assert.Equal("Morgan", field.QueryText);

        field.SelectedItem = null;
        Assert.Equal("", field.QueryText);
    }

    [AvaloniaFact]
    public void Linear_progress_formats_percentage_and_customizes_track()
    {
        var progress = new KControl.Progress { Value = 25, ValueFormat = "{0:0.0}% complete", TrackBrush = Brushes.Red, IsIndeterminate = true, IsAnimationEnabled = false };
        WithWindow(progress, () =>
        {
            Assert.Contains("complete", progress.ValueText);
            Assert.Same(Brushes.Red, Part<Border>(progress, "PART_Track").Background);
            Assert.DoesNotContain(":animated", progress.Classes);
            Assert.Equal(96, Part<Border>(progress, "PART_Value").Width);
            progress.ValueFormat = "{";
            Assert.Equal("25%", progress.ValueText);
        });
    }

    [AvaloniaFact]
    public void Ring_determinate_arc_clamps_values_and_disables_rotation()
    {
        var ring = new KControl.Progress { Variant = KControl.ProgressVariant.Circular, IsIndeterminate = false, Value = 25 };
        WithWindow(ring, () =>
        {
            Assert.Equal(90, ring.SweepAngle);
            Assert.Equal(90, Part<Avalonia.Controls.Shapes.Arc>(ring, "PART_ArcFill").SweepAngle);
            Assert.DoesNotContain(":spinning", ring.Classes);
            ring.Value = 200;
            Assert.Equal(100, ring.Value);
            ring.IsIndeterminate = true;
            Assert.Equal(110, ring.SweepAngle);
            Assert.Contains(":spinning", ring.Classes);
            ring.IsAnimationEnabled = false;
            Assert.DoesNotContain(":spinning", ring.Classes);
        });
    }

    [AvaloniaFact]
    public void Skeleton_shape_changes_preserve_static_motion_setting()
    {
        var skeleton = new Skeleton { Variant = SkeletonVariant.Rectangular, IsAnimated = false };
        WithWindow(skeleton, () =>
        {
            Assert.Equal(new CornerRadius(0), skeleton.CornerRadius);
            skeleton.Variant = SkeletonVariant.Circular;
            Assert.Equal(new CornerRadius(9999), skeleton.CornerRadius);
            Assert.False(Part<Border>(skeleton, "PART_Shimmer").IsVisible);
            Assert.DoesNotContain(":animated", skeleton.Classes);
        });
    }

    [AvaloniaFact]
    public void Rating_clear_policy_and_custom_geometry_apply_to_all_symbols()
    {
        var geometry = Geometry.Parse("M 0,0 L 10,0 L 10,10 Z");
        var rating = new KControl.Rating { Value = 3, AllowClear = false, ActiveBrush = Brushes.Red, SymbolGeometry = geometry };
        WithWindow(rating, () =>
        {
            Assert.False(rating.ClearRating());
            Assert.Equal(3, rating.Value);
            var paths = rating.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().ToArray();
            Assert.Equal(5, paths.Length);
            Assert.All(paths, path => Assert.Same(geometry, path.Data));
            Assert.Same(Brushes.Red, paths[0].Fill);
            rating.AllowClear = true;
            Assert.True(rating.ClearRating());
        });
    }

    [AvaloniaFact]
    public void Rating_pointer_targets_visible_symbols_even_when_control_is_stretched()
    {
        var rating = new KControl.Rating { Value = 3, ToggleOnClick = true };
        var window = new Window { Width = 390, Height = 150, Content = rating };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var third = rating.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().ElementAt(2);
            var point = third.TranslatePoint(new Point(third.Bounds.Width / 2, third.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(0, rating.Value);
            rating.AllowClear = false;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(3, rating.Value);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(3, rating.Value);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Tooltip_arrow_and_native_service_configuration_work()
    {
        var tooltip = new KControl.Tooltip { Content = "Help", ShowArrow = true };
        WithWindow(tooltip, () => Assert.True(Part<Avalonia.Controls.Shapes.Path>(tooltip, "PART_Arrow").IsVisible));
        var target = new Avalonia.Controls.Button();
        tooltip.AttachTo(target, 125, PlacementMode.Top);
        Assert.Same(tooltip, ToolTip.GetTip(target));
        Assert.Equal(125, ToolTip.GetShowDelay(target));
        Assert.False(tooltip.ShowFor(target));
        Assert.False(tooltip.HideFor(target));
    }

    [AvaloniaFact]
    public void List_item_templates_and_density_are_live()
    {
        var item = new KControl.ListItem { Content = "Row", LeadingContent = "Icon", LeadingContentTemplate = LabelTemplate, TrailingContent = "Action", TrailingContentTemplate = LabelTemplate };
        WithWindow(item, () =>
        {
            Assert.Same(LabelTemplate, Part<ContentPresenter>(item, "PART_Leading").ContentTemplate);
            Assert.Same(LabelTemplate, Part<ContentPresenter>(item, "PART_Trailing").ContentTemplate);
            item.IsDense = true;
            Assert.Equal(40, item.MinHeight);
        });
    }

    [AvaloniaFact]
    public void Settings_row_custom_value_and_trailing_content_replace_text()
    {
        var row = new KControl.ListItem { Content = "Notifications", Value = "Enabled", ValueContent = "Custom", ValueContentTemplate = LabelTemplate, LeadingContent = "Icon" };
        WithWindow(row, () =>
        {
            Assert.True(Part<ContentPresenter>(row, "PART_ValueContent").IsVisible);
            Assert.True(Part<ContentPresenter>(row, "PART_Leading").IsVisible);
            Assert.False(Part<TextBlock>(row, "PART_ValueText").IsVisible);
            row.TrailingContent = "Trailing";
            Assert.False(Part<ContentPresenter>(row, "PART_ValueContent").IsVisible);
            Assert.True(Part<ContentPresenter>(row, "PART_Trailing").IsVisible);
        });
    }

    [AvaloniaFact]
    public void Empty_state_illustration_size_spacing_and_template_are_configurable()
    {
        var empty = new KControl.EmptyState { Icon = "Files", IconSize = 80, ContentSpacing = 16, IconTemplate = LabelTemplate };
        WithWindow(empty, () =>
        {
            Assert.Equal(80, Part<Border>(empty, "PART_Icon").Width);
            Assert.Contains(empty.GetVisualDescendants().OfType<StackPanel>(), panel => panel.Spacing == 16);
            Assert.Contains(empty.GetVisualDescendants().OfType<ContentPresenter>(), presenter => presenter.ContentTemplate == LabelTemplate);
        });
    }

    [AvaloniaFact]
    public void Timeline_inherits_spacing_and_connector_policy_with_local_overrides()
    {
        var first = new KControl.TimelineItem { Header = "First" };
        var second = new KControl.TimelineItem { Header = "Second", ItemSpacing = 12 };
        var timeline = new KControl.Timeline { ItemSpacing = 8, ShowConnectors = false, Items = { first, second } };
        WithWindow(timeline, () =>
        {
            Assert.Equal(8, first.ItemSpacing);
            Assert.Equal(12, second.ItemSpacing);
            Assert.False(Part<Border>(first, "PART_Line").IsVisible);
            timeline.ShowConnectors = true;
            Assert.True(Part<Border>(first, "PART_Line").IsVisible);
            Assert.False(Part<Border>(second, "PART_Line").IsVisible);
        });
    }

    [AvaloniaFact]
    public void Breadcrumb_inherits_separator_template_and_collapsed_label()
    {
        var breadcrumb = new KControl.Breadcrumb { MaxItems = 3, SeparatorTemplate = LabelTemplate, CollapsedLabel = "More", Items = { "Root", "Folder", "Group", "Current" } };
        WithWindow(breadcrumb, () =>
        {
            var collapsed = breadcrumb.GetVisualDescendants().OfType<KControl.BreadcrumbItem>().Single(item => item.IsEllipsis);
            Assert.Equal("More", Part<TextBlock>(collapsed, "PART_Ellipsis").Text);
            Assert.Same(LabelTemplate, Part<ContentPresenter>(collapsed, "PART_Separator").ContentTemplate);
        });
    }

    [AvaloniaFact]
    public void Steps_policy_applies_to_methods_commands_and_direct_selection()
    {
        var allowed = false;
        var steps = new KControl.Steps { IsLinear = false, Items = { new KControl.StepItem(), new KControl.StepItem(), new KControl.StepItem() } };
        WithWindow(steps, () =>
        {
            steps.SelectedIndex = 0;
            steps.CanMoveTo = index => index != 1 || allowed;
            Assert.False(steps.Next());
            Assert.False(steps.NextCommand.CanExecute(null));
            steps.SelectedIndex = 1;
            Assert.Equal(0, steps.SelectedIndex);
            allowed = true;
            steps.RefreshNavigation();
            Assert.True(steps.Next());
            Assert.Equal(1, steps.SelectedIndex);
        });
    }

    [AvaloniaTheory, InlineData(false), InlineData(true)]
    public void All_fifteen_live_examples_fit_phone_width(bool custom)
    {
        foreach (var kind in Enum.GetValues<ComponentOptionsKind>())
        {
            var control = ComponentOptionsSamples.Build(kind, custom);
            WithWindow(new ScrollViewer { Content = control }, () =>
            {
                Assert.True(control.Bounds.Width <= 390, $"{kind}: {control.Bounds.Width}");
            });
        }
    }

    [AvaloniaFact]
    public void Focused_option_routes_build_and_render_their_registered_view()
    {
        foreach (var kind in Enum.GetValues<ComponentOptionsKind>())
        {
            var model = new ComponentOptionsViewModel(kind);
            var view = new AvaloniaControls.ViewLocator().Build(model)!;
            view.DataContext = model;
            WithWindow(view, () =>
            {
                Assert.IsType<ComponentOptionsView>(view);
                Assert.NotEmpty(view.GetVisualDescendants().OfType<CheckBox>());
            });
        }
    }

    private static readonly IDataTemplate LabelTemplate = new FuncDataTemplate<object>((value, _) => new TextBlock { Text = value?.ToString() });
    private static T Part<T>(Control control, string name) where T : Control => control.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);
    private static void WithWindow(Control content, Action action)
    {
        var window = new Window { Width = 390, Height = 600, Content = content };
        window.Show();
        try { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); action(); }
        finally { window.Close(); }
    }
}
