using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;

namespace AvaloniaControls.Kit.Tests;

/// <summary>What a check box looks like for each combination of state, appearance, size and theme.</summary>
public class CheckBoxAppearanceTests
{
    private static Frame Draw(string theme, Action<KitCheckBox> configure)
    {
        var box = new KitCheckBox { Margin = new Thickness(16) };
        configure(box);
        return Frame.Render(box, theme, 64, 56);
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Solid_box_is_filled_with_primary_only_when_checked(string theme)
    {
        using var off = Draw(theme, b => b.IsChecked = false);
        using var on = Draw(theme, b => b.IsChecked = true);

        Assert.True(off.Count("KitBrushPrimary") == 0, "An unchecked box must not paint the primary fill.");
        Assert.True(on.Count("KitBrushPrimary") > 150, "A checked box must paint a primary fill.");
        Assert.True(on.Count("KitBrushForegroundOnAccent") > 8, "A checked box must draw its checkmark in the on-accent color.");
        Assert.True(on.DifferenceFrom(off) > 0.05);
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Indeterminate_box_is_filled_and_differs_from_checked(string theme)
    {
        using var mixed = Draw(theme, b => { b.IsThreeState = true; b.IsChecked = null; });
        using var on = Draw(theme, b => b.IsChecked = true);

        Assert.True(mixed.Count("KitBrushPrimary") > 150);
        Assert.True(mixed.DifferenceFrom(on) > 0.005, "The dash and the checkmark must look different.");
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Disabled_box_never_paints_primary(string theme)
    {
        using var disabled = Draw(theme, b => { b.IsChecked = true; b.IsEnabled = false; });
        using var enabled = Draw(theme, b => b.IsChecked = true);

        Assert.Equal(0, disabled.Count("KitBrushPrimary"));
        Assert.True(disabled.Count("KitBrushDisabledBackground") > 100);
        Assert.True(disabled.DifferenceFrom(enabled) > 0.05);
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Appearance_changes_how_the_checked_box_is_colored(string theme)
    {
        using var solid = Draw(theme, b => { b.Appearance = Appearance.Solid; b.IsChecked = true; });
        using var subtle = Draw(theme, b => { b.Appearance = Appearance.Subtle; b.IsChecked = true; });
        using var outline = Draw(theme, b => { b.Appearance = Appearance.Outline; b.IsChecked = true; });

        // Subtle: a tinted box and a mark in the primary text color, never the solid primary fill.
        Assert.True(subtle.Count("KitBrushPrimarySubtle") > 100);
        Assert.True(subtle.Count("KitBrushPrimaryText") > 4);
        Assert.True(subtle.Count("KitBrushPrimary") < solid.Count("KitBrushPrimary") / 4);

        // Outline: the border and the mark are primary, the inside stays a neutral surface.
        Assert.True(outline.Count("KitBrushPrimary") > 20);
        Assert.True(outline.Count("KitBrushPrimary") < solid.Count("KitBrushPrimary") / 2);
        Assert.True(outline.Count("KitBrushSurfaceRaised") > 60);

        Assert.True(solid.DifferenceFrom(subtle) > 0.02);
        Assert.True(solid.DifferenceFrom(outline) > 0.02);
        Assert.True(subtle.DifferenceFrom(outline) > 0.02);
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Size_scales_the_box(string theme)
    {
        int Area(ControlSize size)
        {
            using var frame = Draw(theme, b => { b.Size = size; b.IsChecked = true; });
            return frame.Count("KitBrushPrimary");
        }

        var small = Area(ControlSize.Small);
        var medium = Area(ControlSize.Medium);
        var large = Area(ControlSize.Large);
        Assert.True(small < medium && medium < large, $"Box area should grow with size, got {small} < {medium} < {large}.");
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Invalid_unchecked_box_draws_a_danger_border_and_checking_it_removes_it(string theme)
    {
        using var invalid = Draw(theme, b => b.Classes.Add("invalid"));
        using var valid = Draw(theme, b => { });
        using var checkedInvalid = Draw(theme, b => { b.Classes.Add("invalid"); b.IsChecked = true; });

        var dangerWhenInvalid = invalid.Count("KitBrushDanger", tolerance: 60);
        Assert.True(dangerWhenInvalid > 30, $"invalid box danger pixels: {dangerWhenInvalid}");
        Assert.Equal(0, valid.Count("KitBrushDanger", tolerance: 60));
        Assert.Equal(0, checkedInvalid.Count("KitBrushDanger", tolerance: 60));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Content_is_drawn_beside_the_box(string theme)
    {
        using var bare = Frame.Render(new KitCheckBox { Margin = new Thickness(16) }, theme, 200, 56);
        using var labelled = Frame.Render(new KitCheckBox { Margin = new Thickness(16), Content = "Remember me" }, theme, 200, 56);

        Assert.True(labelled.InkBounds()!.Value.Width > bare.InkBounds()!.Value.Width + 30);
    }
}
