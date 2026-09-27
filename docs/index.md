---
layout: home

hero:
  name: AvaloniaControls.Kit
  text: Avalonia controls, built on tokens
  tagline: Desktop first, mobile second, one assembly for both. Three controls to start with, and no literal colour anywhere in a template.
  actions:
    - theme: brand
      text: Get started
      link: /guide/getting-started
    - theme: alt
      text: Components
      link: /components/button
    - theme: alt
      text: Playground
      link: /playground/index.html
      target: _self

features:
  - title: Token-driven
    details: Every control resolves its colours, spacing and radii through named resources. Override a handful of brushes and the whole library follows — in both theme variants, at once.
  - title: Built on the framework
    details: Button derives from Avalonia's Button and Dropdown from ComboBox. Commands, keyboard navigation, selection and virtualization are the framework's, not a reimplementation.
  - title: Adapts on width, not on OS
    details: Controls switch layout, density and touch targets on how wide the window is and whether the last input was a finger — so a snapped desktop window and a phone get the same correct answer.
---

## Every figure on this site is a real frame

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
