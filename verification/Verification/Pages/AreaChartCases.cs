// Editable consumer examples for AvaloniaControls.Kit.Controls.AreaChart.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class AreaChartCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.AreaChart();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // ChartBase.Accent
        yield return new(
            "Accent/0", "Accent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Accent = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Accent = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Accent);

        // ChartBase.Accent
        yield return new(
            "Accent/1", "Accent", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Accent = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Accent = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Accent);

        // AreaChart.AreaFill
        yield return new(
            "AreaFill/0", "AreaFill", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AreaFill = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).AreaFill = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).AreaFill);

        // AreaChart.AreaFill
        yield return new(
            "AreaFill/1", "AreaFill", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AreaFill = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).AreaFill = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).AreaFill);

        // AreaChart.Baseline
        yield return new(
            "Baseline/0", "Baseline", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Baseline = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Baseline = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Baseline);

        // ChartBase.CategoryLabels
        yield return new(
            "CategoryLabels/0", "CategoryLabels", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CategoryLabels = new global::System.Collections.Generic.List\u003Cglobal::System.String\u003E { \u0022Alpha\u0022, \u0022Beta\u0022, \u0022Gamma\u0022 };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).CategoryLabels = new global::System.Collections.Generic.List<global::System.String> { "Alpha", "Beta", "Gamma" }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).CategoryLabels);

        // ChartBase.DataItemsProvider
        yield return new(
            "DataItemsProvider/0", "DataItemsProvider", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataItemsProvider = () =\u003E new global::System.Collections.Generic.List\u003Cglobal::AvaloniaControls.Kit.Controls.ChartDataItem\u003E { new global::AvaloniaControls.Kit.Controls.ChartDataItem(\u0022series\u0022, 0, \u0022Alpha\u0022, 5, new Avalonia.Point(20, 20)) };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataItemsProvider = () => new global::System.Collections.Generic.List<global::AvaloniaControls.Kit.Controls.ChartDataItem> { new global::AvaloniaControls.Kit.Controls.ChartDataItem("series", 0, "Alpha", 5, new Avalonia.Point(20, 20)) }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataItemsProvider);

        // ChartBase.DataItemsProvider
        yield return new(
            "DataItemsProvider/1", "DataItemsProvider", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataItemsProvider = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataItemsProvider = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataItemsProvider);

        // ChartBase.EnableBrushSelection
        yield return new(
            "EnableBrushSelection/0", "EnableBrushSelection", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EnableBrushSelection = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableBrushSelection = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableBrushSelection);

        // ChartBase.EnableBrushSelection
        yield return new(
            "EnableBrushSelection/1", "EnableBrushSelection", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EnableBrushSelection = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableBrushSelection = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableBrushSelection);

        // ChartBase.EnableZoom
        yield return new(
            "EnableZoom/0", "EnableZoom", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EnableZoom = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableZoom = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableZoom);

        // ChartBase.EnableZoom
        yield return new(
            "EnableZoom/1", "EnableZoom", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EnableZoom = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableZoom = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).EnableZoom);

        // ChartBase.GridLineBrush
        yield return new(
            "GridLineBrush/0", "GridLineBrush", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLineBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineBrush);

        // ChartBase.GridLineBrush
        yield return new(
            "GridLineBrush/1", "GridLineBrush", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLineBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineBrush);

        // ChartBase.GridLineCount
        yield return new(
            "GridLineCount/0", "GridLineCount", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLineCount = 10;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineCount = 10; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineCount);

        // ChartBase.GridLineThickness
        yield return new(
            "GridLineThickness/0", "GridLineThickness", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.GridLineThickness = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineThickness = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GridLineThickness);

        // ChartBase.HighlightedItem
        yield return new(
            "HighlightedItem/0", "HighlightedItem", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HighlightedItem;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HighlightedItem);

        // TrendChartBase.Interpolation
        yield return new(
            "Interpolation/0", "Interpolation", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.Linear;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.Linear; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation);

        // TrendChartBase.Interpolation
        yield return new(
            "Interpolation/1", "Interpolation", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.StepBefore;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.StepBefore; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation);

        // TrendChartBase.Interpolation
        yield return new(
            "Interpolation/2", "Interpolation", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.StepAfter;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.StepAfter; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation);

        // TrendChartBase.Interpolation
        yield return new(
            "Interpolation/3", "Interpolation", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.StepCenter;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation = global::AvaloniaControls.Kit.Controls.ChartInterpolation.StepCenter; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Interpolation);

        // ChartBase.IsInteractive
        yield return new(
            "IsInteractive/0", "IsInteractive", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsInteractive = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsInteractive = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsInteractive);

        // ChartBase.IsInteractive
        yield return new(
            "IsInteractive/1", "IsInteractive", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsInteractive = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsInteractive = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsInteractive);

        // ChartBase.Maximum
        yield return new(
            "Maximum/0", "Maximum", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Maximum = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Maximum = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Maximum);

        // ChartBase.Minimum
        yield return new(
            "Minimum/0", "Minimum", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Minimum = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Minimum = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Minimum);

        // ChartBase.PlotPadding
        yield return new(
            "PlotPadding/0", "PlotPadding", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PlotPadding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).PlotPadding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).PlotPadding);

        // ChartBase.ReferenceLines
        yield return new(
            "ReferenceLines/0", "ReferenceLines", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ReferenceLines;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ReferenceLines);

        // CategoryChartBase.Series
        yield return new(
            "Series/0", "Series", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Series = new global::System.Collections.Generic.List\u003Cglobal::AvaloniaControls.Kit.Controls.ChartSeries\u003E { new global::AvaloniaControls.Kit.Controls.ChartSeries { Label = \u0022Series\u0022, Values = new double[] { 2, 8, 5 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Series = new global::System.Collections.Generic.List<global::AvaloniaControls.Kit.Controls.ChartSeries> { new global::AvaloniaControls.Kit.Controls.ChartSeries { Label = "Series", Values = new double[] { 2, 8, 5 } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Series);

        // ChartBase.ShowAxisLabels
        yield return new(
            "ShowAxisLabels/0", "ShowAxisLabels", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowAxisLabels = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowAxisLabels = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowAxisLabels);

        // ChartBase.ShowAxisLabels
        yield return new(
            "ShowAxisLabels/1", "ShowAxisLabels", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowAxisLabels = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowAxisLabels = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowAxisLabels);

        // ChartBase.ShowGridLines
        yield return new(
            "ShowGridLines/0", "ShowGridLines", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowGridLines = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowGridLines = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowGridLines);

        // ChartBase.ShowGridLines
        yield return new(
            "ShowGridLines/1", "ShowGridLines", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowGridLines = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowGridLines = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ShowGridLines);

        // TrendChartBase.SpanGaps
        yield return new(
            "SpanGaps/0", "SpanGaps", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SpanGaps = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).SpanGaps = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).SpanGaps);

        // TrendChartBase.SpanGaps
        yield return new(
            "SpanGaps/1", "SpanGaps", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SpanGaps = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).SpanGaps = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).SpanGaps);

        // TrendChartBase.StrokeDashArray
        yield return new(
            "StrokeDashArray/0", "StrokeDashArray", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.StrokeDashArray = new global::System.Collections.Generic.List\u003Cglobal::System.Double\u003E { 2d, 8d, 5d, 11d, 7d };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).StrokeDashArray = new global::System.Collections.Generic.List<global::System.Double> { 2d, 8d, 5d, 11d, 7d }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).StrokeDashArray);

        // AreaChart.StrokeThickness
        yield return new(
            "StrokeThickness/0", "StrokeThickness", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.StrokeThickness = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).StrokeThickness = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).StrokeThickness);

        // ChartBase.TooltipFormatter
        yield return new(
            "TooltipFormatter/0", "TooltipFormatter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TooltipFormatter = (arg0) =\u003E \u0022Sample callback result\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipFormatter = (arg0) => "Sample callback result"; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipFormatter);

        // ChartBase.TooltipFormatter
        yield return new(
            "TooltipFormatter/1", "TooltipFormatter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TooltipFormatter = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipFormatter = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipFormatter);

        // ChartBase.TooltipMode
        yield return new(
            "TooltipMode/0", "TooltipMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TooltipMode = global::AvaloniaControls.Kit.Controls.ChartTooltipMode.Item;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipMode = global::AvaloniaControls.Kit.Controls.ChartTooltipMode.Item; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipMode);

        // ChartBase.TooltipMode
        yield return new(
            "TooltipMode/1", "TooltipMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TooltipMode = global::AvaloniaControls.Kit.Controls.ChartTooltipMode.Axis;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipMode = global::AvaloniaControls.Kit.Controls.ChartTooltipMode.Axis; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TooltipMode);

        // ChartBase.ValueAxis
        yield return new(
            "ValueAxis/0", "ValueAxis", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueAxis = new global::AvaloniaControls.Kit.Controls.ChartAxis { Label = \u0022Value axis\u0022 };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ValueAxis = new global::AvaloniaControls.Kit.Controls.ChartAxis { Label = "Value axis" }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ValueAxis);

        // ChartBase.ValueAxis
        yield return new(
            "ValueAxis/1", "ValueAxis", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueAxis = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ValueAxis = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ValueAxis);

        // ChartBase.Values
        yield return new(
            "Values/0", "Values", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Values = new global::System.Collections.Generic.List\u003Cglobal::System.Double\u003E { 2d, 8d, 5d, 11d, 7d };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Values = new global::System.Collections.Generic.List<global::System.Double> { 2d, 8d, 5d, 11d, 7d }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Values);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ActualThemeVariant);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ContextMenu);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).FocusAdorner);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new AreaChart { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.AreaChart { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new AreaChart { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.AreaChart { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new AreaChart { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.AreaChart { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).OpacityMask);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Parent);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Tag);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.AreaChart)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.AreaChart)instance;
        control.RegionSelected += (arg0, arg1) => log("RegionSelected");
        control.HighlightChanged += (arg0, arg1) => log("HighlightChanged");
        control.ItemActivated += (arg0, arg1) => log("ItemActivated");
        control.ViewChanged += (arg0, arg1) => log("ViewChanged");
        control.DataChanged += (arg0, arg1) => log("DataChanged");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
