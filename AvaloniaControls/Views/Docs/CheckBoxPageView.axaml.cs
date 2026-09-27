using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaControls.Views.Docs;

public partial class CheckBoxPageView : UserControl
{
    public CheckBoxPageView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}

