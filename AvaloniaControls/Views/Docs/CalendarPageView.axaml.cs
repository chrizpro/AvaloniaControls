using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;

namespace AvaloniaControls.Views.Docs;

public partial class CalendarPageView : UserControl
{
    public CalendarPageView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContextChanged += (_, _) => Hook();
    }

    private void Hook()
    {
        if (DataContext is not CalendarPageViewModel model) return;
        model.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(CalendarPageViewModel.ShowMarkers)) ApplyMarkers(model); };
        ApplyMarkers(model);
    }

    // Markers are a collection and not a property, so the page fills it from the option.
    private void ApplyMarkers(CalendarPageViewModel model)
    {
        if (this.FindControl<Control>("Cal") is not Kit.Controls.Calendar calendar) return;
        calendar.Markers.Clear();
        if (!model.ShowMarkers) return;

        var today = DateTimeOffset.Now;
        calendar.Markers.Add(new CalendarMarker(today.AddDays(2)));
        calendar.Markers.Add(new CalendarMarker(today.AddDays(2), Avalonia.Media.Brushes.Orange));
        calendar.Markers.Add(new CalendarMarker(today.AddDays(5)));
        calendar.Markers.Add(new CalendarMarker(today.AddDays(9)));
        calendar.Markers.Add(new CalendarMarker(today.AddDays(-4)));
    }
}
