using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaControls.Views.Docs;

public partial class ThemingPageView : UserControl
{
    public ThemingPageView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
