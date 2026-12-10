# Autocomplete

## Overview

`Autocomplete` is a field you type into that suggests matches as you go. Pick one value or several, load the
suggestions from a server, and optionally let people add values that are not on the list. `TagsInput` is
the same control set up for free-form tags.

Use [`Dropdown`](/components/dropdown) when people choose from a short, fixed list. Use `Autocomplete` when the
list is long, comes from a search, or people may need to type something new.

## Examples

```xml
<kit:Autocomplete Placeholder="Search people"
                  ItemsSource="{Binding People}"
                  SelectedItem="{Binding Owner}" />
```

Type and the list narrows to the items whose label contains the text. Arrow keys move through the matches,
Enter chooses one and Escape closes the list. By default the first press into the field opens the list
(`OpenOnFocus`), and a chosen item clears the typing (`ClearQueryOnSelection`).

### Try it

<Example example="autocomplete-examples" poster="/snapshots/fig-autocomplete-light.png" posterDark="/snapshots/fig-autocomplete-dark.png" :height="760" caption="Search loads after a short delay. Pick up to three people, and add free-text tags." />

### Labels and keys

```csharp
var people = new Autocomplete
{
    ItemLabelSelector = item => ((Person)item).Name,
    ItemKeySelector = item => ((Person)item).Id,
};
```

`ItemLabelSelector` says what text to show and search. `ItemKeySelector` says which items are the same one,
which matters when two people share a name or when a new request returns fresh objects for the same
people. Set `OptionTemplate` for richer rows; the label is still what the search matches. `ItemGroupSelector`
adds a group name to each row, and `ItemFilter` replaces the default contains-the-text matching.

### Loading from a server

```csharp
people.LoadItemsAsync = async (query, cancellation) =>
    (await repository.SearchPeople(query, cancellation)).Cast<object>().ToArray();
```

Set `LoadItemsAsync` and the control asks for results as the text changes, after `DebounceDelay` (200
milliseconds by default). A new query cancels the one before it, and a late answer to an old query is thrown
away. While it waits, `IsLoading` is true and the list shows `LoadingText`; if the request fails, `LoadError`
holds the message and a Retry button appears. `EmptyText` is shown when nothing matches.

### Several values

```xml
<kit:Autocomplete IsMultiple="True" MaximumSelections="5" TokenLimit="3" Placeholder="Add people" />
```

With `IsMultiple`, each choice becomes a removable token and `SelectedItems` holds them. `MaximumSelections` stops
at a limit (zero is no limit). `TokenLimit` collapses extra tokens into a "+N" button that expands them, and only
changes how many are shown. `HideSelectedItems` keeps chosen items out of the list.

### Tags and values that are not on the list

```xml
<kit:TagsInput Placeholder="Type a tag" MaximumSelections="5" />
```

`AllowCustomText` lets Enter turn what was typed into a value, and `CustomItemFactory` builds the item from the
text. `CustomTextRejected` fires when text could not become one. `TagsInput` is an `Autocomplete` with
`IsMultiple` and `AllowCustomText` already on. Backspace in an empty field removes the last token.

`CanSelectItem` can refuse an item, such as one that is already assigned elsewhere.

### Behavior options

`SelectOnTab` chooses the highlighted match when Tab is pressed. `AutoHighlight` highlights the first match
as soon as the list opens. `KeepOpenOnSelection` leaves a single-choice list open after a pick.
`ClearOnEscape` clears the typing. `SelectOnFocus` selects the typed text when focus arrives.

### Field variants

`Variant` takes the same `Outlined`, `Filled` and `Flushed` values as [`TextField`](/components/text-field) and passes them to the inner text box, so a search box can match the rest of a form.

```xml
<kit:Autocomplete Label="City" Variant="Flushed" ItemsSource="{Binding Cities}" />
```

## Usage notes

