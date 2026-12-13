using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaControls.Inspector.Tests;

public partial class SourceView : UserControl
{
    public SourceView() => AvaloniaXamlLoader.Load(this);
}

public sealed class SourceViewModel
{
    public string Title => "Settings";
}
