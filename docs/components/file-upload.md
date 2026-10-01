# File upload

A drop zone, platform file picker and upload queue. The control validates selection and represents
progress; your application owns transport to the server.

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

<Api :rows="[
  { name: 'Files', type: 'ObservableCollection<FileUploadEntry>', summary: 'Accepted queue displayed by the control.' },
  { name: 'AllowMultiple', type: 'bool', default: 'true', summary: 'Allows a queue; false replaces the current file.' },
  { name: 'Accept', type: 'string?', default: 'null', summary: 'Comma-separated extensions or picker patterns.' },
  { name: 'MaxFileSize', type: 'long', default: '0', summary: 'Per-file byte limit; zero is unlimited.' },
  { name: 'MaxFiles', type: 'int', default: '0', summary: 'Queue limit; zero is unlimited.' },
  { name: 'Title / Description / BrowseText', type: 'string?', summary: 'Drop-zone copy.' },
  { name: 'IsCompact', type: 'bool', default: 'false', summary: 'Uses a smaller attachment presentation.' },
  { name: 'Hint', type: 'string', summary: 'Read-only description generated from limits unless Description is supplied.' },
]" />

<Api kind="methods" :rows="[
  { name: 'BrowseAsync()', type: 'Task', summary: 'Opens the platform picker and adds accepted files.' },
  { name: 'AddFilesAsync(files)', type: 'Task<IReadOnlyList<FileUploadEntry>>', summary: 'Reads platform metadata, validates and queues files.' },
  { name: 'AddEntries(entries)', type: 'IReadOnlyList<FileUploadEntry>', summary: 'Validates and queues entries; useful for tests and custom pickers.' },
  { name: 'Remove(entry)', type: 'bool', summary: 'Removes an entry and reports whether it was present.' },
  { name: 'FormatSize(bytes)', type: 'static string', summary: 'Formats bytes as the built-in queue does.' },
]" />

<Api kind="events" :rows="[
  { name: 'FilesAdded', type: 'EventHandler<IReadOnlyList<FileUploadEntry>>', summary: 'Accepted entries ready for application upload.' },
  { name: 'FileRejected', type: 'EventHandler<FileRejectedEventArgs>', summary: 'A rejected name and reason.' },
  { name: 'FileRemoved', type: 'EventHandler<FileUploadEntry>', summary: 'An entry removed by the user or code.' },
]" />
