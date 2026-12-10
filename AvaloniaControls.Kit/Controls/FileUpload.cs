using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Where a <see cref="FileUploadEntry"/> is in its upload.</summary>
public enum FileUploadStatus
{
    /// <summary>Chosen, not yet sent.</summary>
    Pending,

    /// <summary>Being sent; <see cref="FileUploadEntry.Progress"/> says how far.</summary>
    Uploading,

    /// <summary>Sent.</summary>
    Complete,

    /// <summary>Sending failed; <see cref="FileUploadEntry.Error"/> says why.</summary>
    Failed,
}

/// <summary>Why a <see cref="FileUpload"/> turned a file away.</summary>
public enum FileRejectionReason
{
    /// <summary>Its extension is not among <see cref="FileUpload.Accept"/>.</summary>
    FileType,

    /// <summary>It is larger than <see cref="FileUpload.MaxFileSize"/>.</summary>
    TooLarge,

    /// <summary>It would take the list past <see cref="FileUpload.MaxFiles"/>.</summary>
    TooMany,

    /// <summary>It is smaller than the minimum file size.</summary>
    TooSmall,

    /// <summary>The application validation rule refused it.</summary>
    CustomValidation,
}

/// <summary>Carries a file a <see cref="FileUpload"/> turned away, and why.</summary>
public sealed class FileRejectedEventArgs(string name, FileRejectionReason reason) : EventArgs
{
    /// <summary>The file's name.</summary>
    public string Name { get; } = name;

    /// <summary>Why it was refused.</summary>
    public FileRejectionReason Reason { get; } = reason;
}

/// <summary>One file in a <see cref="FileUpload"/>: its name and size, and how its upload is going.</summary>
/// <remarks>
/// The control lists files; it does not send them. Your code reads <see cref="File"/>, uploads it
/// however it uploads things, and reports back through <see cref="Status"/> and
/// <see cref="Progress"/>, which the row shows as they change.
/// </remarks>
public sealed class FileUploadEntry(string name, long? size, IStorageFile? file = null) : AvaloniaObject
{
    /// <summary>Defines the <see cref="Status"/> property.</summary>
    public static readonly StyledProperty<FileUploadStatus> StatusProperty =
        AvaloniaProperty.Register<FileUploadEntry, FileUploadStatus>(nameof(Status));

    /// <summary>Defines the <see cref="Progress"/> property.</summary>
    public static readonly StyledProperty<double> ProgressProperty =
        AvaloniaProperty.Register<FileUploadEntry, double>(nameof(Progress), coerce: (_, v) => Math.Clamp(v, 0, 100));

    /// <summary>Defines the <see cref="Error"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorProperty =
        AvaloniaProperty.Register<FileUploadEntry, string?>(nameof(Error));

    /// <summary>The file's name, with its extension.</summary>
    public string Name { get; } = name;

    /// <summary>Its size in bytes, when the platform reported one.</summary>
    public long? Size { get; } = size;

    /// <summary>The size as a row shows it: <c>2.4 MB</c>.</summary>
    public string SizeText => Size is { } bytes ? FileUpload.FormatSize(bytes) : string.Empty;

    /// <summary>The platform file, to open and read. Null for an entry created in code.</summary>
    public IStorageFile? File { get; } = file;

