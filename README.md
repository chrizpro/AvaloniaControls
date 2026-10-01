# AvaloniaControls.Kit

A cross-platform Avalonia control library built on design tokens, with a documentation site whose
figures and demos are the real controls rather than pictures of them.

Desktop first, mobile second, one assembly for both. The library references **only** the core
`Avalonia` package — no `Avalonia.Desktop`, no `Avalonia.Browser` — which is what lets the same
binary load on Windows, macOS, Linux, Android, iOS and WebAssembly with no platform-specific variant.

```xml
<Application.Styles>
    <FluentTheme />
    <kit:KitTheme />
</Application.Styles>
```

---

## The controls

| Control | What it is |
| --- | --- |
| **Button** | Six emphasis variants, three sizes, an icon slot on either side, pill/square shapes, and a loading state that suppresses both `Click` and `Command`. |
| **Dropdown** | Single-select field with label, helper and error text, two treatments, a leading icon, a clear button and a loading state. Opens a **sheet** instead of a popup on a phone. Derives from `ComboBox`. |
| **Card** | Header, media, body, expandable region, footer and action slots; three surface variants with an elevation ramp; click, selection, loading, busy and empty states. |
| **Slider** | Label with a live value readout, helper and error text, three sizes, ticks with optional snapping, both orientations, and a value bubble while dragging. Derives from `Slider`. |
| **Sheet** | A panel that rises from the bottom over a scrim, dismissed by dragging it down, tapping outside, or Escape. |
| **RichTextEditor** | Markdown editor with a formatting toolbar, keyboard shortcuts and a live preview beside the source. Not a what-you-see editor — see its page for why. |
| **Rating** | Keyboard-operable bounded star selector with a two-way value, configurable maximum, shared size ramp and display-only state. |
| **Avatar** | Image or initials identity surface with circle/square forms and semantic presence indicators. |
| **Alert** | In-context info, success, warning and error message with an optional title and two-way dismiss state. |
| **TextField family** | `TextField`, multiline `TextArea`, `PasswordField`, `SearchBar`, and bounded `NumericField` share labels, helper/error text, filled/outlined variants, and size ramps. |
| **Switch** | Immediate binary-setting control with three track sizes, and an optional label that turns it into a full settings row. |
| **SegmentedButton** | Compact selectable segment for composing single- or multi-select choices. |
| **ListItem / SettingsRow** | Touch-friendly application and settings rows with leading, supporting, trailing, value, and selected-state affordances. |
| **Divider / Badge** | Horizontal or vertical separation, optionally labelled (`OR`, a date); and counts capped at `99+` that hide at zero, dots and short text in five colour variants. |
| **LinearProgress** | Determinate or indeterminate horizontal progress, with an optional label and percentage. |
| **Snackbar** | Two-way transient message with an optional recovery action. |
| **Dialog / AlertDialog** | In-tree modal surfaces with two-way open state, headings, and dismiss events. |
| **Tooltip** | Compact contextual-label surface for icon-only actions and flyouts. |
| **NavigationStack** | Push and pop pages with a slide between them. The platform back request (the Android back button and gesture) and Alt+Left both pop one, and only when there is one to pop. |
| **NavigationDrawer** | A panel of top-level destinations that slides in from the leading edge over a scrim, with a two-way open state. |
| **Tabs / Pager** | A tab strip over swipeable content, and full-width swipeable pages with a `PageIndicator`. Derive from `TabControl` and `Carousel`. |
| **ActionSheet** | A `Sheet` of full-width actions that closes when one is chosen, with destructive and stay-open items. |
| **SectionedList / ListSection / EmptyState** | Captioned groups of rows that ask for more near the end of the scroll, and what to show when there is nothing to list. |
| **ToastHost** | Queued, auto-dismissing messages with severity and an optional action, shown with one method call. |
| **Chip** | Filter chips that toggle and input chips that can be removed. Derives from `ToggleButton`. |
| **SegmentedControl** | A single-select track of equal segments. Derives from `ListBox`. |
| **Stepper** | A bounded number moved one step at a time with touch-sized minus and plus buttons. Derives from `RangeBase`. |
| **PinField** | One-time code and PIN entry into a row of boxes, backed by a real `TextBox` so the numeric keyboard and paste work. |
| **DateField / TimeField** | Label, helper and error text around the framework date and time wheels. |
| **Dial** | A rotary knob whose value follows the angle of the pointer, with ticks, snapping, any start and sweep angle, and a drag that does not wrap past either end. Derives from `RangeBase`. |
| **ColorPicker / ColorField / ColorPalette** | A saturation and brightness square, hue and opacity strips, a hex field and swatches, all editing one `Color`; and a form field that opens it in a popup, or a sheet on a phone. Built on the core `HsvColor`. |
| **DataGrid** | Sortable, searchable, pageable table with single, multiple and toggle selection, resizable and flexible columns, formatted or templated cells, striping, density, and loading and empty states. Its rows are a `ListBox`. |

Plus the primitives they are built from: `ProgressRing`, `Skeleton`, `SelectionSheet`.

### Validation

