using Avalonia;

namespace AvaloniaControls.Kit.Controls;

public partial class FileUpload
{
    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<FileUpload, bool>(nameof(IsReadOnly));

    /// <summary>Prevents user edits while allowing application bindings to update the displayed value.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>Defines the inclusive minimum file size in bytes.</summary>
    public static readonly StyledProperty<long> MinFileSizeProperty = AvaloniaProperty.Register<FileUpload, long>(nameof(MinFileSize), validate: value => value >= 0);
    /// <summary>Defines whether files can be dropped onto the control.</summary>
    public static readonly StyledProperty<bool> AllowDropProperty = AvaloniaProperty.Register<FileUpload, bool>(nameof(AllowDrop), true);
    /// <summary>Defines an application validation rule.</summary>
    public static readonly StyledProperty<Func<FileUploadEntry, bool>?> ValidateFileProperty = AvaloniaProperty.Register<FileUpload, Func<FileUploadEntry, bool>?>(nameof(ValidateFile));
    /// <summary>Smallest accepted size in bytes. Zero has no minimum; unknown sizes are accepted.</summary>
    public long MinFileSize { get => GetValue(MinFileSizeProperty); set => SetValue(MinFileSizeProperty, value); }
    /// <summary>Allows dropping files. Browse remains available when false.</summary>
    public bool AllowDrop { get => GetValue(AllowDropProperty); set => SetValue(AllowDropProperty, value); }
    /// <summary>Additional file acceptance rule, after built-in type, size, and count checks.</summary>
    public Func<FileUploadEntry, bool>? ValidateFile { get => GetValue(ValidateFileProperty); set => SetValue(ValidateFileProperty, value); }
}
