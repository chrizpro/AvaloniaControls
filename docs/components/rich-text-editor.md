# Rich text editor

A text editor with a formatting toolbar, keyboard shortcuts and a live preview. Works on every
target — desktop, mobile and the browser.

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

## Editing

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

Three behaviours are worth knowing, because they are the ones that make a toolbar feel broken when
they are missing:

- **An empty selection takes the word under the caret.** Put the caret in the middle of a word,
  press bold, and the word goes bold — you do not have to select it first.
- **Markers just outside the selection still count.** Double-clicking the word inside `**bold**`
  selects only the word; pressing bold again notices the markers anyway and removes them.
- **A prefix comes off only when every line has it.** Select a mixed block, press the bullet button
  once and every line becomes a bullet; press again and they all lose it.

All of that lives in `MarkdownSyntax`, which is pure string work with no Avalonia in it, so those
cases are pinned down by ordinary unit tests rather than by clicking.

## Modes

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

## Tools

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

## What the preview renders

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

## What this is not

It is worth being blunt, because the name invites the wrong expectation.

This is a **markdown editor with a live preview**, not a what-you-see editor. The formatting markers
stay visible in the pane you type into. A true WYSIWYG control needs three things this does not have:
a document model of formatted runs, text layout across those runs with a caret that moves through
them, and editing operations defined over the model rather than over a string.

Avalonia can render styled runs — `TextLayout` takes styled spans — so it is buildable. What it is
not is a weekend: it means owning caret movement, hit testing, selection across runs, input methods,
undo, clipboard with format, and accessibility, all of which come free today from `TextBox`.

## API

<Api :rows="[
  { name: 'Text', type: 'string?', default: 'null', summary: 'The markdown source. Binds two-way.' },
  { name: 'Mode', type: 'RichTextEditorMode', default: 'Split', summary: 'Split, Edit or Preview. Split stacks into two rows below 620px.' },
  { name: 'Tools', type: 'RichTextTools', default: 'All', summary: 'Flags — which toolbar buttons to offer. None hides the toolbar and keeps the shortcuts.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption above the editor.' },
  { name: 'HelperText', type: 'string?', default: 'null', summary: 'Guidance below it.' },
  { name: 'ErrorText', type: 'string?', default: 'null', summary: 'Validation message. Non-empty switches the appearance and replaces HelperText.' },
  { name: 'Placeholder', type: 'string?', default: 'null', summary: 'Watermark shown in an empty editor.' },
  { name: 'IsReadOnly', type: 'bool', default: 'false', summary: 'Stops editing without dimming the text. Formatting commands become no-ops.' },
  { name: 'ShowToolbar', type: 'bool', default: 'true', summary: 'The toolbar. Shortcuts work without it.' },
  { name: 'MinLines', type: 'int', default: '6', summary: 'How many lines tall the editor starts. It grows with the content.' },
  { name: 'Preview', type: 'Control?', summary: 'Read-only. The rendered preview, rebuilt shortly after typing stops.' },
  { name: 'WordCount', type: 'int', summary: 'Read-only. Words in the source, for a budget shown beside the editor.' },
  { name: 'ToggleBold() / ToggleItalic() / …', type: 'void', summary: 'Every toolbar command, callable from code. Each one call into MarkdownSyntax.' },
  { name: 'ClearDocument()', type: 'bool', summary: 'Clears editable source without replacing its binding.' },
  { name: 'SetMode(mode)', type: 'bool', summary: 'Changes the pane mode.' },
  { name: 'FocusEditor()', type: 'bool', summary: 'Moves keyboard focus to the source editor.' },
  { name: 'RefreshPreview()', type: 'void', summary: 'Immediately rebuilds the rendered preview.' },
]" />

`FormattingApplied` and `PreviewRebuilt` observe those two pipelines. Derived editors can override
`OnFormattingApplied` and `OnPreviewRebuilt` without replacing the toolbar or preview scheduler.

## Formatting from your own code

`MarkdownSyntax` is public, so a command outside the toolbar — a slash menu, a paste handler, a
template inserter — applies formatting the same way the buttons do:

```csharp
var edit = MarkdownSyntax.ToggleWrap(text, selectionStart, selectionLength, "**");
Text = edit.Text;
// edit.SelectionStart / edit.SelectionLength say where the caret should land
```

## Platform notes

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