Assign the callbacks before the control is used, and call `RefreshResults()` if you change `ItemFilter` or the
label selector afterwards. Assigning `SelectedItem` from code or a binding fills the box with that item's label on a single-choice
field, as picking it from the list does; turn `ClearQueryOnSelection` off to keep the typing separate. `ErrorText` shows a validation message under the field.

## API

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AllowCustomText` | `bool` | `false` | Turn typed text into a value. |
| `AutoHighlight` | `bool` | `false` | Highlight the first match automatically. |
| `CanSelectItem` | `Func<object, bool>?` | `null` | Refuses an item. |
| `ClearOnEscape` | `bool` | `false` | Escape clears the typing. |
| `ClearQueryOnSelection` | `bool` | `true` | Clear the typing after a choice. |
| `CustomItemFactory` | `Func<string, object>?` | `null` | Builds an item from typed text. |
| `DebounceDelay` | `TimeSpan` | `200ms` | Wait after typing before loading. |
| `EmptyText` | `string` | `No results` | Shown when nothing matches. |
| `ErrorText` | `string?` | `null` | Validation message under the field. |
| `HideSelectedItems` | `bool` | `true` | Leave chosen items out of the list. |
| `HighlightedItem` | `object?` | `—` | The match the keyboard is on. Read-only. |
| `IsLoading` | `bool` | `—` | True while a request is running. Read-only. |
| `IsMultiple` | `bool` | `false` | Choose several values. |
| `IsReadOnly` | `bool` | `false` | Prevent user changes. |
| `ItemFilter` | `Func<object, string, bool>?` | contains | Whether an item matches the typing. |
| `ItemGroupSelector` | `Func<object, string?>?` | `null` | A group name for an item. |
| `ItemKeySelector` | `Func<object, object>?` | identity | Which items are the same one. |
| `ItemLabelSelector` | `Func<object, string>?` | `ToString` | The text of an item. |
| `ItemsSource` | `IEnumerable?` | `null` | The items to suggest from. |
| `KeepOpenOnSelection` | `bool` | `false` | Keep a single-choice list open after a pick. |
| `LoadError` | `string?` | `—` | The message of a failed request. Read-only. |
| `LoadingText` | `string` | `Loading…` | Shown while loading. |
| `LoadItemsAsync` | `Func<string, CancellationToken, Task<IReadOnlyList<object>>>?` | `null` | Loads suggestions for the typing. |
| `MaximumSelections` | `int` | `0` | Most values accepted. Zero is unlimited. |
| `OpenOnFocus` | `bool` | `true` | Open the list when the field gains focus. |
| `OptionTemplate` | `IDataTemplate?` | `null` | How a suggestion row looks. |
| `Placeholder` | `string?` | `null` | Prompt shown while the field is empty. |
| `QueryText` | `string?` | empty | What is typed in the field. Binds two-way. |
| `SelectedItem` | `object?` | `null` | The chosen value, when one is allowed. Binds two-way. |
| `SelectedItems` | `ObservableCollection<object>` | empty | The chosen values when `IsMultiple`. |
| `SelectOnFocus` | `bool` | `false` | Select the typing when focus arrives. |
| `SelectOnTab` | `bool` | `false` | Choose the highlighted match on Tab. |
| `TokenLimit` | `int` | `0` | Tokens shown before the rest collapse. Zero shows all. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined, Filled or Flushed field surface, shared with `TextField`. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `RefreshAsync()` | `Task` | Loads results for the current typing. |
| `RefreshResults()` | `void` | Applies local filtering again. |
| `Select(object item)` | `bool` | Chooses an available item. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`AutocompleteSelectionEventArgs`](/csharp/autocomplete-selection-event-args) | A choice was accepted or removed. |
| `CustomTextRejected` | `EventArgs` | Typed text could not become a value. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Autocomplete`. Entries written as `Autocomplete:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Autocomplete:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Autocomplete`, `TagsInput` | Apply styles to this control type. |