    /// <summary>Where the upload is.</summary>
    public FileUploadStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>How far the upload is, from 0 to 100.</summary>
    public double Progress
    {
        get => GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>Why the upload failed.</summary>
    public string? Error
    {
        get => GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    /// <summary>Defines the <see cref="StatusText"/> property.</summary>
    public static readonly DirectProperty<FileUploadEntry, string> StatusTextProperty =
        AvaloniaProperty.RegisterDirect<FileUploadEntry, string>(nameof(StatusText), o => o.StatusText);

    /// <summary>Defines the <see cref="IsUploading"/> property.</summary>
    public static readonly DirectProperty<FileUploadEntry, bool> IsUploadingProperty =
        AvaloniaProperty.RegisterDirect<FileUploadEntry, bool>(nameof(IsUploading), o => o.IsUploading);

    /// <summary>Defines the <see cref="IsFailed"/> property.</summary>
    public static readonly DirectProperty<FileUploadEntry, bool> IsFailedProperty =
        AvaloniaProperty.RegisterDirect<FileUploadEntry, bool>(nameof(IsFailed), o => o.IsFailed);

    private string _statusText = string.Empty;
    private bool _isUploading;
    private bool _isFailed;

    /// <summary>The second line of the row: the size, the progress, or what went wrong.</summary>
    public string StatusText
    {
        get => _statusText.Length > 0 ? _statusText : SizeText;
        private set => SetAndRaise(StatusTextProperty, ref _statusText, value);
    }

    /// <summary>Whether <see cref="Status"/> is <see cref="FileUploadStatus.Uploading"/>.</summary>
    public bool IsUploading
    {
        get => _isUploading;
        private set => SetAndRaise(IsUploadingProperty, ref _isUploading, value);
    }

    /// <summary>Whether <see cref="Status"/> is <see cref="FileUploadStatus.Failed"/>.</summary>
    public bool IsFailed
    {
        get => _isFailed;
        private set => SetAndRaise(IsFailedProperty, ref _isFailed, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == StatusProperty || change.Property == ProgressProperty || change.Property == ErrorProperty)
        {
            IsUploading = Status == FileUploadStatus.Uploading;
            IsFailed = Status == FileUploadStatus.Failed;
            var size = SizeText.Length > 0 ? SizeText + " · " : string.Empty;
            StatusText = Status switch
            {
                FileUploadStatus.Uploading => size + Math.Round(Progress).ToString(CultureInfo.CurrentCulture) + "%",
                FileUploadStatus.Complete => size + "Uploaded",
                FileUploadStatus.Failed => Error ?? "Upload failed",
                _ => SizeText,
            };
        }
    }
}

/// <summary>
/// Choose files to upload, by pressing a button or dropping them on the control, and see the chosen
/// files listed with their sizes and progress.
/// </summary>
/// <remarks>
/// The button opens the platform's own file picker through <see cref="TopLevel.StorageProvider"/>:
/// the system dialog on desktop, the document picker on a phone, and the browser's file chooser on
/// WebAssembly. Files are checked against <see cref="Accept"/>, <see cref="MaxFileSize"/> and
/// <see cref="MaxFiles"/> before they are listed; what fails is reported through
/// <see cref="FileRejected"/> rather than silently dropped.
/// </remarks>
[TemplatePart("PART_Browse", typeof(Avalonia.Controls.Button))]
[PseudoClasses(":drag-over", ":has-files", ":compact")]
public partial class FileUpload : TemplatedControl
{
    /// <summary>Defines the <see cref="AllowMultiple"/> property.</summary>
    public static readonly StyledProperty<bool> AllowMultipleProperty =
        AvaloniaProperty.Register<FileUpload, bool>(nameof(AllowMultiple), true);

    /// <summary>Defines the <see cref="Accept"/> property.</summary>
    public static readonly StyledProperty<string?> AcceptProperty =
        AvaloniaProperty.Register<FileUpload, string?>(nameof(Accept));

    /// <summary>Defines the <see cref="MaxFileSize"/> property.</summary>
    public static readonly StyledProperty<long> MaxFileSizeProperty =
        AvaloniaProperty.Register<FileUpload, long>(nameof(MaxFileSize));

    /// <summary>Defines the <see cref="MaxFiles"/> property.</summary>
    public static readonly StyledProperty<int> MaxFilesProperty =
        AvaloniaProperty.Register<FileUpload, int>(nameof(MaxFiles));

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<FileUpload, string?>(nameof(Title), "Drop files here");

    /// <summary>Defines the <see cref="Description"/> property.</summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<FileUpload, string?>(nameof(Description));

    /// <summary>Defines the <see cref="BrowseText"/> property.</summary>
    public static readonly StyledProperty<string> BrowseTextProperty =
        AvaloniaProperty.Register<FileUpload, string>(nameof(BrowseText), "Choose files");

    /// <summary>Defines the <see cref="IsCompact"/> property.</summary>
    public static readonly StyledProperty<bool> IsCompactProperty =
        AvaloniaProperty.Register<FileUpload, bool>(nameof(IsCompact));

    /// <summary>Defines the <see cref="Hint"/> property.</summary>
    public static readonly DirectProperty<FileUpload, string> HintProperty =
        AvaloniaProperty.RegisterDirect<FileUpload, string>(nameof(Hint), o => o.Hint);

    private Avalonia.Controls.Button? _browse;
    private string _hint = string.Empty;

    /// <summary>Creates a <see cref="FileUpload"/>.</summary>
    public FileUpload()
    {
        RemoveCommand = new ParameterCommand(item => { if (item is FileUploadEntry entry) Remove(entry); });
        Files.CollectionChanged += (_, _) => PseudoClasses.Set(":has-files", Files.Count > 0);
        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AddHandler(DragDrop.DragLeaveEvent, (_, _) => PseudoClasses.Set(":drag-over", false));
        AddHandler(DragDrop.DropEvent, OnDrop);
        SyncHint();
    }

    /// <summary>Raised after files pass the checks and are listed.</summary>
    public event EventHandler<IReadOnlyList<FileUploadEntry>>? FilesAdded;

    /// <summary>Raised for each file turned away.</summary>
    public event EventHandler<FileRejectedEventArgs>? FileRejected;

    /// <summary>Raised when a listed file is removed.</summary>
    public event EventHandler<FileUploadEntry>? FileRemoved;

    /// <summary>The chosen files, in the order they were added.</summary>
    public ObservableCollection<FileUploadEntry> Files { get; } = [];

    /// <summary>Removes the entry passed as its parameter. The remove button on each row runs it.</summary>
    public ICommand RemoveCommand { get; }

    /// <summary>Whether more than one file can be chosen at a time.</summary>
    public bool AllowMultiple
    {
        get => GetValue(AllowMultipleProperty);
        set => SetValue(AllowMultipleProperty, value);
    }

    /// <summary>Extensions accepted, comma separated: <c>.png, .jpg, .pdf</c>. Empty accepts anything.</summary>
    public string? Accept
    {
        get => GetValue(AcceptProperty);
        set => SetValue(AcceptProperty, value);
    }

    /// <summary>The largest file accepted, in bytes. Zero, the default, has no limit.</summary>
    public long MaxFileSize
    {
        get => GetValue(MaxFileSizeProperty);
        set => SetValue(MaxFileSizeProperty, value);
    }

    /// <summary>How many files the list can hold. Zero, the default, has no limit.</summary>
    public int MaxFiles
    {
        get => GetValue(MaxFilesProperty);
        set => SetValue(MaxFilesProperty, value);
    }

    /// <summary>The first line in the drop zone.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>A second line in the drop zone. Without one, the accepted types and limits are described instead.</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>The caption of the button that opens the picker.</summary>
    public string BrowseText
    {
        get => GetValue(BrowseTextProperty);
        set => SetValue(BrowseTextProperty, value);
    }

    /// <summary>Just the button and the list, with no drop zone: for a form row, or a phone, where nothing is dragged.</summary>
    public bool IsCompact
    {
        get => GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

    /// <summary>The second line of the drop zone: the description, or the limits in words.</summary>
    public string Hint
    {
        get => _hint;
        private set => SetAndRaise(HintProperty, ref _hint, value);
    }

    /// <summary>Formats a size the way a row shows it.</summary>
    public static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        var unit = 0;

        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return size.ToString(unit == 0 || size >= 100 ? "0" : "0.#", CultureInfo.CurrentCulture) + " " + units[unit];
    }

    /// <summary>Opens the platform file picker and adds what is chosen.</summary>
    public async Task BrowseAsync()
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return;
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage)
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = AllowMultiple,
            FileTypeFilter = Patterns() is { Count: > 0 } patterns
                ? [new FilePickerFileType(Accept) { Patterns = patterns }]
                : null,
        });

        await AddFilesAsync(files);
    }

    /// <summary>Checks platform files and adds the ones that pass.</summary>
    public async Task<IReadOnlyList<FileUploadEntry>> AddFilesAsync(IEnumerable<IStorageFile> files)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return [];
        var entries = new List<FileUploadEntry>();

        foreach (var file in files)
        {
            long? size = null;

            try
            {
                size = (long?)(await file.GetBasicPropertiesAsync()).Size;
            }
            catch (Exception)
            {
                // A platform that cannot report a size is not a reason to refuse the file.
            }

            entries.Add(new FileUploadEntry(file.Name, size, file));
        }

        return AddEntries(entries);
    }

    /// <summary>Checks entries against the limits and lists the ones that pass.</summary>
    /// <returns>The entries that were added.</returns>
    public IReadOnlyList<FileUploadEntry> AddEntries(IEnumerable<FileUploadEntry> entries)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return [];
        var added = new List<FileUploadEntry>();
        var extensions = Patterns().Select(p => p.TrimStart('*')).ToList();

        foreach (var entry in entries)
        {
            FileRejectionReason? reason =
                extensions.Count > 0 && !extensions.Any(ext => entry.Name.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) ? FileRejectionReason.FileType
                : MaxFileSize > 0 && entry.Size > MaxFileSize ? FileRejectionReason.TooLarge
                : MinFileSize > 0 && entry.Size < MinFileSize ? FileRejectionReason.TooSmall
                : AllowMultiple && MaxFiles > 0 && Files.Count >= MaxFiles ? FileRejectionReason.TooMany
                : ValidateFile?.Invoke(entry) == false ? FileRejectionReason.CustomValidation
                : null;

            if (reason is { } refused)
            {
                FileRejected?.Invoke(this, new FileRejectedEventArgs(entry.Name, refused));
                continue;
            }

            // A single-file control replaces its file rather than refusing the new one.
            if (!AllowMultiple)
            {
                Files.Clear();
            }

            Files.Add(entry);
            added.Add(entry);
        }

        if (added.Count > 0)
        {
            FilesAdded?.Invoke(this, added);
        }

        return added;
    }

    /// <summary>Takes a file off the list.</summary>
    public bool Remove(FileUploadEntry entry)
    {
        if (IsReadOnly || !IsEffectivelyEnabled || !Files.Remove(entry))
        {
            return false;
        }

        FileRemoved?.Invoke(this, entry);
        return true;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_browse is not null) _browse.Click -= OnBrowseClick;
        base.OnApplyTemplate(e);
        _browse = e.NameScope.Find<Avalonia.Controls.Button>("PART_Browse");
        if (_browse is not null) _browse.Click += OnBrowseClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == AcceptProperty || change.Property == MaxFileSizeProperty ||
            change.Property == MaxFilesProperty || change.Property == MinFileSizeProperty || change.Property == DescriptionProperty)
        {
            SyncHint();
        }
        else if (change.Property == IsCompactProperty)
        {
            PseudoClasses.Set(":compact", IsCompact);
        }
    }

    private async void OnBrowseClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            await BrowseAsync();
        }
        catch (Exception)
        {
            // A picker that fails to open, or is dismissed oddly by a platform, leaves the list as it was.
        }
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
#pragma warning disable CS0618 // DataFormats.Files and GetFiles are the API this Avalonia version provides for dropped files.
        var files = e.Data.Contains(DataFormats.Files);
