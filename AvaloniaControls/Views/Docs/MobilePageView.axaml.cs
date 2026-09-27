using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaControls.Views.Docs;

public partial class MobilePageView : UserControl
{
    public MobilePageView() => AvaloniaXamlLoader.Load(this);
}
