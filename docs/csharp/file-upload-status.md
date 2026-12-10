# FileUploadStatus Enum

Where a `FileUploadEntry` is in its upload.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype?view=net-9.0) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum?view=net-9.0) → [FileUploadStatus](/csharp/file-upload-status)

```csharp
public enum FileUploadStatus
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new FileUploadEntry { Status = FileUploadStatus.Pending };
```

## Members

| Name | Value | Description |
| --- | --- | --- |
| `Pending` | 0 | Chosen, not yet sent. |
| `Uploading` | 1 | Being sent; `Progress` says how far. |
| `Complete` | 2 | Sent. |
| `Failed` | 3 | Sending failed; `Error` says why. |

## Used by

- [`FileUploadEntry.Status`](/csharp/file-upload-entry)
