# FileRejectedEventArgs Class

Carries a file a `FileUpload` turned away, and why.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs?view=net-9.0) → [FileRejectedEventArgs](/csharp/file-rejected-event-args)

```csharp
public sealed class FileRejectedEventArgs : EventArgs
```

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new FileUpload();
control.FileRejected += (sender, e) =>
{
    // e is a FileRejectedEventArgs.
};
```

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Name` | `string` | The file's name. |
| `Reason` | `FileRejectionReason` | Why it was refused. |


## Used by

- [`FileUpload.FileRejected`](/csharp/file-upload)
