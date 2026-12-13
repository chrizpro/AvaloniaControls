# FileUpload Class

Choose files to upload, by pressing a button or dropping them on the control, and see the chosen files listed with their sizes and progress.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [FileUpload](/csharp/file-upload)

```csharp
public class FileUpload : TemplatedControl
```

## Remarks

The button opens the platform's own file picker through StorageProvider: the system dialog on desktop, the document picker on a phone, and the browser's file chooser on WebAssembly. Files are checked against Accept, MaxFileSize and MaxFiles before they are listed; what fails is reported through FileRejected rather than silently dropped.

## Constructors

| Name | Description |
| --- | --- |
| `FileUpload()` | Initializes a new instance of the `FileUpload` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowMultipleProperty` | `StyledProperty<bool>` | Identifies the `AllowMultiple` property. |
| `AcceptProperty` | `StyledProperty<string?>` | Identifies the `Accept` property. |
| `MaxFileSizeProperty` | `StyledProperty<long>` | Identifies the `MaxFileSize` property. |
| `MaxFilesProperty` | `StyledProperty<int>` | Identifies the `MaxFiles` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `DescriptionProperty` | `StyledProperty<string?>` | Identifies the `Description` property. |
| `BrowseTextProperty` | `StyledProperty<string>` | Identifies the `BrowseText` property. |
| `IsCompactProperty` | `StyledProperty<bool>` | Identifies the `IsCompact` property. |
| `HintProperty` | `DirectProperty<FileUpload, string>` | Identifies the `Hint` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the IsReadOnly property. |
| `MinFileSizeProperty` | `StyledProperty<long>` | Identifies the MinFileSize property. |
| `AllowDropProperty` | `StyledProperty<bool>` | Identifies the AllowDrop property. |
| `ValidateFileProperty` | `StyledProperty<Func<FileUploadEntry, bool>?>` | Identifies the ValidateFile property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Accept` | `string?` | Extensions accepted, comma separated: .png, .jpg, .pdf. |
| `AllowDrop` | `bool` | Allows dropping files. Browse remains available when false. |
| `AllowMultiple` | `bool` | Gets or sets whether more than one file can be chosen at a time. The default is `true`. |
| `BrowseText` | `string` | Gets or sets the caption of the button that opens the picker. The default is `"Choose files"`. |
| `Description` | `string?` | Gets or sets a second line in the drop zone. |
| `Files` | `ObservableCollection<FileUploadEntry>` | Gets the chosen files, in the order they were added. |
| `Hint` | `string` | Gets the second line of the drop zone: the description, or the limits in words. |
| `IsCompact` | `bool` | Gets or sets the just the button and the list, with no drop zone: for a form row, or a phone, where nothing is dragged. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `MaxFiles` | `int` | Gets or sets how many files the list can hold. |
| `MaxFileSize` | `long` | Gets or sets the largest file accepted, in bytes. |
| `MinFileSize` | `long` | Smallest accepted size in bytes. Zero has no minimum; unknown sizes are accepted. |
| `RemoveCommand` | `ICommand` | Removes the entry passed as its parameter. |
| `Title` | `string?` | Gets or sets the first line in the drop zone. The default is `"Drop files here"`. |
| `ValidateFile` | `Func<FileUploadEntry, bool>?` | Additional file acceptance rule, after built-in type, size, and count checks. |

## Methods

| Name | Description |
| --- | --- |
| `AddEntries(IEnumerable<FileUploadEntry>)` | Checks entries against the limits and lists the ones that pass. |
| `AddFilesAsync(IEnumerable<IStorageFile>)` | Checks platform files and adds the ones that pass. |
| `BrowseAsync()` | Opens the platform file picker and adds what is chosen. |
| `FormatSize(long)` | Formats a size the way a row shows it. |
| `Remove(FileUploadEntry)` | Takes a file off the list. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CanExecuteChanged` | `EventArgs` | Occurs when CanExecuteChanged. |
| `FileRejected` | `FileRejectedEventArgs` | Occurs for each file turned away. |
| `FileRemoved` | `FileUploadEntry` | Occurs when a listed file is removed. |
| `FilesAdded` | `IReadOnlyList<FileUploadEntry>` | Occurs after files pass the checks and are listed. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [FileUpload component](/components/file-upload)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
