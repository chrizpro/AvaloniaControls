// Editable consumer examples for AvaloniaControls.Kit.Controls.DataGridSummaryPresenter.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class DataGridSummaryPresenterCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter();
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
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ActualThemeVariant);

        // StackPanel.AreHorizontalSnapPointsRegular
        yield return new(
            "AreHorizontalSnapPointsRegular/0", "AreHorizontalSnapPointsRegular", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AreHorizontalSnapPointsRegular = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreHorizontalSnapPointsRegular = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreHorizontalSnapPointsRegular);

        // StackPanel.AreHorizontalSnapPointsRegular
        yield return new(
            "AreHorizontalSnapPointsRegular/1", "AreHorizontalSnapPointsRegular", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AreHorizontalSnapPointsRegular = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreHorizontalSnapPointsRegular = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreHorizontalSnapPointsRegular);

        // StackPanel.AreVerticalSnapPointsRegular
        yield return new(
            "AreVerticalSnapPointsRegular/0", "AreVerticalSnapPointsRegular", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AreVerticalSnapPointsRegular = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreVerticalSnapPointsRegular = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreVerticalSnapPointsRegular);

        // StackPanel.AreVerticalSnapPointsRegular
        yield return new(
            "AreVerticalSnapPointsRegular/1", "AreVerticalSnapPointsRegular", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AreVerticalSnapPointsRegular = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreVerticalSnapPointsRegular = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).AreVerticalSnapPointsRegular);

        // Panel.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Background);

        // Panel.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Background);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Bounds);

        // Panel.Children
        yield return new(
            "Children/0", "Children", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Children;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Children);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ContextMenu);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).FocusAdorner);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsInitialized);

        // Panel.IsItemsHost
        yield return new(
            "IsItemsHost/0", "IsItemsHost", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsItemsHost;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsItemsHost);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new DataGridSummaryPresenter { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new DataGridSummaryPresenter { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new DataGridSummaryPresenter { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).OpacityMask);

        // StackPanel.Orientation
        yield return new(
            "Orientation/0", "Orientation", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Orientation = global::Avalonia.Layout.Orientation.Horizontal;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Orientation = global::Avalonia.Layout.Orientation.Horizontal; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Orientation);

        // StackPanel.Orientation
        yield return new(
            "Orientation/1", "Orientation", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Orientation = global::Avalonia.Layout.Orientation.Vertical;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Orientation = global::Avalonia.Layout.Orientation.Vertical; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Orientation);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Parent);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Resources);

        // StackPanel.Spacing
        yield return new(
            "Spacing/0", "Spacing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Spacing = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Spacing = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Spacing);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Tag);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.DataGridSummaryPresenter)instance;
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
