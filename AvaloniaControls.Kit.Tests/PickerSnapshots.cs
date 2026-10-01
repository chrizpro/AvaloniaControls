using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.ViewModels.Docs;
using AvaloniaControls.Views.Docs;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class PickerSnapshots
{
    [AvaloniaTheory]
    [InlineData(PickerExample.Dial, "dial", "Light", 760, 420)]
    [InlineData(PickerExample.Dial, "dial", "Dark", 760, 420)]
    [InlineData(PickerExample.Knob, "knob", "Light", 760, 420)]
    [InlineData(PickerExample.Knob, "knob", "Dark", 760, 420)]
    [InlineData(PickerExample.ColorPicker, "color-picker", "Light", 660, 560)]
    [InlineData(PickerExample.ColorPicker, "color-picker", "Dark", 660, 560)]
    [InlineData(PickerExample.ColorField, "color-field", "Light", 660, 400)]
    [InlineData(PickerExample.ColorField, "color-field", "Dark", 660, 400)]
    public void Focused_picker(PickerExample example, string name, string theme, double width, double height) =>
        SnapshotHarness.Capture(
            $"{name}-{theme.ToLowerInvariant()}", theme, width, height,
            new Panel { Children = { new PickersPageView { DataContext = new PickersPageViewModel(example) } } });
}
