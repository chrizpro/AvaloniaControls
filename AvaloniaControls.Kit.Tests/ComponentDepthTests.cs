using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;
using KitDialog = AvaloniaControls.Kit.Controls.Dialog;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;

namespace AvaloniaControls.Kit.Tests;

public class ComponentDepthTests
{
    [AvaloniaFact]
    public void Dialog_playground_fits_a_phone_width()
    {
        var view = new AvaloniaControls.Views.Docs.DialogPageView { DataContext = new AvaloniaControls.ViewModels.Docs.DialogPageViewModel() };
        var window = new Window { Width = 390, Height = 800, Content = new ScrollViewer { Content = view } };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var dialog = view.GetVisualDescendants().OfType<KitDialog>().Single();
            var origin = dialog.TranslatePoint(default, window)!.Value;
            Assert.True(origin.X >= 0);
            Assert.True(origin.X + dialog.Bounds.Width <= 390);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Button_feedback_keeps_pointer_keyboard_and_loading_activation_consistent()
    {
        var button = new KitButton { Content = "Save", IsRippleEnabled = true, Elevation = 2 };
        var count = 0;
        button.Click += (_, _) => count++;
        var window = new Window { Width = 400, Height = 200, Content = button };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(1, count);
            button.Focus();
            window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
            Assert.Equal(2, count);
            Assert.True(button.Invoke());
            Assert.Equal(3, count);
            button.IsLoading = true;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.False(button.Invoke());
            Assert.Equal(3, count);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Button_template_honors_elevation_motion_and_custom_loading_content()
    {
        var button = new KitButton { Content = "Save", Elevation = 2, IsAnimationEnabled = false, IsLoading = true, LoadingContent = "Working" };
        var window = new Window { Content = button };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var root = button.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_Root");
            Assert.Null(root.Transitions);
            Assert.True(button.TryFindResource("KitShadow2", button.ActualThemeVariant, out var shadow));
            Assert.Equal((BoxShadows)shadow!, root.BoxShadow);
            Assert.False(button.GetVisualDescendants().OfType<Progress>().Single(p => p.Name == "PART_ProgressRing").IsVisible);
            Assert.Contains(button.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Working");
            button.LoadingContent = null;
            Assert.True(button.GetVisualDescendants().OfType<Progress>().Single(p => p.Name == "PART_ProgressRing").IsVisible);
            button.IsAnimationEnabled = true;
            Assert.NotNull(root.Transitions);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Dialog_dismissal_policies_gate_real_escape_scrim_and_close_command()
    {
        var dialog = new KitDialog { IsOpen = true, Title = "Edit", Content = new TextBlock { Text = "Body" }, CloseOnEscape = false, CloseOnScrim = false };
        var window = new Window { Width = 600, Height = 400, Content = dialog };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            dialog.Focus();
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.MouseDown(new Point(8, 8), MouseButton.Left);
            window.MouseUp(new Point(8, 8), MouseButton.Left);
            Assert.True(dialog.IsOpen);
            dialog.CloseOnScrim = true;
            window.MouseDown(new Point(8, 8), MouseButton.Left);
            window.MouseUp(new Point(8, 8), MouseButton.Left);
            Assert.False(dialog.IsOpen);
            dialog.Open();
            dialog.ShowCloseButton = false;
            Assert.True(dialog.CloseCommand.CanExecute(null));
            Assert.False(dialog.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single(b => b.Name == "PART_CloseButton").IsVisible);
            dialog.CloseOnEscape = true;
            dialog.Focus();
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            Assert.False(dialog.IsOpen);
            dialog.Open();
            dialog.IsDismissible = false;
            Assert.False(dialog.CloseCommand.CanExecute(null));
            Assert.False(dialog.Close(DialogCloseReason.ScrimPressed));
            Assert.True(dialog.Close());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Dialog_surface_limits_scroll_the_body_and_fullscreen_fills_host()
    {
        var dialog = new KitDialog { IsOpen = true, IsFullWidth = true, SurfaceMaxWidth = 360, SurfaceMaxHeight = 250, Title = "Long form", Content = new Border { Height = 900 } };
        var window = new Window { Width = 600, Height = 400, Content = dialog };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var surface = dialog.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_Surface");
            var scroll = dialog.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_BodyScroll");
            Assert.Equal(360, surface.Bounds.Width);
            Assert.Equal(250, surface.Bounds.Height);
            Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
            dialog.IsFullScreen = true;
            window.UpdateLayout();
            Assert.Equal(600, surface.Bounds.Width);
            Assert.Equal(400, surface.Bounds.Height);
            Assert.Equal(new CornerRadius(0), surface.CornerRadius);
        }
        finally { window.Close(); }
    }
}
