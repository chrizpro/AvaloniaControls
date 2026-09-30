# Dropdown

A single-select field with a label, helper and error text, two field treatments, a leading icon, a
clear button and a loading state.

```xml
<kit:Dropdown Label="Environment"
              PlaceholderText="Choose one"
              ItemsSource="{Binding Environments}"
              SelectedItem="{Binding Environment}"
              IsClearable="True" />
```

`Dropdown` derives from Avalonia's `ComboBox`, so item binding, selection, popup placement, keyboard
navigation and virtualization are the framework's rather than a reimplementation. Only the template
and the field furniture around it are new.

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same controls start running in place, compiled to WebAssembly — and the
**Desktop / Tablet / Phone** switch runs that same example at real device dimensions with the touch
code path forced. One example runs at a time, so the page stays light.
:::

## The field

`Variant` picks the treatment, `Size` the density, and `Icon` adds a leading adornment inside the
field. `Label` and `PlaceholderText` are the two pieces of text always worth setting.

<Example
  example="dropdown-field"
  poster="/snapshots/dropdown-field-light.png"
  posterDark="/snapshots/dropdown-field-dark.png"
  :height="600" />

The label and the helper text are deliberately not hit-testable. The base `ComboBox` opens its list
on a press anywhere in the control, and clicking a caption should not open a list.

## Validation

`ErrorText` is the switch. Setting it to a non-empty value puts the field into its error appearance
and takes the place of `HelperText`, so you do not have to clear one to show the other.

<Example
  example="dropdown-validation"
  poster="/snapshots/dropdown-validation-light.png"
  posterDark="/snapshots/dropdown-validation-dark.png"
  :height="470"
  caption="Clear the ErrorText field and the helper text comes back on its own." />

```xml
<kit:Dropdown Label="Environment"
              HelperText="Applies to the next deployment."
              ErrorText="{Binding EnvironmentError}"
              ItemsSource="{Binding Environments}"
              SelectedItem="{Binding Environment}" />
```

## Clearing, loading and disabled

<Example
  example="dropdown-states"
  poster="/snapshots/dropdown-states-light.png"
  posterDark="/snapshots/dropdown-states-dark.png"
  :height="520" />

`IsClearable` shows a clear button whenever something is selected. It resets `SelectedItem` and
`SelectedIndex`, and marks the click handled so the popup does not open on the way out — which is
the opposite of what someone pressing "clear" wants. `ClearSelection()` does the same from code.

`IsLoading` swaps the chevron for a progress ring and stops the field taking input, so nobody opens
an empty list while the items are still being fetched. It deliberately does **not** touch
`IsEnabled` — that stays yours to control, which is why both switches are in the example above.

## Choosing on a phone

A popup anchored under a 38px field is a fine way to choose from a list with a mouse and a hostile
one with a thumb. The rows are small, they open under the hand that is pointing at them, and a long
list runs off the bottom of the screen.

So in a **compact** window the popup is replaced by a sheet: full-width rows sized for a finger,
near the bottom where the thumb already is, scrolling in its own right, over a scrim that dismisses
it.

<Example
  example="dropdown-presentation"
  poster="/snapshots/mobile-sheet-light.png"
  posterDark="/snapshots/mobile-sheet-dark.png"
  device="phone"
  caption="This one starts on Phone. Open the list to see the sheet, then switch to Desktop and open it again." />

Nothing in your markup changes. The same `Dropdown`, the same `ItemsSource`, the same
`SelectedItem` — the presentation is chosen from the window, not from the call site.

The switch is on **width alone**, not on touch. A touchscreen laptop at full width has plenty of
room for a popup, and pushing a sheet up over a desktop window because someone tapped rather than
clicked would be a worse answer than the one it replaced.

| `Presentation` | Behaviour |
| --- | --- |
| `Auto` | A sheet in a compact window, a popup everywhere else. The default. |
| `Popup` | Always the anchored popup. |
| `Sheet` | Always the sheet — for a list long enough that a popup is the wrong shape. |

