using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

public partial class AvatarPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _initials = "CW";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private ControlSize _size = ControlSize.Medium;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private AvatarShape _shape = AvatarShape.Circle;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private AvatarStatus _status = AvatarStatus.Success;

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();
    public AvatarShape[] Shapes { get; } = Enum.GetValues<AvatarShape>();
    public AvatarStatus[] Statuses { get; } = Enum.GetValues<AvatarStatus>();
    public string Xaml => new XamlSnippet("kit:Avatar")
        .Attr("Initials", Initials).Attr("Size", Size, ControlSize.Medium).Attr("Shape", Shape, AvatarShape.Circle)
        .Attr("Status", Status, AvatarStatus.None).ToString();
}

