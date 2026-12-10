using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides text field. adornments.</summary>
public partial class TextField
{
    /// <summary>Identifies the LeadingContent property.</summary>
    public static readonly StyledProperty<object?> LeadingContentProperty = AvaloniaProperty.Register<TextField, object?>(nameof(LeadingContent));
    /// <summary>Identifies the TrailingContent property.</summary>
    public static readonly StyledProperty<object?> TrailingContentProperty = AvaloniaProperty.Register<TextField, object?>(nameof(TrailingContent));
    /// <summary>Identifies the LeadingContentTemplate property.</summary>
    public static readonly StyledProperty<IDataTemplate?> LeadingContentTemplateProperty = AvaloniaProperty.Register<TextField, IDataTemplate?>(nameof(LeadingContentTemplate));
    /// <summary>Identifies the TrailingContentTemplate property.</summary>
    public static readonly StyledProperty<IDataTemplate?> TrailingContentTemplateProperty = AvaloniaProperty.Register<TextField, IDataTemplate?>(nameof(TrailingContentTemplate));
    /// <summary>Identifies the IsRequired property.</summary>
    public static readonly StyledProperty<bool> IsRequiredProperty = AvaloniaProperty.Register<TextField, bool>(nameof(IsRequired));
    /// <summary>Identifies the RequiredMarker property.</summary>
    public static readonly StyledProperty<string> RequiredMarkerProperty = AvaloniaProperty.Register<TextField, string>(nameof(RequiredMarker), "*");
    /// <summary>Identifies the ReserveHelperSpace property.</summary>
    public static readonly StyledProperty<bool> ReserveHelperSpaceProperty = AvaloniaProperty.Register<TextField, bool>(nameof(ReserveHelperSpace));
    /// <summary>Content before the editor, such as a search icon or currency symbol.</summary>
    public object? LeadingContent { get => GetValue(LeadingContentProperty); set => SetValue(LeadingContentProperty, value); }
    /// <summary>Content after the editor. Action controls retain their own keyboard focus.</summary>
    public object? TrailingContent { get => GetValue(TrailingContentProperty); set => SetValue(TrailingContentProperty, value); }
    /// <summary>Provides leading content template.</summary>
    public IDataTemplate? LeadingContentTemplate { get => GetValue(LeadingContentTemplateProperty); set => SetValue(LeadingContentTemplateProperty, value); }
    /// <summary>Provides trailing content template.</summary>
    public IDataTemplate? TrailingContentTemplate { get => GetValue(TrailingContentTemplateProperty); set => SetValue(TrailingContentTemplateProperty, value); }
    /// <summary>Shows a required marker. Use Form validation to enforce required input.</summary>
    public bool IsRequired { get => GetValue(IsRequiredProperty); set => SetValue(IsRequiredProperty, value); }
    /// <summary>Provides required marker.</summary>
    public string RequiredMarker { get => GetValue(RequiredMarkerProperty); set => SetValue(RequiredMarkerProperty, value); }
    /// <summary>Retains a supporting-text row to prevent validation layout jumps.</summary>
    public bool ReserveHelperSpace { get => GetValue(ReserveHelperSpaceProperty); set => SetValue(ReserveHelperSpaceProperty, value); }

    private void UpdateAdornments()
    {
        PseudoClasses.Set(":has-leading", LeadingContent is not null);
        PseudoClasses.Set(":has-trailing", TrailingContent is not null);
        PseudoClasses.Set(":required", IsRequired && !string.IsNullOrWhiteSpace(Label));
        PseudoClasses.Set(":reserve-helper", ReserveHelperSpace);
    }
}
