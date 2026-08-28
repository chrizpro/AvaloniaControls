using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaControls.Views.Docs;

public partial class DropdownPageView : UserControl
{
    public DropdownPageView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
