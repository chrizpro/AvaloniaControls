// Editable consumer examples for AvaloniaControls.Kit.Controls.ContextMenu.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class ContextMenuCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.ContextMenu();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ActualThemeVariant);

        // SelectingItemsControl.AutoScrollToSelectedItem
        yield return new(
            "AutoScrollToSelectedItem/0", "AutoScrollToSelectedItem", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AutoScrollToSelectedItem = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).AutoScrollToSelectedItem = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).AutoScrollToSelectedItem);

        // SelectingItemsControl.AutoScrollToSelectedItem
        yield return new(
            "AutoScrollToSelectedItem/1", "AutoScrollToSelectedItem", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AutoScrollToSelectedItem = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).AutoScrollToSelectedItem = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).AutoScrollToSelectedItem);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Cursor);

        // ContextMenu.CustomPopupPlacementCallback
        yield return new(
            "CustomPopupPlacementCallback/0", "CustomPopupPlacementCallback", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CustomPopupPlacementCallback = parameters =\u003E { parameters.Offset = new Avalonia.Point(12, 12); };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).CustomPopupPlacementCallback = parameters => { parameters.Offset = new Avalonia.Point(12, 12); }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).CustomPopupPlacementCallback);

        // ContextMenu.CustomPopupPlacementCallback
        yield return new(
            "CustomPopupPlacementCallback/1", "CustomPopupPlacementCallback", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CustomPopupPlacementCallback = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).CustomPopupPlacementCallback = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).CustomPopupPlacementCallback);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DesiredSize);

        // ItemsControl.DisplayMemberBinding
        yield return new(
            "DisplayMemberBinding/0", "DisplayMemberBinding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DisplayMemberBinding = new Avalonia.Data.Binding(\u0022Name\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DisplayMemberBinding = new Avalonia.Data.Binding("Name"); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DisplayMemberBinding);

        // ItemsControl.DisplayMemberBinding
        yield return new(
            "DisplayMemberBinding/1", "DisplayMemberBinding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DisplayMemberBinding = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DisplayMemberBinding = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).DisplayMemberBinding);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalAlignment);

        // ContextMenu.HorizontalOffset
        yield return new(
            "HorizontalOffset/0", "HorizontalOffset", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalOffset = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalOffset = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).HorizontalOffset);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsMeasureValid);

        // MenuBase.IsOpen
        yield return new(
            "IsOpen/0", "IsOpen", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsOpen;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsOpen);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTabStop);

        // SelectingItemsControl.IsTextSearchEnabled
        yield return new(
            "IsTextSearchEnabled/0", "IsTextSearchEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTextSearchEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTextSearchEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTextSearchEnabled);

        // SelectingItemsControl.IsTextSearchEnabled
        yield return new(
            "IsTextSearchEnabled/1", "IsTextSearchEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTextSearchEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTextSearchEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsTextSearchEnabled);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).IsVisible);

        // ItemsControl.ItemContainerGenerator
        yield return new(
            "ItemContainerGenerator/0", "ItemContainerGenerator", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemContainerGenerator;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemContainerGenerator);

        // ItemsControl.ItemContainerTheme
        yield return new(
            "ItemContainerTheme/0", "ItemContainerTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemContainerTheme = new Avalonia.Styling.ControlTheme(typeof(Avalonia.Controls.Control)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemContainerTheme = new Avalonia.Styling.ControlTheme(typeof(Avalonia.Controls.Control)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemContainerTheme);

        // ItemsControl.ItemContainerTheme
        yield return new(
            "ItemContainerTheme/1", "ItemContainerTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemContainerTheme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemContainerTheme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemContainerTheme);

        // ItemsControl.ItemCount
        yield return new(
            "ItemCount/0", "ItemCount", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemCount;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemCount);

        // ItemsControl.Items
        yield return new(
            "Items/0", "Items", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Items;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Items);

        // ItemsControl.ItemsPanel
        yield return new(
            "ItemsPanel/0", "ItemsPanel", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsPanel = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Panel?\u003E(() =\u003E new Avalonia.Controls.WrapPanel());",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsPanel = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Panel?>(() => new Avalonia.Controls.WrapPanel()); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsPanel);

        // ItemsControl.ItemsPanelRoot
        yield return new(
            "ItemsPanelRoot/0", "ItemsPanelRoot", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemsPanelRoot;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsPanelRoot);

        // ItemsControl.ItemsSource
        yield return new(
            "ItemsSource/0", "ItemsSource", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null; control.Items.Clear(); control.ItemsSource = SampleData.Rows();",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsSource = null; ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Items.Clear(); ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsSource = SampleData.Rows(); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsSource);

        // ItemsControl.ItemsSource
        yield return new(
            "ItemsSource/1", "ItemsSource", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsSource = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsSource);

        // ItemsControl.ItemsView
        yield return new(
            "ItemsView/0", "ItemsView", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemsView;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemsView);

        // ItemsControl.ItemTemplate
        yield return new(
            "ItemTemplate/0", "ItemTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemTemplate);

        // ItemsControl.ItemTemplate
        yield return new(
            "ItemTemplate/1", "ItemTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ItemTemplate);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new ContextMenu { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.ContextMenu { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new ContextMenu { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.ContextMenu { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new ContextMenu { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.ContextMenu { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Parent);

        // ContextMenu.Placement
        yield return new(
            "Placement/0", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Pointer;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Pointer; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/1", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/2", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/3", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/4", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/5", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/6", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.AnchorAndGravity;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.AnchorAndGravity; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/7", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/8", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/9", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/10", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/11", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedTop;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedTop; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/12", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedBottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedBottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/13", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedTop;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedTop; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/14", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedBottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedBottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.Placement
        yield return new(
            "Placement/15", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Custom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement = global::Avalonia.Controls.PlacementMode.Custom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Placement);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/0", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.None; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/1", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/2", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/3", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.VerticalMask;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.VerticalMask; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/4", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/5", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/6", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/7", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/8", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/9", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/10", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.HorizontalMask;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.HorizontalMask; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementAnchor
        yield return new(
            "PlacementAnchor/11", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.AllMask;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.AllMask; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementAnchor);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/0", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.None; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/1", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideX;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideX; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/2", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideY;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideY; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/3", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipX;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipX; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/4", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipY;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipY; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/5", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeX;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeX; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/6", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeY;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeY; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/7", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.All;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.All; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementConstraintAdjustment);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/0", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.None; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/1", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/2", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/3", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/4", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/5", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/6", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/7", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementGravity
        yield return new(
            "PlacementGravity/8", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementGravity);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/0", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Pointer;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Pointer; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/1", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/2", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/3", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/4", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/5", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/6", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.AnchorAndGravity;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.AnchorAndGravity; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/7", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/8", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/9", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/10", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/11", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedTop;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedTop; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/12", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedBottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedBottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/13", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedTop;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedTop; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/14", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedBottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedBottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementMode
        yield return new(
            "PlacementMode/15", "PlacementMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementMode = global::Avalonia.Controls.PlacementMode.Custom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode = global::Avalonia.Controls.PlacementMode.Custom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementMode);

        // ContextMenu.PlacementRect
        yield return new(
            "PlacementRect/0", "PlacementRect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementRect = new Avalonia.Rect(0, 0, 100, 50);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementRect = new Avalonia.Rect(0, 0, 100, 50); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementRect);

        // ContextMenu.PlacementRect
        yield return new(
            "PlacementRect/1", "PlacementRect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementRect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementRect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementRect);

        // ContextMenu.PlacementTarget
        yield return new(
            "PlacementTarget/0", "PlacementTarget", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementTarget = new Avalonia.Controls.TextBox { Text = \u0022Target control\u0022 };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementTarget = new Avalonia.Controls.TextBox { Text = "Target control" }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementTarget);

        // ContextMenu.PlacementTarget
        yield return new(
            "PlacementTarget/1", "PlacementTarget", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementTarget = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementTarget = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).PlacementTarget);

        // ItemsControl.Presenter
        yield return new(
            "Presenter/0", "Presenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Presenter;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Presenter);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Resources);

        // SelectingItemsControl.SelectedIndex
        yield return new(
            "SelectedIndex/0", "SelectedIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedIndex);

        // SelectingItemsControl.SelectedItem
        yield return new(
            "SelectedItem/0", "SelectedItem", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedItem = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedItem);

        // SelectingItemsControl.SelectedItem
        yield return new(
            "SelectedItem/1", "SelectedItem", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedItem = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedItem);

        // SelectingItemsControl.SelectedValue
        yield return new(
            "SelectedValue/0", "SelectedValue", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedValue = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValue = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValue);

        // SelectingItemsControl.SelectedValue
        yield return new(
            "SelectedValue/1", "SelectedValue", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedValue = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValue = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValue);

        // SelectingItemsControl.SelectedValueBinding
        yield return new(
            "SelectedValueBinding/0", "SelectedValueBinding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedValueBinding = new Avalonia.Data.Binding(\u0022Name\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValueBinding = new Avalonia.Data.Binding("Name"); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValueBinding);

        // SelectingItemsControl.SelectedValueBinding
        yield return new(
            "SelectedValueBinding/1", "SelectedValueBinding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedValueBinding = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValueBinding = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).SelectedValueBinding);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalAlignment);

        // ContextMenu.VerticalOffset
        yield return new(
            "VerticalOffset/0", "VerticalOffset", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalOffset = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalOffset = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).VerticalOffset);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).Width);

        // ContextMenu.WindowManagerAddShadowHint
        yield return new(
            "WindowManagerAddShadowHint/0", "WindowManagerAddShadowHint", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.WindowManagerAddShadowHint = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WindowManagerAddShadowHint = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WindowManagerAddShadowHint);

        // ContextMenu.WindowManagerAddShadowHint
        yield return new(
            "WindowManagerAddShadowHint/1", "WindowManagerAddShadowHint", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.WindowManagerAddShadowHint = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WindowManagerAddShadowHint = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WindowManagerAddShadowHint);

        // SelectingItemsControl.WrapSelection
        yield return new(
            "WrapSelection/0", "WrapSelection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.WrapSelection = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WrapSelection = true; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WrapSelection);

        // SelectingItemsControl.WrapSelection
        yield return new(
            "WrapSelection/1", "WrapSelection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.WrapSelection = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WrapSelection = false; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).WrapSelection);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.ContextMenu)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.ContextMenu)instance;
        control.SelectionChanged += (arg0, arg1) => log("SelectionChanged");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
