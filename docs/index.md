---
layout: home
title: Controls for every screen
---

## One control, several ways in

The API does not force every application into either code-behind or MVVM. Bind state when it belongs
to a view model, call a method when the view needs to do something now, and replace a template when
the default visual structure is not yours.

Browse form fields, navigation, feedback, and data display in the [component catalog](/components/).
Add specialized features with [Extensions](/extensions/): RichTextEditor, Graphs, and Validations.

Turn those controls into application features with [Recipes](/recipes/): validated settings,
MVVM dialogs, loading and recovery states, custom item templates, behavior overrides, reusable
control themes, and touch-friendly layouts.

Prefer code to XAML? The [C# API](/csharp/) covers code-first setup, control class contracts,
and useful public supporting types, starting with Button and Dialog.

<div class="kit-api-path" role="list" aria-label="The five parts of a Kit control API">
  <div class="kit-api-path__item" role="listitem"><strong>Properties</strong><span>describe state</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Methods</strong><span>perform actions</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Events</strong><span>report lifecycle</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Templates</strong><span>compose appearance</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Hooks</strong><span>specialize behavior</span></div>
</div>

[Read the API design philosophy](/guide/api-design), then see [how to extend a control without
forking it](/guide/extending-controls).

## Every figure is a real frame

The images in these pages are not mockups. They are rendered by the test suite from the actual
controls, in both theme variants, on every build — so a figure cannot show something the library no
longer does.

The playgrounds go further: they are the Avalonia application itself, compiled to WebAssembly and
embedded in the page. What you click is the library — and switching the device picker to Phone
reloads the same build with the mobile code path forced, rather than showing you a picture of it.

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago" IsExpandable="True">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />

    <kit:Card.Actions>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Dismiss" Variant="Text" Size="Small" />
            <kit:Button Content="Open" Size="Small" />
        </StackPanel>
    </kit:Card.Actions>
</kit:Card>
```

## Desktop inspection

Inspect the running desktop app with the separate [Desktop inspector](/guide/desktop-inspector):
control trees, live properties, DataContext state, and a change timeline.

## Latest from the blog

<LatestPosts :count="3" />

More in the [blog](/blog/), and what each version contains in the [release notes](/releases/).
