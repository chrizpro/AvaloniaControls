using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Renders labeled marks below a horizontal slider without handling input.</summary>
public sealed class SliderMarksPresenter : Control
{
    internal Slider? Owner { get; set; }
    /// <summary>Provides slider marks presenter.</summary>
    public SliderMarksPresenter() { IsHitTestVisible = false; Height = 20; }
    /// <summary>Provides render.</summary>
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Owner is not { } slider || slider.IsRange || slider.Maximum <= slider.Minimum || slider.Orientation != Avalonia.Layout.Orientation.Horizontal) return;
        var brush = this.TryFindResource("KitBrushForegroundMuted", out var resource) && resource is IBrush found ? found : Brushes.Gray;
        foreach (var mark in slider.Marks.Where(mark => mark.Label is not null && mark.Value >= slider.Minimum && mark.Value <= slider.Maximum))
        {
            var ratio = (mark.Value - slider.Minimum) / (slider.Maximum - slider.Minimum); if (slider.IsDirectionReversed) ratio = 1 - ratio;
            var text = new FormattedText(mark.Label!, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, brush);
            var x = 10 + Math.Max(0, Bounds.Width - 20) * ratio;
            context.DrawText(text, new(Math.Clamp(x - text.Width / 2, 0, Math.Max(0, Bounds.Width - text.Width)), 0));
        }
    }
}
