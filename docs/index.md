---
layout: home

hero:
  name: AvaloniaControls.Kit
  text: Controls that still feel like Avalonia
  tagline: Bindable state, useful methods, replaceable templates, and adaptive behaviour. One token-driven assembly for desktop, mobile, and WebAssembly.
  actions:
    - theme: brand
      text: Browse components
      link: /components/
    - theme: alt
      text: Get started
      link: /guide/getting-started
    - theme: alt
      text: Validation
      link: /validation/
    - theme: alt
      text: Playground
      link: /playground/index.html
      target: _self

features:
  - title: State and action
    details: Avalonia properties describe durable state. Methods perform immediate work. Commands and events connect the same behaviour to MVVM and the control tree.
  - title: Composable by default
    details: Content regions and data templates handle local changes. Control themes replace the whole visual structure. Focused virtual hooks and policies change behaviour.
  - title: Adaptive, not platform-sniffing
    details: Layout, density and touch targets follow window width and the current input mode, so a snapped desktop window and a phone reach the same useful answer.
  - title: Validation for any control
    details: Rules, four interaction modes, async checks and a Form that submits only when everything passes — on text fields, pickers, check boxes and more.
    link: /validation/
  - title: Figures the tests draw
    details: Every image is rendered from the real control, on its own, in both themes, on every run.
    link: /blog/figures-found-the-bugs
  - title: Honest about the gaps
    details: What is deliberately missing, and why, is written down on the roadmap rather than left to be discovered.
    link: /releases/roadmap
---

## One control, several ways in

The API does not force every application into either code-behind or MVVM. Bind state when it belongs
to a view model, call a method when the view needs to do something now, and replace a template when
the default visual structure is not yours.

Browse **73 component guides**—from form fields and navigation to box plots, heat maps, and X/Y bubble maps—in the [alphabetical component catalogue](/components/).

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
  <div class="kit-api-path__item" role="listitem"><strong>Hooks</strong><span>specialize behaviour</span></div>
</div>

[Read the API design philosophy](/guide/api-design), then see [how to extend a control without
forking it](/guide/extending-controls).

## Every figure is a real frame

The screenshots in these pages are not mockups. They are rendered by the test suite from the actual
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

## Latest from the blog

<LatestPosts :count="3" />

More in the [blog](/blog/), and what each version contains in the [release notes](/releases/).
