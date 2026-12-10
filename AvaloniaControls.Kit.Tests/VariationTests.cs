using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;
using KitCheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using KitRadio = AvaloniaControls.Kit.Controls.RadioButton;
using KitSlider = AvaloniaControls.Kit.Controls.Slider;

namespace AvaloniaControls.Kit.Tests;

/// <summary>The looks and options added across the shared components: appearance, variants, sizes, counters, masks and origins.</summary>
public class VariationTests
{
    private static Window Show(Control content, double width = 480, double height = 360)
    {
        var window = new Window { Width = width, Height = height, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static T Part<T>(Control host, string name) where T : Control =>
        host.GetVisualDescendants().OfType<T>().First(control => control.Name == name);

    // ---- check box, radio button, switch ----

    [AvaloniaFact]
    public void Check_box_and_radio_button_appearance_sets_its_state_and_changes_the_checked_box()
    {
        var solid = new KitCheckBox { IsChecked = true };
        var subtle = new KitCheckBox { IsChecked = true, Appearance = Appearance.Subtle };
        var outline = new KitCheckBox { IsChecked = true, Appearance = Appearance.Outline };
        var radio = new KitRadio { IsChecked = true, Appearance = Appearance.Outline };
        Show(new StackPanel { Children = { solid, subtle, outline, radio } });

        Assert.DoesNotContain(":subtle", solid.Classes);
        Assert.Contains(":subtle", subtle.Classes);
        Assert.Contains(":outline", outline.Classes);
        Assert.Contains(":outline", radio.Classes);

        var solidBox = Part<Border>(solid, "PART_Indicator");
        var subtleBox = Part<Border>(subtle, "PART_Indicator");
        var outlineBox = Part<Border>(outline, "PART_Indicator");
        Assert.NotEqual(((Avalonia.Media.ISolidColorBrush)solidBox.Background!).Color, ((Avalonia.Media.ISolidColorBrush)subtleBox.Background!).Color);
        Assert.NotEqual(((Avalonia.Media.ISolidColorBrush)solidBox.Background!).Color, ((Avalonia.Media.ISolidColorBrush)outlineBox.Background!).Color);
        Assert.Equal(new Thickness(2), outlineBox.BorderThickness);
    }

    [AvaloniaFact]
    public void A_raised_switch_gives_its_thumb_a_shadow()
    {
        var flat = new Switch { IsChecked = true };
        var raised = new Switch { IsChecked = true, IsRaised = true };
        Show(new StackPanel { Children = { flat, raised } });

        Assert.Null(Part<Avalonia.Controls.Shapes.Ellipse>(flat, "PART_Thumb").Effect);
        Assert.NotNull(Part<Avalonia.Controls.Shapes.Ellipse>(raised, "PART_Thumb").Effect);
    }

    // ---- fields ----

    [AvaloniaFact]
    public void Autocomplete_and_otp_field_take_a_field_variant()
    {
        var autocomplete = new Autocomplete { Variant = FieldVariant.Flushed, Width = 260 };
        var otp = new OtpField { Variant = FieldVariant.Filled };
        Show(new StackPanel { Children = { autocomplete, otp } });

        Assert.Equal(FieldVariant.Flushed, autocomplete.GetVisualDescendants().OfType<TextField>().First().Variant);
        Assert.Contains(":field-filled", otp.Classes);
        otp.Variant = FieldVariant.Flushed;
        Assert.Contains(":field-flushed", otp.Classes);
        Assert.DoesNotContain(":field-filled", otp.Classes);
    }

    [AvaloniaFact]
    public void A_text_field_counts_its_characters_against_its_limit()
    {
        var field = new TextField { ShowCharacterCount = true, MaxLength = 20, Text = "hello", Width = 260 };
        Show(field);

        Assert.Equal("5 / 20", field.CharacterCountText);
        Assert.True(Part<TextBlock>(field, "PART_Counter").IsVisible);

        field.Text = "twelve chars";
        Assert.Equal("12 / 20", field.CharacterCountText);

        var unlimited = new TextField { ShowCharacterCount = true, Text = "abc", Width = 260 };
        Show(unlimited);
        Assert.Equal("3", unlimited.CharacterCountText);
    }

    [AvaloniaFact]
    public void A_mask_shapes_what_is_typed_and_keeps_the_unmasked_text()
    {
        var phone = new TextField { Mask = "(000) 000-0000", Width = 260 };
        Show(phone);

        phone.Text = "5551234567";
        Assert.Equal("(555) 123-4567", phone.Text);
        Assert.Equal("5551234567", phone.UnmaskedText);

        phone.Text = "55";
        Assert.Equal("(55", phone.Text);

        // Backspacing over a literal does not put it back.
        phone.Text = "(555) 1";
        phone.Text = "(555)";
        Assert.Equal("(555", phone.Text);
        Assert.Equal("555", phone.UnmaskedText);

        // Characters that do not fit their slot are dropped.
        phone.Text = "55a5b5";
        Assert.Equal("(555) 5", phone.Text);
        Assert.Equal("5555", phone.UnmaskedText);

        var plate = new TextField { Mask = "AA-000" };
        plate.Text = "ab123";
        Assert.Equal("ab-123", plate.Text);
        Assert.Equal("ab123", plate.UnmaskedText);
    }

    // ---- tabs ----

    [AvaloniaFact]
    public void Tabs_variant_and_strip_placement_reach_each_tab()
    {
        var tabs = new Tabs { Variant = TabsVariant.Pills, TabStripPlacement = Dock.Left, Width = 360, Height = 200 };
        tabs.Items.Add(new Tab { Header = "One", Content = "a" });
        tabs.Items.Add(new Tab { Header = "Two", Content = "b" });
        Show(tabs);

        Assert.Contains(":pills", tabs.Classes);
        var tab = tabs.Items.OfType<Tab>().First();
        Assert.Contains(":pills", tab.Classes);
        Assert.Contains(":strip-left", tab.Classes);

        tabs.Variant = TabsVariant.Enclosed;
        tabs.TabStripPlacement = Dock.Top;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains(":enclosed", tab.Classes);
        Assert.DoesNotContain(":pills", tab.Classes);
        Assert.DoesNotContain(":strip-left", tab.Classes);
    }

    // ---- dialog ----

    [AvaloniaFact]
    public void A_dialog_width_comes_from_its_size_unless_one_is_set_directly()
    {
        var dialog = new Dialog { Title = "Sized" };
        Assert.Equal(480, dialog.EffectiveSurfaceMaxWidth);

        dialog.Size = DialogSize.Small;
        Assert.Equal(360, dialog.EffectiveSurfaceMaxWidth);
        dialog.Size = DialogSize.ExtraLarge;
        Assert.Equal(880, dialog.EffectiveSurfaceMaxWidth);

        dialog.SurfaceMaxWidth = 500;
        dialog.Size = DialogSize.Small;
        Assert.Equal(500, dialog.EffectiveSurfaceMaxWidth);

        Assert.DoesNotContain(":full-screen", dialog.Classes);
        dialog.Size = DialogSize.Full;
        Assert.Contains(":full-screen", dialog.Classes);
    }

    [AvaloniaFact]
    public void A_dialog_can_sit_against_the_top_or_bottom_edge()
    {
        var dialog = new Dialog { Title = "Placed", IsOpen = true, Placement = DialogPlacement.Top };
        Show(dialog, 480, 480);
        Assert.Contains(":top", dialog.Classes);
        Assert.Equal(Avalonia.Layout.VerticalAlignment.Top, Part<Border>(dialog, "PART_Surface").VerticalAlignment);

        dialog.Placement = DialogPlacement.Bottom;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(Avalonia.Layout.VerticalAlignment.Bottom, Part<Border>(dialog, "PART_Surface").VerticalAlignment);
    }

    // ---- alert ----

    [AvaloniaFact]
    public void An_alert_can_be_solid_outlined_neutral_or_loading()
    {
        var alert = new Alert { Severity = AlertSeverity.Error, Appearance = Appearance.Solid, Content = "Failed" };
        Show(alert);

        Assert.Contains(":solid", alert.Classes);
        var root = Part<Border>(alert, "PART_Root");
        Assert.True(alert.TryFindResource("KitBrushDanger", alert.ActualThemeVariant, out var danger));
        Assert.Equal(((Avalonia.Media.ISolidColorBrush)danger!).Color, ((Avalonia.Media.ISolidColorBrush)root.Background!).Color);

        alert.Appearance = Appearance.Outline;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains(":outline", alert.Classes);
        Assert.Equal(Avalonia.Media.Colors.Transparent, ((Avalonia.Media.ISolidColorBrush)Part<Border>(alert, "PART_Root").Background!).Color);

        alert.Severity = AlertSeverity.Neutral;
        Assert.Contains(":neutral", alert.Classes);

        Assert.False(Part<Progress>(alert, "PART_Spinner").IsVisible);
        alert.IsLoading = true;
        Dispatcher.UIThread.RunJobs();
        Assert.True(Part<Progress>(alert, "PART_Spinner").IsVisible);
        Assert.False(Part<TextBlock>(alert, "PART_InfoIcon").IsVisible);
    }

    // ---- slider ----

    [AvaloniaFact]
    public void A_slider_with_a_center_origin_fills_between_the_middle_and_the_thumb()
    {
        var slider = new KitSlider { Minimum = -10, Maximum = 10, Value = 5, Origin = SliderOrigin.Center, Width = 300 };
        Show(slider);
        var fill = Part<Border>(slider, "PART_OriginFill");

        Assert.Contains(":origin-offset", slider.Classes);
        Assert.True(fill.IsVisible);
        Assert.True(fill.Width > 20);

        var rightOfCenter = fill.Margin.Left;
        slider.Value = -5;
        Dispatcher.UIThread.RunJobs();
        Assert.True(fill.Margin.Left < rightOfCenter);

        slider.Origin = SliderOrigin.Start;
        Assert.False(fill.IsVisible);
        Assert.DoesNotContain(":origin-offset", slider.Classes);

        slider.Origin = SliderOrigin.Center;
        slider.IsRange = true;
        Assert.False(fill.IsVisible);
    }

    // ---- badge, chip, avatar ----

    [AvaloniaFact]
    public void Badge_and_chip_appearances_set_their_state()
    {
        var subtle = new Badge { Count = 3, Appearance = Appearance.Subtle };
        var outline = new Badge { Count = 3, Appearance = Appearance.Outline };
        var dot = new Badge { IsDot = true, Appearance = Appearance.Outline };
        var tonal = new Chip { Content = "Tonal", Variant = ChipVariant.Tonal };
        var solid = new Chip { Content = "Solid", Variant = ChipVariant.Solid };

        Assert.Contains(":subtle", subtle.Classes);
        Assert.Contains(":outline", outline.Classes);
        Assert.DoesNotContain(":outline", dot.Classes);
        Assert.Contains(":tonal", tonal.Classes);
        Assert.Contains(":solid", solid.Classes);
    }

    [AvaloniaFact]
    public void An_avatar_can_be_any_size_and_picks_a_color_from_the_person()
    {
        var avatar = new Avatar { Initials = "AM", Diameter = 72 };
        Assert.Equal(72, avatar.Width);
        Assert.Equal(72, avatar.Height);
        Assert.True(avatar.FontSize > 20);

        string Tone(string seed) => string.Join("", new Avatar { Initials = "XX", ColorSeed = seed, AutoColor = true }.Classes.Where(c => c.StartsWith(":tone-")));

        Assert.Equal(Tone("Ada Lovelace"), Tone("Ada Lovelace"));
        var tones = new[] { "Ada", "Grace", "Alan", "Linus", "Margaret", "Dennis", "Barbara", "Ken" }.Select(Tone).Distinct().Count();
        Assert.True(tones > 1);
        Assert.Empty(new Avatar { Initials = "AM" }.Classes.Where(c => c.StartsWith(":tone-")));
    }

    // ---- button, progress, card, accordion ----

    [AvaloniaFact]
    public void A_loading_button_can_say_what_it_is_doing_and_put_the_spinner_after_it()
    {
        var button = new KitButton { Content = "Save", LoadingText = "Saving…", IsLoading = true };
        Show(button);

        Assert.False(Part<Avalonia.Controls.Presenters.ContentPresenter>(button, "PART_ContentPresenter").IsVisible);
        Assert.True(Part<TextBlock>(button, "PART_LoadingText").IsVisible);
        Assert.True(Part<Progress>(button, "PART_ProgressRing").IsVisible);
        Assert.False(Part<Progress>(button, "PART_ProgressRingRight").IsVisible);

        button.LoadingPlacement = IconPlacement.Right;
        Dispatcher.UIThread.RunJobs();
        Assert.False(Part<Progress>(button, "PART_ProgressRing").IsVisible);
        Assert.True(Part<Progress>(button, "PART_ProgressRingRight").IsVisible);

        button.IsLoading = false;
        Dispatcher.UIThread.RunJobs();
        Assert.True(Part<Avalonia.Controls.Presenters.ContentPresenter>(button, "PART_ContentPresenter").IsVisible);
    }

    [AvaloniaFact]
    public void A_progress_bar_can_be_striped_and_square()
    {
        var bar = new Progress { Value = 40, Width = 240, IsStriped = true, Shape = ProgressShape.Square };
        Show(bar);

        Assert.True(Part<Border>(bar, "PART_Stripes").IsVisible);
        Assert.Equal(new CornerRadius(0), Part<Border>(bar, "PART_Track").CornerRadius);

        bar.Shape = ProgressShape.Rounded;
        bar.IsStriped = false;
        Dispatcher.UIThread.RunJobs();
        Assert.False(Part<Border>(bar, "PART_Stripes").IsVisible);
        Assert.Equal(new CornerRadius(4), Part<Border>(bar, "PART_Track").CornerRadius);
    }

    [AvaloniaFact]
    public void A_card_size_sets_the_room_inside()
    {
        var small = new Card { Size = ControlSize.Small, Content = "x" };
        var large = new Card { Size = ControlSize.Large, Content = "x" };
        var medium = new Card { Content = "x" };
        Show(new StackPanel { Children = { small, medium, large } });

        Assert.Equal(new Thickness(12), small.Padding);
        Assert.Equal(new Thickness(28), large.Padding);
        Assert.NotEqual(small.Padding, medium.Padding);
        Assert.NotEqual(large.Padding, medium.Padding);
    }

    [AvaloniaFact]
    public void An_accordion_variant_reaches_its_panels()
    {
        var accordion = new Accordion { Variant = AccordionVariant.Plain };
        var item = new AccordionItem { Header = "One", Content = "a" };
        accordion.Items.Add(item);
        Show(accordion);

        Assert.Contains(":plain", item.Classes);
        accordion.Variant = AccordionVariant.Filled;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains(":filled", item.Classes);
        Assert.DoesNotContain(":plain", item.Classes);
    }
}
