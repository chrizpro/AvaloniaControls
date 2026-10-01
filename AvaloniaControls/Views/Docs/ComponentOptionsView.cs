using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Primitives;
using AvaloniaControls.ViewModels.Docs;
using KControl = AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Views.Docs;

/// <summary>Focused examples for the presentation and policy API batch.</summary>
public sealed class ComponentOptionsView : UserControl
{
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is not ComponentOptionsViewModel model) return;
        var preview = new ContentControl { Content = ComponentOptionsSamples.Build(model.Kind, false), HorizontalContentAlignment = HorizontalAlignment.Stretch };
        var options = new CheckBox { Content = "Use the customized configuration" };
        options.PropertyChanged += (_, change) =>
        {
            if (change.Property == CheckBox.IsCheckedProperty) preview.Content = ComponentOptionsSamples.Build(model.Kind, options.IsChecked == true);
        };
        Content = new ScrollViewer
        {
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            Content = new StackPanel { Margin = new Thickness(16), Spacing = 20, Children =
            {
                new TextBlock { Text = ComponentOptionsSamples.Description(model.Kind), TextWrapping = TextWrapping.Wrap },
                preview,
                options,
            } },
        };
    }
}

/// <summary>Shared fresh examples for live previews and documentation figures.</summary>
public static class ComponentOptionsSamples
{
    public static string Description(ComponentOptionsKind kind) => kind switch
    {
        ComponentOptionsKind.Avatar => "Use initials or custom fallback content, and choose how an image scales.",
        ComponentOptionsKind.Badge => "Keep normal count capping or supply a custom count formatter.",
        ComponentOptionsKind.Alert => "Supply custom icons and actions, or hide the icon entirely.",
        ComponentOptionsKind.Divider => "Choose separator thickness and label alignment.",
        ComponentOptionsKind.LinearProgress => "Format the percentage and customize the track brush; indeterminate motion can be disabled.",
        ComponentOptionsKind.ProgressRing => "Switch between an activity spinner and a determinate percentage arc.",
        ComponentOptionsKind.Skeleton => "Rounded, rectangular, and circular placeholders support static reduced-motion presentation.",
        ComponentOptionsKind.Rating => "Try rating with custom symbols and brushes. The customized version toggles a clicked selection back to zero.",
        ComponentOptionsKind.Tooltip => "A wrapping tooltip surface with an optional downward arrow. Avalonia's ToolTip service owns popup placement.",
        ComponentOptionsKind.ListItem => "Compact spacing and templates customize the leading and trailing slots.",
        ComponentOptionsKind.SettingsRow => "Use text values or arbitrary value content, while retaining row slots.",
        ComponentOptionsKind.EmptyState => "An illustration template, illustration size, and content spacing tailor empty screens.",
        ComponentOptionsKind.Timeline => "Adjust inherited entry spacing and hide connectors without changing the event data.",
        ComponentOptionsKind.Breadcrumb => "Customize separator templates and the label used to reveal a collapsed path.",
        _ => "Next and Back respect the navigation policy. The customized configuration blocks entry into step two.",
    };

