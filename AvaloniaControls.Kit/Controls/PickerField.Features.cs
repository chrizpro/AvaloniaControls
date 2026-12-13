using Avalonia;

namespace AvaloniaControls.Kit.Controls;

public abstract partial class PickerField
{
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<PickerField, bool>(nameof(IsReadOnly));

    /// <summary>Prevents user edits while allowing application bindings to update the displayed value.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    private string? _selectionError;
    /// <summary>Reports picker rejection without replacing an application-supplied ErrorText.</summary>
    protected void ReportSelectionError(string? message)
    {
        _selectionError = message;
        UpdateFieldState();
    }
}
