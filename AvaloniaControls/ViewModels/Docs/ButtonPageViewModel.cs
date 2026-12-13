using System;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which slice of the Button surface an embedded example puts knobs on.</summary>
/// <remarks>
/// A documentation page reads better as several small examples, each about one idea, than as one
/// panel with every property on it. The preview and the snippet are the same in all of them; only
/// the editors on show change, so there is one code path behind every example on the page.
/// </remarks>
public enum ButtonExample
{
    /// <summary>Every property. The standalone playground and the device frame use this.</summary>
    All,

    /// <summary>Variant, and the label that carries it.</summary>
    Emphasis,

    /// <summary>Size, shape and full width.</summary>
    Sizing,

    /// <summary>The icon slot and which side it sits on.</summary>
    Icons,

    /// <summary>Loading and disabled, with a counter that shows activation being swallowed.</summary>
    States,
    /// <summary>Elevation, activation feedback, and motion settings.</summary>
    Feedback,
}

/// <summary>
/// Drives every Button example. The preview binds straight to these properties, and the snippet is
/// rebuilt from the same values, so the code shown can never drift from the control on screen.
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
    [NotifyPropertyChangedFor(nameof(Icon))]
    private string _iconGlyph = "✓";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isFullWidth;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isEnabled = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private int _elevation;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isRippleEnabled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isAnimationEnabled = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(LoadingContent))]
    private bool _useCustomLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ActivationSummary))]
    private int _clickCount;

    /// <summary>Creates a view model showing the editors for one example.</summary>
    public ButtonPageViewModel(ButtonExample example = ButtonExample.All)
    {
        Example = example;

        // Each example opens on the state that makes its own point: the icon example starts with an
        // icon, the sizing example with something worth resizing.
        if (example == ButtonExample.Icons)
        {
            ShowIcon = true;
        }

        if (example == ButtonExample.States)
        {
            Label = "Submit";
        }
        if (example == ButtonExample.Feedback) { Elevation = 2; IsRippleEnabled = true; }
    }

    /// <summary>Which example this instance is driving.</summary>
    public ButtonExample Example { get; }

    public ButtonVariant[] Variants { get; } = Enum.GetValues<ButtonVariant>();

    public ControlSize[] Sizes { get; } = Enum.GetValues<ControlSize>();

    public ButtonShape[] Shapes { get; } = Enum.GetValues<ButtonShape>();

    public IconPlacement[] IconPlacements { get; } = Enum.GetValues<IconPlacement>();

    /// <summary>Glyphs offered by the icon picker. Plain text, so no font dependency is added.</summary>
    public string[] IconGlyphs { get; } = ["✓", "＋", "→", "↗", "★", "⌂"];

    /// <summary>The glyph handed to the live preview. Null when the icon is switched off.</summary>
    public string? Icon => ShowIcon ? IconGlyph : null;

    // One flag per editor group, so the view can show a focused set of rows without a converter.
    public bool ShowContentRow => Example is ButtonExample.All or ButtonExample.Emphasis or ButtonExample.Icons;

    public bool ShowEmphasisRows => Example is ButtonExample.All or ButtonExample.Emphasis;

    public bool ShowSizingRows => Example is ButtonExample.All or ButtonExample.Sizing;

    public bool ShowIconRows => Example is ButtonExample.All or ButtonExample.Icons;

    public bool ShowStateRows => Example is ButtonExample.All or ButtonExample.States;
    public bool ShowFeedbackRows => Example is ButtonExample.All or ButtonExample.Feedback;
    public string? LoadingContent => UseCustomLoading ? "…" : null;

    /// <summary>Only the states example needs the counter; elsewhere it is noise.</summary>
    public bool ShowActivationCounter => Example is ButtonExample.States or ButtonExample.Feedback;

    /// <summary>Evidence that <c>IsLoading</c> swallows activation rather than merely looking busy.</summary>
    public string ActivationSummary => ClickCount switch
    {
        0 => "The command has not run yet.",
        1 => "The command has run once.",
        _ => $"The command has run {ClickCount} times.",
    };

    public string Xaml => new XamlSnippet("kit:Button")
        .Attr("Content", Label)
        .Attr("Variant", Variant, ButtonVariant.Filled)
        .Attr("Size", Size, ControlSize.Medium)
        .Attr("Shape", Shape, ButtonShape.Rounded)
        .Attr("Icon", Icon)
        .Attr("IconPlacement", ShowIcon ? IconPlacement : IconPlacement.Left, IconPlacement.Left)
        .Flag("IsLoading", IsLoading)
        .Flag("IsFullWidth", IsFullWidth)
        .Attr("IsEnabled", IsEnabled, true)
        .Attr("Elevation", Elevation, 0)
        .Flag("IsRippleEnabled", IsRippleEnabled)
        .Attr("IsAnimationEnabled", IsAnimationEnabled, true)
        .Attr("LoadingContent", LoadingContent)
        .ToString();

    /// <summary>Bound to the preview's <c>Command</c> so the counter only moves when it really fires.</summary>
    [RelayCommand]
    private void RecordActivation() => ClickCount++;
}