`SheetTitle` captions the sheet, falling back to `Label` and then `PlaceholderText`. A sheet covers
the field that explained itself, so it has to say what is being chosen.

The sheet is `SelectionSheet`, a primitive in the library. It lives in the window's overlay layer
rather than in a `Popup`, which is what lets it cover the whole window on every target including
WebAssembly — where a popup is clipped to the application canvas.

## Controlling selection behavior

Sometimes every part of a dropdown is right except which items may be committed. Set
`CanSelectItem` for a local rule; a rejected candidate returns to the last committed item without
replacing the `SelectedItem` binding:

```csharp
environmentDropdown.CanSelectItem = item => ((Environment)item).IsAvailable;
environmentDropdown.SelectionCommitted += (_, e) => Save(e.Item);
```

For a reusable control family, derive from `Dropdown` and override `CanCommitSelection`. The
`OnSelectionCommitted`, `OnOpened`, and `OnClosed` hooks are available when the specialization also
needs its own lifecycle behavior. This is the same capability through two idioms: a composable
delegate for a screen-specific rule, or an override for a stable component policy.

Use `Open()` and `Close()` for imperative UI flows. They select the adaptive popup or sheet through
the same path as user input and return whether that presentation is open. `Opened` and `Closed`
observe either presentation.

## Not in this version

Type-ahead search and multi-select are the two obvious gaps. Both change the control's selection
model rather than just its template, so they are deliberately left out of the first release rather
than half-built.

## API

### Properties

<Api :rows="[
  { name: 'Variant', type: 'FieldVariant', default: 'Outlined', summary: 'Outlined or Filled field treatment.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large. Raised to the 44px floor on touch.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption above the field.' },
  { name: 'HelperText', type: 'string?', default: 'null', summary: 'Guidance below the field.' },
  { name: 'ErrorText', type: 'string?', default: 'null', summary: 'Validation message. Non-empty switches the field to its error appearance and replaces HelperText.' },
  { name: 'Icon / IconTemplate', type: 'object?', default: 'null', summary: 'Leading adornment inside the field.' },
  { name: 'IsClearable', type: 'bool', default: 'false', summary: 'Shows a clear button while something is selected.' },
  { name: 'IsLoading', type: 'bool', default: 'false', summary: 'Progress ring in place of the chevron; stops taking input without touching IsEnabled.' },
  { name: 'CanSelectItem', type: 'Func<object, bool>?', default: 'null', summary: 'Composable policy invoked before a candidate selection is committed.' },
  { name: 'Presentation', type: 'DropdownPresentation', default: 'Auto', summary: 'Auto, Popup or Sheet. Auto uses a sheet in a compact window and a popup everywhere else.' },
  { name: 'SheetTitle', type: 'string?', default: 'null', summary: 'Caption at the top of the sheet. Falls back to Label, then PlaceholderText.' },
  { name: 'UsesSheet', type: 'bool', summary: 'Whether this dropdown would open a sheet rather than a popup right now.' },
  { name: 'ItemsSource / SelectedItem', type: '—', summary: 'Inherited from ComboBox, along with PlaceholderText, ItemTemplate, IsDropDownOpen and MaxDropDownHeight.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Open() / Close()', type: 'bool', summary: 'Opens or closes the current popup/sheet presentation and reports its resulting state.' },
  { name: 'ClearSelection()', type: 'void', summary: 'Resets SelectedItem and SelectedIndex without replacing their bindings.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Opened / Closed', type: 'event', summary: 'The popup or adaptive sheet opened or closed.' },
  { name: 'SelectionCommitted', type: 'event', summary: 'An allowed selection was committed; exposes the previous and current items.' },
]" />

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Full keyboard navigation from the base <code>ComboBox</code>: arrow keys, Home/End, type-to-select, Escape to dismiss.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>The popup is replaced by a sheet, the field stretches to the available width, and the 44px touch floor applies whatever <code>Size</code> says. See <a href="#choosing-on-a-phone">Choosing on a phone</a>.</span>
  </div>
</div>
