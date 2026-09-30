# Lists and feedback

The list and feedback primitives cover common application rows, compact status signals, progress, and transient feedback.

```xml
<kit:ListItem LeadingContent="●"
              SupportingText="Manage alerts and notification preferences."
              TrailingContent="›">
    Notifications
</kit:ListItem>
```

This is an overview only. Each control has its own documentation page and dedicated visual poster so its API and use cases are easy to find.

::: tip This is the real Avalonia control
Press **Try it** to run the controls in WebAssembly. Choose a primitive, change its properties, and
the preview and copyable XAML update from the same state.
:::

<Example
  example="list-feedback"
  poster="/snapshots/list-feedback-light.png"
  posterDark="/snapshots/list-feedback-dark.png"
  :height="690"
  caption="The workbench exposes the relevant property surface for each list and feedback primitive." />

## ListItem and SettingsRow

`ListItem` provides `LeadingContent`, primary `Content`, `SupportingText`, `TrailingContent`, and a
two-way `IsSelected` state. `Select()`, `Deselect()`, `ToggleSelection()`, and `SelectionChanged`
provide an intent surface without pretending the row itself is a button. `SettingsRow` is the
settings-focused counterpart.

## Divider and Badge

Use `Divider` to separate related content. It supports horizontal and vertical `Orientation`. `Badge` displays short count/status content; set `IsDot="True"` for a compact unread indicator.

## LinearProgress

`LinearProgress` exposes `Minimum`, `Maximum`, `Value`, and `IsIndeterminate`. `SetProgress()` and
`Increment()` preserve bindings; `Completed` and `OnCompleted` observe reaching the maximum. Use
determinate progress whenever a bounded amount of work can be reported.

## Snackbar

[`Snackbar`](/components/snackbar) is a non-blocking, two-way `IsOpen` message with imperative
open/close, a cancellable lifecycle, and a parameterized action. Position it in the root layout
above page content so it remains visible during navigation.

## Dialog and AlertDialog

[`Dialog`](/components/dialog) is an in-tree modal surface with two-way `IsOpen`, imperative
`Open()` / `Close()` methods, a cancellable lifecycle, custom header and footer regions, and close
reasons. Put it last in a root `Panel` so it renders above page content. `AlertDialog` is the
semantic confirmation variant and inherits the same API.

## Tooltip

`Tooltip` is a compact text surface for short explanatory context. It can be hosted by the application's flyout or overlay mechanism alongside icon-only actions.



