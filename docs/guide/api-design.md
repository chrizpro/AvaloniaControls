# API design

Kit controls follow Avalonia's model without treating a control as a bag of properties. Bindable
state belongs in Avalonia properties; immediate work belongs in methods; observable lifecycle
belongs in events. Templates shape what is rendered, and focused extension points let an application
change one rule without taking ownership of the whole control.

<div class="kit-api-path" role="list" aria-label="The five parts of a Kit control API">
  <div class="kit-api-path__item" role="listitem"><strong>Properties</strong><span>durable, bindable state</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Methods</strong><span>immediate actions</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Events</strong><span>observable lifecycle</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Templates</strong><span>replaceable presentation</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Hooks</strong><span>specialized behaviour</span></div>
</div>

<p class="kit-principle">Properties are nouns and adjectives. Methods are verbs. Events say what
happened. Templates say what is rendered. Virtual methods define where behaviour may change.</p>

This is a direction for the library as well as a description of its strongest controls today. Not
every control exposes every layer yet. A small value object may need only properties; a grid or
navigation stack needs considerably more.

## Properties describe state

Use an Avalonia property when a value can be bound, styled, animated, inherited, or restored. A
property answers what the control *is* or *has* at this moment.

```xml
<kit:Sheet IsOpen="{Binding IsFiltersOpen}"
           Detent="Half"
           IsDismissable="True" />
```

`IsOpen`, `Detent`, and `IsDismissable` remain useful after the initial assignment. They belong to
the state of the sheet, so properties are the natural API.

Two-way properties are reserved for state the control can change itself: selection, an open state,
an edited value, or the current page. Configuration such as a size or a template is normally
one-way.

## Methods perform actions

Use a method when code asks the control to do something now. The action can change several pieces of
state, coordinate focus, run a transition, or return a useful result.

```csharp
grid.Refresh();
grid.ScrollIntoView(order);
navigation.Push(new OrderDetailViewModel(order));
toasts.Show("Order saved.", AlertSeverity.Success);
```

Methods are not an escape from binding. They are the direct API for view orchestration, tests, and
controls that collaborate with one another. A method that changes a bindable property uses
`SetCurrentValue`, preserving any binding already on it.

```csharp
public void Open() => SetCurrentValue(IsOpenProperty, true);
```

Setting `IsOpen`, calling `Open()`, pressing a template button, and executing a command should all
enter the same internal state machine. They must not have subtly different focus, animation, or
event behaviour.

### When a method belongs

<dl class="kit-decision">
  <div><dt>Use a property</dt><dd>The value is durable state: selection, loading, placement, size, open state.</dd></div>
  <div><dt>Use a method</dt><dd>The caller requests work: refresh, clear, scroll, navigate, commit, dismiss.</dd></div>
  <div><dt>Return a value</dt><dd>The outcome matters immediately: whether a page popped or an edit committed.</dd></div>
  <div><dt>Return a task</dt><dd>The caller needs the end of a real asynchronous lifetime, not merely an animation delay.</dd></div>
</dl>

A dialog is a useful boundary. An in-tree `Dialog` can reasonably provide `Open()` and `Close()` as
conveniences over `IsOpen`. A result-producing modal operation belongs to a host that knows where the
dialog is rendered:

```csharp
DialogResult result = await dialogHost.ShowAsync(editorDialog, cancellationToken);
```

The dialog owns interaction and validation. The host owns placement, stacking, focus restoration,
and the asynchronous lifetime.

## Commands connect actions to XAML

A command is useful when an action is naturally bound or a replacement template must invoke it.
Commands do not need to mirror every public method.

```xml
<kit:Button Content="Back" Command="{Binding #Stack.BackCommand}" />
```

Good command candidates have a meaningful `CanExecute` state: going back, committing an edit,
increasing a bounded value, or closing a dialog that is allowed to close. A highly specific method
such as `ScrollIntoView(item)` usually remains a method.

## Events expose lifecycle and decisions

Events report outcomes without making the control depend on application code. Use routed events
when a parent should be able to handle the same action for several descendants. Use an ordinary
event for a private, instance-level conversation.

Lifecycle events should distinguish observation from interception:

```text
Opening  -> cancel or prepare
Opened   -> observe completion
Closing  -> cancel and inspect the reason
Closed   -> observe completion
```

A closing event should carry a semantic reason such as `EscapeKey`, `ScrimPressed`,
`PrimaryAction`, or `Programmatic`. Consumers can then protect unsaved work without replacing raw
keyboard and pointer handling.

## Composition shapes content

Avalonia content properties and data templates fill the role that render fragments fill in component
frameworks. A plain content slot accepts an existing control or a value:

```xml
<kit:Card>
    <kit:Card.Header>
        <views:AccountSummary />
    </kit:Card.Header>
</kit:Card>
```

A data template is a contextual content factory:

```xml
<kit:Dropdown ItemsSource="{Binding People}">
    <kit:Dropdown.ItemTemplate>
        <DataTemplate DataType="vm:Person">
            <StackPanel>
                <TextBlock Text="{Binding Name}" />
                <TextBlock Text="{Binding Email}" />
            </StackPanel>
        </DataTemplate>
    </kit:Dropdown.ItemTemplate>
</kit:Dropdown>
```

Public content regions use a consistent pair when the context may be data:

```csharp
public object? Header { get; set; }
public IDataTemplate? HeaderTemplate { get; set; }
```

This keeps the API natural in XAML, code, compiled bindings, and AOT builds.

## Base classes model real families

A public base class earns its place when derived controls share a semantic identity and a behavioural
lifecycle—not merely a few property declarations.

`PickerField`, for example, gives date and time fields the same supporting-text lifecycle. A future
overlay base could coordinate opening, closing, focus, and dismissal for dialogs, sheets, and
drawers. Those are behavioural families.

Cross-cutting features use composition when inheritance would discard a valuable framework base.
`TextField`, `Dropdown`, and `Slider` cannot all inherit a common field class while also remaining a
`TextBox`, `ComboBox`, and `Slider`. Shared Avalonia properties, an interface, and an internal helper
can give them one field contract without fighting single inheritance.

## Behaviour is replaceable at the decision point

An override should operate on the smallest semantic decision that remains coherent across mouse,
keyboard, touch, automation, and programmatic use.

```csharp
public sealed class CustomerPicker : AutoComplete
{
    protected override bool CanCommitSuggestion(object suggestion) =>
        suggestion is Customer { IsArchived: false };
}
```

Overriding `CanCommitSuggestion` is safer than overriding `OnKeyDown`: the selection rule now applies
to every way a suggestion can be committed. Applications that prefer composition can supply the same
rule as a delegate or policy object. See [Extending controls](/guide/extending-controls) for both
routes.

## Appearance remains lookless

Control behaviour lives in C#. Default visual structure lives in a `ControlTheme`. Visual states are
published as pseudo-classes, and the smallest necessary set of named template parts connects the
two.

A consumer can therefore change a token, replace one content template, assign another control
theme, or replace the complete control template without copying the control's interaction logic.
Required parts are kept few because every required part constrains a replacement template.

## Declarative primitives stay declarative

API depth does not mean every control receives an `Open`, `Close`, or `Commit` method. `Badge`,
`Avatar`, `Divider`, `Tooltip`, `TopAppBar`, and `EmptyState` describe content or appearance; their
useful extension surface is properties, content slots, themes, templates, and pseudo-classes.
Likewise `CheckBox`, `RadioButton`, `Switch`, and `SegmentedButton` deliberately retain Avalonia's
native toggle, command, automation, and routed-event contracts instead of wrapping them in a second
parallel lifecycle.

Methods are added when the control owns a semantic operation: a sheet dismisses, a picker commits,
a list loads more, or a range control steps. This keeps the method section meaningful rather than
measuring API quality by member count.

## The contract in one paragraph

Kit controls are native Avalonia controls. Bindable state is expressed through Avalonia properties;
immediate actions through methods; bindable user actions through commands; and observable or
interceptable lifecycle through events. Controls are visually lookless and expose content regions,
data templates, control themes, documented template parts, and pseudo-classes. Public base classes
model genuine behavioural families, while optional capabilities are composed through templates,
delegates, and strategy interfaces.
