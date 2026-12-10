# RichTextEditor Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RichTextEditor](/csharp/rich-text-editor)

```csharp
public class RichTextEditor : TemplatedControl
```

## Constructors

| Name | Description |
| --- | --- |
| `RichTextEditor()` | Initializes a new instance of the `RichTextEditor` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `TextProperty` | `StyledProperty<string?>` | Identifies the `Text` property. |
| `ModeProperty` | `StyledProperty<RichTextEditorMode>` | Identifies the `Mode` property. |
| `ToolsProperty` | `StyledProperty<RichTextTools>` | Identifies the `Tools` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `PlaceholderProperty` | `StyledProperty<string?>` | Identifies the `Placeholder` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `ShowToolbarProperty` | `StyledProperty<bool>` | Identifies the `ShowToolbar` property. |
| `MinLinesProperty` | `StyledProperty<int>` | Identifies the `MinLines` property. |
| `PreviewProperty` | `DirectProperty<RichTextEditor, Control?>` | Identifies the `Preview` property. |
| `WordCountProperty` | `DirectProperty<RichTextEditor, int>` | Identifies the `WordCount` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ErrorText` | `string?` | Gets or sets the validation message. |
| `HelperText` | `string?` | Gets or sets the guidance below it. |
| `IsReadOnly` | `bool` | Stops editing without dimming the text, for a document someone may still want to read. |
| `Label` | `string?` | Gets or sets the caption above the editor. |
| `MinLines` | `int` | Gets or sets how many lines tall the editor starts. The default is `6`. |
| `Mode` | `RichTextEditorMode` | Gets or sets which panes are shown. The default is `RichTextEditorMode.Split`. |
| `Placeholder` | `string?` | Gets or sets the watermark shown in an empty editor. |
| `Preview` | `Control?` | Gets the rendered preview. The default is `editor => editor.Preview`. |
| `ShowToolbar` | `bool` | Gets or sets the formatting toolbar. The default is `true`. |
| `Text` | `string?` | Gets or sets the markdown source. |
| `Tools` | `RichTextTools` | Gets or sets which formatting buttons the toolbar offers. The default is `RichTextTools.All`. |
| `WordCount` | `int` | Words in the source, for a character or word budget shown next to the editor. The default is `editor => editor.WordCount`. |

## Methods

| Name | Description |
| --- | --- |
| `ClearDocument()` | Clears the document without replacing the text binding. |
| `FocusEditor()` | Moves keyboard focus into the source editor when it is available. |
| `HasTool(RichTextTools)` | Whether a given tool is switched on, for the template to bind each button's visibility. |
| `InsertLink(string?)` | Turns the selection into a link, leaving the caret where the URL goes. |
| `protected virtual OnFormattingApplied()` | Raises FormattingApplied. |
| `protected virtual OnPreviewRebuilt()` | Raises PreviewRebuilt. |
| `RefreshPreview()` | Rebuilds the preview immediately. |
| `SetMode(RichTextEditorMode)` | Changes mode and reports whether it changed. |
| `ToggleBold()` | Applies bold to the selection, or removes it. |
| `ToggleBulletList()` | Makes the lines the selection touches a bullet list, or removes it. |
| `ToggleCode()` | Applies inline code to the selection, or removes it. |
| `ToggleHeading()` | Makes the lines the selection touches a heading, or removes it. |
| `ToggleItalic()` | Applies italic to the selection, or removes it. |
| `ToggleNumberedList()` | Makes the lines the selection touches a numbered list, or removes it. |
| `ToggleQuote()` | Makes the lines the selection touches a quote, or removes it. |
| `ToggleStrikethrough()` | Applies strikethrough to the selection, or removes it. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `FormattingApplied` | `EventArgs` | Occurs after a formatting command changes the source. |
| `PreviewRebuilt` | `EventArgs` | Occurs after the preview is rebuilt. |

## Inherited members

From [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl): see the documentation for the members it declares.

## See also

- [RichTextEditor component](/components/rich-text-editor)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
