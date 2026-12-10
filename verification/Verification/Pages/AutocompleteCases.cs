// Editable consumer examples for AvaloniaControls.Kit.Controls.Autocomplete.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class AutocompleteCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.Autocomplete();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // Autocomplete.AllowCustomText
        yield return new(
            "AllowCustomText/0", "AllowCustomText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowCustomText = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AllowCustomText = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AllowCustomText);

        // Autocomplete.AllowCustomText
        yield return new(
            "AllowCustomText/1", "AllowCustomText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowCustomText = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AllowCustomText = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AllowCustomText);

        // Autocomplete.AutoHighlight
        yield return new(
            "AutoHighlight/0", "AutoHighlight", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AutoHighlight = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AutoHighlight = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AutoHighlight);

        // Autocomplete.AutoHighlight
        yield return new(
            "AutoHighlight/1", "AutoHighlight", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AutoHighlight = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AutoHighlight = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).AutoHighlight);

        // Autocomplete.CanSelectItem
        yield return new(
            "CanSelectItem/0", "CanSelectItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanSelectItem = (arg0) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CanSelectItem = (arg0) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CanSelectItem);

        // Autocomplete.CanSelectItem
        yield return new(
            "CanSelectItem/1", "CanSelectItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanSelectItem = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CanSelectItem = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CanSelectItem);

        // Autocomplete.ClearOnEscape
        yield return new(
            "ClearOnEscape/0", "ClearOnEscape", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClearOnEscape = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearOnEscape = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearOnEscape);

        // Autocomplete.ClearOnEscape
        yield return new(
            "ClearOnEscape/1", "ClearOnEscape", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClearOnEscape = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearOnEscape = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearOnEscape);

        // Autocomplete.ClearQueryOnSelection
        yield return new(
            "ClearQueryOnSelection/0", "ClearQueryOnSelection", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClearQueryOnSelection = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearQueryOnSelection = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearQueryOnSelection);

        // Autocomplete.ClearQueryOnSelection
        yield return new(
            "ClearQueryOnSelection/1", "ClearQueryOnSelection", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClearQueryOnSelection = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearQueryOnSelection = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClearQueryOnSelection);

        // Autocomplete.CustomItemFactory
        yield return new(
            "CustomItemFactory/0", "CustomItemFactory", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CustomItemFactory = (arg0) =\u003E \u0022Sample item\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CustomItemFactory = (arg0) => "Sample item"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CustomItemFactory);

        // Autocomplete.CustomItemFactory
        yield return new(
            "CustomItemFactory/1", "CustomItemFactory", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CustomItemFactory = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CustomItemFactory = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CustomItemFactory);

        // Autocomplete.DebounceDelay
        yield return new(
            "DebounceDelay/0", "DebounceDelay", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DebounceDelay = TimeSpan.FromMilliseconds(800);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DebounceDelay = TimeSpan.FromMilliseconds(800); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DebounceDelay);

        // Autocomplete.EmptyText
        yield return new(
            "EmptyText/0", "EmptyText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EmptyText = \u0022Sample text for EmptyText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).EmptyText = "Sample text for EmptyText"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).EmptyText);

        // Autocomplete.EmptyText
        yield return new(
            "EmptyText/1", "EmptyText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EmptyText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).EmptyText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).EmptyText);

        // Autocomplete.ErrorText
        yield return new(
            "ErrorText/0", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022Sample text for ErrorText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ErrorText = "Sample text for ErrorText"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ErrorText);

        // Autocomplete.ErrorText
        yield return new(
            "ErrorText/1", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ErrorText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ErrorText);

        // Autocomplete.ErrorText
        yield return new(
            "ErrorText/2", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ErrorText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ErrorText);

        // Autocomplete.HideSelectedItems
        yield return new(
            "HideSelectedItems/0", "HideSelectedItems", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HideSelectedItems = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HideSelectedItems = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HideSelectedItems);

        // Autocomplete.HideSelectedItems
        yield return new(
            "HideSelectedItems/1", "HideSelectedItems", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HideSelectedItems = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HideSelectedItems = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HideSelectedItems);

        // Autocomplete.HighlightedItem
        yield return new(
            "HighlightedItem/0", "HighlightedItem", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HighlightedItem;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HighlightedItem);

        // Autocomplete.IsLoading
        yield return new(
            "IsLoading/0", "IsLoading", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoading;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsLoading);

        // Autocomplete.IsMultiple
        yield return new(
            "IsMultiple/0", "IsMultiple", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsMultiple = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsMultiple = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsMultiple);

        // Autocomplete.IsMultiple
        yield return new(
            "IsMultiple/1", "IsMultiple", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsMultiple = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsMultiple = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsMultiple);

        // Autocomplete.IsReadOnly
        yield return new(
            "IsReadOnly/0", "IsReadOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsReadOnly = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsReadOnly);

        // Autocomplete.IsReadOnly
        yield return new(
            "IsReadOnly/1", "IsReadOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsReadOnly = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsReadOnly);

        // Autocomplete.ItemFilter
        yield return new(
            "ItemFilter/0", "ItemFilter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemFilter = (arg0, arg1) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemFilter = (arg0, arg1) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemFilter);

        // Autocomplete.ItemFilter
        yield return new(
            "ItemFilter/1", "ItemFilter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemFilter = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemFilter = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemFilter);

        // Autocomplete.ItemGroupSelector
        yield return new(
            "ItemGroupSelector/0", "ItemGroupSelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemGroupSelector = (arg0) =\u003E \u0022Sample callback result\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemGroupSelector = (arg0) => "Sample callback result"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemGroupSelector);

        // Autocomplete.ItemGroupSelector
        yield return new(
            "ItemGroupSelector/1", "ItemGroupSelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemGroupSelector = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemGroupSelector = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemGroupSelector);

        // Autocomplete.ItemKeySelector
        yield return new(
            "ItemKeySelector/0", "ItemKeySelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemKeySelector = (arg0) =\u003E \u0022Sample item\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemKeySelector = (arg0) => "Sample item"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemKeySelector);

        // Autocomplete.ItemKeySelector
        yield return new(
            "ItemKeySelector/1", "ItemKeySelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemKeySelector = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemKeySelector = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemKeySelector);

        // Autocomplete.ItemLabelSelector
        yield return new(
            "ItemLabelSelector/0", "ItemLabelSelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemLabelSelector = (arg0) =\u003E \u0022Sample callback result\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemLabelSelector = (arg0) => "Sample callback result"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemLabelSelector);

        // Autocomplete.ItemLabelSelector
        yield return new(
            "ItemLabelSelector/1", "ItemLabelSelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemLabelSelector = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemLabelSelector = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemLabelSelector);

        // Autocomplete.ItemsSource
        yield return new(
            "ItemsSource/0", "ItemsSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = SampleData.Rows();",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemsSource = SampleData.Rows(); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemsSource);

        // Autocomplete.ItemsSource
        yield return new(
            "ItemsSource/1", "ItemsSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemsSource = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ItemsSource);

        // Autocomplete.KeepOpenOnSelection
        yield return new(
            "KeepOpenOnSelection/0", "KeepOpenOnSelection", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.KeepOpenOnSelection = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).KeepOpenOnSelection = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).KeepOpenOnSelection);

        // Autocomplete.KeepOpenOnSelection
        yield return new(
            "KeepOpenOnSelection/1", "KeepOpenOnSelection", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.KeepOpenOnSelection = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).KeepOpenOnSelection = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).KeepOpenOnSelection);

        // Autocomplete.LoadError
        yield return new(
            "LoadError/0", "LoadError", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.LoadError;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadError);

        // Autocomplete.LoadingText
        yield return new(
            "LoadingText/0", "LoadingText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LoadingText = \u0022Sample text for LoadingText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadingText = "Sample text for LoadingText"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadingText);

        // Autocomplete.LoadingText
        yield return new(
            "LoadingText/1", "LoadingText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LoadingText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadingText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadingText);

        // Autocomplete.LoadItemsAsync
        yield return new(
            "LoadItemsAsync/0", "LoadItemsAsync", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LoadItemsAsync = (arg0, arg1) =\u003E System.Threading.Tasks.Task.FromResult\u003Cglobal::System.Collections.Generic.IReadOnlyList\u003Cglobal::System.Object\u003E\u003E(new global::System.Collections.Generic.List\u003Cglobal::System.Object\u003E { \u0022Beta\u0022 });",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadItemsAsync = (arg0, arg1) => System.Threading.Tasks.Task.FromResult<global::System.Collections.Generic.IReadOnlyList<global::System.Object>>(new global::System.Collections.Generic.List<global::System.Object> { "Beta" }); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadItemsAsync);

        // Autocomplete.LoadItemsAsync
        yield return new(
            "LoadItemsAsync/1", "LoadItemsAsync", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LoadItemsAsync = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadItemsAsync = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).LoadItemsAsync);

        // Autocomplete.MaximumSelections
        yield return new(
            "MaximumSelections/0", "MaximumSelections", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaximumSelections = 10;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MaximumSelections = 10; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MaximumSelections);

        // Autocomplete.OpenOnFocus
        yield return new(
            "OpenOnFocus/0", "OpenOnFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpenOnFocus = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpenOnFocus = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpenOnFocus);

        // Autocomplete.OpenOnFocus
        yield return new(
            "OpenOnFocus/1", "OpenOnFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpenOnFocus = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpenOnFocus = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpenOnFocus);

        // Autocomplete.OptionTemplate
        yield return new(
            "OptionTemplate/0", "OptionTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OptionTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OptionTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OptionTemplate);

        // Autocomplete.OptionTemplate
        yield return new(
            "OptionTemplate/1", "OptionTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OptionTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OptionTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OptionTemplate);

        // Autocomplete.Placeholder
        yield return new(
            "Placeholder/0", "Placeholder", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placeholder = \u0022Placeholder sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Placeholder = "Placeholder sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Placeholder);

        // Autocomplete.Placeholder
        yield return new(
            "Placeholder/1", "Placeholder", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placeholder = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Placeholder = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Placeholder);

        // Autocomplete.Placeholder
        yield return new(
            "Placeholder/2", "Placeholder", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placeholder = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Placeholder = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Placeholder);

        // Autocomplete.QueryText
        yield return new(
            "QueryText/0", "QueryText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.QueryText = \u0022Sample text for QueryText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).QueryText = "Sample text for QueryText"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).QueryText);

        // Autocomplete.QueryText
        yield return new(
            "QueryText/1", "QueryText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.QueryText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).QueryText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).QueryText);

        // Autocomplete.QueryText
        yield return new(
            "QueryText/2", "QueryText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.QueryText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).QueryText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).QueryText);

        // Autocomplete.SelectedItem
        yield return new(
            "SelectedItem/0", "SelectedItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectedItem = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectedItem);

        // Autocomplete.SelectedItem
        yield return new(
            "SelectedItem/1", "SelectedItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectedItem = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectedItem);

        // Autocomplete.SelectedItems
        yield return new(
            "SelectedItems/0", "SelectedItems", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SelectedItems;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectedItems);

        // Autocomplete.SelectOnFocus
        yield return new(
            "SelectOnFocus/0", "SelectOnFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectOnFocus = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnFocus = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnFocus);

        // Autocomplete.SelectOnFocus
        yield return new(
            "SelectOnFocus/1", "SelectOnFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectOnFocus = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnFocus = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnFocus);

        // Autocomplete.SelectOnTab
        yield return new(
            "SelectOnTab/0", "SelectOnTab", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectOnTab = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnTab = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnTab);

        // Autocomplete.SelectOnTab
        yield return new(
            "SelectOnTab/1", "SelectOnTab", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectOnTab = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnTab = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).SelectOnTab);

        // Autocomplete.TokenLimit
        yield return new(
            "TokenLimit/0", "TokenLimit", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TokenLimit = 3;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).TokenLimit = 3; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).TokenLimit);

        // Autocomplete.Variant
        yield return new(
            "Variant/0", "Variant", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Outlined;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Outlined; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Variant);

        // Autocomplete.Variant
        yield return new(
            "Variant/1", "Variant", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Filled;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Filled; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Variant);

        // Autocomplete.Variant
        yield return new(
            "Variant/2", "Variant", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Flushed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Variant = global::AvaloniaControls.Kit.Controls.FieldVariant.Flushed; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Variant);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ClipToBounds);

        // ContentControl.Content
        yield return new(
            "Content/0", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Content = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Content);

        // ContentControl.Content
        yield return new(
            "Content/1", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Content = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Content);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/0", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContentTemplate);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/1", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContentTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContentTemplate);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/0", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/1", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/2", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/3", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).HorizontalContentAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Autocomplete { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.Autocomplete { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Autocomplete { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.Autocomplete { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Autocomplete { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.Autocomplete { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Parent);

        // ContentControl.Presenter
        yield return new(
            "Presenter/0", "Presenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Presenter;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Presenter);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/0", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/1", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/2", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/3", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).VerticalContentAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.Autocomplete)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.Autocomplete)instance;
        control.SelectionCommitted += (arg0, arg1) => log("SelectionCommitted");
        control.CustomTextRejected += (arg0, arg1) => log("CustomTextRejected");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
