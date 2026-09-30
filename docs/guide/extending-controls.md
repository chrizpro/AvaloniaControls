# Extending controls

Start with the narrowest extension point that expresses the change. A local visual adjustment should
not require a subclass; a different selection rule should not require a replacement template.

The library supports two complementary routes: compose a control from public pieces, or derive from
it and override a focused behavioural hook. Composition is usually easier to reuse. Inheritance is
valuable when a control is genuinely a specialized kind of another control.

## The extension ladder

<dl class="kit-decision">
  <div><dt>Tokens and properties</dt><dd>Change values while keeping the default structure and behaviour.</dd></div>
  <div><dt>Content templates</dt><dd>Replace one region or the presentation of an item.</dd></div>
  <div><dt>Policy objects</dt><dd>Replace a cohesive algorithm such as filtering, validation, or data loading.</dd></div>
  <div><dt>Control themes</dt><dd>Replace the visual structure while keeping the behaviour.</dd></div>
  <div><dt>Subclass hooks</dt><dd>Specialize a semantic decision or lifecycle.</dd></div>
</dl>

Move down the ladder only when the preceding option cannot express the requirement. This keeps
application code coupled to the smallest possible part of the control.

## Change values with properties and tokens

Properties handle instance-level choices:

```xml
<kit:Button Variant="Tonal" Size="Large" Shape="Pill" />
```

Tokens handle system-level choices:

```xml
<SolidColorBrush x:Key="KitBrushPrimary" Color="#FF006C67" />
<x:Double x:Key="KitRadiusMd">4</x:Double>
```

Choose a token when every instance should follow. Choose a control property when the decision belongs
to one use. The [theming guide](/guide/theming) lists the shared visual vocabulary.

## Replace one region with a template

Suppose the dropdown behaviour is right, but a person must be shown with an avatar, name, and team.
Keep its selection, keyboard navigation, popup, and compact sheet presentation; replace only the item
presentation.

```xml
<kit:Dropdown ItemsSource="{Binding People}"
              SelectedItem="{Binding Owner}">
    <kit:Dropdown.ItemTemplate>
        <DataTemplate DataType="vm:Person">
            <Grid ColumnDefinitions="Auto,*" ColumnSpacing="10">
                <kit:Avatar Initials="{Binding Initials}" />
                <StackPanel Grid.Column="1">
                    <TextBlock Text="{Binding Name}" FontWeight="SemiBold" />
                    <TextBlock Text="{Binding Team}" Opacity=".68" />
                </StackPanel>
            </Grid>
        </DataTemplate>
    </kit:Dropdown.ItemTemplate>
</kit:Dropdown>
```

The control still owns how an item is reached and selected. The application owns what that item
looks like.

## Compose a behavioural rule

Consider a customer picker that may show archived customers for context but must not commit them.
A delegate is sufficient when the rule is small:

```csharp
customerPicker.CanSelectItem = item =>
    item is Customer { IsArchived: false };
```

When the behaviour has multiple related decisions, use a policy:

```csharp
public interface ISelectionPolicy
{
    bool CanSelect(object item);
    string? GetDisabledReason(object item);
}

customerPicker.SelectionPolicy = new CustomerSelectionPolicy();
```

The policy can be shared by several pickers and tested without a visual tree. It also gives the
control enough information to render a disabled item and explain why it cannot be selected.

Policies are a good fit for:

- filtering and searching;
- validation;
- value formatting;
- async data loading;
- placement and collision rules;
- authorization and selection rules.

They are less useful for a single boolean or label; use an ordinary property there.

::: info API direction
Policy examples describe the extension model the library is adopting. A component page documents
the policies and hooks that control currently implements; their presence here is not a promise that
every control already has each member.
:::

## Specialize behaviour with a base class

Inheritance is appropriate when the application is creating a reusable kind of the original control.
The same customer rule can become a control:

```csharp
public sealed class CustomerPicker : AutoComplete
{
    protected override bool CanCommitSuggestion(object suggestion)
    {
        return suggestion is Customer { IsArchived: false };
    }
}
```

The inherited control retains filtering, focus, keyboard navigation, touch presentation, loading,
templates, and accessibility. Only the selection decision changes.

Prefer a semantic hook such as `CanCommitSuggestion` or `OnClosing` over a raw input hook such as
`OnKeyDown`. A semantic hook applies to every input path. A keyboard override can accidentally make
mouse, touch, and automation behave differently.

### Intercept a lifecycle

An editor dialog may be the standard dialog in every respect except that it protects unsaved work:

```csharp
public sealed class EditorDialog : Dialog
{
    public bool HasUnsavedChanges { get; set; }

    protected override void OnClosing(DialogClosingEventArgs e)
    {
        base.OnClosing(e);

        if (HasUnsavedChanges &&
            e.Reason is DialogCloseReason.EscapeKey
                or DialogCloseReason.ScrimPressed)
        {
            e.Cancel = true;
        }
    }
}
```

Calling `base` first allows the control's contract to run before the specialization narrows it. A
component's reference page should say whether a hook is called before or after the corresponding
event and which state has already changed.

## Replace the complete appearance

If the behaviour is correct but the anatomy is not, provide another `ControlTheme`:

```xml
<ControlTheme x:Key="CompactDialogTheme"
              TargetType="kit:Dialog"
              BasedOn="{StaticResource {x:Type kit:Dialog}}">
    <Setter Property="Template">
        <ControlTemplate>
            <!-- Application-specific structure using the documented parts. -->
        </ControlTemplate>
    </Setter>
</ControlTheme>
```

```xml
<kit:Dialog Theme="{StaticResource CompactDialogTheme}" />
```

A replacement template must honor required template parts. Optional parts can be omitted and lose
only their corresponding affordance. The component page is the contract: it lists part names,
types, whether they are required, public pseudo-classes, and the properties the default template
binds.

Do not reach into the default template by visual-tree position. An element that is not a documented
part is an implementation detail and may move between releases.

## Choose composition or inheritance

<dl class="kit-decision">
  <div><dt>Choose composition</dt><dd>The rule varies per instance, should be injected, or should be tested without a control.</dd></div>
  <div><dt>Choose inheritance</dt><dd>You are publishing a reusable specialized control with a stable semantic difference.</dd></div>
  <div><dt>Choose a theme</dt><dd>The behaviour is already correct and only the visual anatomy differs.</dd></div>
  <div><dt>Request a hook</dt><dd>The only available override is raw input or private template structure. That indicates a missing semantic extension point.</dd></div>
</dl>

Both routes should converge on the same protected decision method. A composable policy is consulted
by the base implementation; a derived control may override that implementation. This prevents two
customization systems from acquiring different behaviour.

```csharp
protected virtual bool CanCommitSuggestion(object suggestion)
{
    return SelectionPolicy?.CanSelect(suggestion)
        ?? CanSelectItem?.Invoke(suggestion)
        ?? true;
}
```

That is the balance the library aims for: simple applications configure controls, larger applications
compose policies, and control authors still have a precise inheritance surface when they need one.
