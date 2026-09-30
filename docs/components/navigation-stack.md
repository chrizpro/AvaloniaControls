# Navigation stack

`NavigationStack` holds a stack of pages: push one to go forward, pop to come back, with a slide
between them. It is the piece every phone app otherwise writes for itself.

<Example
  example="navigation-stack"
  poster="/snapshots/fig-navigation-stack-light.png"
  posterDark="/snapshots/fig-navigation-stack-dark.png"
  :height="600"
  caption="Open a project, go a level deeper, then come back with the bar button."
  phoneOnly />

```xml
<kit:NavigationStack x:Name="Stack">
    <views:ProjectListView />
</kit:NavigationStack>
```

```csharp
Stack.Push(new ProjectDetailViewModel(project));   // forward
Stack.Pop();                                       // back
BackButton.Command = Stack.BackCommand;            // disables itself on the root
```

A page is any object. A control is shown as it is; anything else goes through `PageTemplate` or the
data templates of the application, so a stack of view models works without the stack knowing what a
view is.

## Guarding navigation

Set `NavigationGuard` for a screen-level rule, such as refusing to leave an invalid editor. It sees
the operation, source, destination, and current depth before mutation. `Navigating` provides the
same cancellable decision as an event; derived stacks can override `OnNavigating`.

Every mutation method returns whether it committed. `NavigationCompleted` carries the detailed
operation while the original `Navigated` event remains as a simple compatibility notification.

## Going back

Three things pop a page, and they are all the same call:

- `BackCommand`, for the button in a `TopAppBar`. It reports `CanExecute` as false on the root, so
  the button disables itself.
- The platform back request, which is how the Android back button and back gesture arrive. The
  stack claims it only when there is a page to pop, so on the root it still leaves the application.
- Alt+Left, and the browser-back key, while focus is inside the stack.

## Not in this version

An interactive edge swipe that drags the page back under the finger. The slide is a transition that
runs to completion, not a gesture that follows the pointer.

## API

### Properties

<Api :rows="[
  { name: 'Root', type: 'object?', default: 'null', summary: 'The first page, and the XAML content. Setting it discards everything stacked above.' },
  { name: 'PageTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Builds the view for a page that is not already a control.' },
  { name: 'CurrentPage', type: 'object?', summary: 'The page on top.' },
  { name: 'Depth', type: 'int', summary: 'How many pages are stacked, the root included.' },
  { name: 'CanGoBack', type: 'bool', summary: 'Whether there is a page under the current one.' },
  { name: 'Pages', type: 'IReadOnlyList<object>', summary: 'The stacked pages, root first.' },
  { name: 'NavigationGuard', type: 'Func<NavigationStackEventArgs, bool>?', default: 'null', summary: 'Composable policy evaluated before method-driven navigation.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'Push(page)', type: 'bool', summary: 'Puts a page on top and reports whether navigation committed.' },
  { name: 'Pop()', type: 'bool', summary: 'Removes the top page. Returns false on the root.' },
  { name: 'PopToRoot()', type: 'bool', summary: 'Removes every page above the root.' },
  { name: 'Replace(page)', type: 'bool', summary: 'Swaps the top page without growing the stack.' },
]" />

### Commands

<Api kind="commands" :rows="[
  { name: 'BackCommand', type: 'ICommand', summary: 'Pops one page. Cannot execute on the root.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Navigated', type: 'event', summary: 'The page on top changed.' },
  { name: 'Navigating', type: 'cancelable event', summary: 'Raised before a method-driven stack mutation.' },
  { name: 'NavigationCompleted', type: 'NavigationStackEventArgs', summary: 'Detailed notification after a stack mutation.' },
]" />
