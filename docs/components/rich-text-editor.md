# Rich Text Editor

Part of [Extensions](/extensions/). Currently included in `AvaloniaControls.Kit`; separate NuGet packaging is planned.


## Overview

A text editor with a formatting toolbar, keyboard shortcuts and a live preview. Works on every
target — desktop, mobile and the browser.

## Examples

```xml
<kit:RichTextEditor Label="Release notes"
                    Text="{Binding Notes}"
                    Mode="Split"
                    HelperText="Markdown. Ctrl+B, Ctrl+I and Ctrl+K." />
```

::: warning The document is markdown, and that is a deliberate trade
A true what-you-see editor needs a document model of formatted runs, text layout across them, and a
caret that moves through them — and Avalonia has no `RichTextBox` to build that on.

Storing markdown instead means the caret, selection, undo, clipboard, input methods and
accessibility all come from `TextBox`, which has spent years getting them right on five platforms.
**What this means in practice:** press **B** and `**asterisks**` appear around your selection in the
source pane, and the word goes bold in the preview beside it. You never see bold text under your
caret. If that is not what you want, this is the wrong control, and no amount of polish here will
change that — see [What this is not](#what-this-is-not).

What you get in exchange is a document that is a `string` — diffable, storable in any column,
readable by anything, and with the caret, undo, clipboard and input methods handled by code that has
been right on five platforms for years.
:::

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same controls start running in place — and the **Desktop / Tablet / Phone**
switch runs that same example at real device dimensions.
:::

### Editing

Select some text and press a toolbar button, or use the shortcut. Press it again to take the
formatting off — every button is a toggle, not a stamp.

<Example
  example="editor-editing"
  poster="/snapshots/editor-tools-light.png"
  posterDark="/snapshots/editor-tools-dark.png"
  :height="680"
  caption="Select a word, press B, then press it again." />

| Shortcut | Does |
| --- | --- |
| `Ctrl` + `B` | Bold |
| `Ctrl` + `I` | Italic |
| `Ctrl` + `K` | Link, leaving the caret where the URL goes |

The shortcuts are handled by the editor rather than the text box inside it, so they keep working
with `ShowToolbar="False"` — and keep working if you retemplate the toolbar away entirely.

Three behaviors are worth knowing, because they are the ones that make a toolbar feel broken when
they are missing:

- **An empty selection takes the word under the caret.** Put the caret in the middle of a word,
  press bold, and the word goes bold — you do not have to select it first.
- **Markers just outside the selection still count.** Double-clicking the word inside `**bold**`
  selects only the word; pressing bold again notices the markers anyway and removes them.
- **A prefix comes off only when every line has it.** Select a mixed block, press the bullet button
  once and every line becomes a bullet; press again and they all lose it.

All of that lives in `MarkdownSyntax`, which is pure string work with no Avalonia in it, so those
cases are pinned down by ordinary unit tests rather than by clicking.

### Modes

<Example
  example="editor-modes"
  poster="/snapshots/editor-modes-light.png"
  posterDark="/snapshots/editor-modes-dark.png"
  :height="620" />

| `Mode` | Shows |
| --- | --- |
| `Split` | Source and preview side by side. **The default.** |
| `Edit` | The source only, for a field where the markdown itself is the point. |
| `Preview` | The rendered result only — useful with `IsReadOnly` for showing a stored document. |

`Split` is the default deliberately. With the preview off, pressing **B** puts two asterisks on the
screen and nothing else happens — the rendered half is the only thing that makes this a rich text
editor rather than a text box with buttons that add punctuation.

`Split` becomes two **rows** below 620px rather than two half-width columns, because half of not
enough is nothing. That happens on measured width, so it also covers a desktop window someone has
dragged narrow — not just phones.

The preview is rebuilt 150ms after typing stops rather than on every keystroke. A preview a few
frames behind the caret is not something anyone notices; re-parsing a long document sixty times a
second is.

### Tools

`Tools` is a flags enum, so a toolbar can be cut down to what a given field actually needs.

<Example
  example="editor-tools"
  poster="/snapshots/editor-tools-light.png"
  posterDark="/snapshots/editor-tools-dark.png"
  :height="620"
  caption="A comment box does not need a heading button." />

```xml
<!-- A comment box: inline formatting only -->
<kit:RichTextEditor Tools="Bold,Italic,Code,Link" Text="{Binding Comment}" />

<!-- No toolbar at all. The shortcuts still work. -->
<kit:RichTextEditor Tools="None" Text="{Binding Comment}" />
```

### What the preview renders

A deliberate subset, and a small one:

| Supported | Not supported |
| --- | --- |
| Headings `#` to `######` | Tables |
| `**bold**`, `*italic*`, `_italic_` | Nested lists |
| `~~strikethrough~~`, `` `code` `` | Footnotes, task lists |
| `> quotes` | Inline HTML |
| `- bullets`, `1. numbered` | Images |
| Fenced code blocks | Reference-style links |

Rendering markdown fully is a library's worth of work, and taking a dependency on one would put a
parser into a control library that currently has none. If you need the full grammar, bind `Text` to
your own renderer and use `Mode="Edit"`.

**Links are drawn but not clickable.** Opening a URL is the application's decision, not a preview's,
and a control library that launches a browser on its own is a surprise nobody asked for.

`FormattingApplied` and `PreviewRebuilt` observe those two pipelines. Derived editors can override
`OnFormattingApplied` and `OnPreviewRebuilt` without replacing the toolbar or preview scheduler.

### Formatting from your own code

`MarkdownSyntax` is public, so a command outside the toolbar — a slash menu, a paste handler, a
template inserter — applies formatting the same way the buttons do:

```csharp
var edit = MarkdownSyntax.ToggleWrap(text, selectionStart, selectionLength, "**");
Text = edit.Text;
// edit.SelectionStart / edit.SelectionLength say where the caret should land
```

## Usage notes

### What this is not

It is worth being blunt, because the name invites the wrong expectation.

This is a **markdown editor with a live preview**, not a what-you-see editor. The formatting markers
stay visible in the pane you type into. A true WYSIWYG control needs three things this does not have:
a document model of formatted runs, text layout across those runs with a caret that moves through
them, and editing operations defined over the model rather than over a string.

Avalonia can render styled runs — `TextLayout` takes styled spans — so it is buildable. What it is
not is a weekend: it means owning caret movement, hit testing, selection across runs, input methods,
undo, clipboard with format, and accessibility, all of which come free today from `TextBox`.

### Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Where <code>Mode="Split"</code> earns its place. Full keyboard editing, undo and clipboard come from the underlying <code>TextBox</code>.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>The toolbar buttons grow to the 44px floor on touch, and a split editor stacks into two rows rather than two half-width columns. On a phone with the keyboard up there is room for one pane, so <code>Mode="Edit"</code> is worth setting explicitly there. See <a href="/guide/adaptive">the adaptive axis</a>.</span>
  </div>
</div>

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ClearDocument()` | `bool` | `—` | Clears editable source without replacing its binding. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches the appearance and replaces HelperText. |
| `FocusEditor()` | `bool` | `—` | Moves keyboard focus to the source editor. |
| `HelperText` | `string?` | `null` | Guidance below it. |
| `IsReadOnly` | `bool` | `false` | Stops editing without dimming the text. Formatting commands become no-ops. |
| `Label` | `string?` | `null` | Caption above the editor. |
| `MinLines` | `int` | `6` | How many lines tall the editor starts. It grows with the content. |
| `Mode` | [`RichTextEditorMode`](/csharp/rich-text-editor-mode) | `Split` | Split, Edit or Preview. Split stacks into two rows below 620px. |
| `Placeholder` | `string?` | `null` | Watermark shown in an empty editor. |
| `Preview` | `Control?` | `—` | Read-only. The rendered preview, rebuilt shortly after typing stops. |
| `RefreshPreview()` | `void` | `—` | Immediately rebuilds the rendered preview. |
| `SetMode(mode)` | `bool` | `—` | Changes the pane mode. |
| `ShowToolbar` | `bool` | `true` | The toolbar. Shortcuts work without it. |
| `Text` | `string?` | `null` | The markdown source. Binds two-way. |
| `Tools` | [`RichTextTools`](/csharp/rich-text-tools) | `All` | Flags — which toolbar buttons to offer. None hides the toolbar and keeps the shortcuts. |
| `WordCount` | `int` | `—` | Read-only. Words in the source, for a budget shown beside the editor. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearDocument()` | `bool` | Clears the document without replacing the text binding. |
| `FocusEditor()` | `bool` | Moves keyboard focus into the source editor when it is available. |
| `HasTool(RichTextTools tool)` | `bool` | Whether a given tool is switched on, for the template to bind each button's visibility. |
| `InsertLink(string? url = null)` | `void` | Turns the selection into a link, leaving the caret where the URL goes. |
| `RefreshPreview()` | `void` | Rebuilds the preview immediately. |
| `SetMode(RichTextEditorMode mode)` | `bool` | Changes mode and reports whether it changed. |
| `ToggleBold()` | `void` | Applies bold to the selection, or removes it. |
| `ToggleBulletList()` | `void` | Makes the lines the selection touches a bullet list, or removes it. |
| `ToggleCode()` | `void` | Applies inline code to the selection, or removes it. |
| `ToggleHeading()` | `void` | Makes the lines the selection touches a heading, or removes it. |
| `ToggleItalic()` | `void` | Applies italic to the selection, or removes it. |
| `ToggleNumberedList()` | `void` | Makes the lines the selection touches a numbered list, or removes it. |
| `ToggleQuote()` | `void` | Makes the lines the selection touches a quote, or removes it. |
| `ToggleStrikethrough()` | `void` | Applies strikethrough to the selection, or removes it. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `FormattingApplied` | `EventArgs` | Raised after a formatting command changes the source. |
| `PreviewRebuilt` | `EventArgs` | Raised after the preview is rebuilt. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|RichTextEditor`. Entries written as `RichTextEditor:state` are selector forms: append the pseudo-class to the type selector, such as `kit|RichTextEditor:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `RichTextEditor` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitBrushSurfaceSunken` | Surface Sunken brush from the active theme. |
| `KitEditorToolTheme` | ControlTheme resource used by this component. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitTouchTargetMin` | Touch Target Min theme metric. |
| `RichTextEditor:error` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:has-helper` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:has-label` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:mode-edit` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:mode-preview` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:mode-split` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:stacked` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:toolbar` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `RichTextEditor:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
