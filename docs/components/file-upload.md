# File Upload

## Overview

A drop zone, platform file picker and upload queue. The control validates selection and represents
progress; your application owns transport to the server.

## Examples

```xml
<kit:FileUpload x:Name="Attachments"
                Accept=".png, .jpg, .pdf"
                MaxFileSize="10485760"
                MaxFiles="5"
                FilesAdded="OnFilesAdded" />
```

<Example example="file-upload" poster="/snapshots/fig-file-upload-light.png" posterDark="/snapshots/fig-file-upload-dark.png" :height="560" caption="Drag files in or use the native picker; type, size and count limits are checked first." />

`FilesAdded` gives accepted `FileUploadEntry` values. Read `entry.File` and perform the upload, then
update `Status`, `Progress` and `Error`; those are bindable Avalonia properties and the queue reacts
immediately. `FileRejected` distinguishes `FileType`, `TooLarge` and `TooMany`.

```csharp
private async void OnFilesAdded(object? sender, IReadOnlyList<FileUploadEntry> entries)
{
    foreach (var entry in entries)
    {
        entry.Status = FileUploadStatus.Uploading;
        await uploader.SendAsync(entry.File!, value => entry.Progress = value);
        entry.Status = FileUploadStatus.Complete;
    }
}
```

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accept` | `string?` | `null` | Comma-separated extensions or picker patterns. |
| `AllowDrop` | `bool` | `true` | Allows dropping files. Browse remains available when false. |
| `AllowMultiple` | `bool` | `true` | Allows a queue; false replaces the current file. |
| `BrowseText` | `string` | `Choose files` | Drop-zone copy. |
| `Description` | `string?` | `null` | Drop-zone copy. |
| `Files` | `ObservableCollection<`[`FileUploadEntry`](/csharp/file-upload-entry)`>` | `—` | Accepted queue displayed by the control. |
| `FileUploadEntry.Error` | `string?` | `null` | Why the upload failed. |
| `FileUploadEntry.File` | `IStorageFile?` | `—` | The platform file, to open and read. Null for an entry created in code. |
| `FileUploadEntry.IsFailed` | `bool` | `—` | Whether Status is Failed. |
| `FileUploadEntry.IsUploading` | `bool` | `—` | Whether Status is Uploading. |
| `FileUploadEntry.Name` | `string` | `—` | The file's name, with its extension. |
| `FileUploadEntry.Progress` | `double` | `0` | How far the upload is, from 0 to 100. |
| `FileUploadEntry.Size` | `long?` | `—` | Its size in bytes, when the platform reported one. |
| `FileUploadEntry.SizeText` | `string` | `—` | The size as a row shows it: 2.4 MB. |
| `FileUploadEntry.Status` | [`FileUploadStatus`](/csharp/file-upload-status) | `Pending` | Where the upload is. |
| `FileUploadEntry.StatusText` | `string` | `—` | The second line of the row: the size, the progress, or what went wrong. |
| `Hint` | `string` | `—` | Read-only description generated from limits unless Description is supplied. |
| `IsCompact` | `bool` | `false` | Uses a smaller attachment presentation. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `MaxFiles` | `int` | `0` | Queue limit; zero is unlimited. |
| `MaxFileSize` | `long` | `0` | Per-file byte limit; zero is unlimited. |
| `MinFileSize` | `long` | `0` | Smallest accepted size in bytes. Zero has no minimum; unknown sizes are accepted. |
| `RemoveCommand` | `ICommand` | `—` | Removes the entry passed as its parameter. The remove button on each row runs it. |
| `Title` | `string?` | `Drop files here` | Drop-zone copy. |
| `ValidateFile` | `Func<`[`FileUploadEntry`](/csharp/file-upload-entry)`, bool>?` | `null` | Additional file acceptance rule, after built-in type, size, and count checks. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AddEntries(IEnumerable<FileUploadEntry> entries)` | `IReadOnlyList<`[`FileUploadEntry`](/csharp/file-upload-entry)`>` | Validates and queues entries; useful for tests and custom pickers. |
| `AddFilesAsync(IEnumerable<IStorageFile> files)` | `Task<IReadOnlyList<`[`FileUploadEntry`](/csharp/file-upload-entry)`>>` | Reads platform metadata, validates and queues files. |
| `BrowseAsync()` | `Task` | Opens the platform picker and adds accepted files. |
| `FormatSize(long bytes)` | `string` | Formats bytes as the built-in queue does. |
| `Remove(FileUploadEntry entry)` | `bool` | Removes an entry and reports whether it was present. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `FilesAdded` | `IReadOnlyList<`[`FileUploadEntry`](/csharp/file-upload-entry)`>` | Accepted entries ready for application upload. |
| `FileRejected` | [`FileRejectedEventArgs`](/csharp/file-rejected-event-args) | A rejected name and reason. |
| `FileRemoved` | [`FileUploadEntry`](/csharp/file-upload-entry) | An entry removed by the user or code. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|FileUpload`. Entries written as `FileUpload:state` are selector forms: append the pseudo-class to the type selector, such as `kit|FileUpload:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `FileUpload` | Apply styles or replace the control theme. FileUploadEntry holds queue data rather than a visual template. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitFileRemoveButton` | File Remove Button theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitRadiusSm` | Radius Sm theme metric. |
| `FileUpload:compact` | State selector maintained by the control; use it in styles to customize that state. |
| `FileUpload:drag-over` | State selector maintained by the control; use it in styles to customize that state. |
| `FileUpload:has-files` | State selector maintained by the control; use it in styles to customize that state. |
