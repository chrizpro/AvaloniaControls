using Avalonia;
using Avalonia.Media;
using Avalonia.Input;
using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Page indicator presentations.</summary>
public enum PageIndicatorMode
{
    /// <summary>One selectable dot per page.</summary>
    Dots,
    /// <summary>Current page and total count.</summary>
    Text,
    /// <summary>A filled track showing position.</summary>
    Progress,
}
/// <summary>Additional pager presentations.</summary>
public partial class Carousel
{
    /// <summary>Identifies the IndicatorMode property.</summary>
    public static readonly StyledProperty<PageIndicatorMode> IndicatorModeProperty = AvaloniaProperty.Register<Carousel, PageIndicatorMode>(nameof(IndicatorMode));
    /// <summary>Presentation used by the page indicator.</summary>
    public PageIndicatorMode IndicatorMode { get => GetValue(IndicatorModeProperty); set => SetValue(IndicatorModeProperty, value); }
}
/// <summary>Alternative text and progress presentations for page counts.</summary>
public partial class PageIndicator
{
    /// <summary>Identifies the Mode property.</summary>
    public static readonly StyledProperty<PageIndicatorMode> ModeProperty = AvaloniaProperty.Register<PageIndicator, PageIndicatorMode>(nameof(Mode));
    /// <summary>Chooses dots, text, or a progress track.</summary>
    public PageIndicatorMode Mode { get => GetValue(ModeProperty); set => SetValue(ModeProperty, value); }
    private FormattedText IndicatorText() => new($"{(Count == 0 ? 0 : Math.Clamp(SelectedIndex + 1, 1, Count))} / {Count}", CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 13, Brush("KitBrushForeground", Brushes.Black));
    private bool DrawAlternative(DrawingContext context)
    {
        if (Mode == PageIndicatorMode.Text) { var text = IndicatorText(); context.DrawText(text, new((Bounds.Width - text.Width) / 2, (Bounds.Height - text.Height) / 2)); return true; }
        if (Mode != PageIndicatorMode.Progress) return false;
        var width = Math.Max(0, Bounds.Width - Inset * 2); var track = new Rect(Inset, (Bounds.Height - 4) / 2, width, 4);
        context.DrawRectangle(Brush("KitBrushOutlineStrong", Brushes.Gray), null, track, 2, 2);
        if (Count > 0) context.DrawRectangle(Brush("KitBrushPrimary", Brushes.RoyalBlue), null, track.WithWidth(width * Math.Clamp((SelectedIndex + 1d) / Count, 0, 1)), 2, 2);
        return true;
    }
    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var target = e.Key switch { Key.Left => SelectedIndex - 1, Key.Right => SelectedIndex + 1, Key.Home => 0, Key.End => Count - 1, _ => -1 };
        if (target >= 0) e.Handled = SelectIndex(target);
    }
}
