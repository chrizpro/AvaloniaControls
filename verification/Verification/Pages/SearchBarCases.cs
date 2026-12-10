// Editable consumer examples for AvaloniaControls.Kit.Controls.SearchBar.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class SearchBarCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.SearchBar();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // TextField.CharacterCountText
        yield return new(
            "CharacterCountText/0", "CharacterCountText", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.CharacterCountText;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CharacterCountText);

        // TextField.ErrorText
        yield return new(
            "ErrorText/0", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022Sample text for ErrorText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ErrorText = "Sample text for ErrorText"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ErrorText);

        // TextField.ErrorText
        yield return new(
            "ErrorText/1", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ErrorText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ErrorText);

        // TextField.ErrorText
        yield return new(
            "ErrorText/2", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ErrorText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ErrorText);

        // TextField.HelperText
        yield return new(
            "HelperText/0", "HelperText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = \u0022Sample text for HelperText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HelperText = "Sample text for HelperText"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HelperText);

        // TextField.HelperText
        yield return new(
            "HelperText/1", "HelperText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HelperText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HelperText);

        // TextField.HelperText
        yield return new(
            "HelperText/2", "HelperText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HelperText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HelperText);

        // TextField.IsClearable
        yield return new(
            "IsClearable/0", "IsClearable", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsClearable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsClearable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsClearable);

        // TextField.IsClearable
        yield return new(
            "IsClearable/1", "IsClearable", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsClearable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsClearable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsClearable);

        // TextField.IsPassword
        yield return new(
            "IsPassword/0", "IsPassword", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsPassword = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPassword = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPassword);

        // TextField.IsPassword
        yield return new(
            "IsPassword/1", "IsPassword", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsPassword = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPassword = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPassword);

        // TextField.IsPasswordRevealed
        yield return new(
            "IsPasswordRevealed/0", "IsPasswordRevealed", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsPasswordRevealed = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPasswordRevealed = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPasswordRevealed);

        // TextField.IsPasswordRevealed
        yield return new(
            "IsPasswordRevealed/1", "IsPasswordRevealed", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsPasswordRevealed = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPasswordRevealed = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPasswordRevealed);

        // TextField.IsRequired
        yield return new(
            "IsRequired/0", "IsRequired", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsRequired = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsRequired = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsRequired);

        // TextField.IsRequired
        yield return new(
            "IsRequired/1", "IsRequired", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsRequired = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsRequired = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsRequired);

        // TextField.Label
        yield return new(
            "Label/0", "Label", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = \u0022Label sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Label = "Label sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Label);

        // TextField.Label
        yield return new(
            "Label/1", "Label", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Label = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Label);

        // TextField.Label
        yield return new(
            "Label/2", "Label", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Label = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Label);

        // TextField.LeadingContent
        yield return new(
            "LeadingContent/0", "LeadingContent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LeadingContent = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContent = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContent);

        // TextField.LeadingContent
        yield return new(
            "LeadingContent/1", "LeadingContent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LeadingContent = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContent = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContent);

        // TextField.LeadingContentTemplate
        yield return new(
            "LeadingContentTemplate/0", "LeadingContentTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LeadingContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContentTemplate);

        // TextField.LeadingContentTemplate
        yield return new(
            "LeadingContentTemplate/1", "LeadingContentTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LeadingContentTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContentTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LeadingContentTemplate);

        // TextField.Mask
        yield return new(
            "Mask/0", "Mask", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mask = \u0022Mask sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Mask = "Mask sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Mask);

        // TextField.Mask
        yield return new(
            "Mask/1", "Mask", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mask = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Mask = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Mask);

        // TextField.Mask
        yield return new(
            "Mask/2", "Mask", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Mask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Mask);

        // TextField.RequiredMarker
        yield return new(
            "RequiredMarker/0", "RequiredMarker", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RequiredMarker = \u0022RequiredMarker sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RequiredMarker = "RequiredMarker sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RequiredMarker);

        // TextField.RequiredMarker
        yield return new(
            "RequiredMarker/1", "RequiredMarker", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RequiredMarker = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RequiredMarker = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RequiredMarker);

        // TextField.ReserveHelperSpace
        yield return new(
            "ReserveHelperSpace/0", "ReserveHelperSpace", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ReserveHelperSpace = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ReserveHelperSpace = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ReserveHelperSpace);

        // TextField.ReserveHelperSpace
        yield return new(
            "ReserveHelperSpace/1", "ReserveHelperSpace", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ReserveHelperSpace = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ReserveHelperSpace = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ReserveHelperSpace);

        // TextField.ShowCharacterCount
        yield return new(
            "ShowCharacterCount/0", "ShowCharacterCount", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowCharacterCount = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowCharacterCount = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowCharacterCount);

        // TextField.ShowCharacterCount
        yield return new(
            "ShowCharacterCount/1", "ShowCharacterCount", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowCharacterCount = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowCharacterCount = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowCharacterCount);

        // TextField.ShowRevealButton
        yield return new(
            "ShowRevealButton/0", "ShowRevealButton", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowRevealButton = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowRevealButton = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowRevealButton);

        // TextField.ShowRevealButton
        yield return new(
            "ShowRevealButton/1", "ShowRevealButton", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowRevealButton = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowRevealButton = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ShowRevealButton);

        // TextField.Size
        yield return new(
            "Size/0", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Small;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Small; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Size);

        // TextField.Size
        yield return new(
            "Size/1", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Size);

        // TextField.Size
        yield return new(
            "Size/2", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Large;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Large; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Size);

        // TextField.SubmitOnEnter
        yield return new(
            "SubmitOnEnter/0", "SubmitOnEnter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SubmitOnEnter = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SubmitOnEnter = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SubmitOnEnter);

        // TextField.SubmitOnEnter
        yield return new(
            "SubmitOnEnter/1", "SubmitOnEnter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SubmitOnEnter = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SubmitOnEnter = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SubmitOnEnter);

        // TextField.TrailingContent
        yield return new(
            "TrailingContent/0", "TrailingContent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrailingContent = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContent = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContent);

        // TextField.TrailingContent
        yield return new(
            "TrailingContent/1", "TrailingContent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrailingContent = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContent = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContent);

        // TextField.TrailingContentTemplate
        yield return new(
            "TrailingContentTemplate/0", "TrailingContentTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrailingContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContentTemplate);

        // TextField.TrailingContentTemplate
        yield return new(
            "TrailingContentTemplate/1", "TrailingContentTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrailingContentTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContentTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TrailingContentTemplate);

        // TextField.UnmaskedText
        yield return new(
            "UnmaskedText/0", "UnmaskedText", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.UnmaskedText;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UnmaskedText);

        // TextField.Variant
        yield return new(
            "Variant/0", "Variant", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Outlined;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Outlined; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Variant);

        // TextField.Variant
        yield return new(
            "Variant/1", "Variant", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Filled;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Filled; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Variant);

        // TextField.Variant
        yield return new(
            "Variant/2", "Variant", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Flushed;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Flushed; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Variant);

        // TextBox.AcceptsReturn
        yield return new(
            "AcceptsReturn/0", "AcceptsReturn", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AcceptsReturn = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsReturn = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsReturn);

        // TextBox.AcceptsReturn
        yield return new(
            "AcceptsReturn/1", "AcceptsReturn", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AcceptsReturn = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsReturn = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsReturn);

        // TextBox.AcceptsTab
        yield return new(
            "AcceptsTab/0", "AcceptsTab", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AcceptsTab = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsTab = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsTab);

        // TextBox.AcceptsTab
        yield return new(
            "AcceptsTab/1", "AcceptsTab", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AcceptsTab = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsTab = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).AcceptsTab);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Bounds);

        // TextBox.CanCopy
        yield return new(
            "CanCopy/0", "CanCopy", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.CanCopy;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CanCopy);

        // TextBox.CanCut
        yield return new(
            "CanCut/0", "CanCut", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.CanCut;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CanCut);

        // TextBox.CanPaste
        yield return new(
            "CanPaste/0", "CanPaste", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.CanPaste;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CanPaste);

        // TextBox.CanRedo
        yield return new(
            "CanRedo/0", "CanRedo", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.CanRedo;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CanRedo);

        // TextBox.CanUndo
        yield return new(
            "CanUndo/0", "CanUndo", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.CanUndo;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CanUndo);

        // TextBox.CaretBlinkInterval
        yield return new(
            "CaretBlinkInterval/0", "CaretBlinkInterval", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CaretBlinkInterval = TimeSpan.FromMilliseconds(800);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretBlinkInterval = TimeSpan.FromMilliseconds(800); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretBlinkInterval);

        // TextBox.CaretBrush
        yield return new(
            "CaretBrush/0", "CaretBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CaretBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretBrush);

        // TextBox.CaretBrush
        yield return new(
            "CaretBrush/1", "CaretBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CaretBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretBrush);

        // TextBox.CaretIndex
        yield return new(
            "CaretIndex/0", "CaretIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CaretIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CaretIndex);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Classes);

        // TextBox.ClearSelectionOnLostFocus
        yield return new(
            "ClearSelectionOnLostFocus/0", "ClearSelectionOnLostFocus", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClearSelectionOnLostFocus = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClearSelectionOnLostFocus = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClearSelectionOnLostFocus);

        // TextBox.ClearSelectionOnLostFocus
        yield return new(
            "ClearSelectionOnLostFocus/1", "ClearSelectionOnLostFocus", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClearSelectionOnLostFocus = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClearSelectionOnLostFocus = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClearSelectionOnLostFocus);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalAlignment);

        // TextBox.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/0", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment);

        // TextBox.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/1", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment);

        // TextBox.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/2", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment);

        // TextBox.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/3", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).HorizontalContentAlignment);

        // TextBox.InnerLeftContent
        yield return new(
            "InnerLeftContent/0", "InnerLeftContent", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.InnerLeftContent = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerLeftContent = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerLeftContent);

        // TextBox.InnerLeftContent
        yield return new(
            "InnerLeftContent/1", "InnerLeftContent", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.InnerLeftContent = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerLeftContent = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerLeftContent);

        // TextBox.InnerRightContent
        yield return new(
            "InnerRightContent/0", "InnerRightContent", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.InnerRightContent = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerRightContent = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerRightContent);

        // TextBox.InnerRightContent
        yield return new(
            "InnerRightContent/1", "InnerRightContent", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.InnerRightContent = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerRightContent = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).InnerRightContent);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsHitTestVisible);

        // TextBox.IsInactiveSelectionHighlightEnabled
        yield return new(
            "IsInactiveSelectionHighlightEnabled/0", "IsInactiveSelectionHighlightEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsInactiveSelectionHighlightEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsInactiveSelectionHighlightEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsInactiveSelectionHighlightEnabled);

        // TextBox.IsInactiveSelectionHighlightEnabled
        yield return new(
            "IsInactiveSelectionHighlightEnabled/1", "IsInactiveSelectionHighlightEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsInactiveSelectionHighlightEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsInactiveSelectionHighlightEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsInactiveSelectionHighlightEnabled);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsPointerOver);

        // TextBox.IsReadOnly
        yield return new(
            "IsReadOnly/0", "IsReadOnly", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsReadOnly = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsReadOnly);

        // TextBox.IsReadOnly
        yield return new(
            "IsReadOnly/1", "IsReadOnly", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsReadOnly = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsReadOnly);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsTabStop);

        // TextBox.IsUndoEnabled
        yield return new(
            "IsUndoEnabled/0", "IsUndoEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsUndoEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsUndoEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsUndoEnabled);

        // TextBox.IsUndoEnabled
        yield return new(
            "IsUndoEnabled/1", "IsUndoEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsUndoEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsUndoEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsUndoEnabled);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).KeyBindings);

        // TextBox.LetterSpacing
        yield return new(
            "LetterSpacing/0", "LetterSpacing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LetterSpacing = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LetterSpacing = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LetterSpacing);

        // TextBox.LineHeight
        yield return new(
            "LineHeight/0", "LineHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LineHeight = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LineHeight = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).LineHeight);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxHeight);

        // TextBox.MaxLength
        yield return new(
            "MaxLength/0", "MaxLength", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxLength = 10;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxLength = 10; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxLength);

        // TextBox.MaxLines
        yield return new(
            "MaxLines/0", "MaxLines", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxLines = 10;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxLines = 10; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxLines);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MinHeight);

        // TextBox.MinLines
        yield return new(
            "MinLines/0", "MinLines", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinLines = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MinLines = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MinLines);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new SearchBar { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.SearchBar { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new SearchBar { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.SearchBar { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new SearchBar { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.SearchBar { Name = null }));

        // TextBox.NewLine
        yield return new(
            "NewLine/0", "NewLine", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.NewLine = \u0022NewLine sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).NewLine = "NewLine sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).NewLine);

        // TextBox.NewLine
        yield return new(
            "NewLine/1", "NewLine", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.NewLine = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).NewLine = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).NewLine);

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Parent);

        // TextBox.PasswordChar
        yield return new(
            "PasswordChar/0", "PasswordChar", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PasswordChar = \u0027*\u0027;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).PasswordChar = '*'; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).PasswordChar);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Resources);

        // TextBox.RevealPassword
        yield return new(
            "RevealPassword/0", "RevealPassword", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RevealPassword = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RevealPassword = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RevealPassword);

        // TextBox.RevealPassword
        yield return new(
            "RevealPassword/1", "RevealPassword", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RevealPassword = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RevealPassword = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).RevealPassword);

        // TextBox.SelectedText
        yield return new(
            "SelectedText/0", "SelectedText", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedText = \u0022Sample text for SelectedText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectedText = "Sample text for SelectedText"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectedText);

        // TextBox.SelectedText
        yield return new(
            "SelectedText/1", "SelectedText", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectedText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectedText);

        // TextBox.SelectedText
        yield return new(
            "SelectedText/2", "SelectedText", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectedText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectedText);

        // TextBox.SelectionBrush
        yield return new(
            "SelectionBrush/0", "SelectionBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionBrush);

        // TextBox.SelectionBrush
        yield return new(
            "SelectionBrush/1", "SelectionBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionBrush);

        // TextBox.SelectionEnd
        yield return new(
            "SelectionEnd/0", "SelectionEnd", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionEnd = 3;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionEnd = 3; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionEnd);

        // TextBox.SelectionForegroundBrush
        yield return new(
            "SelectionForegroundBrush/0", "SelectionForegroundBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionForegroundBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionForegroundBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionForegroundBrush);

        // TextBox.SelectionForegroundBrush
        yield return new(
            "SelectionForegroundBrush/1", "SelectionForegroundBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionForegroundBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionForegroundBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionForegroundBrush);

        // TextBox.SelectionStart
        yield return new(
            "SelectionStart/0", "SelectionStart", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionStart = 3;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionStart = 3; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).SelectionStart);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TemplatedParent);

        // TextBox.Text
        yield return new(
            "Text/0", "Text", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Text = \u0022Sample text for Text\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Text = "Sample text for Text"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Text);

        // TextBox.Text
        yield return new(
            "Text/1", "Text", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Text = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Text = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Text);

        // TextBox.Text
        yield return new(
            "Text/2", "Text", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Text = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Text = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Text);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/0", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/1", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/2", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/3", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.Start;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.Start; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/4", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.End;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.End; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/5", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.DetectFromContent;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.DetectFromContent; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextAlignment
        yield return new(
            "TextAlignment/6", "TextAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextAlignment = global::Avalonia.Media.TextAlignment.Justify;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment = global::Avalonia.Media.TextAlignment.Justify; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextAlignment);

        // TextBox.TextWrapping
        yield return new(
            "TextWrapping/0", "TextWrapping", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextWrapping = global::Avalonia.Media.TextWrapping.NoWrap;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextWrapping = global::Avalonia.Media.TextWrapping.NoWrap; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextWrapping);

        // TextBox.TextWrapping
        yield return new(
            "TextWrapping/1", "TextWrapping", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextWrapping = global::Avalonia.Media.TextWrapping.Wrap;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextWrapping = global::Avalonia.Media.TextWrapping.Wrap; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextWrapping);

        // TextBox.TextWrapping
        yield return new(
            "TextWrapping/2", "TextWrapping", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TextWrapping = global::Avalonia.Media.TextWrapping.WrapWithOverflow;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextWrapping = global::Avalonia.Media.TextWrapping.WrapWithOverflow; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).TextWrapping);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Transitions);

        // TextBox.UndoLimit
        yield return new(
            "UndoLimit/0", "UndoLimit", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UndoLimit = 3;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UndoLimit = 3; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UndoLimit);

        // TextBox.UseFloatingWatermark
        yield return new(
            "UseFloatingWatermark/0", "UseFloatingWatermark", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseFloatingWatermark = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseFloatingWatermark = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseFloatingWatermark);

        // TextBox.UseFloatingWatermark
        yield return new(
            "UseFloatingWatermark/1", "UseFloatingWatermark", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseFloatingWatermark = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseFloatingWatermark = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseFloatingWatermark);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalAlignment);

        // TextBox.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/0", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment);

        // TextBox.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/1", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment);

        // TextBox.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/2", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment);

        // TextBox.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/3", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).VerticalContentAlignment);

        // TextBox.Watermark
        yield return new(
            "Watermark/0", "Watermark", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Watermark = \u0022Watermark sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Watermark = "Watermark sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Watermark);

        // TextBox.Watermark
        yield return new(
            "Watermark/1", "Watermark", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Watermark = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Watermark = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Watermark);

        // TextBox.Watermark
        yield return new(
            "Watermark/2", "Watermark", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Watermark = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Watermark = null; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Watermark);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.SearchBar)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.SearchBar)instance;
        control.TextCleared += (arg0, arg1) => log("TextCleared");
        control.Submitted += (arg0, arg1) => log("Submitted");
        control.RevealChanged += (arg0, arg1) => log("RevealChanged");
        control.TextChanged += (arg0, arg1) => log("TextChanged");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
