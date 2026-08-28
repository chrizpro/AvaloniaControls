# Dropdown

A single-select field with a label, helper and error text, two field treatments, a leading icon, a
clear button and a loading state.

`Dropdown` derives from Avalonia's `ComboBox`, so item binding, selection, popup placement, keyboard
navigation and virtualization are the framework's rather than a reimplementation. Only the template
and the field furniture around it are new.

```xml
<kit:Dropdown Label="Environment"
              PlaceholderText="Choose one"
              ItemsSource="{Binding Environments}"
              SelectedItem="{Binding Environment}"
              IsClearable="True" />
```

<Playground control="dropdown" poster="/snapshots/dropdowns-light.png" posterDark="/snapshots/dropdowns-dark.png" />

## Variants and states

<Figure
  src="/snapshots/dropdowns-light.png"
  dark="/snapshots/dropdowns-dark.png"
  alt="Outlined and filled dropdowns with helper text, error state, leading icon, loading, disabled and the size ramp" />

## Validation

`ErrorText` is the switch. Setting it to a non-empty value puts the field into its error appearance
and takes the place of `HelperText`, so you do not have to clear one to show the other.

```xml
<kit:Dropdown Label="Environment"
              HelperText="Applies to the next deployment."
              ErrorText="{Binding EnvironmentError}"
              ItemsSource="{Binding Environments}"
              SelectedItem="{Binding Environment}" />
```

## Loading

`IsLoading` swaps the chevron for a progress ring and stops the field taking input, so nobody opens
an empty list while the items are still being fetched. It deliberately does **not** touch
`IsEnabled` — that stays yours to control.

## Clearing

`IsClearable` shows a clear button whenever something is selected. It resets `SelectedItem` and
`SelectedIndex`, and marks the click handled so the popup does not open on the way out — which is
the opposite of what someone pressing "clear" wants.

`ClearSelection()` does the same thing from code.

## Not in this version

Type-ahead search and multi-select are the two obvious gaps. Both change the control's selection
model rather than just its template, so they are deliberately left out of the first release rather
than half-built.

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>Full keyboard navigation from the base <code>ComboBox</code>: arrow keys, Home/End, type-to-select, Escape to dismiss.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>Use <code>Size="Large"</code> so the field clears the 44px touch-target floor. The popup uses the platform's overlay, so a long list scrolls rather than running off the screen.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Web</span>
    <span>The popup is drawn inside the application's own overlay layer, so it is clipped by the canvas rather than by the browser window. Inside a page that means it cannot escape the embedded frame — worth remembering if you host the app in a small iframe of your own.</span>
  </div>
</div>

## API

<Api :rows="[
  { name: 'Variant', type: 'FieldVariant', default: 'Outlined', summary: 'Outlined or Filled field treatment.' },
  { name: 'Size', type: 'ControlSize', default: 'Medium', summary: 'Small, Medium or Large.' },
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption above the field.' },
  { name: 'HelperText', type: 'string?', default: 'null', summary: 'Guidance below the field.' },
  { name: 'ErrorText', type: 'string?', default: 'null', summary: 'Validation message. Non-empty switches the field to its error appearance and replaces HelperText.' },
  { name: 'Icon / IconTemplate', type: 'object?', default: 'null', summary: 'Leading adornment inside the field.' },
  { name: 'IsClearable', type: 'bool', default: 'false', summary: 'Shows a clear button while something is selected.' },
  { name: 'IsLoading', type: 'bool', default: 'false', summary: 'Progress ring in place of the chevron; stops taking input without touching IsEnabled.' },
  { name: 'ClearSelection()', type: 'void', summary: 'Resets SelectedItem and SelectedIndex.' },
  { name: 'ItemsSource / SelectedItem', type: '—', summary: 'Inherited from ComboBox, along with PlaceholderText, ItemTemplate, IsDropDownOpen and MaxDropDownHeight.' },
]" />
