using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class BetaDepthTests
{
    [AvaloniaFact]
    public void Chart_and_numeric_playground_options_reach_real_controls()
    {
        var graphVm = new GraphsPageViewModel(GraphExample.Bar);
        var graphView = new GraphsPageView { DataContext = graphVm };
        var window = new Window { Width = 1000, Height = 800, Content = graphView };
        window.Show();
        try
        {
            graphVm.ShowMultipleSeries = true; graphVm.BarLayout = BarChartLayout.Stacked;
            Dispatcher.UIThread.RunJobs();
            var chart = graphView.GetVisualDescendants().OfType<BarChart>().Single(c => c.Series.Count == 2);
            Assert.Equal(2, chart.Series.Count); Assert.Equal(BarChartLayout.Stacked, chart.Layout);
            graphVm.ShowComparison = false;
            Assert.False(chart.Series[1].IsVisible);
            var formVm = new FormsPageViewModel(FormExample.NumericField);
            var formView = new FormsPageView { DataContext = formVm };
            window.Content = formView;
            formVm.NumericTrigger = NumericUpdateTrigger.Explicit; formVm.CultureName = "de-DE";
            Dispatcher.UIThread.RunJobs();
            var number = formView.GetVisualDescendants().OfType<NumericField>().Single();
            Assert.Equal(NumericUpdateTrigger.Explicit, number.UpdateTrigger);
            Assert.Equal("de-DE", number.Culture?.Name);
            number.Text = "12,25"; Assert.Equal(2, formVm.Quantity);
            Assert.True(number.CommitText()); Assert.Equal(12.25, formVm.Quantity);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Grid_playground_filters_reach_columns_and_reset()
    {
        var vm = new DataGridPageViewModel();
        var view = new DataGridPageView { DataContext = vm };
        var window = new Window { Width = 1100, Height = 900, Content = view };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var grid = view.FindControl<AvaloniaControls.Kit.Controls.DataGrid>("OrdersGrid")!;
            vm.RegionFilter = "Nordics"; vm.MinimumTotal = 1000; vm.OnlyPaid = true;
            Dispatcher.UIThread.RunJobs();
            Assert.NotEmpty(grid.View);
            Assert.All(grid.View.Cast<OrderRow>(), row => { Assert.Equal("Nordics", row.Region); Assert.True(row.Total >= 1000); Assert.Equal("Paid", row.Status); });
            vm.RegionFilter = null; vm.MinimumTotal = 0; vm.OnlyPaid = false;
            Assert.Equal(36, grid.ItemCount);
        }
        finally { window.Close(); }
    }
    private sealed class NumericProbe : NumericField
    {
        public void KeyPress(Key key, KeyModifiers modifiers = KeyModifiers.None) => OnKeyDown(new KeyEventArgs { Key = key, KeyModifiers = modifiers });
        public void Blur() => OnLostFocus(new RoutedEventArgs());
    }

    [AvaloniaFact]
    public void Series_use_shared_scale_and_hiding_all_does_not_restore_fallback()
    {
        var chart = new LineChart { Values = new double[] { 500 } };
        chart.Series.Add(new() { Values = new double[] { -10, 20 } });
        chart.Series.Add(new() { Values = new double[] { 80 }, IsVisible = false });
        Assert.Equal((-10d, 20d), chart.GetValueRange());
        chart.Series[1].IsVisible = true;
        Assert.Equal((-10d, 80d), chart.GetValueRange());
        foreach (var series in chart.Series) series.IsVisible = false;
        Assert.Equal((0d, 1d), chart.GetValueRange());
        chart.Series.Clear();
        Assert.Equal((0d, 500d), chart.GetValueRange());
        Assert.NotSame(chart.Series, new AreaChart().Series);
    }

    [AvaloniaFact]
    public void Grouped_bars_share_categories_and_stacks_separate_positive_and_negative_values()
    {
        var chart = new BarChart { PlotPadding = new Thickness(0), BarWidthRatio = 1 };
        chart.Series.Add(new() { Values = new double[] { 20, -10, double.NaN } });
        chart.Series.Add(new() { Values = new double[] { 30, -15, 5 } });
        chart.Arrange(new Rect(0, 0, 300, 200));
        Assert.True(chart.TryGetBarBounds(0, 0, out var first));
        Assert.True(chart.TryGetBarBounds(1, 0, out var second));
        Assert.Equal(first.Right, second.Left);
        Assert.False(chart.TryGetBarBounds(0, 2, out _));
        chart.Layout = BarChartLayout.Stacked;
        Assert.Equal((-25d, 50d), chart.GetValueRange());
        chart.TryGetBarBounds(0, 0, out first); chart.TryGetBarBounds(1, 0, out second);
        Assert.Equal(first.Left, second.Left);
        Assert.Equal(first.Top, second.Bottom, 8);
        chart.TryGetBarBounds(0, 1, out first); chart.TryGetBarBounds(1, 1, out second);
        Assert.Equal(first.Bottom, second.Top, 8);
        chart.Orientation = ChartOrientation.Horizontal;
        chart.TryGetBarBounds(0, 0, out first); chart.TryGetBarBounds(1, 0, out second);
        Assert.Equal(first.Right, second.Left, 8);
    }

    [AvaloniaFact]
    public void Huge_stacks_and_degenerate_explicit_ranges_remain_finite()
    {
        var chart = new BarChart { Layout = BarChartLayout.Stacked };
        chart.Series.Add(new() { Values = new double[] { double.MaxValue } });
        chart.Series.Add(new() { Values = new double[] { double.MaxValue } });
        Assert.Equal(double.MaxValue, chart.GetValueRange().Maximum);
        chart.Minimum = chart.Maximum = -double.MaxValue;
        var range = chart.GetValueRange();
        Assert.True(double.IsFinite(range.Minimum) && double.IsFinite(range.Maximum));
        Assert.True(range.Maximum > range.Minimum);
    }

    [AvaloniaFact]
    public void Attached_charts_observe_replacements_and_release_removed_series()
    {
        var values = new ObservableCollection<double> { 2, 4 };
        var series = new ChartSeries { Values = values };
        var chart = new LineChart(); chart.Series.Add(series);
        var window = new Window { Content = chart }; window.Show();
        var changes = 0; chart.DataChanged += (_, _) => changes++;
        values.Add(8); Assert.Equal(1, changes);
        series.Values = new double[] { 12 }; Assert.Equal(2, changes);
        values.Add(16); Assert.Equal(2, changes);
        chart.Series.Clear(); Assert.Equal(3, changes);
        series.IsVisible = false; Assert.Equal(3, changes);
        window.Close();
    }

    [AvaloniaFact]
    public void Numeric_live_edits_preserve_intermediate_text_and_commit_formats()
    {
        var field = new NumericField { Culture = CultureInfo.InvariantCulture };
        field.Text = "12.";
        Assert.Equal(12, field.Value); Assert.Equal("12.", field.Text);
        Assert.True(field.CommitText()); Assert.Equal("12", field.Text);
    }

    [AvaloniaFact]
    public void Numeric_explicit_commit_uses_culture_rounding_and_rejects_nonfinite_input()
    {
        var field = new NumericField { UpdateTrigger = NumericUpdateTrigger.Explicit, Culture = CultureInfo.GetCultureInfo("de-DE"), DecimalPlaces = 2, Value = 3 };
        field.Text = "12,345"; Assert.Equal(3, field.Value);
        Assert.True(field.CommitText()); Assert.Equal(12.35, field.Value);
        var failures = 0; field.ParseFailed += (_, _) => failures++;
        field.Text = "NaN"; Assert.False(field.CommitText());
        field.Text = "invalid"; Assert.False(field.CommitText());
        Assert.Equal(2, failures); Assert.Equal(12.35, field.Value);
    }

    [AvaloniaFact]
    public void Numeric_focus_keyboard_readonly_and_bounds_behave_consistently()
    {
        var field = new NumericProbe { UpdateTrigger = NumericUpdateTrigger.LostFocus, Culture = CultureInfo.InvariantCulture, Value = 2, Step = .25, LargeStep = 10 };
        field.Text = "7"; Assert.Equal(2, field.Value); field.Blur(); Assert.Equal(7, field.Value);
        field.KeyPress(Key.Up); Assert.Equal(7.25, field.Value);
        field.KeyPress(Key.Down, KeyModifiers.Shift); Assert.Equal(0, field.Value);
        field.UpdateTrigger = NumericUpdateTrigger.Explicit;
        field.Text = "5"; field.KeyPress(Key.Escape); Assert.Equal("0", field.Text);
        field.Text = "5"; field.KeyPress(Key.Enter); Assert.Equal(5, field.Value);
        field.Maximum = 3; Assert.Equal(3, field.Value);
        field.IsReadOnly = true; field.Text = "1";
        Assert.False(field.CommitText()); Assert.False(field.Decrease()); Assert.Equal(3, field.Value);
        field.IsReadOnly = false; field.IsEnabled = false; Assert.False(field.Increase());
    }
}
