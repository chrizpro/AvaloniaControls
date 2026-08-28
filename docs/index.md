---
layout: home

hero:
  name: AvaloniaControls.Kit
  text: Avalonia controls, built on tokens
  tagline: One assembly for desktop, mobile and the browser. Three controls to start with, and no literal colour anywhere in a template.
  actions:
    - theme: brand
      text: Get started
      link: /guide/getting-started
    - theme: alt
      text: Components
      link: /components/button
    - theme: alt
      text: Playground
      link: /playground/
      target: _self

features:
  - title: Token-driven
    details: Every control resolves its colours, spacing and radii through named resources. Override a handful of brushes and the whole library follows — in both theme variants, at once.
  - title: Built on the framework
    details: Button derives from Avalonia's Button and Dropdown from ComboBox. Commands, keyboard navigation, selection and virtualization are the framework's, not a reimplementation.
  - title: One build, every target
    details: The library references only the core Avalonia package, so the same assembly loads under WebAssembly and on mobile with no platform-specific variant.
---

## Every figure on this site is a real frame

The screenshots in these pages are not mockups. They are rendered by the test suite from the actual
controls, in both theme variants, on every build — so a figure cannot show something the library no
longer does.

The playgrounds go further: they are the Avalonia application itself, compiled to WebAssembly and
embedded in the page. What you click is the library.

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
