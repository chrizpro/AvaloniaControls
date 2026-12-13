// Editable consumer examples for AvaloniaControls.Kit.Controls.DataGrid.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class DataGridCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.DataGrid();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // DataGrid.ActiveCell
        yield return new(
            "ActiveCell/0", "ActiveCell", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActiveCell;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ActiveCell);

        // DataGrid.AreAllMatchingRowsSelected
        yield return new(
            "AreAllMatchingRowsSelected/0", "AreAllMatchingRowsSelected", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.AreAllMatchingRowsSelected;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).AreAllMatchingRowsSelected);

        // DataGrid.CacheRemotePages
        yield return new(
            "CacheRemotePages/0", "CacheRemotePages", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CacheRemotePages = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CacheRemotePages = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CacheRemotePages);

        // DataGrid.CacheRemotePages
        yield return new(
            "CacheRemotePages/1", "CacheRemotePages", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CacheRemotePages = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CacheRemotePages = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CacheRemotePages);

        // DataGrid.CanSelectRow
        yield return new(
            "CanSelectRow/0", "CanSelectRow", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanSelectRow = (arg0) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanSelectRow = (arg0) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanSelectRow);

        // DataGrid.CanSelectRow
        yield return new(
            "CanSelectRow/1", "CanSelectRow", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanSelectRow = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanSelectRow = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanSelectRow);

        // DataGrid.CanUserEdit
        yield return new(
            "CanUserEdit/0", "CanUserEdit", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserEdit = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserEdit = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserEdit);

        // DataGrid.CanUserEdit
        yield return new(
            "CanUserEdit/1", "CanUserEdit", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserEdit = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserEdit = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserEdit);

        // DataGrid.CanUserMultiSort
        yield return new(
            "CanUserMultiSort/0", "CanUserMultiSort", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserMultiSort = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserMultiSort = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserMultiSort);

        // DataGrid.CanUserMultiSort
        yield return new(
            "CanUserMultiSort/1", "CanUserMultiSort", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserMultiSort = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserMultiSort = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserMultiSort);

        // DataGrid.CanUserResizeColumns
        yield return new(
            "CanUserResizeColumns/0", "CanUserResizeColumns", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserResizeColumns = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserResizeColumns = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserResizeColumns);

        // DataGrid.CanUserResizeColumns
        yield return new(
            "CanUserResizeColumns/1", "CanUserResizeColumns", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserResizeColumns = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserResizeColumns = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserResizeColumns);

        // DataGrid.CanUserSort
        yield return new(
            "CanUserSort/0", "CanUserSort", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserSort = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserSort = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserSort);

        // DataGrid.CanUserSort
        yield return new(
            "CanUserSort/1", "CanUserSort", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanUserSort = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserSort = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CanUserSort);

        // DataGrid.Columns
        yield return new(
            "Columns/0", "Columns", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Columns;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Columns);

        // DataGrid.CommitEditOnLostFocus
        yield return new(
            "CommitEditOnLostFocus/0", "CommitEditOnLostFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CommitEditOnLostFocus = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CommitEditOnLostFocus = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CommitEditOnLostFocus);

        // DataGrid.CommitEditOnLostFocus
        yield return new(
            "CommitEditOnLostFocus/1", "CommitEditOnLostFocus", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CommitEditOnLostFocus = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CommitEditOnLostFocus = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CommitEditOnLostFocus);

        // DataGrid.DataSource
        yield return new(
            "DataSource/0", "DataSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataSource = (arg0, arg1) =\u003E System.Threading.Tasks.Task.FromResult\u003Cglobal::AvaloniaControls.Kit.Controls.DataGridPage\u003E(SampleData.DataPage());",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataSource = (arg0, arg1) => System.Threading.Tasks.Task.FromResult<global::AvaloniaControls.Kit.Controls.DataGridPage>(SampleData.DataPage()); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataSource);

        // DataGrid.DataSource
        yield return new(
            "DataSource/1", "DataSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataSource = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataSource = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataSource);

        // DataGrid.EditContext
        yield return new(
            "EditContext/0", "EditContext", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.EditContext;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).EditContext);

        // DataGrid.EmptyContent
        yield return new(
            "EmptyContent/0", "EmptyContent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EmptyContent = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).EmptyContent = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).EmptyContent);

        // DataGrid.EmptyContent
        yield return new(
            "EmptyContent/1", "EmptyContent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EmptyContent = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).EmptyContent = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).EmptyContent);

        // DataGrid.ExcludedRowKeys
        yield return new(
            "ExcludedRowKeys/0", "ExcludedRowKeys", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ExcludedRowKeys;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ExcludedRowKeys);

        // DataGrid.ExpandedItems
        yield return new(
            "ExpandedItems/0", "ExpandedItems", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ExpandedItems;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ExpandedItems);

        // DataGrid.Filter
        yield return new(
            "Filter/0", "Filter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Filter = (arg0) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Filter = (arg0) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Filter);

        // DataGrid.Filter
        yield return new(
            "Filter/1", "Filter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Filter = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Filter = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Filter);

        // DataGrid.FilterText
        yield return new(
            "FilterText/0", "FilterText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FilterText = \u0022Sample text for FilterText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FilterText = "Sample text for FilterText"; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FilterText);

        // DataGrid.FilterText
        yield return new(
            "FilterText/1", "FilterText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FilterText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FilterText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FilterText);

        // DataGrid.FilterText
        yield return new(
            "FilterText/2", "FilterText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FilterText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FilterText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FilterText);

        // DataGrid.GridLines
        yield return new(
            "GridLines/0", "GridLines", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLines = global::AvaloniaControls.Kit.Controls.DataGridLines.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GridLines = global::AvaloniaControls.Kit.Controls.DataGridLines.None; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GridLines);

        // DataGrid.GridLines
        yield return new(
            "GridLines/1", "GridLines", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLines = global::AvaloniaControls.Kit.Controls.DataGridLines.Horizontal;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GridLines = global::AvaloniaControls.Kit.Controls.DataGridLines.Horizontal; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GridLines);

        // DataGrid.GridLines
        yield return new(
            "GridLines/2", "GridLines", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLines = global::AvaloniaControls.Kit.Controls.DataGridLines.All;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GridLines = global::AvaloniaControls.Kit.Controls.DataGridLines.All; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GridLines);

        // DataGrid.GroupDescriptions
        yield return new(
            "GroupDescriptions/0", "GroupDescriptions", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GroupDescriptions;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupDescriptions);

        // DataGrid.GroupFooterTemplate
        yield return new(
            "GroupFooterTemplate/0", "GroupFooterTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GroupFooterTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupFooterTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupFooterTemplate);

        // DataGrid.GroupFooterTemplate
        yield return new(
            "GroupFooterTemplate/1", "GroupFooterTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GroupFooterTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupFooterTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupFooterTemplate);

        // DataGrid.GroupHeaderTemplate
        yield return new(
            "GroupHeaderTemplate/0", "GroupHeaderTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GroupHeaderTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupHeaderTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupHeaderTemplate);

        // DataGrid.GroupHeaderTemplate
        yield return new(
            "GroupHeaderTemplate/1", "GroupHeaderTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GroupHeaderTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupHeaderTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GroupHeaderTemplate);

        // DataGrid.HeaderGroups
        yield return new(
            "HeaderGroups/0", "HeaderGroups", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HeaderGroups;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HeaderGroups);

        // DataGrid.IsLoading
        yield return new(
            "IsLoading/0", "IsLoading", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsLoading = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsLoading = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsLoading);

        // DataGrid.IsLoading
        yield return new(
            "IsLoading/1", "IsLoading", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsLoading = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsLoading = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsLoading);

        // DataGrid.IsSaving
        yield return new(
            "IsSaving/0", "IsSaving", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsSaving;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsSaving);

        // DataGrid.IsStriped
        yield return new(
            "IsStriped/0", "IsStriped", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsStriped = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsStriped = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsStriped);

        // DataGrid.IsStriped
        yield return new(
            "IsStriped/1", "IsStriped", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsStriped = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsStriped = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsStriped);

        // DataGrid.ItemCount
        yield return new(
            "ItemCount/0", "ItemCount", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemCount;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ItemCount);

        // DataGrid.ItemsSource
        yield return new(
            "ItemsSource/0", "ItemsSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = SampleData.Rows();",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ItemsSource = SampleData.Rows(); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ItemsSource);

        // DataGrid.ItemsSource
        yield return new(
            "ItemsSource/1", "ItemsSource", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ItemsSource = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ItemsSource);

        // DataGrid.LastClipboardError
        yield return new(
            "LastClipboardError/0", "LastClipboardError", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.LastClipboardError;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).LastClipboardError);

        // DataGrid.LoadError
        yield return new(
            "LoadError/0", "LoadError", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.LoadError;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).LoadError);

        // DataGrid.PageCount
        yield return new(
            "PageCount/0", "PageCount", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.PageCount;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).PageCount);

        // DataGrid.PageIndex
        yield return new(
            "PageIndex/0", "PageIndex", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PageIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).PageIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).PageIndex);

        // DataGrid.PageSize
        yield return new(
            "PageSize/0", "PageSize", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PageSize = 10;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).PageSize = 10; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).PageSize);

        // DataGrid.PageSummary
        yield return new(
            "PageSummary/0", "PageSummary", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.PageSummary;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).PageSummary);

        // DataGrid.RowDetailsTemplate
        yield return new(
            "RowDetailsTemplate/0", "RowDetailsTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RowDetailsTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowDetailsTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowDetailsTemplate);

        // DataGrid.RowDetailsTemplate
        yield return new(
            "RowDetailsTemplate/1", "RowDetailsTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RowDetailsTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowDetailsTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowDetailsTemplate);

        // DataGrid.RowGroups
        yield return new(
            "RowGroups/0", "RowGroups", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.RowGroups;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowGroups);

        // DataGrid.RowHeightSelector
        yield return new(
            "RowHeightSelector/0", "RowHeightSelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RowHeightSelector = (arg0) =\u003E 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowHeightSelector = (arg0) => 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowHeightSelector);

        // DataGrid.RowHeightSelector
        yield return new(
            "RowHeightSelector/1", "RowHeightSelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RowHeightSelector = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowHeightSelector = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowHeightSelector);

        // DataGrid.RowKeySelector
        yield return new(
            "RowKeySelector/0", "RowKeySelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RowKeySelector = (arg0) =\u003E \u0022Sample item\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowKeySelector = (arg0) => "Sample item"; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowKeySelector);

        // DataGrid.RowKeySelector
        yield return new(
            "RowKeySelector/1", "RowKeySelector", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RowKeySelector = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowKeySelector = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RowKeySelector);

        // DataGrid.SaveEditAsync
        yield return new(
            "SaveEditAsync/0", "SaveEditAsync", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SaveEditAsync = (arg0, arg1) =\u003E System.Threading.Tasks.Task.FromResult\u003Cstring?\u003E((string?)null);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveEditAsync = (arg0, arg1) => System.Threading.Tasks.Task.FromResult<string?>((string?)null); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveEditAsync);

        // DataGrid.SaveEditAsync
        yield return new(
            "SaveEditAsync/1", "SaveEditAsync", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SaveEditAsync = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveEditAsync = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveEditAsync);

        // DataGrid.SaveRowAsync
        yield return new(
            "SaveRowAsync/0", "SaveRowAsync", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SaveRowAsync = (arg0, arg1) =\u003E System.Threading.Tasks.Task.FromResult\u003Cstring?\u003E((string?)null);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveRowAsync = (arg0, arg1) => System.Threading.Tasks.Task.FromResult<string?>((string?)null); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveRowAsync);

        // DataGrid.SaveRowAsync
        yield return new(
            "SaveRowAsync/1", "SaveRowAsync", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SaveRowAsync = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveRowAsync = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SaveRowAsync);

        // DataGrid.SelectedItem
        yield return new(
            "SelectedItem/0", "SelectedItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectedItem = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectedItem);

        // DataGrid.SelectedItem
        yield return new(
            "SelectedItem/1", "SelectedItem", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectedItem = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectedItem = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectedItem);

        // DataGrid.SelectedItems
        yield return new(
            "SelectedItems/0", "SelectedItems", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SelectedItems;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectedItems);

        // DataGrid.SelectedRowKeys
        yield return new(
            "SelectedRowKeys/0", "SelectedRowKeys", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SelectedRowKeys;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectedRowKeys);

        // DataGrid.SelectionAnchor
        yield return new(
            "SelectionAnchor/0", "SelectionAnchor", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SelectionAnchor;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionAnchor);

        // DataGrid.SelectionMode
        yield return new(
            "SelectionMode/0", "SelectionMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.None; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode);

        // DataGrid.SelectionMode
        yield return new(
            "SelectionMode/1", "SelectionMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.Single;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.Single; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode);

        // DataGrid.SelectionMode
        yield return new(
            "SelectionMode/2", "SelectionMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.Multiple;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.Multiple; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode);

        // DataGrid.SelectionMode
        yield return new(
            "SelectionMode/3", "SelectionMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.Toggle;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode = global::AvaloniaControls.Kit.Controls.DataGridSelectionMode.Toggle; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SelectionMode);

        // DataGrid.ShowGroupFooters
        yield return new(
            "ShowGroupFooters/0", "ShowGroupFooters", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowGroupFooters = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowGroupFooters = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowGroupFooters);

        // DataGrid.ShowGroupFooters
        yield return new(
            "ShowGroupFooters/1", "ShowGroupFooters", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowGroupFooters = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowGroupFooters = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowGroupFooters);

        // DataGrid.ShowHeader
        yield return new(
            "ShowHeader/0", "ShowHeader", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowHeader = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowHeader = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowHeader);

        // DataGrid.ShowHeader
        yield return new(
            "ShowHeader/1", "ShowHeader", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowHeader = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowHeader = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ShowHeader);

        // DataGrid.Size
        yield return new(
            "Size/0", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Small;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Small; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Size);

        // DataGrid.Size
        yield return new(
            "Size/1", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Size);

        // DataGrid.Size
        yield return new(
            "Size/2", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Large;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Large; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Size);

        // DataGrid.SortColumn
        yield return new(
            "SortColumn/0", "SortColumn", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SortColumn;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SortColumn);

        // DataGrid.SortDescriptions
        yield return new(
            "SortDescriptions/0", "SortDescriptions", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SortDescriptions;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SortDescriptions);

        // DataGrid.SortDirection
        yield return new(
            "SortDirection/0", "SortDirection", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SortDirection;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SortDirection);

        // DataGrid.Summaries
        yield return new(
            "Summaries/0", "Summaries", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Summaries;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Summaries);

        // DataGrid.SummaryRows
        yield return new(
            "SummaryRows/0", "SummaryRows", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.SummaryRows;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SummaryRows);

        // DataGrid.SummaryTemplate
        yield return new(
            "SummaryTemplate/0", "SummaryTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SummaryTemplate = SampleData.ItemTemplate();",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SummaryTemplate = SampleData.ItemTemplate(); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SummaryTemplate);

        // DataGrid.SummaryTemplate
        yield return new(
            "SummaryTemplate/1", "SummaryTemplate", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SummaryTemplate = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SummaryTemplate = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).SummaryTemplate);

        // DataGrid.UseExternalFiltering
        yield return new(
            "UseExternalFiltering/0", "UseExternalFiltering", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseExternalFiltering = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalFiltering = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalFiltering);

        // DataGrid.UseExternalFiltering
        yield return new(
            "UseExternalFiltering/1", "UseExternalFiltering", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseExternalFiltering = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalFiltering = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalFiltering);

        // DataGrid.UseExternalSorting
        yield return new(
            "UseExternalSorting/0", "UseExternalSorting", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseExternalSorting = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalSorting = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalSorting);

        // DataGrid.UseExternalSorting
        yield return new(
            "UseExternalSorting/1", "UseExternalSorting", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseExternalSorting = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalSorting = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseExternalSorting);

        // DataGrid.View
        yield return new(
            "View/0", "View", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.View;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).View);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new DataGrid { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.DataGrid { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new DataGrid { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.DataGrid { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new DataGrid { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.DataGrid { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Parent);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.DataGrid)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.DataGrid)instance;
        control.RowActivated += (arg0, arg1) => log("RowActivated");
        control.SelectionChanged += (arg0, arg1) => log("SelectionChanged");
        control.SortChanged += (arg0, arg1) => log("SortChanged");
        control.PersistentSelectionChanged += (arg0, arg1) => log("PersistentSelectionChanged");
        control.RowExpanded += (arg0, arg1) => log("RowExpanded");
        control.RowCollapsed += (arg0, arg1) => log("RowCollapsed");
        control.CellEditStarting += (arg0, arg1) => log("CellEditStarting");
        control.CellEditCommitting += (arg0, arg1) => log("CellEditCommitting");
        control.CellEditCommitted += (arg0, arg1) => log("CellEditCommitted");
        control.CellEditCanceled += (arg0, arg1) => log("CellEditCanceled");
        control.SummariesChanged += (arg0, arg1) => log("SummariesChanged");
        control.ColumnStateChanged += (arg0, arg1) => log("ColumnStateChanged");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