Rules attach to any form control and write their message where that control already shows errors.
A `Form` checks them all before it submits.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel>
        <kit:ValidationSummary />
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:PasswordField x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
        <kit:PasswordField Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
        <kit:Button Content="Create account" Command="{Binding $parent[kit:Form].SubmitCommand}" />
    </StackPanel>
</kit:Form>
```

- **Rules**: required, min/max length, pattern, email, url, range, matches, and custom or
  asynchronous functions — as elements, or in a short form.
- **Interaction modes**: Eager (the default: quiet while typing, checked on leaving the field, then
  live until fixed), Aggressive, Lazy and Passive — VeeValidate's, set once on the form.
- **Messages** go into `ErrorText` *beneath* any value you set yourself, so a server's error wins;
  everything else gets an `invalid` class and a `ValidationMessage`.
- **Forms** submit only when every field passes, wait for asynchronous rules, focus the first
  problem, and list what is wrong in a `ValidationSummary`.

It is deliberately not a schema system. Rules that belong to the model still go through
`INotifyDataErrorInfo` and Avalonia's own binding validation. The documentation site has
it as a section of its own: concepts, guides, worked examples and a full API reference.

---

## Four ideas the library is built on

### 1. No control template contains a literal colour

Every visual value resolves through a named token. Restyling the whole set is a matter of
redefining a handful of resources, not forking a template.

```xml
<ResourceDictionary.ThemeDictionaries>
    <ResourceDictionary x:Key="Light">
        <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF0E7C66" />
    </ResourceDictionary>
</ResourceDictionary.ThemeDictionaries>
```

The documentation site's CSS palette is **generated from those same resource dictionaries** by a
test that asks the live theme for each value. The site's colours cannot drift from the library's,
because there is one source and the site is a projection of it.

### 2. Controls adapt on window width and input, never on the operating system

`OperatingSystem.IsAndroid()` is the obvious thing to reach for and it is wrong in more cases than
it is right: a snapped desktop window is 700px wide and wants the compact layout; a Windows tablet
wants 44px targets; a WebAssembly build reports its platform as *the browser* whatever size it is.

So every adaptive control switches on two values instead — `FormFactor` (from the window's width)
and `InputMode` (from the last pointer event). Both are inherited attached properties, so an
application, a test, or the device frame on the documentation site can force either one.

Two things hang off it that are not cosmetic:

- **Hover stops being an affordance.** Every hover style is gated on `:pointer`, so a tap never
  fires one. A hover state that never runs on the device it was meant for is an affordance you
  think you have and do not.
- **Targets clear the touch floor.** `:touch` raises every interactive control to 44px, overriding
  the size ramp — and the slider's *knob itself* grows, not an invisible box behind it.

### 3. Derive from the framework wherever it already has the hard part

`Button`, `Dropdown`, `Slider`, `CheckBox` and `RadioButton` derive from Avalonia's own controls, so commands, selection,
 keyboard navigation, virtualization, snapping and drag handling are the framework's rather than a
reimplementation. `Card` and `Sheet` are new because there was nothing to derive from.

`DataGrid` is the in-between case. Avalonia's own grid ships in a separate package, and this library
references only the core one, so the grid is new — but its rows are a `ListBox`, which is where
selection, keyboard navigation and virtualization come from. Only the columns, the header and the
filter-sort-page view in front of the rows are this library's.

The rich text editor is the clearest case. A true what-you-see editor needs a document model of
formatted runs and a caret that moves through them, and Avalonia has no `RichTextBox`. Storing
**markdown** instead means caret, selection, undo, clipboard, input methods and accessibility all
come from `TextBox`. What you give up is seeing bold as bold while you type it; what you get is a
document that is a `string`. That trade is stated at the top of its documentation page, not buried.

### 4. Every figure is a frame the real controls painted

The images on the site are rendered by the test suite from the actual controls, in both theme
variants, on every run. A figure cannot show something the library no longer does.

Each figure shows **one component**, in the configurations its page talks about: no option panels,
no neighbouring controls. They are composed in `DocsFigures` rather than taken from the playground
views, because a playground is the right shape for trying a control and the wrong one for a picture
of it. Drawing them that way found four bugs the playground screenshots had been hiding: charts that
never picked up the theme colour, rating stars that did not render, a checkmark that overflowed the
small checkbox, and a snackbar action drawn dark on dark.

This is also how the visual review happens. Rendering to PNG and *looking at the result* caught
things that reading AXAML never would: a busy scrim that did not dim because `Opacity` on a shared
brush does not composite, white-on-red at 4.37:1, a footer divider hanging over nothing, and a
selection sheet that opened showing one list row out of four.

---

## The documentation site

Static HTML with the Avalonia app embedded only where interaction is the point.

An Avalonia application renders to a `<canvas>`, which means the browser cannot see inside it: text
is not selectable, `Ctrl+F` finds nothing, and screen readers get nothing from the DOM. So the prose,
tables and figures are documents, and only the playgrounds are a canvas.

The site is split into sections, each with its own sidebar: **Guide**, **Components**, **Validation**
(rules, modes, forms, async, testing and an API reference), **C# API**, **Recipes**, **Release notes**
(per-version notes, changelog, compatibility, versioning, roadmap) and a **Blog**. A blog post is a
markdown file in `docs/blog/` with `title`, `date`, `description` and `tags` frontmatter; the index
and the home page's latest posts are generated from them.

Each component page is **overview → examples → API**, and each example section carries only its own
properties rather than one panel with everything on it. Press **Try it** and the real controls start
running in place, compiled to WebAssembly. **Desktop / Tablet / Phone** runs that same example at
real device dimensions with the touch code path forced.

Only one example runs at a time per page — each live one is a whole WebAssembly runtime, and several
idling behind scrolled-past headings would make the page worse than the figures it replaced.

`docs:playground` versions the otherwise stable Browser bootstrap URLs on every publish. The runtime
assets themselves are fingerprinted, so this prevents a cached older loader from requesting WASM
files replaced by a newer deploy.

Two examples prove a documented claim rather than asserting it: the button's states example counts
command runs, so turning `IsLoading` on visibly stops the count; the card's does the same for
"a button inside the card does not activate the card".

```sh
npm run docs:dev          # the documentation site
npm run docs:playground   # republish the WebAssembly app the site embeds
```

---

## Repository layout

```
AvaloniaControls.Kit/          the library — the only thing that ships
  Adaptive/                    FormFactor, InputMode, the attached properties
  Controls/                    Button, Card, Dropdown, Slider, Sheet, RichTextEditor, DataGrid,
                               and the navigation, list and input controls a phone screen is built from
  Primitives/                  ProgressRing, Skeleton, SelectionSheet, PanTracker
  Text/                        MarkdownSyntax, MarkdownRenderer
  Validation/                  rules, interaction modes, and the attached properties that run them
  Themes/Tokens/               colours, metrics, elevation, motion
  Themes/Controls/             one ControlTheme per control

