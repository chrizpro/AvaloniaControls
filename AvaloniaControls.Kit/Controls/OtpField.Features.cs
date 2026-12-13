using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

public partial class OtpField
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<FieldVariant> VariantProperty = AvaloniaProperty.Register<OtpField, FieldVariant>(nameof(Variant));

    private static readonly IDisposable VariantHook =
        VariantProperty.Changed.AddClassHandler<OtpField>((field, _) => field.UpdateVariantClasses());

    /// <summary>
    /// How the boxes are drawn: outlined, the default; filled with a tint; or flushed, a line under each character
    /// with no box around it.
    /// </summary>
    public FieldVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    private void UpdateVariantClasses()
    {
        PseudoClasses.Set(":field-outlined", Variant == FieldVariant.Outlined);
        PseudoClasses.Set(":field-filled", Variant == FieldVariant.Filled);
        PseudoClasses.Set(":field-flushed", Variant == FieldVariant.Flushed);
    }

    /// <summary>Defines submission on a complete user edit.</summary>
    public static readonly StyledProperty<bool> AutoSubmitProperty = AvaloniaProperty.Register<OtpField, bool>(nameof(AutoSubmit));
    /// <summary>Defines removal of keyboard focus after a complete user edit.</summary>
    public static readonly StyledProperty<bool> BlurOnCompleteProperty = AvaloniaProperty.Register<OtpField, bool>(nameof(BlurOnComplete));
    /// <summary>Submits a completed code while the field has focus. Restoring a value without focus does not submit.</summary>
    public bool AutoSubmit { get => GetValue(AutoSubmitProperty); set => SetValue(AutoSubmitProperty, value); }
    /// <summary>Removes focus after completion, letting the platform dismiss its input keyboard.</summary>
    public bool BlurOnComplete { get => GetValue(BlurOnCompleteProperty); set => SetValue(BlurOnCompleteProperty, value); }
}
