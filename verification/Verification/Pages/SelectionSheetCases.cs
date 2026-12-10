// Editable consumer examples for AvaloniaControls.Kit.Primitives.SelectionSheet.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class SelectionSheetCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Primitives.SelectionSheet();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // Sheet.Detent
        yield return new(
            "Detent/0", "Detent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Detent = global::AvaloniaControls.Kit.Controls.SheetDetent.Content;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Detent = global::AvaloniaControls.Kit.Controls.SheetDetent.Content; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Detent);

        // Sheet.Detent
        yield return new(
            "Detent/1", "Detent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Detent = global::AvaloniaControls.Kit.Controls.SheetDetent.Half;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Detent = global::AvaloniaControls.Kit.Controls.SheetDetent.Half; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Detent);

        // Sheet.Detent
        yield return new(
            "Detent/2", "Detent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Detent = global::AvaloniaControls.Kit.Controls.SheetDetent.Large;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Detent = global::AvaloniaControls.Kit.Controls.SheetDetent.Large; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Detent);

        // Sheet.FinalFocusControl
        yield return new(
            "FinalFocusControl/0", "FinalFocusControl", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FinalFocusControl = new Avalonia.Controls.TextBox { Text = \u0022Target control\u0022 };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FinalFocusControl = new Avalonia.Controls.TextBox { Text = "Target control" }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FinalFocusControl);

        // Sheet.FinalFocusControl
        yield return new(
            "FinalFocusControl/1", "FinalFocusControl", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FinalFocusControl = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FinalFocusControl = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FinalFocusControl);

        // Sheet.InitialFocusControl
        yield return new(
            "InitialFocusControl/0", "InitialFocusControl", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.InitialFocusControl = new Avalonia.Controls.TextBox { Text = \u0022Target control\u0022 };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).InitialFocusControl = new Avalonia.Controls.TextBox { Text = "Target control" }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).InitialFocusControl);

        // Sheet.InitialFocusControl
        yield return new(
            "InitialFocusControl/1", "InitialFocusControl", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.InitialFocusControl = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).InitialFocusControl = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).InitialFocusControl);

        // Sheet.IsDismissable
        yield return new(
            "IsDismissable/0", "IsDismissable", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsDismissable = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsDismissable = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsDismissable);

        // Sheet.IsDismissable
        yield return new(
            "IsDismissable/1", "IsDismissable", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsDismissable = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsDismissable = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsDismissable);

        // Sheet.IsOpen
        yield return new(
            "IsOpen/0", "IsOpen", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsOpen = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsOpen = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsOpen);

        // Sheet.IsOpen
        yield return new(
            "IsOpen/1", "IsOpen", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsOpen = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsOpen = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsOpen);

        // SelectionSheet.ItemsSource
        yield return new(
            "ItemsSource/0", "ItemsSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = SampleData.Rows();",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemsSource = SampleData.Rows(); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemsSource);

        // SelectionSheet.ItemsSource
        yield return new(
            "ItemsSource/1", "ItemsSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemsSource = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemsSource);

        // SelectionSheet.ItemTemplate
        yield return new(
            "ItemTemplate/0", "ItemTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemTemplate);

        // SelectionSheet.ItemTemplate
        yield return new(
            "ItemTemplate/1", "ItemTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ItemTemplate);

        // Sheet.RestoreFocus
        yield return new(
            "RestoreFocus/0", "RestoreFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RestoreFocus = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RestoreFocus = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RestoreFocus);

        // Sheet.RestoreFocus
        yield return new(
            "RestoreFocus/1", "RestoreFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RestoreFocus = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RestoreFocus = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RestoreFocus);

        // SelectionSheet.SelectedItem
        yield return new(
            "SelectedItem/0", "SelectedItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).SelectedItem = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).SelectedItem);

        // SelectionSheet.SelectedItem
        yield return new(
            "SelectedItem/1", "SelectedItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).SelectedItem = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).SelectedItem);

        // Sheet.ShowHandle
        yield return new(
            "ShowHandle/0", "ShowHandle", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowHandle = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ShowHandle = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ShowHandle);

        // Sheet.ShowHandle
        yield return new(
            "ShowHandle/1", "ShowHandle", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowHandle = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ShowHandle = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ShowHandle);

        // Sheet.Title
        yield return new(
            "Title/0", "Title", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022Title sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Title = "Title sample"; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Title);

        // Sheet.Title
        yield return new(
            "Title/1", "Title", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Title = ""; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Title);

        // Sheet.Title
        yield return new(
            "Title/2", "Title", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Title = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Title);

        // Sheet.TrapFocus
        yield return new(
            "TrapFocus/0", "TrapFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrapFocus = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TrapFocus = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TrapFocus);

        // Sheet.TrapFocus
        yield return new(
            "TrapFocus/1", "TrapFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrapFocus = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TrapFocus = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TrapFocus);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ClipToBounds);

        // ContentControl.Content
        yield return new(
            "Content/0", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Content = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Content);

        // ContentControl.Content
        yield return new(
            "Content/1", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Content = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Content);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/0", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContentTemplate);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/1", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContentTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContentTemplate);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/0", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/1", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/2", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/3", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).HorizontalContentAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new SelectionSheet { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Primitives.SelectionSheet { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new SelectionSheet { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Primitives.SelectionSheet { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new SelectionSheet { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Primitives.SelectionSheet { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Parent);

        // ContentControl.Presenter
        yield return new(
            "Presenter/0", "Presenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Presenter;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Presenter);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/0", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/1", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/2", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/3", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).VerticalContentAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Primitives.SelectionSheet)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Primitives.SelectionSheet)instance;
        control.SelectionCommitted += (arg0, arg1) => log("SelectionCommitted");
        control.Closed += (arg0, arg1) => log("Closed");
        control.Opened += (arg0, arg1) => log("Opened");
        control.Opening += (arg0, arg1) => log("Opening");
        control.Closing += (arg0, arg1) => log("Closing");
        control.ClosedDetailed += (arg0, arg1) => log("ClosedDetailed");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
