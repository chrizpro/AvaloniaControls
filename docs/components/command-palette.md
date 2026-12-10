# Command Palette

## Overview

Search and execute grouped actions using labels, keyword aliases, accent folding and fuzzy ranking. Compose with the existing modal Dialog.

## Examples

<Example example="command-palette-examples" poster="/snapshots/fig-command-palette-light.png" posterDark="/snapshots/fig-command-palette-dark.png" :height="800" caption="Open the palette, type to search by label or keyword, then use the arrow keys and Enter." />

## Usage notes

See the [Data workflows guide](/guide/data-workflows) for code, selection/query contracts, what your app is responsible for, and known limits.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| CommandEntry.CanExecute | policy callback | null | Additional availability policy. |
| CommandEntry.Command | ICommand? | null | Native command and CanExecute policy. |
| CommandEntry.ExecuteAsync | async callback | null | Awaitable action with cancellation. |
| CommandEntry.Group / Keywords | string? | null | Result heading and searchable aliases. |
| Commands | ObservableCollection of CommandEntry | empty | Actions or navigation entries with stable keys. |
| Error | string? | null | Last execution failure. |
| IsExecuting | bool | false | An asynchronous action is pending. |
| QueryText | string | empty | Two-way command search text. |
| Score | scoring callback | null | Optional ranking replacement. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| CancelExecution() | void | Cancel pending cooperative execution. |
| CreateDialog(title) | Dialog | Build a hostable modal dialog with focus lifecycle. |
| ExecuteAsync(entry) | Task of bool | Execute an available entry with failure reporting. |
| FocusQuery() | void | Focus search after layout. |
| RefreshResults() | void | Reapply scoring and availability. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| Executed | CommandEntryEventArgs | An action completed successfully. |
| CloseRequested | EventArgs | Escape requested host closure. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|CommandPalette`. Entries written as `CommandPalette:state` are selector forms: append the pseudo-class to the type selector, such as `kit|CommandPalette:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target|Purpose |
| --- | --- |
| Native list, button, field and grid themes | Reuse the host theme and existing Kit tokens. |
| Control classes / external templates | Customize composition through templates and native control styles. |

