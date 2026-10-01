---
title: A markdown editor, not a rich text box — and why we said so
date: 2026-09-27
description: Avalonia has no RichTextBox. The editor stores markdown, shows the markers, and says so at the top of its page. What that buys, what it costs, and the cases that make a toolbar feel right.
tags: [Design, Text]
---

# A markdown editor, not a rich text box — and why we said so

Somebody will open the component list, see **RichTextEditor**, and expect bold text to look bold while
they type it. It does not. This post is about why, and about the decision to put that fact at the top
of the page instead of the bottom.

## The missing control

A what-you-see editor needs three things: a document model of formatted runs, text layout across those
runs with a caret that moves through them, and editing operations defined over the *model* rather than
over a string. Avalonia has no `RichTextBox`. It can render styled spans, so a rich editor is buildable.
It is not a weekend: it means owning caret movement, hit testing, selection across runs, input methods,
undo, clipboard with formats, and accessibility.

`TextBox` already does every one of those, on five platforms, and has been right for years.

## The trade

Storing **markdown** instead means all of that stays with `TextBox`. What you give up is seeing bold as
bold while you type it: press **B** and `**asterisks**` appear around the selection in the pane you
type into, and the word goes bold in the preview beside it. What you get is a document that is a
`string` — diffable, storable in any column, readable by anything.

That is a real trade and a defensible one. It is also a surprise to anyone who read only the name. So
the editor's page opens with a warning, not a footnote:

> **The document is markdown, and that is a deliberate trade.** […] If that is not what you want, this
> is the wrong control, and no amount of polish here will change that.

Being blunt about a limitation early is kinder than a person discovering it after they have built a
screen around the control.

## Making a toolbar feel right

The part that is genuinely work is not the model; it is the small behaviours that separate a toolbar
that feels built-in from one that feels broken. Three of them:

- **An empty selection takes the word under the caret.** Put the caret in the middle of a word and
  press bold, and the word goes bold. You do not have to select it first.
- **Markers just outside the selection still count.** Double-clicking the word inside `**bold**`
  selects only the word. Pressing bold again notices the markers anyway and removes them, instead of
  wrapping the word in a second pair.
- **A prefix comes off only when every line has it.** Select a mixed block, press the bullet button,
  and every line becomes a bullet. Press again and they all lose it. Every button is a toggle, not a
  stamp.

## Why it is testable

All of that lives in `MarkdownSyntax`, which is **pure string work with no Avalonia in it**. A
formatting command takes some text and a selection and returns new text and a new selection. So every
case above, and the awkward ones — toggling off, empty selections, multi-line prefixes — is covered
by ordinary unit tests. No window, no clicking.

It is also public. If you want a bold button somewhere that is not the toolbar, call it:

```csharp
var edit = MarkdownSyntax.ToggleWrap(text, selectionStart, selectionLength, "**");
Text = edit.Text;      // and edit.SelectionStart / SelectionLength say where the caret should land
```

The shortcuts (`Ctrl+B`, `Ctrl+I`, `Ctrl+K`) are handled by the editor rather than the text box inside
it, so they keep working with the toolbar hidden — and keep working if you retemplate the toolbar away.

## What the preview renders

A deliberate subset: headings, bold, italic, strikethrough, code, quotes, bullets, numbered lists and
fenced code. No tables, nested lists, footnotes, inline HTML, images or reference-style links, and links
are drawn but not clickable — opening a URL is the application's decision. That is stated in the
README's list of things deliberately not there, and again on the page. Taking a dependency on a full
markdown parser would put one into a control library that currently has none; a stated subset, done
correctly, can be trusted, and if you need the whole grammar you can bind `Text` to your own renderer.

## What to take from it

Three things generalise beyond editors:

1. **When the framework lacks the model, don't fake it with a control.** Pick the representation the
   framework *can* do well, and be honest about what that costs.
2. **Put the limit where the decision is made.** The warning is at the top of the page, not in a list
   of known issues.
3. **Keep the logic out of the UI.** The hard-won behaviour is in a class with no dependencies on the
   toolkit, so it is tested like arithmetic.

*See the [Rich text editor](/components/rich-text-editor) page, including [what it is not](/components/rich-text-editor#what-this-is-not).*
