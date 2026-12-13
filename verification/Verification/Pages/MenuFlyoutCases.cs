// Editable consumer examples for AvaloniaControls.Kit.Controls.MenuFlyout.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class MenuFlyoutCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.MenuFlyout();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // PopupFlyoutBase.CustomPopupPlacementCallback
        yield return new(
            "CustomPopupPlacementCallback/0", "CustomPopupPlacementCallback", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CustomPopupPlacementCallback = parameters =\u003E { parameters.Offset = new Avalonia.Point(12, 12); };",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).CustomPopupPlacementCallback = parameters => { parameters.Offset = new Avalonia.Point(12, 12); }; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).CustomPopupPlacementCallback);

        // PopupFlyoutBase.CustomPopupPlacementCallback
        yield return new(
            "CustomPopupPlacementCallback/1", "CustomPopupPlacementCallback", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CustomPopupPlacementCallback = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).CustomPopupPlacementCallback = null; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).CustomPopupPlacementCallback);

        // MenuFlyout.FlyoutPresenterClasses
        yield return new(
            "FlyoutPresenterClasses/0", "FlyoutPresenterClasses", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.FlyoutPresenterClasses;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).FlyoutPresenterClasses);

        // MenuFlyout.FlyoutPresenterTheme
        yield return new(
            "FlyoutPresenterTheme/0", "FlyoutPresenterTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlyoutPresenterTheme = new Avalonia.Styling.ControlTheme(typeof(global::AvaloniaControls.Kit.Controls.MenuFlyout)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).FlyoutPresenterTheme = new Avalonia.Styling.ControlTheme(typeof(global::AvaloniaControls.Kit.Controls.MenuFlyout)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).FlyoutPresenterTheme);

        // MenuFlyout.FlyoutPresenterTheme
        yield return new(
            "FlyoutPresenterTheme/1", "FlyoutPresenterTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlyoutPresenterTheme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).FlyoutPresenterTheme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).FlyoutPresenterTheme);

        // PopupFlyoutBase.HorizontalOffset
        yield return new(
            "HorizontalOffset/0", "HorizontalOffset", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalOffset = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).HorizontalOffset = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).HorizontalOffset);

        // FlyoutBase.IsOpen
        yield return new(
            "IsOpen/0", "IsOpen", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsOpen;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).IsOpen);

        // MenuFlyout.ItemContainerTheme
        yield return new(
            "ItemContainerTheme/0", "ItemContainerTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemContainerTheme = new Avalonia.Styling.ControlTheme(typeof(Avalonia.Controls.Control)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemContainerTheme = new Avalonia.Styling.ControlTheme(typeof(Avalonia.Controls.Control)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemContainerTheme);

        // MenuFlyout.ItemContainerTheme
        yield return new(
            "ItemContainerTheme/1", "ItemContainerTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemContainerTheme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemContainerTheme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemContainerTheme);

        // MenuFlyout.Items
        yield return new(
            "Items/0", "Items", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Items;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Items);

        // MenuFlyout.ItemsSource
        yield return new(
            "ItemsSource/0", "ItemsSource", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null; control.Items.Clear(); control.ItemsSource = new Avalonia.Controls.MenuItem[] { new Avalonia.Controls.MenuItem { Header = \u0022First action\u0022 }, new Avalonia.Controls.MenuItem { Header = \u0022Second action\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemsSource = null; ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Items.Clear(); ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemsSource = new Avalonia.Controls.MenuItem[] { new Avalonia.Controls.MenuItem { Header = "First action" }, new Avalonia.Controls.MenuItem { Header = "Second action" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemsSource);

        // MenuFlyout.ItemsSource
        yield return new(
            "ItemsSource/1", "ItemsSource", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemsSource = null; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemsSource);

        // MenuFlyout.ItemTemplate
        yield return new(
            "ItemTemplate/0", "ItemTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemTemplate);

        // MenuFlyout.ItemTemplate
        yield return new(
            "ItemTemplate/1", "ItemTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ItemTemplate);

        // PopupFlyoutBase.OverlayDismissEventPassThrough
        yield return new(
            "OverlayDismissEventPassThrough/0", "OverlayDismissEventPassThrough", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OverlayDismissEventPassThrough = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayDismissEventPassThrough = true; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayDismissEventPassThrough);

        // PopupFlyoutBase.OverlayDismissEventPassThrough
        yield return new(
            "OverlayDismissEventPassThrough/1", "OverlayDismissEventPassThrough", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OverlayDismissEventPassThrough = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayDismissEventPassThrough = false; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayDismissEventPassThrough);

        // PopupFlyoutBase.OverlayInputPassThroughElement
        yield return new(
            "OverlayInputPassThroughElement/0", "OverlayInputPassThroughElement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OverlayInputPassThroughElement = new Avalonia.Controls.TextBox { Text = \u0022Target control\u0022 };",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayInputPassThroughElement = new Avalonia.Controls.TextBox { Text = "Target control" }; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayInputPassThroughElement);

        // PopupFlyoutBase.OverlayInputPassThroughElement
        yield return new(
            "OverlayInputPassThroughElement/1", "OverlayInputPassThroughElement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OverlayInputPassThroughElement = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayInputPassThroughElement = null; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).OverlayInputPassThroughElement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/0", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Pointer;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Pointer; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/1", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/2", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/3", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/4", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/5", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/6", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.AnchorAndGravity;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.AnchorAndGravity; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/7", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/8", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.TopEdgeAlignedRight; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/9", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/10", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/11", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedTop;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedTop; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/12", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedBottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.LeftEdgeAlignedBottom; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/13", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedTop;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedTop; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/14", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedBottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.RightEdgeAlignedBottom; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.Placement
        yield return new(
            "Placement/15", "Placement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placement = global::Avalonia.Controls.PlacementMode.Custom;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement = global::Avalonia.Controls.PlacementMode.Custom; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Placement);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/0", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.None; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/1", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/2", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/3", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.VerticalMask;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.VerticalMask; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/4", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/5", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/6", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/7", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/8", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.TopRight; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/9", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.BottomRight; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/10", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.HorizontalMask;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.HorizontalMask; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementAnchor
        yield return new(
            "PlacementAnchor/11", "PlacementAnchor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.AllMask;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor = global::Avalonia.Controls.Primitives.PopupPositioning.PopupAnchor.AllMask; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementAnchor);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/0", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.None; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/1", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideX;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideX; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/2", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideY;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.SlideY; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/3", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipX;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipX; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/4", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipY;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.FlipY; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/5", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeX;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeX; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/6", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeY;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.ResizeY; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementConstraintAdjustment
        yield return new(
            "PlacementConstraintAdjustment/7", "PlacementConstraintAdjustment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.All;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment = global::Avalonia.Controls.Primitives.PopupPositioning.PopupPositionerConstraintAdjustment.All; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementConstraintAdjustment);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/0", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.None; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/1", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/2", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/3", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/4", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/5", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/6", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/7", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.TopRight; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.PlacementGravity
        yield return new(
            "PlacementGravity/8", "PlacementGravity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity = global::Avalonia.Controls.Primitives.PopupPositioning.PopupGravity.BottomRight; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).PlacementGravity);

        // PopupFlyoutBase.ShowMode
        yield return new(
            "ShowMode/0", "ShowMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowMode = global::Avalonia.Controls.FlyoutShowMode.Standard;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ShowMode = global::Avalonia.Controls.FlyoutShowMode.Standard; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ShowMode);

        // PopupFlyoutBase.ShowMode
        yield return new(
            "ShowMode/1", "ShowMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowMode = global::Avalonia.Controls.FlyoutShowMode.Transient;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ShowMode = global::Avalonia.Controls.FlyoutShowMode.Transient; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ShowMode);

        // PopupFlyoutBase.ShowMode
        yield return new(
            "ShowMode/2", "ShowMode", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowMode = global::Avalonia.Controls.FlyoutShowMode.TransientWithDismissOnPointerMoveAway;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ShowMode = global::Avalonia.Controls.FlyoutShowMode.TransientWithDismissOnPointerMoveAway; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).ShowMode);

        // FlyoutBase.Target
        yield return new(
            "Target/0", "Target", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Target;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).Target);

        // PopupFlyoutBase.VerticalOffset
        yield return new(
            "VerticalOffset/0", "VerticalOffset", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalOffset = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).VerticalOffset = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.MenuFlyout)o).VerticalOffset);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.MenuFlyout)instance;
    }
}
