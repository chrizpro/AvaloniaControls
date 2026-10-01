using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Converts entry spacing to the timeline body's trailing margin.</summary>
public sealed class TimelineSpacingConverter : IValueConverter
{
    /// <summary>Shared converter instance.</summary>
    public static TimelineSpacingConverter Instance { get; } = new();
    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => new Thickness(12, 0, 0, value is double spacing ? spacing : 26);
    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => AvaloniaProperty.UnsetValue;
}
