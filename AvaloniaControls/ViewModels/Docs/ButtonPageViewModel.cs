using System;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>
/// Drives the Button page playground. The preview binds straight to these properties, and the
/// snippet is rebuilt from the same values, so the code shown can never drift from the control on
/// screen.
/// </summary>
public partial class ButtonPageViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ButtonVariant _variant = ButtonVariant.Filled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ControlSize _size = ControlSize.Medium;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private ButtonShape _shape = ButtonShape.Rounded;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private IconPlacement _iconPlacement = IconPlacement.Left;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _label = "Save changes";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(Icon))]
    private bool _showIcon;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isFullWidth;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isEnabled = true;

    public ButtonVariant[] Variants { get; } = Enum.GetValues<ButtonVariant>();

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    public ButtonShape[] Shapes { get; } = Enum.GetValues<ButtonShape>();

    public IconPlacement[] IconPlacements { get; } = Enum.GetValues<IconPlacement>();

    /// <summary>The glyph handed to the live preview. Null when the icon is switched off.</summary>
    public string? Icon => ShowIcon ? "✓" : null;

    public string Xaml => new XamlSnippet("kit:Button")
        .Attr("Content", Label)
        .Attr("Variant", Variant, ButtonVariant.Filled)
        .Attr("Size", Size, ControlSize.Medium)
        .Attr("Shape", Shape, ButtonShape.Rounded)
        .Attr("Icon", ShowIcon ? "✓" : null)
        .Attr("IconPlacement", ShowIcon ? IconPlacement : IconPlacement.Left, IconPlacement.Left)
        .Flag("IsLoading", IsLoading)
        .Flag("IsFullWidth", IsFullWidth)
        .Attr("IsEnabled", IsEnabled, true)
        .ToString();
}
