using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Text;
using AvaloniaControls.Kit.Themes;
using AvaloniaControls.Kit.Tests.RecipeSamples;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

public class CodeFirstTests
{
    [AvaloniaFact]
    public void Code_dialog_can_be_hosted_and_opened_repeatedly()
    {
        var opener = new KitButton { Content = "Open editor" };
        var cancel = new KitButton { Content = "Cancel", Variant = ButtonVariant.Outlined };
        var dialog = new Dialog
        {
            Title = "Edit profile", CloseOnScrim = false,
            IsFullWidth = true, SurfaceMaxWidth = 560,
            Content = new TextField { Label = "Display name", Text = "Alex Morgan" },
            Footer = cancel,
        };
        opener.Click += (_, _) => dialog.Open();
        cancel.Click += (_, _) => dialog.Close();
        var root = new Panel { Children = { opener, dialog } };
        Assert.True(opener.Invoke());
        Assert.True(dialog.IsOpen);
        Assert.True(dialog.Open());
        Assert.True(cancel.Invoke());
        Assert.False(dialog.IsOpen);
        Assert.Equal(2, root.Children.Count);
    }

    [AvaloniaFact]
    public void Code_chart_records_populate_specialized_series()
    {
        var scatter = new ScatterPlot { Points = new[] { new ChartPoint(1, 3), new ChartPoint(2, 5) } };
        var boxes = new BoxPlot();
        boxes.SetBoxes(new[] { new BoxPlotItem(1, 2, 4, 6, 9) });
        var heat = new HeatMap();
        heat.SetCells(new[] { new HeatMapCell(0, 0, 12), new HeatMapCell(0, 1, 24) });
        var bubbles = new BubbleMap();
        bubbles.SetPoints(new[] { new BubbleMapPoint(1, 3, 10), new BubbleMapPoint(2, 5, 25) });
        Assert.Equal(2, scatter.Points.Count);
        Assert.Equal(4, boxes.Boxes[0].Median);
        Assert.Equal(24, heat.Cells[1].Value);
        Assert.Equal(25, bubbles.Points[1].Value);
        boxes.ClearBoxes();
        heat.ClearCells();
        bubbles.ClearPoints();
        Assert.Empty(boxes.Boxes);
        Assert.Empty(heat.Cells);
        Assert.Empty(bubbles.Points);
    }

    [AvaloniaFact]
    public void Theme_constructor_loads_its_control_resources()
    {
        var theme = new KitTheme();
        Assert.True(theme.Resources.TryGetResource(typeof(KitButton), ThemeVariant.Light, out var resource));
        Assert.IsType<ControlTheme>(resource);
    }

    [AvaloniaFact]
    public void Code_button_binding_and_activation_follow_notifying_state()
    {
        var model = new SettingsViewModel();
        var button = new KitButton { Content = "Save", Command = model.SaveCommand };
        using var binding = button.Bind(ContentControl.ContentProperty, new Binding(nameof(SettingsViewModel.DisplayName)) { Source = model, Mode = BindingMode.OneWay });
        Assert.Equal("Alex Morgan", button.Content);
        model.DisplayName = "Morgan";
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Morgan", button.Content);
        Assert.True(button.Invoke());
        button.IsLoading = true;
        Assert.False(button.CanInvoke);
        Assert.False(button.Invoke());
    }

    [AvaloniaFact]
    public void Code_adaptive_overrides_distinguish_forced_and_resolved_values()
    {
        var root = new StackPanel();
        var button = new KitButton();
        root.Children.Add(button);
        KitAdaptive.SetFormFactor(root, FormFactor.Compact);
        KitAdaptive.SetInputMode(root, InputMode.Touch);
        Assert.Equal(FormFactor.Compact, KitAdaptive.ResolveFormFactor(button));
        Assert.Equal(InputMode.Touch, KitAdaptive.ResolveInputMode(button));
        KitAdaptive.SetFormFactor(root, null);
        KitAdaptive.SetInputMode(root, null);
        Assert.Null(KitAdaptive.GetFormFactor(root));
        Assert.Equal(FormFactor.Expanded, KitAdaptive.ResolveFormFactor(button));
    }

    [AvaloniaFact]
    public void Markdown_helpers_return_edits_without_mutating_an_editor()
    {
        var edit = MarkdownSyntax.ToggleWrap("hello", 0, 5, "**");
        Assert.Equal("**hello**", edit.Text);
        Assert.Equal(2, edit.SelectionStart);
        Assert.Equal(5, edit.SelectionLength);
        var preview = MarkdownRenderer.Render("# Heading\n\nHello **world**.", new TextBlock());
        Assert.IsType<StackPanel>(preview);
    }
}
