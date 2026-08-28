using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaControls.ViewModels;

namespace AvaloniaControls.Views;

public partial class MainView : UserControl
{
    private const double NarrowThreshold = 900;

    public MainView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Avalonia has no media queries, so the breakpoint is applied here. Driving it off the actual
    /// arranged width - rather than off a platform check - is what lets one build serve desktop,
    /// the mobile heads and a resized browser window.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.IsNarrow = finalSize.Width < NarrowThreshold;
        }

        return base.ArrangeOverride(finalSize);
    }

    private void OnScrimPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.IsNavOpen = false;
        }
    }
}
