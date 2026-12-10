---
title: Derive from the framework wherever it already has the hard part
date: 2026-09-30
description: Why a data grid is a ListBox, a wizard is a TabControl and an OTP field is a TextBox — and the one time the rule had to bend.
tags: [Design, Architecture]
---

# Derive from the framework wherever it already has the hard part

When a control is missing, the first question is not "how do I draw it?" It is "what does Avalonia
already have that is nearly this?" The answer decides how much of the control is yours to get right.

## What the framework is already good at

Selection. Keyboard navigation. Virtualization. Popup placement. Focus. Command routing. Input methods.
Accessibility. Each of those is years of corner cases, and each is easy to get ninety percent right
and miserable to finish.

So the rule is to derive from the framework's control whenever it already has the hard part, and write
only what is genuinely new — the template, and the one behavior the base class lacks.

| Control | Derives from | What it adds |
| --- | --- | --- |
| `Button`, `CheckBox`, `RadioButton`, `Slider` | the framework's own | Variants, sizes, loading state, a template |
| `Dropdown` | `ComboBox` | Field furniture, a sheet instead of a popup on a phone |
| `SplitButton`, `ContextMenu`, `MenuItem` | the framework's | A kit template and a destructive entry |
| `Tabs` | `TabControl` | A swipe between pages |
| `Steps` | `TabControl` | An order: a step cannot be reached before the one in front of it |
| `Carousel` | Avalonia's `Carousel` | A swipe, page dots, arrows and autoplay |
| `Tree` | `TreeView` | Indentation, icons, expand all |
| `SegmentedControl` | `ListBox` | One selected segment on an equal-width track |
| `Dial` | `RangeBase` | An arc |
| `Chip` | `ToggleButton` | A removable pill |
| `OtpField` | `TextBox` | Boxes drawn over a real text box |
| `DataGrid` | `TemplatedControl`, with a `ListBox` for its rows | Columns, a header, and a filter-sort-page view |

## Two cases worth the detail

### The data grid is a list

Avalonia has a data grid, in a separate package. The library references only the core `Avalonia`
package so that one assembly loads on every target, so wrapping it was not an option. What it did have
was `ListBox`.

A grid's rows are a list. Selection, keyboard navigation (arrows, Home, End), virtualization and focus
are `ListBox`'s, untouched. What a list does *not* have is the columns, the header that has to line up
with them, and the view between your collection and the rows — filter, then sort, then page.

That is what `DataGrid` is: a `ListBox` for the rows, a header row, and a view. It is a fraction of a
grid written from scratch, and its keyboard and selection behavior is whatever Avalonia's is.

There was one real gotcha. The header and every row have to agree on each column's width, to the
pixel. If the header is laid out by one panel and the rows by another, they drift the moment either
rounds differently. The fix was to have one panel do both — the same code lays out the header and each
row, from widths the grid settles *once*, before either is measured. A test asserts the header's left
edge and width match the cell beneath it.

### The OTP field is a text box in disguise

A one-time code is six boxes. The obvious build is six small text boxes with focus hopping between
them, and it is a trap: paste does not work, a soft keyboard behaves oddly, and autofill has nowhere
to put a code.

Instead `OtpField` derives from `TextBox` and keeps a real, invisible text presenter. The six boxes
are a *drawing* of `Text`. The soft keyboard, paste and focus are the platform's, because there is
exactly one text box under the drawing. A press anywhere on the control puts the caret at the end,
because there is only one place to type.

## Where the rule bends

Not everything has something to derive from. `Card` and `Sheet` are new because nothing was close: a
bottom sheet with detents and drag-to-dismiss is a different animal from a popup. `RichTextEditor`
derives from nothing for a different reason — Avalonia has no `RichTextBox` to start from, which is
why it stores markdown and says so ([the post on that](/blog/markdown-not-wysiwyg)).

Even then, the new controls reuse pieces: `SelectionSheet` is a `Sheet`, and so `Dropdown`'s phone sheet
got drag-to-dismiss for free the day `Sheet` learned it.

## The costs

Deriving is not free.

- **You inherit the base class's quirks.** `ComboBox` opens its popup on a press anywhere in the
  control, so `Dropdown`'s label and helper text are deliberately not hit-testable, or pressing a
  caption would open a list.
- **Names collide.** `Stepper` would have been confused with the plus-and-minus buttons on a number field, so the wizard derived
  from `TabControl` is called `Steps`.
- **Containers need care.** A control that derives from `ItemsControl` has to say what an item's
  container is (`CreateContainerForItemOverride` and `NeedsContainerOverride`), or it quietly builds
  the framework's — and the kit's template never applies to the items.
- **Your template must provide the parts the base class expects**, by name, or parts of it stop
  working. The list is on each page.

None of those outweighs not owning caret movement, hit testing and selection state.

## The test

How do you know you got the derivation right? One assertion, over every control:

```csharp
Assert.True(control is TemplatedControl { Template: not null }, $"{control.GetType().Name} has no control theme.");
```

A control with no resolved theme keeps a null template and renders nothing — silently. The one theme
file that did get left out of `KitTheme` hid for a while precisely because the controls it styled were
not in that list yet; every control is added to it the moment it exists.

*See also: [API design](/guide/api-design), and [Extending controls](/guide/extending-controls) for
what you can build on top.*
