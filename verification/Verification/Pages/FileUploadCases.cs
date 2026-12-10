// Editable consumer examples for AvaloniaControls.Kit.Controls.FileUpload.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class FileUploadCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.FileUpload();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // FileUpload.Accept
        yield return new(
            "Accept/0", "Accept", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Accept = \u0022Accept sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Accept = "Accept sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Accept);

        // FileUpload.Accept
        yield return new(
            "Accept/1", "Accept", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Accept = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Accept = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Accept);

        // FileUpload.Accept
        yield return new(
            "Accept/2", "Accept", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Accept = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Accept = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Accept);

        // FileUpload.AllowDrop
        yield return new(
            "AllowDrop/0", "AllowDrop", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowDrop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowDrop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowDrop);

        // FileUpload.AllowDrop
        yield return new(
            "AllowDrop/1", "AllowDrop", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowDrop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowDrop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowDrop);

        // FileUpload.AllowMultiple
        yield return new(
            "AllowMultiple/0", "AllowMultiple", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowMultiple = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowMultiple = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowMultiple);

        // FileUpload.AllowMultiple
        yield return new(
            "AllowMultiple/1", "AllowMultiple", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowMultiple = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowMultiple = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).AllowMultiple);

        // FileUpload.BrowseText
        yield return new(
            "BrowseText/0", "BrowseText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BrowseText = \u0022Sample text for BrowseText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BrowseText = "Sample text for BrowseText"; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BrowseText);

        // FileUpload.BrowseText
        yield return new(
            "BrowseText/1", "BrowseText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BrowseText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BrowseText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BrowseText);

        // FileUpload.Description
        yield return new(
            "Description/0", "Description", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Description = \u0022Description sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Description = "Description sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Description);

        // FileUpload.Description
        yield return new(
            "Description/1", "Description", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Description = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Description = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Description);

        // FileUpload.Description
        yield return new(
            "Description/2", "Description", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Description = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Description = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Description);

        // FileUpload.Files
        yield return new(
            "Files/0", "Files", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Files;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Files);

        // FileUpload.Hint
        yield return new(
            "Hint/0", "Hint", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Hint;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Hint);

        // FileUpload.IsCompact
        yield return new(
            "IsCompact/0", "IsCompact", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsCompact = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsCompact = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsCompact);

        // FileUpload.IsCompact
        yield return new(
            "IsCompact/1", "IsCompact", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsCompact = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsCompact = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsCompact);

        // FileUpload.IsReadOnly
        yield return new(
            "IsReadOnly/0", "IsReadOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsReadOnly = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsReadOnly);

        // FileUpload.IsReadOnly
        yield return new(
            "IsReadOnly/1", "IsReadOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsReadOnly = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsReadOnly);

        // FileUpload.MaxFiles
        yield return new(
            "MaxFiles/0", "MaxFiles", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxFiles = 10;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxFiles = 10; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxFiles);

        // FileUpload.MaxFileSize
        yield return new(
            "MaxFileSize/0", "MaxFileSize", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxFileSize = 1048576L;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxFileSize = 1048576L; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxFileSize);

        // FileUpload.MinFileSize
        yield return new(
            "MinFileSize/0", "MinFileSize", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinFileSize = 10L;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MinFileSize = 10L; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MinFileSize);

        // FileUpload.RemoveCommand
        yield return new(
            "RemoveCommand/0", "RemoveCommand", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.RemoveCommand;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RemoveCommand);

        // FileUpload.Title
        yield return new(
            "Title/0", "Title", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022Title sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Title = "Title sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Title);

        // FileUpload.Title
        yield return new(
            "Title/1", "Title", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Title = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Title);

        // FileUpload.Title
        yield return new(
            "Title/2", "Title", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Title = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Title);

        // FileUpload.ValidateFile
        yield return new(
            "ValidateFile/0", "ValidateFile", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValidateFile = (arg0) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ValidateFile = (arg0) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ValidateFile);

        // FileUpload.ValidateFile
        yield return new(
            "ValidateFile/1", "ValidateFile", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValidateFile = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ValidateFile = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ValidateFile);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new FileUpload { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.FileUpload { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new FileUpload { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.FileUpload { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new FileUpload { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.FileUpload { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Parent);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.FileUpload)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.FileUpload)instance;
        control.FilesAdded += (arg0, arg1) => log("FilesAdded");
        control.FileRejected += (arg0, arg1) => log("FileRejected");
        control.FileRemoved += (arg0, arg1) => log("FileRemoved");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
