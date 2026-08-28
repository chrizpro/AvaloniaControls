using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaControls.Views.Docs;

public partial class CardPageView : UserControl
{
    public CardPageView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