    public static Control Build(ComponentOptionsKind kind, bool custom) => kind switch
    {
        ComponentOptionsKind.Avatar => new KControl.Avatar { Initials = "AM", FallbackContent = custom ? "●" : null, FallbackContentTemplate = custom ? PillTemplate : null, ImageStretch = custom ? Stretch.Uniform : Stretch.UniformToFill },
        ComponentOptionsKind.Badge => new KControl.Badge { Count = 120, CountFormatter = custom ? count => $"{count} new" : null },
        ComponentOptionsKind.Alert => new KControl.Alert { Title = "Changes saved", Content = "Your team can see the latest settings.", Icon = custom ? "●" : null, ActionContent = custom ? new KControl.Button { Content = "Review", Size = KControl.ControlSize.Small } : null, IsClosable = true },
        ComponentOptionsKind.Divider => new KControl.Divider { Label = "OR", LineThickness = custom ? 3 : 1, LabelAlignment = custom ? HorizontalAlignment.Left : HorizontalAlignment.Center },
        ComponentOptionsKind.LinearProgress => BuildLinearProgress(custom),
        ComponentOptionsKind.ProgressRing => new ProgressRing { Diameter = 48, StrokeThickness = 4, IsIndeterminate = !custom, Value = 65, IsAnimationEnabled = !custom },
        ComponentOptionsKind.Skeleton => new Skeleton { Width = custom ? 64 : 260, Height = 64, Variant = custom ? SkeletonVariant.Circular : SkeletonVariant.Rounded, IsAnimated = false },
        ComponentOptionsKind.Rating => new KControl.Rating { Value = 3, ToggleOnClick = custom, ActiveBrush = custom ? Brushes.DeepPink : null, SymbolGeometry = custom ? Geometry.Parse("M 12,22 L 2,12 C -4,4 6,-2 12,5 C 18,-2 28,4 22,12 Z") : null },
        ComponentOptionsKind.Tooltip => new KControl.Tooltip { Content = "Additional information for this action.", ShowArrow = custom, MaxWidth = 280, HorizontalAlignment = HorizontalAlignment.Left },
        ComponentOptionsKind.ListItem => new KControl.ListItem { Content = "Design review", SupportingText = "Today at 10:00", LeadingContent = "AM", LeadingContentTemplate = custom ? PillTemplate : null, TrailingContent = "Today", IsDense = custom },
        ComponentOptionsKind.SettingsRow => new KControl.SettingsRow { Content = "Notifications", SupportingText = "Choose when to receive alerts", LeadingContent = "●", Value = "Enabled", ValueContent = custom ? new KControl.Switch { IsChecked = true } : null, IsDense = custom },
        ComponentOptionsKind.EmptyState => new KControl.EmptyState { Icon = "No files", IconTemplate = custom ? PillTemplate : null, IconSize = custom ? 80 : 64, ContentSpacing = custom ? 16 : 8, Title = "Nothing here yet", Description = "Create your first document to get started.", Content = new KControl.Button { Content = "Create document" } },
        ComponentOptionsKind.Timeline => new KControl.Timeline { ItemSpacing = custom ? 8 : 26, ShowConnectors = !custom, Items =
        {
            new KControl.TimelineItem { Header = "Build completed", Time = "09:41", Content = "All checks passed.", Marker = "✓", MarkerTemplate = custom ? PillTemplate : null },
            new KControl.TimelineItem { Header = "Release published", Time = "09:45", Content = "Available to the team." },
        } },
        ComponentOptionsKind.Breadcrumb => new KControl.Breadcrumb { MaxItems = 3, CollapsedLabel = custom ? "More" : "…", Separator = custom ? "›" : "/", SeparatorTemplate = custom ? PillTemplate : null, Items = { "Workspace", "Projects", "Design", "Reviews", "Today" } },
        _ => BuildSteps(custom),
    };

    private static Control BuildSteps(bool custom)
    {
        var steps = new KControl.Steps { IsLinear = false, SelectedIndex = 0, Items =
        {
            new KControl.StepItem { Header = "Details", Content = "Enter the project details." },
            new KControl.StepItem { Header = "Review", Content = "Review before publishing." },
            new KControl.StepItem { Header = "Publish", Content = "Ready to publish." },
        } };
        steps.CanMoveTo = index => !custom || index != 1;
        var back = new KControl.Button { Content = "Back", Command = steps.BackCommand };
        var next = new KControl.Button { Content = "Next", Command = steps.NextCommand };
        return new StackPanel { Spacing = 12, Children = { steps, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { back, next } } } };
    }

    private static Control BuildLinearProgress(bool custom)
    {
        var progress = new KControl.LinearProgress { Value = 65, ShowValue = true, Label = "Upload", ValueFormat = custom ? "{0:0.0}% complete" : "{0:0}%" };
        if (custom) progress.TrackBrush = Brushes.LightSlateGray;
        return progress;
    }

    private static readonly IDataTemplate PillTemplate = new FuncDataTemplate<object>((value, _) => new Border
    {
        CornerRadius = new CornerRadius(8), Padding = new Thickness(4), Background = Brushes.LightSlateGray,
        Child = new TextBlock { Text = value?.ToString(), Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center },
    });
}
