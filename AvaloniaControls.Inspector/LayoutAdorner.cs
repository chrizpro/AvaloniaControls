using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AvaloniaControls.Inspector;

internal sealed class LayoutAdorner(Control target, bool showSpacing) : Control
{
    private static readonly IBrush Outline = Brush.Parse("#3273DC");
    private static readonly IBrush MarginFill = Brush.Parse("#70E0A247");
    private static readonly IBrush PaddingFill = Brush.Parse("#7025B58A");
    private static readonly IBrush SelectionFill = Brush.Parse("#183273DC");
    private static readonly Pen BoundsPen = new(Outline, 2);

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var bounds = new Rect(Bounds.Size);
        if (showSpacing)
        {
            var margin = Positive(target.Margin);
            var outer = new Rect(-margin.Left, -margin.Top,
                bounds.Width + margin.Left + margin.Right, bounds.Height + margin.Top + margin.Bottom);
            PaintBands(context, MarginFill, outer, bounds);
            var padding = GetPadding(target);
            if (padding != null)
            {
                var border = target switch
                {
                    Border item => item.BorderThickness,
                    TemplatedControl item => item.BorderThickness,
                    _ => default
                };
                var inner = Inset(bounds, border);
                PaintBands(context, PaddingFill, inner, Inset(inner, padding.Value));
            }
        }
        context.DrawRectangle(showSpacing ? null : SelectionFill, BoundsPen, bounds);
    }

    internal static Thickness? GetPadding(Control control) => control switch
    {
        Decorator item => item.Padding,
        TemplatedControl item => item.Padding,
        TextBlock item => item.Padding,
        _ => null
    };

    private static Thickness Positive(Thickness spacing) => new(Math.Max(0, spacing.Left), Math.Max(0, spacing.Top),
        Math.Max(0, spacing.Right), Math.Max(0, spacing.Bottom));

    private static Rect Inset(Rect bounds, Thickness spacing)
    {
        spacing = Positive(spacing);
        var left = Math.Min(spacing.Left, bounds.Width);
        var top = Math.Min(spacing.Top, bounds.Height);
        return new Rect(bounds.X + left, bounds.Y + top,
            Math.Max(0, bounds.Width - left - spacing.Right), Math.Max(0, bounds.Height - top - spacing.Bottom));
    }

    private static void PaintBands(DrawingContext context, IBrush brush, Rect outer, Rect inner)
    {
        void Band(double x, double y, double width, double height)
        {
            if (width > 0 && height > 0) context.DrawRectangle(brush, null, new Rect(x, y, width, height));
        }
        Band(outer.X, outer.Y, outer.Width, inner.Y - outer.Y);
        Band(outer.X, inner.Bottom, outer.Width, outer.Bottom - inner.Bottom);
        Band(outer.X, inner.Y, inner.X - outer.X, inner.Height);
        Band(inner.Right, inner.Y, outer.Right - inner.Right, inner.Height);
    }
}
