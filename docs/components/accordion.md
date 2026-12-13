# Accordion

## Overview

`Accordion` is a group of collapsible sections that keeps one open at a time, or several if you allow it. Each section is an `AccordionItem`, which also works on its own as a single collapsible section.

## Examples

### Group layout and controlled expansion

The group also coordinates its individual panels.

An item's `Expanding` and `Collapsing` events can cancel a transition. In single-open mode, if the old panel refuses to collapse, the new panel stays closed and `ExpandedIndex` reflects the actual state. If switching off `AllowMultiple` cannot close other panels, it remains enabled. Each item has the appearance and content slots described under [A single panel](#a-single-panel) below.

A set of related disclosures. It keeps one panel open at a time by default, which suits FAQs and
compact settings groups. Set `AllowMultiple="True"` when answers should stay open independently.

```xml
<kit:Accordion>
  <kit:AccordionItem Header="What is included?" IsExpanded="True">
    Every plan includes desktop, mobile and browser support.
  </kit:AccordionItem>
  <kit:AccordionItem Header="Can I change plans?">
    Yes. Changes take effect at the next billing cycle.
  </kit:AccordionItem>
</kit:Accordion>
```

<Example example="accordion" poster="/snapshots/fig-accordion-light.png" posterDark="/snapshots/fig-accordion-dark.png" :height="460" caption="Opening one item closes the previous item." />

Each `AccordionItem` supports a subtitle, arbitrary body content, two-way `IsExpanded`, and its own
expand/collapse methods and events. The accordion coordinates its items; it does not own their
content.

### A single panel

An `AccordionItem` does not need an `Accordion` around it. On its own it is one collapsible section
with a header and arbitrary content, which suits a single optional part of a form or detail view.
For coordinated sections, put the items in an `Accordion`.

```xml
<kit:AccordionItem Header="Advanced settings" Subtitle="Optional controls"
                   IsExpanded="{Binding ShowAdvanced, Mode=TwoWay}">
  <kit:Switch Content="Use compact spacing" />
</kit:AccordionItem>
```

<Example example="accordion-item" poster="/snapshots/fig-accordion-item-light.png" posterDark="/snapshots/fig-accordion-item-dark.png" :height="380" caption="An open panel and a closed panel share the same header treatment." />

The header is a button, so pointer and keyboard activation use the same path. `Header` and
`HeaderTemplate` come from Avalonia's `HeaderedContentControl`; `Content` and `ContentTemplate`
allow any body. The default template exposes `PART_HeaderButton`.

### Layout and transition policies

Expansion and appearance can be configured independently.

`HeaderPadding` defaults to `16,12`; `ContentPadding` defaults to `16,4,16,16`. `ShowExpandIcon` and `ShowDivider` default to true. `ExpandIcon` and `CollapseIcon` accept arbitrary content, rendered through optional `IndicatorTemplate`.

```xml
<kit:AccordionItem Header="Advanced" HeaderPadding="12,6"
                   ContentPadding="12,4,12,8" ShowDivider="False"
                   ExpandIcon="+" CollapseIcon="−">
  <TextBox Watermark="Optional setting" />
</kit:AccordionItem>
```

`IsHeaderEnabled="False"` prevents header activation without disabling body controls or programmatic expansion. `Expanding` and `Collapsing` expose `CancelEventArgs`, including for bound state changes. Compose behavior with event handlers or override `OnExpanding` / `OnCollapsing` in a reusable subclass. `Expanded` and `Collapsed` only observe committed transitions.

### Variants

<Figure src="/snapshots/fig-accordion-variants-light.png" dark="/snapshots/fig-accordion-variants-dark.png" alt="Accordions in the outlined, plain and filled variants" />

```xml
<kit:Accordion Variant="Plain">...</kit:Accordion>
```

`Variant` is `Outlined`, the default, with a border around each item, `Plain`, with only a rule between items, or `Filled`, with a tinted surface and no border. Each item inherits it.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AccordionItem.CollapseIcon` | `object?` | `⌃` | Indicator content when expanded. |
| `AccordionItem.Content` | `object?` | `null` | Body content and its template. |
| `AccordionItem.ContentPadding` | `Thickness` | `16,4,16,16` | Padding around the disclosed content. |
| `AccordionItem.ExpandIcon` | `object?` | `⌄` | Indicator content when collapsed. |
| `AccordionItem.HeaderPadding` | `Thickness` | `16,12,16,12` | Padding around the header. |
| `AccordionItem.IndicatorTemplate` | `IDataTemplate?` | `null` | Template for the expansion indicator. |
| `AccordionItem.IsExpanded` | `bool` | `false` | Two-way disclosure state. |
| `AccordionItem.IsHeaderEnabled` | `bool` | `true` | Allows header activation. The body and programmatic methods remain available. |
| `AccordionItem.ShowDivider` | `bool` | `true` | Shows the rule between the header and body. |
| `AccordionItem.ShowExpandIcon` | `bool` | `true` | Shows the expansion indicator. |
| `AccordionItem.Subtitle` | `string?` | `null` | Optional supporting line in the header. |
| `AllowMultiple` | `bool` | `false` | Allows several panels to remain open. |
| `ExpandedIndex` | `int` | `-1` | Two-way index of the first open panel. Set -1 to collapse all; in multiple mode selecting another index leaves existing panels open. |
| `IsCollapsible` | `bool` | `true` | When false, requests to collapse the last open panel are rejected. Switching panels remains allowed. |
| `Items` | `collection` | `—` | AccordionItem controls in disclosure order. |
| `ItemSpacing` | `double` | `8` | Nonnegative gap between panels; zero creates a joined group. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `Variant` | [`AccordionVariant`](/csharp/accordion-variant) | `Outlined` | Outlined, Plain or Filled items. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AccordionItem.Collapse()` | `void` | Changes state while preserving its binding. |
| `AccordionItem.Expand()` | `void` | Changes state while preserving its binding. |
| `AccordionItem.Toggle()` | `void` | Changes state while preserving its binding. |
| `Collapse(int index)` | `bool` | Opens or closes the item at an index. |
| `CollapseAll()` | `void` | Closes every realized item. |
| `Expand(int index)` | `bool` | Opens or closes the item at an index. |
| `ExpandAll()` | `void` | Opens every item when AllowMultiple is true. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `AccordionItem.Expanding` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the panel closed. |
| `AccordionItem.Collapsing` | `CancelEventArgs` | Raised before closing. Set Cancel to keep the panel open. |
| `AccordionItem.Expanded` | `EventArgs` | Reports a committed state change; subclasses can override OnExpanded or OnCollapsed. |
| `AccordionItem.Collapsed` | `EventArgs` | Reports a committed state change; subclasses can override OnExpanded or OnCollapsed. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Accordion`. Entries written as `:state` or `Accordion:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Accordion:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:plain`, `:filled` | Pseudo-classes on `AccordionItem`, set from `Variant`. |
| `Accordion` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitExpansionHeader` | Expansion Header theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `AccordionItem:expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `AccordionItem:has-subtitle` | State selector maintained by the control; use it in styles to customize that state. |
| `AccordionItem:no-divider` | State selector maintained by the control; use it in styles to customize that state. |
| `AccordionItem:no-indicator` | State selector maintained by the control; use it in styles to customize that state. |