#pragma warning restore CS0618
        e.DragEffects = files && IsEffectivelyEnabled && !IsReadOnly && AllowDrop ? DragDropEffects.Copy : DragDropEffects.None;
        PseudoClasses.Set(":drag-over", files && IsEffectivelyEnabled && !IsReadOnly && AllowDrop);
        e.Handled = true;
    }

    private async void OnDrop(object? sender, DragEventArgs e)
    {
        PseudoClasses.Set(":drag-over", false);

        if (!IsEffectivelyEnabled || IsReadOnly || !AllowDrop)
        {
            return;
        }

#pragma warning disable CS0618
        var files = e.Data.GetFiles()?.OfType<IStorageFile>().ToList() ?? [];
#pragma warning restore CS0618
        e.Handled = true;

        if (!AllowMultiple && files.Count > 1)
        {
            files = files.Take(1).ToList();
        }

        try
        {
            await AddFilesAsync(files);
        }
        catch (Exception)
        {
            // Unreadable dropped files are skipped rather than taking the control down.
        }
    }

    private List<string> Patterns() =>
        (Accept ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ext => "*" + (ext.StartsWith('.') ? ext : "." + ext))
            .ToList();

    private void SyncHint()
    {
        if (!string.IsNullOrWhiteSpace(Description))
        {
            Hint = Description;
            return;
        }

        var parts = new List<string>();
        var types = Patterns().Select(p => p.TrimStart('*').TrimStart('.').ToUpperInvariant()).ToList();

        if (types.Count > 0) parts.Add(string.Join(", ", types));
        if (MinFileSize > 0) parts.Add("at least " + FormatSize(MinFileSize));
        if (MaxFileSize > 0) parts.Add("up to " + FormatSize(MaxFileSize));
        if (MaxFiles > 0) parts.Add(MaxFiles == 1 ? "one file" : $"{MaxFiles} files at most");

        Hint = parts.Count > 0 ? string.Join(" · ", parts) : "or choose them from your device";
    }

    private sealed class ParameterCommand(Action<object?> execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute(parameter);
    }
}
