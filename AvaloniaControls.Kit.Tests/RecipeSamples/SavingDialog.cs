using Avalonia;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Kit.Tests.RecipeSamples;

public class SavingDialog : Dialog
{
    public static readonly StyledProperty<bool> IsSavingProperty =
        AvaloniaProperty.Register<SavingDialog, bool>(nameof(IsSaving));

    public bool IsSaving
    {
        get => GetValue(IsSavingProperty);
        set => SetValue(IsSavingProperty, value);
    }

    protected override void OnClosing(DialogClosingEventArgs e)
    {
        base.OnClosing(e);
        if (IsSaving) e.Cancel = true;
    }
}
