using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The dial's geometry — which value a point on the face means, and what happens in the gap between
/// the ends — and the colour picker keeping its square, its strips, its hex field and its swatches
/// describing one colour.
/// </summary>
public class DialAndColorTests
{
    [AvaloniaFact]
    public void Dial_and_color_intent_methods_apply_their_policies()
    {
        var dial = new Dial { Minimum = 0, Maximum = 10, Value = 2, CanChangeValue = value => value != 5 };
        Assert.False(dial.SetDialValue(5));
        Assert.True(dial.SetDialValue(7));

        var picker = new ColorPicker { CanSelectColor = color => color != Colors.Red };
        Assert.False(picker.SetColor(Colors.Red));
        Assert.True(picker.CommitHex("#00FF00"));
        Assert.Equal(Colors.Lime, picker.Color);
    }
    private static Window Show(Control content, double width = 400, double height = 600)
    {
        var window = new Window { Width = width, Height = height, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static Point On(Window window, Visual target, double x, double y) =>
        target.TranslatePoint(new Point(target.Bounds.Width * x, target.Bounds.Height * y), window)!.Value;

    private static void Press(Window window, Point point)
    {
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Every_control_theme_resolves_and_applies()
    {
        foreach (var control in new Control[] { new Dial(), new Knob(), new ColorPicker(), new ColorField(), new ColorPalette(), new ColorSwatch() })
        {
            Show(control);
            control.ApplyTemplate();

            Assert.True(control is TemplatedControl { Template: not null }, $"{control.GetType().Name} has no control theme.");
        }
    }

    [AvaloniaFact]
    public void Dial_value_follows_the_angle_of_the_press()
    {
        var dial = new Dial { Minimum = 0, Maximum = 100, Value = 0 };
        var window = Show(new StackPanel { Children = { dial } });
        var gauge = dial.GetVisualDescendants().OfType<DialGauge>().Single();

        // Twelve o'clock is half way round a 270 degree arc that starts at half past seven.
        Press(window, On(window, gauge, 0.5, 0.08));
        Assert.Equal(50, dial.Value, 0);
        Assert.Equal(0.5, dial.Fraction, 2);

        // Three o'clock is five sixths of the way.
        Press(window, On(window, gauge, 0.92, 0.5));
        Assert.Equal(83, dial.Value, 0);

        // The gap at the bottom belongs to whichever end is nearer.
        Press(window, On(window, gauge, 0.42, 0.95));
        Assert.Equal(0, dial.Value);
        Press(window, On(window, gauge, 0.58, 0.95));
        Assert.Equal(100, dial.Value);
    }

    [AvaloniaFact]
    public void Dragging_a_dial_past_its_end_does_not_wrap_to_the_other()
    {
        var dial = new Dial { Minimum = 0, Maximum = 100 };
        var window = Show(new StackPanel { Children = { dial } });
        var gauge = dial.GetVisualDescendants().OfType<DialGauge>().Single();

        window.MouseDown(On(window, gauge, 0.92, 0.5), MouseButton.Left);
        window.MouseMove(On(window, gauge, 0.85, 0.85));
        window.MouseMove(On(window, gauge, 0.55, 0.95));
        Assert.Equal(100, dial.Value);

        // Carrying on round into the first half of the arc is still "past the maximum".
        window.MouseMove(On(window, gauge, 0.2, 0.85));
        Assert.Equal(100, dial.Value);

        window.MouseUp(On(window, gauge, 0.2, 0.85), MouseButton.Left);
        Assert.DoesNotContain(":dragging", dial.Classes);
    }

    [AvaloniaFact]
    public void Dial_snaps_to_ticks_and_steps_from_the_keyboard()
    {
        var dial = new Dial { Minimum = 0, Maximum = 10, TickFrequency = 2, IsSnapToTickEnabled = true };
        var window = Show(new StackPanel { Children = { dial } });
        var gauge = dial.GetVisualDescendants().OfType<DialGauge>().Single();

        Assert.Equal(6, dial.TickCount);

        // Twelve o'clock is 5, which is not a tick.
        Press(window, On(window, gauge, 0.5, 0.08));
        Assert.Contains(dial.Value, new[] { 4d, 6d });

        dial.Value = 4;
        window.KeyPressQwerty(PhysicalKey.ArrowUp, RawInputModifiers.None);
        Assert.Equal(6, dial.Value);

        window.KeyPressQwerty(PhysicalKey.End, RawInputModifiers.None);
        Assert.Equal(10, dial.Value);
        window.KeyPressQwerty(PhysicalKey.ArrowUp, RawInputModifiers.None);
        Assert.Equal(10, dial.Value);

        window.KeyPressQwerty(PhysicalKey.Home, RawInputModifiers.None);
        Assert.Equal(0, dial.Value);
    }

    [AvaloniaFact]
    public void Dial_formats_its_value_and_reports_its_size()
    {
        var dial = new Dial { Maximum = 100, Value = 42, FormatString = "{0:0}%", Size = ControlSize.Large, Label = "Volume" };

        Assert.Equal("42%", dial.ValueText);
        Assert.Contains(":large", dial.Classes);
        Assert.Contains(":has-label", dial.Classes);
    }

    [AvaloniaFact]
    public void Dial_and_knob_have_distinct_faces_but_share_range_behavior()
    {
        var dial = new Dial { Maximum = 100 };
        var knob = new Knob { Maximum = 100 };
        Show(new StackPanel { Children = { dial, knob } });

        Assert.Single(dial.GetVisualDescendants().OfType<DialFace>());
        Assert.Single(knob.GetVisualDescendants().OfType<KnobFace>());
        Assert.True(knob.SetKnobValue(72));
        Assert.Equal(72, knob.Value);
        Assert.True(dial.SetDialValue(72));
        Assert.Equal(72, dial.Value);
    }

    [AvaloniaFact]
    public void Setting_the_colour_moves_the_square_the_hex_and_the_swatch()
    {
        var picker = new ColorPicker();
        Show(picker);

        picker.Color = Color.FromRgb(0xE5, 0x39, 0x35);

        Assert.Equal("#E53935", picker.HexText);
        Assert.InRange(picker.Hue, 0, 5);
        Assert.True(picker.Saturation > 0.7);
        Assert.Equal(picker.Color, picker.GetVisualDescendants().OfType<ColorPalette>().Single().SelectedColor);
        Assert.Equal("#E53935", picker.GetVisualDescendants().OfType<TextBox>().Single().Text);
    }

    [AvaloniaFact]
    public void Moving_the_square_and_the_hue_strip_changes_the_colour()
    {
        var changes = 0;
        var picker = new ColorPicker { Color = Colors.Red };
        picker.ColorChanged += (_, _) => changes++;
        var window = Show(picker);
        var spectrum = picker.GetVisualDescendants().OfType<ColorSpectrum>().Single();
        var hue = picker.GetVisualDescendants().OfType<ColorTrack>().First(t => t.Kind == ColorTrackKind.Hue);

        // Dragged out past the top right corner: the pure hue.
        window.MouseDown(On(window, spectrum, 0.5, 0.5), MouseButton.Left);
        Assert.NotEqual(Colors.Red, picker.Color);
        window.MouseMove(On(window, spectrum, 1.3, -0.3));
        window.MouseUp(On(window, spectrum, 1.3, -0.3), MouseButton.Left);
        Assert.Equal(Colors.Red, picker.Color);

        // Dragged off the bottom edge: the thumb stops at the edge, which is black whatever the hue.
        window.MouseDown(On(window, spectrum, 0.5, 0.5), MouseButton.Left);
        window.MouseMove(On(window, spectrum, 0.5, 1.4));
        window.MouseUp(On(window, spectrum, 0.5, 1.4), MouseButton.Left);
        Assert.Equal(Colors.Black, picker.Color);
        Assert.Equal("#000000", picker.HexText);

        // Back to the top right, then a third of the way along the hue strip: green.
        spectrum.Saturation = 1;
        spectrum.Brightness = 1;
        hue.Value = 120;
        Assert.Equal(Color.FromRgb(0, 255, 0), picker.Color);
        Assert.True(changes >= 3);
    }

    [AvaloniaFact]
    public void A_grey_does_not_forget_the_hue_it_was_reached_from()
    {
        // Converting grey back from RGB gives hue zero. If the picker took that, dragging the thumb
        // to the grey edge and back would come out red, whatever colour it started as.
        var picker = new ColorPicker { Color = Color.FromRgb(0, 0, 255) };
        Show(picker);
        Assert.Equal(240, picker.Hue, 0);

        picker.Saturation = 0;
        Assert.Equal(Colors.White, picker.Color);
        Assert.Equal(240, picker.Hue, 0);

        picker.Saturation = 1;
        Assert.Equal(Color.FromRgb(0, 0, 255), picker.Color);
    }

    [AvaloniaFact]
    public void Hex_is_taken_when_it_parses_and_waited_on_when_it_does_not()
    {
        var picker = new ColorPicker { Color = Colors.Black };
        Show(picker);
        var box = picker.GetVisualDescendants().OfType<TextBox>().Single();

        box.Text = "#1E8";
        Assert.Equal(Color.FromRgb(0x11, 0xEE, 0x88), picker.Color);

        // Left as typed: rewriting it to six digits would move the text under the caret.
        Assert.Equal("#1E8", box.Text);

        box.Text = "#1E88";
        Assert.Equal(Color.FromRgb(0x11, 0xEE, 0x88), picker.Color);

        box.Text = "1e88e5";
        Assert.Equal(Color.FromRgb(0x1E, 0x88, 0xE5), picker.Color);

        box.Text = "not a colour";
        Assert.Equal(Color.FromRgb(0x1E, 0x88, 0xE5), picker.Color);
    }

    [AvaloniaFact]
    public void Alpha_is_kept_only_when_enabled()
    {
        var picker = new ColorPicker { Color = Color.FromArgb(0x80, 0x10, 0x20, 0x30) };
        Show(picker);

        // Not enabled: the colour is made opaque rather than carrying an alpha nothing can edit.
        Assert.Equal(Color.FromRgb(0x10, 0x20, 0x30), picker.Color);
        Assert.Equal("#102030", picker.HexText);

        picker.IsAlphaEnabled = true;
        Assert.Equal("#FF102030", picker.HexText);

        picker.Alpha = 0.5;
        Assert.Equal(128, picker.Color.A, 1d);
        Assert.StartsWith("#8", picker.HexText);

        picker.IsAlphaEnabled = false;
        Assert.Equal(255, picker.Color.A);
    }

    [AvaloniaFact]
    public void Pressing_a_swatch_chooses_it()
    {
        var picker = new ColorPicker();
        var window = Show(picker);
        var swatch = picker.GetVisualDescendants().OfType<ColorSwatch>().First();

        Press(window, On(window, swatch, 0.5, 0.5));

        Assert.Equal(ColorPalette.DefaultColors[0], picker.Color);
        Assert.Contains(":selected", swatch.Classes);

        // A colour that is not a swatch selects none of them.
        picker.Color = Color.FromRgb(1, 2, 3);
        Assert.DoesNotContain(":selected", swatch.Classes);
    }

    [AvaloniaFact]
    public void Color_field_opens_a_popup_and_takes_the_colour_chosen_in_it()
    {
        var field = new ColorField { Label = "Accent", Color = Colors.Red };
        var window = Show(new StackPanel { Margin = new Thickness(20), Children = { field } }, width: 900);
        var button = field.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_Button");

        Assert.Equal("#FF0000", field.HexText);
        Assert.False(field.UsesSheet);

        Press(window, On(window, button, 0.5, 0.5));
        Assert.True(field.IsOpen);

        var popup = field.GetVisualDescendants().OfType<Popup>().Single();
        Assert.True(popup.IsOpen);

        var picker = (ColorPicker)((Border)popup.Child!).Child!;
        Assert.Equal(Colors.Red, picker.Color);

        picker.Color = Color.FromRgb(0x1E, 0x88, 0xE5);
        Assert.Equal(Color.FromRgb(0x1E, 0x88, 0xE5), field.Color);
        Assert.Equal("#1E88E5", field.HexText);

        field.IsOpen = false;
        Assert.False(popup.IsOpen);
    }

    [AvaloniaFact]
    public void Color_field_opens_a_sheet_instead_when_the_window_is_compact()
    {
        var field = new ColorField { Label = "Accent", Color = Colors.Red };
        KitAdaptive.SetFormFactor(field, FormFactor.Compact);
        var window = Show(new StackPanel { Children = { field } });

        field.IsOpen = true;
        Dispatcher.UIThread.RunJobs();

        var sheet = OverlayLayer.GetOverlayLayer(window)!.Children.OfType<Sheet>().Single();
        Assert.True(sheet.IsOpen);
        Assert.Equal("Accent", sheet.Title);
        Assert.False(field.GetVisualDescendants().OfType<Popup>().Single().IsOpen);

        ((ColorPicker)sheet.Content!).Color = Colors.Blue;
        Assert.Equal(Colors.Blue, field.Color);
    }
}