AvaloniaControls/              the playground application, shared by every head
AvaloniaControls.Desktop/      \
AvaloniaControls.Browser/       |  the four heads
AvaloniaControls.Android/       |
AvaloniaControls.iOS/          /

AvaloniaControls.Kit.Tests/    behaviour tests and the figure renderer
docs/                          the VitePress site
```

The library never references the playground. The playground references the library by project
reference, so editing a control is immediately visible in it.

---

## Building

```sh
dotnet build AvaloniaControls.slnx -c Release
dotnet test                                        # ~350 tests, and regenerates every figure
dotnet run --project AvaloniaControls.Desktop      # the playground
dotnet pack AvaloniaControls.Kit -c Release        # the nupkg
```

Figures land in `docs/public/snapshots`; review-only images in `artifacts/snapshots`.

### What the tests actually cover

Not assertions about pixels. They cover the things that break silently:

- **Pure logic**, with no UI at all — every markdown formatting command, including toggling off,
  empty selections and multi-line prefixes.
- **Behaviour a screenshot cannot show** — `IsLoading` swallowing activation, a press on a button
  inside a card not activating the card, the dropdown opening a sheet instead of a popup below
  600px, the sheet springing back from a short drag and leaving on a long one (driven by synthetic
  mouse input, end to end).
- **Regressions with a story.** A vertical slider is asserted to have a track *and* a fill with
  non-zero bounds at all three sizes, because two separate bugs during its build both rendered as
  "a thumb floating in space". The editor's preview is asserted to fit inside its own pane, because
  it once measured against the full width and was then arranged into half of it. The data grid's
  header cells are asserted to share their left edge and width with the cells under them, because
  a header laid out by one panel and rows by another drift apart the moment either rounds
  differently.

---

## Things that are deliberately not here

Stated so they read as decisions rather than oversights:

- **`Dropdown`** has no type-ahead search and no multi-select. Both change the selection model
  rather than the template.
- **`Slider`** is single-value. A range slider is a different value model, not a flag on this one.
- **`Sheet`** has one resting detent, not a set of stops to drag between, and dragging works from
  the handle rather than anywhere in the content — arbitrating "scroll the list" against "close the
  sheet" mid-gesture needs a gesture layer this does not have.
- **`RichTextEditor`** renders a markdown subset: no tables, nested lists, footnotes or inline HTML.
- **`DataGrid`** has no in-place edit mode, grouping, frozen columns or column
  reordering, and pages only the collection it is given. A cell template can hold a two-way bound
  editor, which covers the common editing case without a commit/cancel cycle.
- **The app-structure controls are complete in behaviour and plain in motion.** `NavigationStack` has
  no edge swipe that follows the finger, `Tabs` and `Pager` commit a swipe on release rather than
  dragging the page, `NavigationDrawer` cannot be pulled open from the edge, `SectionedList` has no
  sticky headers or virtualization, and `DateField` / `TimeField` show the application theme's wheels
  in a popup rather than tokenised ones in a sheet. Each page says so under "Not in this version".
- **Safe-area insets.** Nothing yet insets itself for a notch or a home indicator. This is the next
  piece of platform work, and it is the one thing the device frame on the site cannot show the
  absence of.

---

## Licence

MIT.
