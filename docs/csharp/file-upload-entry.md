# FileUploadEntry Class

One file in a `FileUpload`: its name and size, and how its upload is going.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [FileUploadEntry](/csharp/file-upload-entry)

```csharp
public sealed class FileUploadEntry : AvaloniaObject
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new FileUpload();
control.FilesAdded += (sender, e) =>
{
    // e is a FileUploadEntry.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Error` | `string?` | Why the upload failed. |
| `File` | `IStorageFile?` | The platform file, to open and read. Null for an entry created in code. |
| `IsFailed` | `bool` | Whether `Status` is `Failed`. |
| `IsUploading` | `bool` | Whether `Status` is `Uploading`. |
| `Name` | `string` | The file's name, with its extension. |
| `Progress` | `double` | How far the upload is, from 0 to 100. |
| `Size` | `long?` | Its size in bytes, when the platform reported one. |
| `SizeText` | `string` | The size as a row shows it: `2.4 MB`. |
| `Status` | `FileUploadStatus` | Where the upload is. |
| `StatusText` | `string` | The second line of the row: the size, the progress, or what went wrong. |


## Used by

- [`FileUpload.FilesAdded`](/csharp/file-upload)
- [`FileUpload.FileRemoved`](/csharp/file-upload)
- [`FileUpload.Files`](/csharp/file-upload)
- [`FileUpload.AddFilesAsync`](/csharp/file-upload)
- [`FileUpload.AddEntries`](/csharp/file-upload)
