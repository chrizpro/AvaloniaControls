# Accordion
## Group layout and controlled expansion

[MUI Accordion](https://mui.com/material-ui/api/accordion/) informed the disclosure customization; this C# group also coordinates individual panels.

<Api :rows="[
  { name: 'ItemSpacing', type: 'double', default: '8', summary: 'Nonnegative gap between panels; zero creates a joined group.' },
  { name: 'ExpandedIndex', type: 'int', default: '-1', summary: 'Two-way index of the first open panel. Set -1 to collapse all; in multiple mode selecting another index leaves existing panels open.' },
]" />

An item's `Expanding` and `Collapsing` events can cancel a transition. In single-open mode, if the old panel refuses to collapse, the new panel stays closed and `ExpandedIndex` reflects the actual state. If switching off `AllowMultiple` cannot close other panels, it remains enabled. Individual items inherit the appearance and content slots described on [Expansion Panel](/components/expansion-panel).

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

`AccordionItem` is an [ExpansionPanel](/components/expansion-panel), so each item supports a
subtitle, arbitrary body content, two-way `IsExpanded`, and its own expand/collapse methods and
events. The accordion coordinates those items; it does not own their content.

## API

<Api :rows="[
  { name: 'AllowMultiple', type: 'bool', default: 'false', summary: 'Allows several panels to remain open.' },
  { name: 'Items', type: 'collection', summary: 'AccordionItem controls in disclosure order.' },
]" />

<Api kind="methods" :rows="[
  { name: 'Expand(index) / Collapse(index)', type: 'bool', summary: 'Opens or closes the item at an index.' },
  { name: 'CollapseAll()', type: 'void', summary: 'Closes every realized item.' },
  { name: 'ExpandAll()', type: 'void', summary: 'Opens every item when AllowMultiple is true.' },
]" />
