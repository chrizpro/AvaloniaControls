# Recipes

Build application features from the controls you already have. These walkthroughs focus on a concrete
problem, the smallest useful customization, and the decisions that remain yours.

## Application patterns

- [A validated settings form](/recipes/settings-form): bind editable values, show errors, and keep validation in the view model.
- [Open and save an MVVM dialog](/recipes/mvvm-dialog): bind visibility, run asynchronous work, and prevent dismissal while saving.
- [Loading, empty, error, and refresh states](/recipes/content-states): distinguish initial loading from refreshing existing content.
- [A touch-friendly settings layout](/recipes/touch-layout): arrange content for narrow windows without guessing the operating system.

## Customization patterns

- [Custom dropdown items](/recipes/custom-items): show people with avatars and apply an application-owned selection rule.
- [Compose behavior or create a subclass](/recipes/behavior-overrides): implement the same dismissal rule through an event or a focused override.
- [A reusable local control theme](/recipes/control-themes): share appearance without replacing interaction behavior.

## Before you copy an example

Register the library theme as described in [Getting started](/guide/getting-started). XAML examples
are fragments inside an Avalonia view and use:

```xml
xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
```

Declare `vm`, `models`, or `local` prefixes for your application's corresponding namespaces where an
example uses them. With compiled bindings, also set the containing view's `x:DataType` to its view-model
type. Your view must receive that view model as its `DataContext`.

C# view-model examples use `ObservableObject`, `RelayCommand`, and `AsyncRelayCommand` from
`CommunityToolkit.Mvvm`. Add that package to your application if you choose this implementation;
the Kit does not require you to use it. Ordinary notifying properties and your own command classes
work too.

Examples with injected save/load delegates intentionally leave persistence to your application.
They are not network clients, repositories, or production validation frameworks.

## Choose the smallest extension

Use properties for choices, content templates for one region, events/delegates for application
rules, and a subclass for a reusable specialized kind of control. A local `ControlTheme` can share
appearance while retaining the existing template. See [Extending controls](/guide/extending-controls)
for the full decision guide.
